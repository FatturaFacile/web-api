<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Contracts\Domain\Enums\ObligationStatus;
use Modules\Contracts\Domain\Enums\ObligationType;
use Modules\Contracts\Domain\Support\RecurrenceRuleCalculator;
use Modules\Contracts\Models\ClmContractObligation;
use Modules\Contracts\Models\ContractAgreement;

final readonly class ManageContractObligationHandler
{
    public function handle(ManageContractObligationCommand $command): ClmContractObligation
    {
        return match ($command->action) {
            ManageContractObligationCommand::ACTION_CREATE => $this->create($command),
            ManageContractObligationCommand::ACTION_UPDATE => $this->update($command),
            ManageContractObligationCommand::ACTION_COMPLETE => $this->complete($command),
            ManageContractObligationCommand::ACTION_WAIVE => $this->waive($command),
            default => throw ValidationException::withMessages(['action' => __('contracts.clm.unsupported_obligation_action')]),
        };
    }

    private function create(ManageContractObligationCommand $command): ClmContractObligation
    {
        $contract = ContractAgreement::query()->findOrFail($command->contractId);

        if ($command->recurrenceRule !== null && trim($command->recurrenceRule) !== '') {
            RecurrenceRuleCalculator::parse($command->recurrenceRule);
        }

        return ClmContractObligation::query()->create([
            'tenant_id' => $contract->tenant_id,
            'contract_id' => $contract->id,
            'title' => (string) $command->title,
            'description' => $command->description,
            'obligation_type' => ObligationType::from((string) $command->obligationType),
            'owner_user_id' => $command->ownerUserId ?? $command->actorUserId,
            'due_date' => (string) $command->dueDate,
            'recurrence_rule' => $command->recurrenceRule,
            'status' => ObligationStatus::Pending,
            'created_by' => $command->actorUserId,
        ]);
    }

    private function update(ManageContractObligationCommand $command): ClmContractObligation
    {
        $obligation = ClmContractObligation::query()->findOrFail($command->obligationId);

        if ($command->recurrenceRule !== null && trim($command->recurrenceRule) !== '') {
            RecurrenceRuleCalculator::parse($command->recurrenceRule);
        }

        $updates = array_filter([
            'title' => $command->title,
            'description' => $command->description,
            'obligation_type' => $command->obligationType !== null ? ObligationType::from($command->obligationType) : null,
            'owner_user_id' => $command->ownerUserId,
            'due_date' => $command->dueDate,
            'recurrence_rule' => $command->recurrenceRule,
            'status' => $command->status !== null ? ObligationStatus::from($command->status) : null,
            'updated_by' => $command->actorUserId,
        ], static fn (mixed $v): bool => $v !== null);

        $obligation->update($updates);

        return $obligation->fresh('owner');
    }

    private function complete(ManageContractObligationCommand $command): ClmContractObligation
    {
        return DB::transaction(function () use ($command): ClmContractObligation {
            $obligation = ClmContractObligation::query()->lockForUpdate()->findOrFail($command->obligationId);

            if (in_array($obligation->status, [ObligationStatus::Completed, ObligationStatus::Waived], true)) {
                throw ValidationException::withMessages([
                    'status' => __('contracts.clm.obligation_already_closed'),
                ]);
            }

            $obligation->update([
                'status' => ObligationStatus::Completed,
                'completed_at' => now(),
                'completed_by_user_id' => $command->actorUserId,
                'evidence_document_id' => $command->evidenceDocumentId,
                'completion_notes' => $command->completionNotes,
                'updated_by' => $command->actorUserId,
            ]);

            if ($obligation->recurrence_rule !== null && trim($obligation->recurrence_rule) !== '') {
                $nextDue = RecurrenceRuleCalculator::nextDueDate(
                    CarbonImmutable::instance($obligation->due_date->toDateTimeImmutable()),
                    $obligation->recurrence_rule,
                );

                if ($nextDue !== null) {
                    ClmContractObligation::query()->create([
                        'tenant_id' => $obligation->tenant_id,
                        'contract_id' => $obligation->contract_id,
                        'title' => $obligation->title,
                        'description' => $obligation->description,
                        'obligation_type' => $obligation->obligation_type,
                        'owner_user_id' => $obligation->owner_user_id,
                        'due_date' => $nextDue->toDateString(),
                        'recurrence_rule' => $obligation->recurrence_rule,
                        'status' => ObligationStatus::Pending,
                        'parent_obligation_id' => $obligation->id,
                        'created_by' => $command->actorUserId,
                    ]);
                }
            }

            return $obligation->fresh('owner');
        });
    }

    private function waive(ManageContractObligationCommand $command): ClmContractObligation
    {
        $obligation = ClmContractObligation::query()->findOrFail($command->obligationId);

        if (in_array($obligation->status, [ObligationStatus::Completed, ObligationStatus::Waived], true)) {
            throw ValidationException::withMessages([
                'status' => __('contracts.clm.obligation_already_closed'),
            ]);
        }

        $obligation->update([
            'status' => ObligationStatus::Waived,
            'completed_at' => now(),
            'completed_by_user_id' => $command->actorUserId,
            'completion_notes' => $command->completionNotes,
            'updated_by' => $command->actorUserId,
        ]);

        return $obligation->fresh('owner');
    }
}
