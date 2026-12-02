<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Commands;

use Modules\FxHedgingTreasury\Domain\ValueObjects\PoolId;

/**
 * Quarterly liquidation of the intercompany interest of a pool: the Hamburg statement of every participant, the interest debit / credit notes, the
 * withholding taxes and the general ledger entry. A simulation returns the same figures and writes nothing. The enforcement overrides the
 * safe harbour setting of the pool for this run (null: use the setting of the pool).
 */
final readonly class LiquidateQuarterlyCashPoolInterestCommand
{
    public function __construct(
        public PoolId $poolId,
        public int $year,
        public int $quarter,
        public bool $simulate = false,
        public ?bool $blockOnBreach = null,
        public ?string $actorId = null,
    ) {}
}
