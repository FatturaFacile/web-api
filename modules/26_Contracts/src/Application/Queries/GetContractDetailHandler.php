<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Queries;

use Carbon\CarbonImmutable;
use Modules\Contracts\Domain\Enums\LinkedModuleCode;
use Modules\Contracts\Domain\Support\CancellationDeadlineCalculator;
use Modules\Contracts\Models\ContractAgreement;

final class GetContractDetailHandler
{
    /**
     * @return array{
     *   contract: ContractAgreement,
     *   days_until_cancellation_deadline: ?int,
     *   radar_bucket: ?string,
     *   financial_summary: array{
     *     total_contract_value: string,
     *     consumed_contract_value: string,
     *     remaining_value: string,
     *     burn_down_percentage: float,
     *     currency: string,
     *     by_module: array<string, array{count: int, committed: string, consumed: string}>
     *   }
     * }
     */
    public function handle(GetContractDetailQuery $query): array
    {
        $contract = ContractAgreement::query()
            ->with([
                'owner',
                'clauses',
                'versions',
                'obligations.owner',
                'obligations.completedBy',
                'linkedRecords',
                'escalations',
                'signatureWorkflows',
            ])
            ->findOrFail($query->contractId);

        $today = CarbonImmutable::today();
        $daysLeft = CancellationDeadlineCalculator::daysRemaining($contract->last_valid_cancellation_date, $today);
        $bucket = CancellationDeadlineCalculator::classifyBucket($contract->last_valid_cancellation_date, $today);

        $byModule = [];
        foreach (LinkedModuleCode::cases() as $code) {
            $subset = $contract->linkedRecords->where('module_code', $code);
            $byModule[$code->value] = [
                'count' => $subset->count(),
                'committed' => number_format((float) $subset->sum('committed_amount'), 4, '.', ''),
                'consumed' => number_format((float) $subset->sum('consumed_amount'), 4, '.', ''),
            ];
        }

        return [
            'contract' => $contract,
            'days_until_cancellation_deadline' => $daysLeft,
            'radar_bucket' => $bucket,
            'financial_summary' => [
                'total_contract_value' => (string) $contract->total_contract_value,
                'consumed_contract_value' => (string) $contract->consumed_contract_value,
                'remaining_value' => $contract->remainingValue(),
                'burn_down_percentage' => $contract->burnDownPercentage(),
                'currency' => $contract->currency,
                'by_module' => $byModule,
            ],
        ];
    }
}
