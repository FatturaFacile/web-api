<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * How a center prices what it hands to another center of the same company.
 */
enum InternalPricingRule: string
{
    use HasValues;

    case STANDARD_COST = 'STANDARD_COST';
    case TRANSFER_PRICE = 'TRANSFER_PRICE';
    case COST_PLUS = 'COST_PLUS';
}
