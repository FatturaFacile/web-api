<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Enums;

use Modules\InternationalTaxEngine\Domain\Enums\Concerns\HasValues;

/**
 * How the VAT rate of a rule is found: the rate of the fixed code, or of the seller / ship-to country by the category of the product group.
 */
enum RateResolution: string
{
    use HasValues;

    case Fixed = 'fixed';
    case SellerCountry = 'seller_country';
    case ShipToCountry = 'ship_to_country';
}
