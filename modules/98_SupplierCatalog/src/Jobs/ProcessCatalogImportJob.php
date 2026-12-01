<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Jobs;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\SupplierCatalog\Application\Services\CatalogImportRunner;
use Modules\SupplierCatalog\Models\CatalogImport;

/**
 * Streams one uploaded price list into the virtual catalogue in the background: a file can be several hundred MB, so it never runs in
 * the request. One attempt only: a failed import is shown to the user, who can fix the file and upload it again.
 */
final class ProcessCatalogImportJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries = 1;

    public int $timeout = 7200;

    public function __construct(public readonly string $importId, public readonly string $tenantId)
    {
        $this->afterCommit();
        $this->onQueue((string) config('supplier_catalog.queue', 'catalog-imports'));
    }

    public function handle(CatalogImportRunner $runner, TenantContext $context): void
    {
        $import = CatalogImport::withoutGlobalScopes()->where('tenant_id', $this->tenantId)->whereKey($this->importId)->first();

        if ($import === null) {
            return;
        }

        $context->setTenant(Tenant::query()->find($this->tenantId));

        try {
            $runner->run($import);
        } finally {
            $context->clear();
        }
    }
}
