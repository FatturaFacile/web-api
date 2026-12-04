<?php

declare(strict_types=1);

namespace Modules\Sustainability\Services\Extraction;

/**
 * The candidates an extractor found and the source rows it could not turn into an emission, with the reason.
 *
 * Each candidate: activity_type, quantity, unit, activity_date (Y-m-d), region, source_type, source_id (uuid),
 * source_document_number, source_document_date, site, reference, data_quality and audit_trail_metadata.
 */
final class ExtractionResult
{
    /**
     * @param  list<array<string, mixed>>  $candidates
     * @param  list<array{source: string, reason: string}>  $skipped
     */
    public function __construct(public array $candidates = [], public array $skipped = []) {}

    /**
     * @param  array<string, mixed>  $candidate
     */
    public function add(array $candidate): void
    {
        $this->candidates[] = $candidate;
    }

    public function skip(string $source, string $reason): void
    {
        $this->skipped[] = ['source' => $source, 'reason' => $reason];
    }
}
