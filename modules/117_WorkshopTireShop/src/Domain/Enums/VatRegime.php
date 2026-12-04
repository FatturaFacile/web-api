<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * VAT regime of a regulatory contribution line: the rate comes from the configuration of the country.
 */
enum VatRegime: string
{
    use HasValues;

    case STANDARD = 'standard';
    case REDUCED = 'reduced';
    case EXEMPT = 'exempt';
}
