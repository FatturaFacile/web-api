<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\SolarOm\Domain\Enums\DefectType;
use Modules\SolarOm\Domain\Enums\IecClass;
use Modules\SolarOm\Domain\Enums\WorkOrderPriority;
use Modules\SolarOm\Domain\Enums\WorkOrderType;

/**
 * Classification of the anomalies of a CEI EN 62446-3 radiometric inspection and the follow-up they trigger. Pure.
 */
final class ThermographyClassifier
{
    public function __construct(
        private readonly float $class2MinDeltaT = 10.0,
        private readonly float $class3MinDeltaT = 20.0,
        private readonly float $degradationPctPerYear = 0.55,
        private readonly float $endOfWarrantyPmaxPct = 87.4,
    ) {}

    /**
     * IEC class from the temperature difference to the neighbouring cells (kelvin). The structural defects without a usable
     * temperature (open string, broken glass) are class 3.
     */
    public function severity(DefectType $type, ?float $deltaT): IecClass
    {
        if ($type === DefectType::OpenString || $type === DefectType::BrokenGlassDelaminationSnailTrails) {
            return IecClass::IecClass3;
        }

        if ($deltaT === null) {
            return IecClass::IecClass2;
        }

        if ($deltaT >= $this->class3MinDeltaT) {
            return IecClass::IecClass3;
        }

        return $deltaT >= $this->class2MinDeltaT ? IecClass::IecClass2 : IecClass::IecClass1;
    }

    /**
     * Class 1 anomalies are only monitored; the others open a field work order.
     */
    public function needsWorkOrder(IecClass $class): bool
    {
        return $class !== IecClass::IecClass1;
    }

    public function workOrderType(DefectType $type): WorkOrderType
    {
        return match ($type) {
            DefectType::BypassDiodeShortOpenSubstring => WorkOrderType::BypassDiodeReplacement,
            DefectType::JunctionBoxOverheating => WorkOrderType::JunctionBoxRepair,
            DefectType::OpenString => WorkOrderType::StringInspection,
            default => WorkOrderType::ModuleReplacement,
        };
    }

    public function priority(IecClass $class, DefectType $type): WorkOrderPriority
    {
        if ($class === IecClass::IecClass3) {
            return $type === DefectType::JunctionBoxOverheating || $type === DefectType::HotSpotDeltaTGt20c ? WorkOrderPriority::Critical : WorkOrderPriority::High;
        }

        return WorkOrderPriority::Normal;
    }

    /**
     * An open string is a wiring problem, not a module defect: it carries no manufacturer claim.
     */
    public function isWarrantyClaimable(DefectType $type): bool
    {
        return $type !== DefectType::OpenString;
    }

    /**
     * Guaranteed Pmax of a module (watt) after a number of years under a linear degradation warranty, floored at the end-of-warranty guarantee.
     */
    public function guaranteedPmaxWp(float $nameplatePmaxWp, float $ageYears, int $warrantyYears): float
    {
        $floor = $nameplatePmaxWp * $this->endOfWarrantyPmaxPct / 100.0;
        $guaranteed = $nameplatePmaxWp * (1.0 - $this->degradationPctPerYear / 100.0 * max(0.0, $ageYears));

        return round(max($floor, $guaranteed), 2);
    }

    public function ageYears(?CarbonImmutable $installedOn, CarbonImmutable $asOf): float
    {
        return $installedOn === null ? 0.0 : round(max(0.0, $installedOn->diffInDays($asOf, false)) / 365.25, 2);
    }
}
