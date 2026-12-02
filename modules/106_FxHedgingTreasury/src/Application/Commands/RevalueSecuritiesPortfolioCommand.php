<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Commands;

use Carbon\CarbonImmutable;

/**
 * Batch revaluation of the open positions at a date: optional market prices per position, the accrued coupon (rateo) and the unrealised result are
 * recomputed; with the year-end flag a year-end valuation movement is written to the ledger of every position.
 */
final readonly class RevalueSecuritiesPortfolioCommand
{
    /**
     * @param  array<string, string>  $prices  holding id => market price
     */
    public function __construct(
        public CarbonImmutable $asOf,
        public array $prices = [],
        public bool $recordYearEnd = false,
        public ?string $actorId = null,
    ) {}
}
