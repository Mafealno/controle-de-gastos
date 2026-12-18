const encoder = new TextEncoder();

async function sha256(value: string): Promise<Uint8Array> {
  return new Uint8Array(await crypto.subtle.digest("SHA-256", encoder.encode(value)));
}

// Compara resumos de tamanho fixo, então o tempo não depende de onde as strings diferem nem do tamanho.
// Segredo ausente ou vazio nunca autentica (falha fechada), mesmo que o outro lado também seja vazio.
export async function constantTimeEqual(left: string, right: string): Promise<boolean> {
  if (!left || !right) return false;
  const [leftDigest, rightDigest] = await Promise.all([sha256(left), sha256(right)]);
  let difference = 0;
  for (let index = 0; index < leftDigest.length; index++) {
    difference |= leftDigest[index] ^ rightDigest[index];
  }
  return difference === 0;
}

export async function computeSignature(rawBody: string, appSecret: string): Promise<string> {
  const key = await crypto.subtle.importKey(
    "raw",
    encoder.encode(appSecret),
    { name: "HMAC", hash: "SHA-256" },
    false,
    ["sign"],
  );
  const mac = new Uint8Array(await crypto.subtle.sign("HMAC", key, encoder.encode(rawBody)));
  const hex = Array.from(mac, (byte) => byte.toString(16).padStart(2, "0")).join("");
  return `sha256=${hex}`;
}

export async function isValidSignature(
  rawBody: string,
  signatureHeader: string | null,
  appSecret: string,
): Promise<boolean> {
  if (!signatureHeader) return false;
  return constantTimeEqual(signatureHeader, await computeSignature(rawBody, appSecret));
}

export async function isValidBearer(authorizationHeader: string | null, token: string): Promise<boolean> {
  if (!authorizationHeader?.startsWith("Bearer ")) return false;
  return constantTimeEqual(authorizationHeader.slice("Bearer ".length), token);
}
