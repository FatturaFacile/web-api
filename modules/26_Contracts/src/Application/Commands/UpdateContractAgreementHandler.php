<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Contracts\Domain\Enums\ClauseCategory;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractAgreementClause;
use Modules\Contracts\Services\ClmDmsBridgeService;

final readonly class UpdateContractAgreementHandler
{
    public function __construct(private ClmDmsBridgeService $dmsBridge) {}

    public function handle(UpdateContractAgreementCommand $command): ContractAgreement
    {
        return DB::transaction(function () use ($command): ContractAgreement {
            $contract = ContractAgreement::query()->lockForUpdate()->findOrFail($command->contractId);

            if (in_array($contract->status, [ContractAgreementStatus::Terminated, ContractAgreementStatus::Expired], true)) {
                throw ValidationException::withMessages([
                    'status' => __('contracts.clm.cannot_edit_closed_contract'),
                ]);
            }

            $before = [
                'title' => $contract->title,
                'initial_end_date' => $contract->initial_end_date?->toDateString(),
                'termination_notice_days' => $contract->termination_notice_days,
                'last_valid_cancellation_date' => $contract->last_valid_cancellation_date?->toDateString(),
                'total_contract_value' => (string) $contract->total_contract_value,
                'indexation_rule' => $contract->indexation_rule->value,
                'status' => $contract->status->value,
            ];

            $contract->fill($command->attributes);
            $contract->updated_by = $command->actorUserId;
            $contract->recalculateLastValidCancellationDate();
            $contract->save();

            if ($command->clauses !== null) {
                $contract->clauses()->delete();
                $sortOrder = 1;
                $hasOnerous = false;

                foreach ($command->clauses as $clauseData) {
                    $isOnerous = (bool) ($clauseData['is_onerous_art_1341'] ?? false);
                    if ($isOnerous) {
                        $hasOnerous = true;
                    }

                    ContractAgreementClause::query()->create([
                        'tenant_id' => $contract->tenant_id,
                        'contract_id' => $contract->id,
                        'clause_template_id' => $clauseData['clause_template_id'] ?? null,
                        'clause_code' => $clauseData['clause_code'],
                        'category' => ClauseCategory::from($clauseData['category']),
                        'title' => $clauseData['title'],
                        'body' => $clauseData['body'],
                        'is_onerous_art_1341' => $isOnerous,
                        'is_custom_override' => (bool) ($clauseData['is_custom_override'] ?? true),
                        'clause_version' => 1,
                        'sort_order' => $sortOrder++,
                        'created_by' => $command->actorUserId,
                    ]);
                }

                $contract->update(['requires_double_signature_art_1341' => $hasOnerous || (bool) ($command->attributes['requires_double_signature_art_1341'] ?? false)]);
            }

            $after = [
                'title' => $contract->title,
                'initial_end_date' => $contract->initial_end_date?->toDateString(),
                'termination_notice_days' => $contract->termination_notice_days,
                'last_valid_cancellation_date' => $contract->last_valid_cancellation_date?->toDateString(),
                'total_contract_value' => (string) $contract->total_contract_value,
                'indexation_rule' => $contract->indexation_rule->value,
                'status' => $contract->status->value,
            ];

            $this->dmsBridge->recordVersionSnapshot(
                $contract,
                $command->changeSummary ?? 'Contract agreement updated',
                ['before' => $before, 'after' => $after],
                null,
                $command->actorUserId,
            );

            return $contract->fresh(['clauses', 'versions', 'obligations', 'linkedRecords', 'signatureWorkflows']);
        });
    }
}
