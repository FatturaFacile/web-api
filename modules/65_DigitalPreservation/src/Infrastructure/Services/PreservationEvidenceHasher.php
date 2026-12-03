<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Services;

use Modules\DigitalPreservation\Infrastructure\Models\PreservationBatch;

/**
 * SHA-256 over the evidence fields of a batch, written when it is sealed. The model guards and the builder refuse
 * changes made through Eloquent; this hash lets `preservation:verify-immutability` detect a change made with raw SQL on
 * any database, which a portable (trigger-free) schema cannot prevent.
 */
final readonly class PreservationEvidenceHasher
{
    public function hash(PreservationBatch $batch): string
    {
        $evidence = [
            $batch->id, $batch->tenant_id, $batch->batch_number, $batch->jurisdiction->value, $batch->document_category->value,
            $batch->period_from->toDateString(), $batch->period_to->toDateString(), (int) $batch->item_count, (int) $batch->total_size_bytes,
            $batch->merkle_root_sha256, $batch->pdv_xml_path, $batch->pdv_sha256, $batch->previous_batch_sha256,
            $batch->retention_until?->toDateString(), $batch->sealed_at?->format('Y-m-d H:i:s'),
        ];

        return hash('sha256', (string) json_encode($evidence, JSON_UNESCAPED_SLASHES | JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR));
    }

    /**
     * Whether the stored hash still matches the evidence fields (true for a batch sealed before the hash existed).
     */
    public function matches(PreservationBatch $batch): bool
    {
        return $batch->evidence_sha256 === null || hash_equals($batch->evidence_sha256, $this->hash($batch));
    }
}
