<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating\Kpi;

use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\ValueObjects\KpiContext;
use Modules\SupplierPortal\ValueObjects\KpiResult;

/**
 * One objective KPI of the vendor rating. A calculator never throws for a supplier without data: it returns a result
 * whose value is null so the engine leaves the KPI out and renormalises the weights.
 */
interface KpiCalculator
{
    public function kpi(): VendorRatingKpi;

    public function calculate(KpiContext $context): KpiResult;
}
