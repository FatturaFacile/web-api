<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Hedging instrument of a derivative contract.
 */
enum InstrumentType: string
{
    use HasValues;

    case FxForwardOutright = 'fx_forward_outright';
    case FxSwap = 'fx_swap';
    case FxOptionCollar = 'fx_option_collar';
}
