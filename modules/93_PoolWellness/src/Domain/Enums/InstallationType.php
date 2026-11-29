<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Kind of water installation served by the vertical.
 */
enum InstallationType: string
{
    use HasValues;

    case RESIDENTIAL_POOL = 'RESIDENTIAL_POOL';
    case CONDOMINIUM_POOL = 'CONDOMINIUM_POOL';
    case PUBLIC_HOTEL_POOL = 'PUBLIC_HOTEL_POOL';
    case ORNAMENTAL_FOUNTAIN = 'ORNAMENTAL_FOUNTAIN';
    case SPA_WELLNESS = 'SPA_WELLNESS';
    case WATER_TREATMENT_PLANT = 'WATER_TREATMENT_PLANT';
}
