import { extractMessages } from "./payload";
import { constantTimeEqual, isValidBearer, isValidSignature } from "./security";

const DEFAULT_PENDING_LIMIT = 100;
const MAX_PENDING_LIMIT = 500;
const DEFAULT_RETENTION_DAYS = 30;
const MILLISECONDS_PER_DAY = 24 * 60 * 60 * 1000;

interface PendingRow {
  seq: number;
  wamid: string;
  payload: string;
}

async function handleVerification(url: URL, env: Env): Promise<Response> {
  const mode = url.searchParams.get("hub.mode");
  const token = url.searchParams.get("hub.verify_token");
  const challenge = url.searchParams.get("hub.challenge");
  if (mode === "subscribe" && token !== null && challenge !== null && (await constantTimeEqual(token, env.VERIFY_TOKEN))) {
    return new Response(challenge, { status: 200 });
  }
  return new Response("Forbidden", { status: 403 });
}

async function handleIncoming(request: Request, env: Env): Promise<Response> {
  const rawBody = await request.text();
  if (!(await isValidSignature(rawBody, request.headers.get("X-Hub-Signature-256"), env.APP_SECRET))) {
    return new Response("Unauthorized", { status: 401 });
  }

  let body: unknown;
  try {
    body = JSON.parse(rawBody);
  } catch {
    return new Response("Bad Request", { status: 400 });
  }

  const messages = extractMessages(body);
  if (messages.length > 0) {
    const receivedAt = new Date().toISOString();
    const insert = env.DB.prepare("INSERT OR IGNORE INTO messages (wamid, received_at, payload) VALUES (?, ?, ?)");
    await env.DB.batch(messages.map((message) => insert.bind(message.wamid, receivedAt, message.json)));
  }
  return new Response("OK", { status: 200 });
}

function parseNonNegativeInteger(value: string | null, fallback: number): number | null {
  if (value === null) return fallback;
  return /^\d+$/.test(value) ? Number(value) : null;
}

async function handlePending(request: Request, url: URL, env: Env): Promise<Response> {
  if (!(await isValidBearer(request.headers.get("Authorization"), env.PC_TOKEN))) {
    return new Response("Unauthorized", { status: 401 });
  }

  const after = parseNonNegativeInteger(url.searchParams.get("after"), 0);
  const requestedLimit = parseNonNegativeInteger(url.searchParams.get("limit"), DEFAULT_PENDING_LIMIT);
  if (after === null || requestedLimit === null || requestedLimit === 0) {
    return new Response("Bad Request", { status: 400 });
  }
  const limit = Math.min(requestedLimit, MAX_PENDING_LIMIT);

  const { results } = await env.DB
    .prepare("SELECT seq, wamid, payload FROM messages WHERE seq > ? ORDER BY seq ASC LIMIT ?")
    .bind(after, limit)
    .all<PendingRow>();

  const messages = results.map((row) => ({ seq: row.seq, wamid: row.wamid, payload: JSON.parse(row.payload) }));
  const nextSeq = messages.length > 0 ? messages[messages.length - 1].seq : after;
  return Response.json({ messages, nextSeq });
}

export async function pruneOldMessages(env: Env, now: Date = new Date()): Promise<void> {
  const parsedDays = Number(env.RETENTION_DAYS);
  const retentionDays = Number.isFinite(parsedDays) && parsedDays > 0 ? parsedDays : DEFAULT_RETENTION_DAYS;
  const cutoff = new Date(now.getTime() - retentionDays * MILLISECONDS_PER_DAY).toISOString();
  await env.DB.prepare("DELETE FROM messages WHERE received_at < ?").bind(cutoff).run();
}

export default {
  async fetch(request: Request, env: Env): Promise<Response> {
    const url = new URL(request.url);
    if (url.pathname === "/webhook" && request.method === "GET") return handleVerification(url, env);
    if (url.pathname === "/webhook" && request.method === "POST") return handleIncoming(request, env);
    if (url.pathname === "/pending" && request.method === "GET") return handlePending(request, url, env);
    return new Response("Not Found", { status: 404 });
  },

  async scheduled(_controller: ScheduledController, env: Env): Promise<void> {
    await pruneOldMessages(env);
  },
} satisfies ExportedHandler<Env>;
