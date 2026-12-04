<?php

declare(strict_types=1);

namespace Modules\ArubaEInvoicing\Console;

use Illuminate\Console\Command;
use Modules\ArubaEInvoicing\Jobs\SyncArubaJob;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;

/**
 * Periodic reconciliation with Aruba for every tenant that has an enabled configuration (callbacks can be lost; Aruba retries them only five times).
 */
final class ArubaSyncCommand extends Command
{
    protected $signature = 'aruba:sync {--tenant= : Only this tenant UUID} {--scope=all : out, in or all}';

    protected $description = 'Queue the reconciliation of sent and received invoices with Aruba for the tenants that use it';

    public function handle(): int
    {
        $scope = in_array($this->option('scope'), ['out', 'in', 'all'], true) ? (string) $this->option('scope') : 'all';

        $tenantIds = ArubaConfiguration::withoutGlobalScopes()
            ->where('enabled', true)
            ->whereNotNull('tenant_id')
            ->when($this->option('tenant'), fn ($query, $tenant) => $query->where('tenant_id', $tenant))
            ->pluck('tenant_id');

        foreach ($tenantIds as $tenantId) {
            SyncArubaJob::dispatch((string) $tenantId, $scope);
        }

        $this->info("Queued {$tenantIds->count()} Aruba reconciliations.");

        return self::SUCCESS;
    }
}
