<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Application\Commands;

use Modules\DebtAndLeasing\Application\Services\LeasingScheduleService;
use Modules\DebtAndLeasing\Application\Services\LoanScheduleService;
use Modules\DebtAndLeasing\Domain\Enums\ScheduleOwnerType;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;

/**
 * The future outflows reach the liquidity forecast (Mod 017) through the DebtAndLeasingFlowSource, which reads the
 * installments not yet posted: generating the plan stamps them as synced.
 */
final readonly class GenerateLoanAndLeasingAmortizationPlanHandler
{
    public function __construct(private LoanScheduleService $loans, private LeasingScheduleService $leases) {}

    public function handle(GenerateLoanAndLeasingAmortizationPlanCommand $command): FinancialLoanOrMortgage|LeasingContractSchedule
    {
        if ($command->ownerType === ScheduleOwnerType::LOAN) {
            return $this->loans->generate(FinancialLoanOrMortgage::query()->findOrFail($command->ownerId), $command->userId);
        }

        return $this->leases->generate(LeasingContractSchedule::query()->findOrFail($command->ownerId), $command->userId);
    }
}
