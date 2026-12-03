<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Direction of the financing seen from the Swiss company.
 */
enum SafeHarbourDirection: string
{
    use HasValues;

    case LoanFromRelated = 'loan_from_related';
    case AdvanceToRelated = 'advance_to_related';
}
