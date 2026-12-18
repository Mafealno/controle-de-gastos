declare namespace Cloudflare {
  interface Env {
    DB: D1Database;
    APP_SECRET: string;
    VERIFY_TOKEN: string;
    PC_TOKEN: string;
    RETENTION_DAYS?: string;
    TEST_MIGRATIONS: import("@cloudflare/vitest-pool-workers").D1Migration[];
  }
}
interface Env extends Cloudflare.Env {}
