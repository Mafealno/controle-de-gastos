export interface IncomingMessage {
  wamid: string;
  json: string;
}

interface WebhookBody {
  entry?: { changes?: { value?: { messages?: { id?: unknown }[] } }[] }[];
}

// Uma entrada por mensagem de entry[].changes[].value.messages[]; notificações de status não têm messages.
export function extractMessages(body: unknown): IncomingMessage[] {
  const messages: IncomingMessage[] = [];
  for (const entry of (body as WebhookBody)?.entry ?? []) {
    for (const change of entry?.changes ?? []) {
      for (const message of change?.value?.messages ?? []) {
        if (typeof message?.id === "string" && message.id.length > 0) {
          messages.push({ wamid: message.id, json: JSON.stringify(message) });
        }
      }
    }
  }
  return messages;
}
