<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Services;

use Modules\DigitalPreservation\Domain\Enums\DossierStatus;
use Modules\DigitalPreservation\Domain\ValueObjects\SwissGebuevRules;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatchItem;
use Modules\DigitalPreservation\Infrastructure\Models\PreservationProcedureDossier;

/**
 * Machine-readable GeBüV manifest of a sealed batch (Art. 7 data set as agreed with the Swiss conservator): what was
 * preserved, how its integrity is anchored (SHA-256, Merkle root, hash chain, time stamp), until when it is retained and
 * which procedure documentation was in force.
 */
final readonly class SwissGebuevManifestBuilder
{
    /**
     * @return array<string, mixed>
     */
    public function build(PreservationBatch $batch): array
    {
        $dossier = PreservationProcedureDossier::where('status', DossierStatus::Approved->value)->orderByDesc('version')->first();

        return [
            'framework' => 'GeBüV/Olico',
            'batch_number' => $batch->batch_number,
            'jurisdiction' => $batch->jurisdiction->value,
            'document_category' => $batch->document_category->value,
            'period_from' => $batch->period_from->toDateString(),
            'period_to' => $batch->period_to->toDateString(),
            'retention_years' => SwissGebuevRules::RetentionYears,
            'retention_until' => $batch->retention_until?->toDateString(),
            'item_count' => $batch->item_count,
            'integrity' => [
                'algorithm' => 'SHA-256', 'pdv_sha256' => $batch->pdv_sha256, 'pda_sha256' => $batch->pda_sha256,
                'merkle_root_sha256' => $batch->merkle_root_sha256, 'previous_batch_sha256' => $batch->previous_batch_sha256,
                'evidence_sha256' => $batch->evidence_sha256,
            ],
            'timestamp' => [
                'gen_time' => $batch->rfc3161_gen_time?->toIso8601String(), 'provider' => $batch->rfc3161_provider, 'qualified' => $batch->rfc3161_qualified,
            ],
            'procedure_documentation' => $dossier === null ? null : [
                'version' => $dossier->version, 'content_sha256' => $dossier->content_sha256, 'valid_from' => $dossier->valid_from->toDateString(),
                'approved_at' => $dossier->approved_at?->toIso8601String(),
            ],
            'records' => $batch->items()->get()->map(static fn (PreservationBatchItem $item): array => [
                'sequence' => $item->sequence, 'document_uuid' => $item->document_uuid, 'document_type' => $item->document_type,
                'document_number' => $item->document_number, 'document_date' => $item->document_date?->toDateString(),
                'file' => $item->archived_filename, 'mime_type' => $item->mime_type, 'size_bytes' => $item->file_size_bytes,
                'sha256' => $item->sha256_hash, 'digital_native' => (bool) ($item->metadata_json['digital_native'] ?? true),
                'retention_until' => $item->retention_until?->toDateString(),
            ])->all(),
        ];
    }
}
