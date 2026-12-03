<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating\Kpi;

use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Contracts\SupplierComplianceStatusInterface;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\ValueObjects\KpiContext;
use Modules\SupplierPortal\ValueObjects\KpiResult;

/**
 * Document and compliance completeness: the share of the required documents that are approved and not expired, read from
 * the compliance dossier through its interface. A supplier from which no document is required has no data for this KPI.
 */
final readonly class ComplianceKpiCalculator implements KpiCalculator
{
    public function __construct(private SupplierComplianceStatusInterface $compliance) {}

    public function kpi(): VendorRatingKpi
    {
        return VendorRatingKpi::Compliance;
    }

    public function calculate(KpiContext $context): KpiResult
    {
        $percent = $this->compliance->completenessPercent($context->tenantId, $context->supplierId());

        return new KpiResult(VendorRatingKpi::Compliance, $percent === null ? null : Decimal::of($percent, 2), [
            'completeness_percent' => $percent === null ? null : Decimal::of($percent, 2),
            'blocking_issues' => count($this->compliance->blockingIssues($context->tenantId, $context->supplierId())),
        ]);
    }
}
