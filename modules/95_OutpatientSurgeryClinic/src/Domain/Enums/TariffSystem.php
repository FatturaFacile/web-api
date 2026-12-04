<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Tariff system of a procedure code.
 */
enum TariffSystem: string
{
    use HasValues;

    case TARMED = 'tarmed';
    case TARDOC = 'tardoc';
    case SWISSDRG = 'swissdrg';
    case IT_NOMENCLATURE = 'it_nomenclature';
}
