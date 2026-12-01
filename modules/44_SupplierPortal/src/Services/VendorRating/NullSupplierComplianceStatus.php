<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating;

use Modules\SupplierPortal\Contracts\SupplierComplianceStatusInterface;

/**
 * Fallback of the compliance interface when the qualification dossier does not bind its own implementation: no blocking
 * issue and no document data, so the compliance KPI is simply left out of the rating.
 */
final class NullSupplierComplianceStatus implements SupplierComplianceStatusInterface
{
    public function blockingIssues(string $tenantId, string $supplierId): array
    {
        return [];
    }

    public function completenessPercent(string $tenantId, string $supplierId): ?string
    {
        return null;
    }
}
