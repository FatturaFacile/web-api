<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Disinfection system of the installation.
 */
enum DisinfectionSystem: string
{
    use HasValues;

    case LIQUID_CHLORINE = 'LIQUID_CHLORINE';
    case TRICHLOR_TABLETS = 'TRICHLOR_TABLETS';
    case SALT_ELECTROLYSIS = 'SALT_ELECTROLYSIS';
    case ACTIVE_OXYGEN = 'ACTIVE_OXYGEN';
    case UV_C_LAMP = 'UV_C_LAMP';
    case OZONE = 'OZONE';
    case BROMINE = 'BROMINE';
}
