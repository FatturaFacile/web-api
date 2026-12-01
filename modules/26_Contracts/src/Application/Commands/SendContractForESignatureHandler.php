<?php

declare(strict_types=1);

namespace Modules\Contracts\Application\Commands;

use App\Models\User;
use Enterprise\EventBus\Contracts\EventBusInterface;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Events\ContractSentForESignatureEvent;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractAgreementClause;
use Modules\Contracts\Models\ContractESignatureWorkflow;
use Modules\ElectronicSignature\Enums\Jurisdiction;
use Modules\ElectronicSignature\Enums\SignatureLevel;
use Modules\ElectronicSignature\Services\EnvelopeService;

final readonly class SendContractForESignatureHandler
{
    public function __construct(
        private EnvelopeService $envelopeService,
        private EventBusInterface $events,
    ) {}

    public function handle(SendContractForESignatureCommand $command): ContractESignatureWorkflow
    {
        $contract = ContractAgreement::query()->with(['clauses', 'versions'])->findOrFail($command->contractId);

        if (! in_array($contract->status, [ContractAgreementStatus::Draft, ContractAgreementStatus::InNegotiation], true)) {
            throw ValidationException::withMessages([
                'status' => __('contracts.clm.invalid_status_for_signature'),
            ]);
        }

        $jurisdiction = $command->jurisdictionOverride ?? $contract->governing_law->signatureJurisdiction();
        $onerousClauses = $contract->clauses->filter(static fn (ContractAgreementClause $c): bool => (bool) $c->is_onerous_art_1341)->values();
        $requiresDoubleSignature = (bool) $contract->requires_double_signature_art_1341 || $onerousClauses->isNotEmpty();

        // Attempt Mod 036 Envelope creation outside DB transaction when a provider config is available for the tenant.
        $envelopeId = null;
        $actor = $command->actorUserId !== null ? User::query()->find($command->actorUserId) : null;
        if ($actor !== null) {
            try {
                $envelope = $this->envelopeService->create([
                    'signable_type' => 'contract_agreement',
                    'signable_id' => $contract->id,
                    'title' => "{$contract->contract_number} — {$contract->title}",
                    'required_level' => SignatureLevel::Advanced->value,
                    'jurisdiction' => Jurisdiction::tryFrom($jurisdiction)?->value ?? Jurisdiction::Eidas->value,
                    'recipients' => [
                        [
                            'name' => $command->signerName,
                            'email' => $command->signerEmail,
                            'role' => 'signer',
                            'routing_order' => 1,
                        ],
                    ],
                ], null, $actor, null, null);
                $envelopeId = $envelope->id;
            } catch (\Throwable) {
                // Fallback gracefully if tenant has no active Mod 036 provider configured yet; CLM workflow remains atomic.
                $envelopeId = null;
            }
        }

        return DB::transaction(function () use ($command, $contract, $jurisdiction, $onerousClauses, $requiresDoubleSignature, $envelopeId): ContractESignatureWorkflow {
            $locked = ContractAgreement::query()->lockForUpdate()->findOrFail($contract->id);
            $latestVersion = $locked->versions()->first();

            $workflow = ContractESignatureWorkflow::query()->create([
                'tenant_id' => $locked->tenant_id,
                'contract_id' => $locked->id,
                'contract_version_id' => $latestVersion?->id,
                'envelope_id' => $envelopeId,
                'governing_law' => $locked->governing_law,
                'jurisdiction' => $jurisdiction,
                'requires_double_signature_art_1341' => $requiresDoubleSignature,
                'onerous_clause_ids' => $onerousClauses->pluck('id')->all(),
                'onerous_clause_summary' => $onerousClauses->map(static fn (ContractAgreementClause $c): array => [
                    'id' => $c->id,
                    'code' => $c->clause_code,
                    'title' => $c->title,
                ])->all(),
                'status' => 'PendingSignature',
                'signer_name' => $command->signerName,
                'signer_email' => $command->signerEmail,
                'sent_at' => now(),
                'created_by' => $command->actorUserId,
            ]);

            $locked->update([
                'status' => ContractAgreementStatus::PendingSignature,
                'requires_double_signature_art_1341' => $requiresDoubleSignature,
                'signature_envelope_id' => $envelopeId,
                'updated_by' => $command->actorUserId,
            ]);

            $this->events->publishAndDispatch(new ContractSentForESignatureEvent(
                contractId: $locked->id,
                workflowId: $workflow->id,
                jurisdiction: $jurisdiction,
                requiresDoubleSignatureArt1341: $requiresDoubleSignature,
                tenantId: (string) $locked->tenant_id,
            ));

            return $workflow;
        });
    }
}
