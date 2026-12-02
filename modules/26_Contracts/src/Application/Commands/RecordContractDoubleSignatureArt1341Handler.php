<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use Enterprise\EventBus\Contracts\EventBusInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Events\ContractSignedEvent;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractESignatureWorkflow;

/**
 * Records the distinct second electronic signature required by Italian Civil Code Art. 1341-1342
 * specifically approving all onerous clauses (Clausole Vessatorie) before a contract can become Active.
 */
final readonly class RecordContractDoubleSignatureArt1341Handler
{
    public function __construct(private EventBusInterface $events) {}

    public function handle(RecordContractDoubleSignatureArt1341Command $command): ContractESignatureWorkflow
    {
        if (! $command->acknowledgmentConfirmed) {
            throw ValidationException::withMessages([
                'acknowledgment_confirmed' => __('contracts.clm.art_1341_confirmation_required'),
            ]);
        }

        return DB::transaction(function () use ($command): ContractESignatureWorkflow {
            $contract = ContractAgreement::query()->with('clauses')->lockForUpdate()->findOrFail($command->contractId);

            $workflow = $contract->signatureWorkflows()
                ->whereIn('status', ['PendingSignature', 'PrimarySigned'])
                ->first();

            if ($workflow === null) {
                throw ValidationException::withMessages([
                    'signature' => __('contracts.clm.signature_workflow_missing'),
                ]);
            }

            if (! $workflow->requires_double_signature_art_1341) {
                throw ValidationException::withMessages([
                    'signature' => __('contracts.clm.double_signature_not_required'),
                ]);
            }

            if ($workflow->primary_signature_signed_at === null) {
                throw ValidationException::withMessages([
                    'signature' => __('contracts.clm.primary_signature_required_first'),
                ]);
            }

            $requiredClauseIds = $contract->clauses
                ->filter(static fn ($clause): bool => (bool) $clause->is_onerous_art_1341)
                ->pluck('id')
                ->all();

            $missing = array_diff($requiredClauseIds, $command->acknowledgedClauseIds);
            if ($missing !== []) {
                throw ValidationException::withMessages([
                    'acknowledged_clause_ids' => __('contracts.clm.art_1341_all_onerous_clauses_required'),
                ]);
            }

            $signedAt = now();
            $signerName = $command->signerName ?? $workflow->signer_name;
            $ackText = $command->acknowledgmentText
                ?? __('contracts.clm.art_1341_default_acknowledgment');

            $hash = hash(
                'sha256',
                "{$contract->id}|double_art_1341|{$signerName}|".implode(',', $requiredClauseIds)."|{$signedAt->toIso8601String()}"
            );

            $workflow->update([
                'double_signature_signed_at' => $signedAt,
                'double_signature_hash' => $hash,
                'double_signature_acknowledgment_text' => $ackText,
                'status' => 'Completed',
                'completed_at' => $signedAt,
                'updated_by' => $command->actorUserId,
            ]);

            foreach ($contract->clauses as $clause) {
                if ($clause->is_onerous_art_1341) {
                    $clause->update([
                        'art_1341_acknowledged_at' => $signedAt,
                        'art_1341_acknowledged_by' => $signerName,
                    ]);
                }
            }

            $contract->update([
                'double_signature_art_1341_signed_at' => $signedAt,
                'status' => ContractAgreementStatus::Active,
                'updated_by' => $command->actorUserId,
            ]);

            $this->events->publishAndDispatch(new ContractSignedEvent(
                contractId: $contract->id,
                workflowId: $workflow->id,
                doubleSignatureArt1341Completed: true,
                tenantId: (string) $contract->tenant_id,
            ));

            return $workflow->fresh();
        });
    }
}
