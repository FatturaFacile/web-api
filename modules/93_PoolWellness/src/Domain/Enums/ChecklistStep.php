<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Step of a service visit checklist.
 */
enum ChecklistStep: string
{
    use HasValues;

    case COVER_REMOVAL = 'COVER_REMOVAL';
    case PUMP_CONTROLLER_REASSEMBLY = 'PUMP_CONTROLLER_REASSEMBLY';
    case FILTER_BACKWASH = 'FILTER_BACKWASH';
    case BALANCE_TANK_CLEANING = 'BALANCE_TANK_CLEANING';
    case BOTTOM_VACUUMING = 'BOTTOM_VACUUMING';
    case WATERLINE_BRUSHING = 'WATERLINE_BRUSHING';
    case CHEMICAL_DOSING = 'CHEMICAL_DOSING';
    case WATER_TESTING = 'WATER_TESTING';
    case COVER_INSTALLATION = 'COVER_INSTALLATION';
    case LINES_DRAINAGE = 'LINES_DRAINAGE';
    case EQUIPMENT_CONSERVATION = 'EQUIPMENT_CONSERVATION';
    case FILTER_MEDIA_CHECK = 'FILTER_MEDIA_CHECK';
}
