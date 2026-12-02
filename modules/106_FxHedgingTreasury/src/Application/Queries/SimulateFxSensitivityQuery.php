<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Queries;

use Carbon\CarbonImmutable;

/**
 * Margin sensitivity: a shock in percent per foreign currency against the reporting currency (+5 EUR means EUR appreciates by 5%).
 */
final readonly class SimulateFxSensitivityQuery
{
    /**
     * @param  array<string, string>  $shocks  currency => percent
     */
    public function __construct(
        public CarbonImmutable $asOf,
        public array $shocks,
        public int $horizonMonths = 12,
    ) {}
}
