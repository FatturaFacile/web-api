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

final readonly class SignContractPrimaryHandler
{
    public function __construct(private EventBusInterface $events) {}

    public function handle(SignContractPrimaryCommand $command): ContractESignatureWorkflow
    {
        return DB::transaction(function () use ($command): ContractESignatureWorkflow {
            $contract = ContractAgreement::query()->lockForUpdate()->findOrFail($command->contractId);

            if ($contract->status !== ContractAgreementStatus::PendingSignature) {
                throw ValidationException::withMessages([
                    'status' => __('contracts.clm.not_pending_signature'),
                ]);
            }

            $workflow = $contract->signatureWorkflows()
                ->whereIn('status', ['PendingSignature', 'PrimarySigned'])
                ->first();

            if ($workflow === null) {
                throw ValidationException::withMessages([
                    'signature' => __('contracts.clm.signature_workflow_missing'),
                ]);
            }

            if ($workflow->primary_signature_signed_at !== null) {
                throw ValidationException::withMessages([
                    'signature' => __('contracts.clm.primary_signature_already_recorded'),
                ]);
            }

            $signedAt = now();
            $signerName = $command->signerName ?? $workflow->signer_name;
            $hash = hash('sha256', "{$contract->id}|primary|{$signerName}|{$signedAt->toIso8601String()}");

            $requiresDouble = (bool) $workflow->requires_double_signature_art_1341;

            $workflow->update([
                'primary_signature_signed_at' => $signedAt,
                'primary_signature_hash' => $hash,
                'status' => $requiresDouble ? 'PrimarySigned' : 'Completed',
                'completed_at' => $requiresDouble ? null : $signedAt,
                'updated_by' => $command->actorUserId,
            ]);

            $contract->update([
                'primary_signed_at' => $signedAt,
                'status' => $requiresDouble ? ContractAgreementStatus::PendingSignature : ContractAgreementStatus::Active,
                'updated_by' => $command->actorUserId,
            ]);

            if (! $requiresDouble) {
                $this->events->publishAndDispatch(new ContractSignedEvent(
                    contractId: $contract->id,
                    workflowId: $workflow->id,
                    doubleSignatureArt1341Completed: false,
                    tenantId: (string) $contract->tenant_id,
                ));
            }

            return $workflow->fresh();
        });
    }
}
