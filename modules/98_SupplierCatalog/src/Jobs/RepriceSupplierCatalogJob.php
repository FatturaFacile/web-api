<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Jobs;

use Illuminate\Bus\Queueable;
use Illuminate\Contracts\Queue\ShouldQueue;
use Illuminate\Foundation\Bus\Dispatchable;
use Illuminate\Queue\InteractsWithQueue;
use Illuminate\Queue\SerializesModels;
use Modules\SupplierCatalog\Application\Services\DiscountMatrixService;

/**
 * Prices the stored articles of a supplier again after its discount rules changed (a rule edit or a METEL discount family import).
 */
final class RepriceSupplierCatalogJob implements ShouldQueue
{
    use Dispatchable, InteractsWithQueue, Queueable, SerializesModels;

    public int $tries = 1;

    public int $timeout = 3600;

    public function __construct(public readonly string $tenantId, public readonly string $supplierId)
    {
        $this->afterCommit();
        $this->onQueue((string) config('supplier_catalog.queue', 'catalog-imports'));
    }

    public function handle(DiscountMatrixService $matrices): void
    {
        $matrices->reprice($this->tenantId, $this->supplierId);
    }
}
