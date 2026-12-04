<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Console;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Console\Command;
use Modules\SupplierCatalog\Application\Services\OriginDocumentService;

/**
 * Daily alerts about the proofs of origin of the suppliers (EUR.1, REX, approved exporter) that are about to expire or expired.
 */
final class AlertExpiringOriginDocumentsCommand extends Command
{
    protected $signature = 'supplier-catalog:alert-expiring-origin-documents {--tenant= : Only this tenant id}';

    protected $description = 'Alert the purchasing staff about supplier proofs of origin expiring soon or expired';

    public function handle(TenantContext $tenantContext, OriginDocumentService $documents): int
    {
        $total = 0;

        Tenant::query()
            ->when($this->option('tenant') !== null, fn ($query) => $query->whereKey((string) $this->option('tenant')))
            ->each(function (Tenant $tenant) use ($tenantContext, $documents, &$total): void {
                $total += $tenantContext->runWithTenant($tenant, fn (): int => $documents->alertDue((string) $tenant->id));
            });

        $this->info("Proofs of origin alerted: {$total}");

        return self::SUCCESS;
    }
}
