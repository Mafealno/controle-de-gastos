import { env } from "cloudflare:workers";
import { beforeEach, describe, expect, it } from "vitest";
import worker, { pruneOldMessages } from "../src/index";
import { extractMessages } from "../src/payload";
import { computeSignature, constantTimeEqual, isValidBearer, isValidSignature } from "../src/security";

const BASE = "https://relay.test";
const PC_AUTH = { Authorization: `Bearer ${env.PC_TOKEN}` };

function webhookBody(...messages: object[]): string {
  return JSON.stringify({ object: "whatsapp_business_account", entry: [{ id: "1", changes: [{ field: "messages", value: { messages } }] }] });
}

const textMessage = (id: string, body = "gastei 20 no mercado") => ({
  id, from: "5511999999999", timestamp: "1766000000", type: "text", text: { body },
});

async function post(rawBody: string, signature?: string): Promise<Response> {
  const headers: Record<string, string> = { "Content-Type": "application/json" };
  headers["X-Hub-Signature-256"] = signature ?? (await computeSignature(rawBody, env.APP_SECRET));
  return worker.fetch(new Request(`${BASE}/webhook`, { method: "POST", headers, body: rawBody }), env);
}

async function countRows(): Promise<number> {
  const row = await env.DB.prepare("SELECT COUNT(*) AS total FROM messages").first<{ total: number }>();
  return row!.total;
}

const get = (path: string, headers: Record<string, string> = {}) =>
  worker.fetch(new Request(`${BASE}${path}`, { headers }), env);

beforeEach(async () => {
  await env.DB.exec("DELETE FROM messages");
});

describe("funções puras", () => {
  it("calcula o HMAC-SHA256 conhecido (RFC 4231, caso 2)", async () => {
    expect(await computeSignature("what do ya want for nothing?", "Jefe")).toBe(
      "sha256=5bdcc146bf60754e6a042426089575c75a003f089d2739839dec58b964ec3843",
    );
  });

  it("valida assinatura certa e rejeita errada ou ausente", async () => {
    const signature = await computeSignature("corpo", "segredo");
    expect(await isValidSignature("corpo", signature, "segredo")).toBe(true);
    expect(await isValidSignature("corpo adulterado", signature, "segredo")).toBe(false);
    expect(await isValidSignature("corpo", null, "segredo")).toBe(false);
  });

  it("compara tokens", async () => {
    expect(await constantTimeEqual("abc", "abc")).toBe(true);
    expect(await constantTimeEqual("abc", "abd")).toBe(false);
    expect(await isValidBearer("Bearer t", "t")).toBe(true);
    expect(await isValidBearer("t", "t")).toBe(false);
    expect(await isValidBearer(null, "t")).toBe(false);
  });

  it("falha fechada quando o segredo está ausente ou vazio", async () => {
    expect(await constantTimeEqual("", "")).toBe(false);
    expect(await constantTimeEqual("", "abc")).toBe(false);
    expect(await constantTimeEqual("abc", undefined as unknown as string)).toBe(false);
    expect(await isValidBearer("Bearer ", "")).toBe(false);
  });

  it("extrai mensagens e ignora status", () => {
    const body = JSON.parse(webhookBody(textMessage("wamid.A"), { id: "wamid.B", type: "audio", audio: { id: "media1" } }));
    expect(extractMessages(body).map((message) => message.wamid)).toEqual(["wamid.A", "wamid.B"]);
    expect(extractMessages({ entry: [{ changes: [{ value: { statuses: [{ id: "x" }] } }] }] })).toEqual([]);
    expect(extractMessages(null)).toEqual([]);
  });
});

describe("CA-1: GET /webhook", () => {
  it("devolve só o challenge com o verify token certo", async () => {
    const response = await get(`/webhook?hub.mode=subscribe&hub.verify_token=${env.VERIFY_TOKEN}&hub.challenge=12345`);
    expect(response.status).toBe(200);
    expect(await response.text()).toBe("12345");
  });

  it("devolve 403 com token errado ou modo errado", async () => {
    expect((await get("/webhook?hub.mode=subscribe&hub.verify_token=errado&hub.challenge=1")).status).toBe(403);
    expect((await get(`/webhook?hub.mode=outro&hub.verify_token=${env.VERIFY_TOKEN}&hub.challenge=1`)).status).toBe(403);
    expect((await get("/webhook")).status).toBe(403);
  });
});

describe("CA-2: assinatura inválida", () => {
  it("responde 401 e não grava", async () => {
    const response = await post(webhookBody(textMessage("wamid.X")), "sha256=" + "0".repeat(64));
    expect(response.status).toBe(401);
    expect(await countRows()).toBe(0);
  });

  it("responde 401 sem o cabeçalho", async () => {
    const response = await worker.fetch(new Request(`${BASE}/webhook`, { method: "POST", body: webhookBody(textMessage("wamid.X")) }), env);
    expect(response.status).toBe(401);
    expect(await countRows()).toBe(0);
  });
});

describe("CA-3: POST válido", () => {
  it("grava a mensagem e responde 200", async () => {
    const response = await post(webhookBody(textMessage("wamid.1")));
    expect(response.status).toBe(200);
    const row = await env.DB.prepare("SELECT wamid, payload FROM messages").first<{ wamid: string; payload: string }>();
    expect(row!.wamid).toBe("wamid.1");
    expect(JSON.parse(row!.payload).text.body).toBe("gastei 20 no mercado");
  });

  it("o mesmo wamid duas vezes gera uma só linha", async () => {
    const body = webhookBody(textMessage("wamid.DUP"));
    expect((await post(body)).status).toBe(200);
    expect((await post(body)).status).toBe(200);
    expect(await countRows()).toBe(1);
  });

  it("payload de status responde 200 sem gravar", async () => {
    const body = JSON.stringify({ entry: [{ changes: [{ value: { statuses: [{ id: "wamid.S", status: "read" }] } }] }] });
    expect((await post(body)).status).toBe(200);
    expect(await countRows()).toBe(0);
  });

  it("JSON inválido com assinatura certa responde 400", async () => {
    expect((await post("não é json")).status).toBe(400);
  });
});

describe("CA-4: GET /pending", () => {
  beforeEach(async () => {
    await post(webhookBody(textMessage("wamid.1"), textMessage("wamid.2"), textMessage("wamid.3")));
  });

  it("devolve em ordem crescente de seq com nextSeq", async () => {
    const data = (await (await get("/pending", PC_AUTH)).json()) as { messages: { seq: number; wamid: string }[]; nextSeq: number };
    expect(data.messages.map((message) => message.wamid)).toEqual(["wamid.1", "wamid.2", "wamid.3"]);
    expect(data.messages[0].seq).toBeLessThan(data.messages[1].seq);
    expect(data.nextSeq).toBe(data.messages[2].seq);
  });

  it("after devolve só seq maior", async () => {
    const all = (await (await get("/pending", PC_AUTH)).json()) as { messages: { seq: number }[] };
    const after = all.messages[0].seq;
    const data = (await (await get(`/pending?after=${after}`, PC_AUTH)).json()) as { messages: { wamid: string }[] };
    expect(data.messages.map((message) => message.wamid)).toEqual(["wamid.2", "wamid.3"]);
  });

  it("respeita limit e, sem novidades, nextSeq repete after", async () => {
    const data = (await (await get("/pending?limit=2", PC_AUTH)).json()) as { messages: unknown[] };
    expect(data.messages).toHaveLength(2);
    const empty = (await (await get("/pending?after=999999", PC_AUTH)).json()) as { messages: unknown[]; nextSeq: number };
    expect(empty.messages).toEqual([]);
    expect(empty.nextSeq).toBe(999999);
  });

  it("limit acima do máximo é limitado a 500 e valores inválidos dão 400", async () => {
    expect((await get("/pending?limit=100000", PC_AUTH)).status).toBe(200);
    expect((await get("/pending?limit=abc", PC_AUTH)).status).toBe(400);
    expect((await get("/pending?after=-1", PC_AUTH)).status).toBe(400);
  });

  it("sem token ou com token errado responde 401", async () => {
    expect((await get("/pending")).status).toBe(401);
    expect((await get("/pending", { Authorization: "Bearer errado" })).status).toBe(401);
  });
});

describe("poda", () => {
  it("apaga só o que passou da retenção", async () => {
    const old = new Date(Date.now() - 31 * 86_400_000).toISOString();
    const recent = new Date(Date.now() - 1 * 86_400_000).toISOString();
    await env.DB.batch([
      env.DB.prepare("INSERT INTO messages (wamid, received_at, payload) VALUES ('wamid.OLD', ?, '{}')").bind(old),
      env.DB.prepare("INSERT INTO messages (wamid, received_at, payload) VALUES ('wamid.NEW', ?, '{}')").bind(recent),
    ]);
    await pruneOldMessages(env);
    const rows = await env.DB.prepare("SELECT wamid FROM messages").all<{ wamid: string }>();
    expect(rows.results.map((row) => row.wamid)).toEqual(["wamid.NEW"]);
  });
});
