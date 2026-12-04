<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Queries;

use Carbon\CarbonImmutable;

/**
 * Net currency exposure per currency and monthly maturity bucket against the active hedging instruments, with the hedge ratio of every bucket.
 */
final readonly class ComputeNetCurrencyExposureAndHedgeRatioQuery
{
    /**
     * @param  list<string>  $currencies  currencies shown even without a movement (default EUR, CHF, USD, GBP)
     */
    public function __construct(
        public CarbonImmutable $asOf,
        public int $horizonMonths = 12,
        public array $currencies = [],
    ) {}
}
