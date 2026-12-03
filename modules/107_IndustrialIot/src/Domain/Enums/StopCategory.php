<?php

declare(strict_types=1);

namespace Modules\IndustrialIot\Domain\Enums;

use Modules\IndustrialIot\Domain\Enums\Concerns\HasValues;

/**
 * Why a machine is not producing.
 */
enum StopCategory: string
{
    use HasValues;

    case UNPLANNED_BREAKDOWN = 'UNPLANNED_BREAKDOWN';
    case IDLE_STARVED = 'IDLE_STARVED';
    case SETUP = 'SETUP';
    case PLANNED_MAINTENANCE = 'PLANNED_MAINTENANCE';

    /** The time counts against the planned production time (availability losses). Planned maintenance is excluded from the planned time. */
    public function countsAsAvailabilityLoss(): bool
    {
        return $this !== self::PLANNED_MAINTENANCE;
    }

    /** The operator has to explain a prolonged stop of this category (planned maintenance is already explained by its work order). */
    public function needsOperatorReason(): bool
    {
        return $this !== self::PLANNED_MAINTENANCE;
    }
}
