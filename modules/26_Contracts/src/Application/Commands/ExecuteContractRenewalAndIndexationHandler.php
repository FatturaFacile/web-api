<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use Carbon\CarbonImmutable;
use Enterprise\EventBus\Contracts\EventBusInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Domain\Enums\IndexationRule;
use Modules\Contracts\Domain\Enums\RenewalType;
use Modules\Contracts\Domain\Support\CancellationDeadlineCalculator;
use Modules\Contracts\Domain\Support\IndexationCalculator;
use Modules\Contracts\Events\ContractRenewedAndIndexedEvent;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Services\ClmDmsBridgeService;

final readonly class ExecuteContractRenewalAndIndexationHandler
{
    public function __construct(
        private ClmDmsBridgeService $dmsBridge,
        private EventBusInterface $events,
    ) {}

    public function handle(ExecuteContractRenewalAndIndexationCommand $command): ContractAgreement
    {
        return DB::transaction(function () use ($command): ContractAgreement {
            $contract = ContractAgreement::query()->lockForUpdate()->findOrFail($command->contractId);

            if (in_array($contract->status, [
                ContractAgreementStatus::NoticeGiven,
                ContractAgreementStatus::Terminated,
                ContractAgreementStatus::Draft,
            ], true)) {
                throw ValidationException::withMessages([
                    'status' => __('contracts.clm.cannot_renew_in_status', ['status' => $contract->status->value]),
                ]);
            }

            $currentEnd = $contract->initial_end_date;
            if ($contract->renewal_type === RenewalType::Perpetual || $currentEnd === null) {
                throw ValidationException::withMessages([
                    'renewal_type' => __('contracts.clm.perpetual_contract_cannot_renew'),
                ]);
            }

            if ($command->newEndDate !== null) {
                $newEnd = CarbonImmutable::parse($command->newEndDate)->startOfDay();
            } elseif ($contract->renewal_term_months !== null && $contract->renewal_term_months > 0) {
                $newEnd = $currentEnd->addMonthsNoOverflow((int) $contract->renewal_term_months);
            } else {
                throw ValidationException::withMessages([
                    'renewal_term_months' => __('contracts.clm.renewal_term_or_date_required'),
                ]);
            }

            if ($newEnd->lte($currentEnd)) {
                throw ValidationException::withMessages([
                    'new_end_date' => __('contracts.clm.new_end_date_must_be_later'),
                ]);
            }

            $newCancellationDate = CancellationDeadlineCalculator::calculate(
                $newEnd,
                (int) $contract->termination_notice_days,
                $contract->renewal_type,
            );

            $pct = $command->explicitIndexationPercentage
                ?? ($contract->indexation_percentage !== null ? (string) $contract->indexation_percentage : null)
                ?? IndexationCalculator::resolveLatestPublishedPercentage((string) $contract->tenant_id, $contract->indexation_rule);

            $indexed = IndexationCalculator::apply(
                (string) $contract->total_contract_value,
                $contract->indexation_rule,
                $pct,
            );

            $effectiveAt = CarbonImmutable::today();
            $contract->update([
                'initial_end_date' => $newEnd->toDateString(),
                'last_valid_cancellation_date' => $newCancellationDate?->toDateString(),
                'total_contract_value' => $indexed['new_value'],
                'indexation_percentage' => $contract->indexation_rule !== IndexationRule::None ? $indexed['applied_percentage'] : null,
                'last_indexed_at' => $contract->indexation_rule !== IndexationRule::None ? now() : $contract->last_indexed_at,
                'next_indexation_date' => $contract->indexation_rule !== IndexationRule::None ? $effectiveAt->addYear()->toDateString() : $contract->next_indexation_date,
                'status' => ContractAgreementStatus::Active,
                'updated_by' => $command->actorUserId,
            ]);

            $this->dmsBridge->recordVersionSnapshot(
                $contract,
                $command->isAutomatic ? 'Automatic evergreen renewal & indexation applied' : 'Contract renewed & indexed',
                [
                    'mode' => $command->isAutomatic ? 'automatic' : 'manual',
                    'previous_end_date' => $currentEnd->toDateString(),
                    'new_end_date' => $newEnd->toDateString(),
                    'new_cancellation_date' => $newCancellationDate?->toDateString(),
                    'old_total_value' => $indexed['old_value'],
                    'new_total_value' => $indexed['new_value'],
                    'applied_indexation_percentage' => $indexed['applied_percentage'],
                ],
                null,
                $command->actorUserId,
            );

            $this->events->publishAndDispatch(new ContractRenewedAndIndexedEvent(
                contractId: $contract->id,
                newEndDate: $newEnd->toDateString(),
                newCancellationDate: $newCancellationDate?->toDateString(),
                oldTotalValue: $indexed['old_value'],
                newTotalValue: $indexed['new_value'],
                appliedIndexationPercentage: $indexed['applied_percentage'],
                effectiveDate: $effectiveAt->toDateString(),
                tenantId: (string) $contract->tenant_id,
            ));

            return $contract->fresh(['clauses', 'versions', 'obligations', 'linkedRecords', 'signatureWorkflows']);
        });
    }
}
