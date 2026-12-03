<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * OECD transfer pricing methods (Guidelines chapter II).
 */
enum TpMethod: string
{
    use HasValues;

    case CUP = 'CUP';
    case COST_PLUS = 'COST_PLUS';
    case RESALE_MINUS = 'RESALE_MINUS';
    case TNMM = 'TNMM';
    case PROFIT_SPLIT = 'PROFIT_SPLIT';
}
