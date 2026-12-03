<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Events;

use Illuminate\Foundation\Events\Dispatchable;

/**
 * A virtual catalogue article became (or was linked to) an operational product.
 */
final readonly class ExternalCatalogItemPromoted
{
    use Dispatchable;

    public function __construct(
        public string $tenantId,
        public string $externalItemId,
        public string $productId,
        public string $supplierId,
        public bool $productCreated,
    ) {}
}
