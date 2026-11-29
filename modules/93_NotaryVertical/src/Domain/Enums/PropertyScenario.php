<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Tax scenario of the deed (registration tax regime).
 */
enum PropertyScenario: string
{
    use HasValues;

    case PRIMA_CASA = 'prima_casa';
    case SECONDA_CASA = 'seconda_casa';
    case AGRICULTURAL_LAND = 'agricultural_land';
    case AGRICULTURAL_LAND_OTHER = 'agricultural_land_other';
    case VAT_SALE = 'vat_sale';
    case FIXED_DEED = 'fixed_deed';
    case FIXED_DEED_LOW = 'fixed_deed_low';
}
