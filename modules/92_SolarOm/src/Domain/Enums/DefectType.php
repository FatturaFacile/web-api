<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum DefectType: string
{
    case HotSpotDeltaTGt20c = 'hot_spot_delta_t_gt_20c';
    case BypassDiodeShortOpenSubstring = 'bypass_diode_short_open_substring';
    case JunctionBoxOverheating = 'junction_box_overheating';
    case BrokenGlassDelaminationSnailTrails = 'broken_glass_delamination_snail_trails';
    case PidPotentialInducedDegradation = 'pid_potential_induced_degradation';
    case OpenString = 'open_string';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
