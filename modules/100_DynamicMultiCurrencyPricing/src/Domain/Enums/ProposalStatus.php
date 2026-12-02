<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of an FX corridor breach proposal.
 */
enum ProposalStatus: string
{
    use HasValues;

    case PENDING = 'PENDING';
    case APPLIED = 'APPLIED';
    case DISMISSED = 'DISMISSED';
}
