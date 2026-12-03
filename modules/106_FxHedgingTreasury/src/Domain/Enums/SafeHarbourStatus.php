<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Result of the ESTV safe harbour validation of an intercompany interest rate.
 */
enum SafeHarbourStatus: string
{
    use HasValues;

    case Compliant = 'compliant';
    case Breach = 'breach';
    case NotApplicable = 'not_applicable';
    case MissingRate = 'missing_rate';
}
