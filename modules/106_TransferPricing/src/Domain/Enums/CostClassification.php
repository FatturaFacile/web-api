<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Treatment of a cost line in the cost plus base (OECD chapter VII).
 */
enum CostClassification: string
{
    use HasValues;

    case ELIGIBLE_DIRECT = 'ELIGIBLE_DIRECT';
    case ELIGIBLE_INDIRECT = 'ELIGIBLE_INDIRECT';
    case SHAREHOLDER_COST_EXCLUDED = 'SHAREHOLDER_COST_EXCLUDED';
    case PASS_THROUGH_NO_MARKUP = 'PASS_THROUGH_NO_MARKUP';
}
