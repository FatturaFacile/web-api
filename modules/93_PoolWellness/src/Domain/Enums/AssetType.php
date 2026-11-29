<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Asset kept in the technical room.
 */
enum AssetType: string
{
    use HasValues;

    case PUMP = 'PUMP';
    case DOSING_CONTROLLER = 'DOSING_CONTROLLER';
    case ELECTROLYSIS_CELL = 'ELECTROLYSIS_CELL';
    case UV_LAMP = 'UV_LAMP';
    case HEAT_EXCHANGER = 'HEAT_EXCHANGER';
    case SENSOR = 'SENSOR';
    case FILTER = 'FILTER';
    case HEAT_PUMP = 'HEAT_PUMP';
    case OTHER = 'OTHER';
}
