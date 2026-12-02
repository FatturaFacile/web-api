<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Enums;

use Modules\InternationalTaxEngine\Domain\Enums\Concerns\HasValues;

/**
 * Tax category of a VAT / MWST code.
 */
enum TaxCategory: string
{
    use HasValues;

    case Standard = 'standard';
    case Reduced = 'reduced';
    case SuperReduced = 'super_reduced';
    case HotelSpecial = 'hotel_special';
    case Exempt = 'exempt';
    case ReverseCharge = 'reverse_charge';
    case OutOfScope = 'out_of_scope';
}
