<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Events;

/**
 * Dispatched whenever the compliance picture of a supplier may have changed: a document was approved, rejected,
 * superseded or found expired, or a requirement was edited. The vendor rating engine listens to it.
 */
final readonly class SupplierComplianceChanged
{
    public function __construct(public string $tenantId, public string $supplierId) {}
}
