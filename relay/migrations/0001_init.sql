CREATE TABLE messages (
  seq INTEGER PRIMARY KEY AUTOINCREMENT,
  wamid TEXT NOT NULL UNIQUE,
  received_at TEXT NOT NULL,
  payload TEXT NOT NULL
);

CREATE INDEX idx_messages_received_at ON messages (received_at);
