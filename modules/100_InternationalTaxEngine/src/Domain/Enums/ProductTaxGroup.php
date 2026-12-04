<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Enums;

use Modules\InternationalTaxEngine\Domain\Enums\Concerns\HasValues;

/**
 * Tax group of the supplied product or service.
 */
enum ProductTaxGroup: string
{
    use HasValues;

    case StandardGoods = 'StandardGoods';
    case FoodBooksReduced = 'FoodBooks_Reduced';
    case HotelAccommodation = 'HotelAccommodation';
    case DigitalServicesTbe = 'DigitalServices_TBE';
    case ConstructionSubcontract = 'ConstructionSubcontract';
    case ExemptServices = 'ExemptServices';
}
