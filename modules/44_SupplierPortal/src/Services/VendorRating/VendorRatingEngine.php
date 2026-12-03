<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Services\VendorRating;

use Carbon\CarbonInterface;
use Modules\Procurement\Models\Supplier;
use Modules\Procurement\Services\SupplierPerformanceService;
use Modules\Procurement\Support\Decimal;
use Modules\SupplierPortal\Contracts\SupplierComplianceStatusInterface;
use Modules\SupplierPortal\Enums\VendorRatingKpi;
use Modules\SupplierPortal\Enums\VendorRatingTier;
use Modules\SupplierPortal\Services\VendorRating\Kpi\ComplianceKpiCalculator;
use Modules\SupplierPortal\Services\VendorRating\Kpi\IncomingQualityKpiCalculator;
use Modules\SupplierPortal\Services\VendorRating\Kpi\KpiCalculator;
use Modules\SupplierPortal\Services\VendorRating\Kpi\OtifDeliveryKpiCalculator;
use Modules\SupplierPortal\Services\VendorRating\Kpi\PriceCompetitivenessKpiCalculator;
use Modules\SupplierPortal\ValueObjects\KpiContext;
use Modules\SupplierPortal\ValueObjects\KpiResult;
use Modules\SupplierPortal\ValueObjects\RatingProfile;
use Modules\SupplierPortal\ValueObjects\RatingResult;
use Modules\SupplierPortal\ValueObjects\Score;

/**
 * Pure rating of a supplier (nothing is stored): runs the four KPI calculators over the rolling window, renormalises the
 * weights over the KPIs that have data (a supplier is never penalised for a KPI without data), normalises the total to
 * 0-100 and classifies the tier of the profile. Any blocking issue of the compliance dossier forces the tier BLOCKED
 * whatever the score.
 */
final readonly class VendorRatingEngine
{
    /**
     * @var list<KpiCalculator>
     */
    private array $calculators;

    public function __construct(
        private SupplierPerformanceService $performance,
        private SupplierComplianceStatusInterface $compliance,
        OtifDeliveryKpiCalculator $delivery,
        IncomingQualityKpiCalculator $quality,
        PriceCompetitivenessKpiCalculator $price,
        ComplianceKpiCalculator $complianceKpi,
    ) {
        $this->calculators = [$delivery, $quality, $price, $complianceKpi];
    }

    /**
     * Rolling window ending on the as-of date (inclusive) and spanning the profile months.
     *
     * @return array{from: string, to: string}
     */
    public static function window(RatingProfile $profile, CarbonInterface $asOf): array
    {
        $to = $asOf->copy()->startOfDay();

        return ['from' => $to->copy()->subMonthsNoOverflow($profile->windowMonths)->addDay()->toDateString(), 'to' => $to->toDateString()];
    }

    public function rate(Supplier $supplier, RatingProfile $profile, ?CarbonInterface $asOf = null): RatingResult
    {
        $asOf ??= now();
        $window = self::window($profile, $asOf);
        $tenantId = (string) $supplier->tenant_id;

        $context = new KpiContext(
            $tenantId,
            $supplier,
            $window['from'],
            $window['to'],
            $asOf->toDateString(),
            $this->performance->metrics($supplier, $window['from'], $window['to']),
        );

        $results = array_map(static fn (KpiCalculator $calculator): KpiResult => $calculator->calculate($context), $this->calculators);
        [$score, $kpis] = $this->combine($results, $profile);

        $blocking = $this->compliance->blockingIssues($tenantId, (string) $supplier->id);

        $tier = match (true) {
            $blocking !== [] => VendorRatingTier::Blocked,
            $score === null => null,
            default => $profile->tierFor($score),
        };

        return new RatingResult($score, $tier, $kpis, $blocking, $profile, $window['from'], $window['to']);
    }

    /**
     * Weighted average over the KPIs with data and the breakdown of every KPI. The compliance dossier alone never rates a supplier:
     * without a delivery, quality or price observation the supplier stays unrated.
     *
     * @param  list<KpiResult>  $results
     * @return array{0: ?Score, 1: array<string, array{value: ?string, weight: string, effective_weight: ?string, data_available: bool, sample: array<string, int|string|null>}>}
     */
    public function combine(array $results, RatingProfile $profile): array
    {
        $weighted = '0';
        $totalWeight = '0';

        foreach ($results as $result) {
            if ($result->hasData()) {
                $weight = $profile->weight($result->kpi);
                $weighted = Decimal::add($weighted, Decimal::mul((string) $result->value, $weight, 4), 4);
                $totalWeight = Decimal::add($totalWeight, $weight, 4);
            }
        }

        $hasOperationalData = array_filter($results, static fn (KpiResult $result): bool => $result->kpi !== VendorRatingKpi::Compliance && $result->hasData()) !== [];
        $hasWeight = $hasOperationalData && Decimal::isPositive($totalWeight);
        $kpis = [];

        foreach ($results as $result) {
            $weight = $profile->weight($result->kpi);
            $kpis[$result->kpi->value] = [
                'value' => $result->value,
                'weight' => $weight,
                'effective_weight' => $result->hasData() && $hasWeight ? Decimal::percentOf($weight, $totalWeight, 2) : null,
                'data_available' => $result->hasData(),
                'sample' => $result->sample,
            ];
        }

        return [$hasWeight ? Score::of(Decimal::div($weighted, $totalWeight, 4)) : null, $kpis];
    }
}
