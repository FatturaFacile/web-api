<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Sources;

use Illuminate\Database\Eloquent\Model;
use Modules\Contracts\Domain\Enums\ContractAgreementStatus;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractAgreementClause;
use Modules\ElectronicSignature\Contracts\SignableDocumentSource;
use Modules\ElectronicSignature\DTOs\SignableDocument;
use Modules\ElectronicSignature\Enums\SignableType;
use Modules\ElectronicSignature\Exceptions\SignatureException;
use Modules\ElectronicSignature\Models\SignatureEnvelope;
use Modules\ElectronicSignature\Services\SimpleDocumentRenderer;

/**
 * Mod 098 CLM ContractAgreement signable document source for Mod 036 Electronic Signature.
 * Supports Swiss CO/OR (ZertES) and Italian Civil Code Art. 1341-1342 Double Signature for onerous clauses.
 */
final class ContractAgreementSignableSource implements SignableDocumentSource
{
    public function __construct(private readonly SimpleDocumentRenderer $renderer) {}

    public function type(): SignableType
    {
        return SignableType::ContractAgreement;
    }

    public function find(string $id): ?Model
    {
        return ContractAgreement::query()->with('clauses')->find($id);
    }

    public function document(Model $record, string $locale): SignableDocument
    {
        if (! $record instanceof ContractAgreement) {
            throw new SignatureException('document_not_found', 404);
        }

        $record->loadMissing('clauses');

        $facts = [
            ['Contract Number', $record->contract_number],
            ['Title', $record->title],
            ['Counterparty', $record->counterparty_name ?? $record->counterparty_type->value],
            ['Category', $record->category->value],
            ['Governing Law', $record->governing_law->value],
            ['Effective Date', $record->effective_date->toDateString()],
            ['End Date', $record->initial_end_date?->toDateString() ?? 'Perpetual'],
            ['Last Valid Cancellation Date', $record->last_valid_cancellation_date?->toDateString() ?? 'N/A'],
            ['Total Value', number_format((float) $record->total_contract_value, 2, '.', "'").' '.$record->currency],
        ];

        $notes = [];
        $onerous = $record->clauses->filter(static fn (ContractAgreementClause $clause): bool => $clause->is_onerous_art_1341);

        if ($record->requires_double_signature_art_1341 || $onerous->isNotEmpty()) {
            $codes = $onerous->map(static fn (ContractAgreementClause $clause): string => "{$clause->clause_code}: {$clause->title}")->implode('; ');
            $notes[] = "Art. 1341-1342 c.c. Double Signature Required — Onerous Clauses: {$codes}";
        }

        $pdf = $this->renderer->render(
            "Contract {$record->contract_number} — {$record->title}",
            $facts,
            [],
            $notes,
            'FatturaFacile CLM (Mod 098)',
        );

        return new SignableDocument(
            $pdf,
            "{$record->contract_number} — {$record->title}",
            (string) $record->total_contract_value,
            $record->currency,
            fileName: "contract-{$record->contract_number}.pdf",
        );
    }

    public function onCompleted(Model $record, SignatureEnvelope $envelope): void
    {
        if (! $record instanceof ContractAgreement) {
            return;
        }

        $workflow = $record->signatureWorkflows()->where('envelope_id', $envelope->id)->first();
        if ($workflow !== null) {
            $workflow->update([
                'primary_signature_signed_at' => $workflow->primary_signature_signed_at ?? now(),
                'primary_signature_hash' => $workflow->primary_signature_hash ?? ($envelope->signed_sha256 ?? $envelope->original_sha256),
                'status' => $record->requires_double_signature_art_1341 && $workflow->double_signature_signed_at === null
                    ? 'PrimarySigned'
                    : 'Completed',
                'completed_at' => $record->requires_double_signature_art_1341 && $workflow->double_signature_signed_at === null
                    ? null
                    : now(),
            ]);
        }

        if (! $record->requires_double_signature_art_1341 || $record->double_signature_art_1341_signed_at !== null) {
            $record->update([
                'primary_signed_at' => $record->primary_signed_at ?? now(),
                'status' => ContractAgreementStatus::Active,
            ]);
        } else {
            $record->update(['primary_signed_at' => $record->primary_signed_at ?? now()]);
        }
    }

    public function onDeclined(Model $record, SignatureEnvelope $envelope): void
    {
        if (! $record instanceof ContractAgreement) {
            return;
        }

        $record->signatureWorkflows()->where('envelope_id', $envelope->id)->update(['status' => 'Declined']);
        $record->update(['status' => ContractAgreementStatus::InNegotiation]);
    }

    public function onExpired(Model $record, SignatureEnvelope $envelope): void
    {
        if (! $record instanceof ContractAgreement) {
            return;
        }

        $record->signatureWorkflows()->where('envelope_id', $envelope->id)->update(['status' => 'Expired']);
    }
}
