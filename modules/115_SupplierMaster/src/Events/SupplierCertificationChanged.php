<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Events;

/**
 * A certification of a supplier was added, renewed, verified, changed, removed or reached its expiry date: the vendor
 * rating (compliance component) has to be recalculated.
 */
final readonly class SupplierCertificationChanged
{
    public function __construct(public string $supplierId, public string $tenantId, public string $reason) {}
}
