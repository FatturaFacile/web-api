<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Measured water parameter.
 */
enum ReadingParameter: string
{
    use HasValues;

    case ph = 'ph';
    case free_chlorine_mg_l = 'free_chlorine_mg_l';
    case total_chlorine_mg_l = 'total_chlorine_mg_l';
    case combined_chlorine_mg_l = 'combined_chlorine_mg_l';
    case cyanuric_acid_mg_l = 'cyanuric_acid_mg_l';
    case total_alkalinity_tac_mg_l = 'total_alkalinity_tac_mg_l';
    case calcium_hardness_th_mg_l = 'calcium_hardness_th_mg_l';
    case redox_potential_mv = 'redox_potential_mv';
    case salinity_g_l = 'salinity_g_l';
    case tds_mg_l = 'tds_mg_l';
    case water_temperature_celsius = 'water_temperature_celsius';
    case ambient_temperature_celsius = 'ambient_temperature_celsius';
}
