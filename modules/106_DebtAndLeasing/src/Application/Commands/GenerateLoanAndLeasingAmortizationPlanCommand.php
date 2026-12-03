<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Commands;

use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;

/**
 * Generates or recalculates (future installments only) the amortization plan of a loan or lease and syncs its future
 * cash outflows into the liquidity forecast (Mod 017).
 */
final readonly class GenerateLoanAndLeasingAmortizationPlanCommand
{
    public function __construct(
        public ScheduleOwnerType $ownerType,
        public string $ownerId,
        public ?string $userId = null,
    ) {}
}
