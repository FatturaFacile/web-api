<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Commands;

use Carbon\CarbonImmutable;
use Modules\FxHedgingTreasury\Domain\ValueObjects\PoolId;

/**
 * Daily sweep of a cash pool (ZBA to 0.00, target balancing, or the virtual notional offset) between the participant accounts and the master account,
 * the update of the intercompany current account by value date and the daily interest accrual. A simulation computes everything and writes nothing.
 */
final readonly class ExecuteDailyCashPoolSweepAndInterestCalcCommand
{
    public function __construct(
        public PoolId $poolId,
        public CarbonImmutable $sweepDate,
        public bool $simulate = false,
        public ?string $actorId = null,
    ) {}
}
