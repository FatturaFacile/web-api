<?php

declare(strict_types=1);

namespace Modules\ConversationalPortalAiBot\Http\Support;

use Illuminate\Support\Facades\DB;

/**
 * Publishes the tenant of the request to PostgreSQL (`app.tenant_id`) so the row level security policies of the chatbot tables apply to the connection.
 * On SQLite (development and tests) the TenantScope of the application is the only isolation and this does nothing.
 */
final class PostgresTenantSession
{
    public function apply(string $tenantId): void
    {
        if (DB::getDriverName() !== 'pgsql') {
            return;
        }

        DB::statement("SELECT set_config('app.tenant_id', ?, false)", [$tenantId]);
    }
}
