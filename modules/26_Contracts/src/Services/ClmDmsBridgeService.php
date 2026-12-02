<?php

declare(strict_types=1);

namespace Modules\Contracts\Services;

use Illuminate\Support\Facades\Schema;
use Modules\Contracts\Models\ContractAgreement;
use Modules\Contracts\Models\ContractVersion;
use Modules\Documents\Models\DmsDocument;
use Modules\Documents\Models\DmsDocumentLink;

/**
 * Bridges Mod 098 CLM ContractAgreement versioning with Mod 007 DMS (DmsDocument / DmsDocumentLink).
 */
final class ClmDmsBridgeService
{
    public function ensureDmsDocument(ContractAgreement $contract, ?string $userId = null): ?DmsDocument
    {
        if (! Schema::hasTable('dms_documents') || ! Schema::hasTable('dms_document_links')) {
            return null;
        }

        if ($contract->dms_document_id !== null) {
            $existing = DmsDocument::query()->find($contract->dms_document_id);
            if ($existing !== null) {
                return $existing;
            }
        }

        $doc = DmsDocument::query()->create([
            'tenant_id' => $contract->tenant_id,
            'title' => "{$contract->contract_number} — {$contract->title}",
            'document_type' => 'contract',
            'status' => 'active',
            'created_by' => $userId ?? $contract->owner_user_id,
        ]);

        DmsDocumentLink::query()->create([
            'tenant_id' => $contract->tenant_id,
            'document_id' => $doc->id,
            'linkable_type' => 'clm_contract_agreement',
            'linkable_id' => $contract->id,
        ]);

        $contract->forceFill(['dms_document_id' => $doc->id])->saveQuietly();

        return $doc;
    }

    /**
     * @param  array<string, mixed>|null  $diffPayload
     */
    public function recordVersionSnapshot(
        ContractAgreement $contract,
        string $changeSummary,
        ?array $diffPayload = null,
        ?string $documentFileId = null,
        ?string $userId = null,
    ): ContractVersion {
        $contract->loadMissing('clauses');

        $snapshot = [
            'contract_number' => $contract->contract_number,
            'title' => $contract->title,
            'status' => $contract->status->value,
            'effective_date' => $contract->effective_date->toDateString(),
            'initial_end_date' => $contract->initial_end_date?->toDateString(),
            'renewal_type' => $contract->renewal_type->value,
            'renewal_term_months' => $contract->renewal_term_months,
            'termination_notice_days' => $contract->termination_notice_days,
            'last_valid_cancellation_date' => $contract->last_valid_cancellation_date?->toDateString(),
            'total_contract_value' => (string) $contract->total_contract_value,
            'currency' => $contract->currency,
            'indexation_rule' => $contract->indexation_rule->value,
            'requires_double_signature_art_1341' => (bool) $contract->requires_double_signature_art_1341,
            'clauses' => $contract->clauses->map(static fn ($clause): array => [
                'code' => $clause->clause_code,
                'title' => $clause->title,
                'is_onerous_art_1341' => (bool) $clause->is_onerous_art_1341,
                'clause_version' => (int) $clause->clause_version,
            ])->values()->all(),
        ];

        $nextVersion = ((int) ($contract->versions()->max('version_number') ?? 0)) + 1;
        $hash = hash('sha256', (string) json_encode($snapshot, JSON_THROW_ON_ERROR));

        $version = ContractVersion::query()->create([
            'tenant_id' => $contract->tenant_id,
            'contract_id' => $contract->id,
            'version_number' => $nextVersion,
            'change_summary' => $changeSummary,
            'diff_payload' => $diffPayload,
            'snapshot_payload' => $snapshot,
            'document_file_id' => $documentFileId,
            'content_hash' => $hash,
            'created_by' => $userId,
        ]);

        $contract->forceFill(['current_version_number' => $nextVersion])->saveQuietly();
        $this->ensureDmsDocument($contract, $userId);

        return $version;
    }
}
