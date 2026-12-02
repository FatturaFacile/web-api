<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Services;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\Enums\InstrumentType;

/**
 * Contractual terms of an FX derivative the pricer needs. Rates are quoted as units of the sell currency for one unit of the buy currency;
 * the notional is in the buy currency. For a swap the value date is the near leg and the maturity date the far leg (the strike is the far rate).
 */
final readonly class DerivativeTerms
{
    public function __construct(
        public InstrumentType $instrument,
        public string $buyCurrency,
        public string $sellCurrency,
        public string $notional,
        public string $strike,
        public ?string $spotAtInception,
        public string $swapPoints,
        public ?string $optionCap,
        public ?string $optionFloor,
        public CarbonImmutable $valueDate,
        public CarbonImmutable $maturityDate,
    ) {}
}
