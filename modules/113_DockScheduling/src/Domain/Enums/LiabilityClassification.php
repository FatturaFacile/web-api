<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Enums;

/**
 * Who is responsible for the dwell time of a truck (demurrage audit).
 */
enum LiabilityClassification: string
{
    case WithinGracePeriod = 'within_grace_period';
    case CarrierLateArrivalExcluded = 'carrier_late_arrival_excluded';
    case FacilityDelayDemurrageRisk = 'facility_delay_demurrage_risk';
    case ForceMajeure = 'force_majeure';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
