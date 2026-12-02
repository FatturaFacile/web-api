<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Commands;

/**
 * Allocates the next number of a sectional sequence. The sequence is given either by its id or by branch + document type (+ fiscal year, + separate VAT activity).
 */
final readonly class AllocateChronologicalBranchDocumentNumberCommand
{
    public function __construct(
        public string $documentDate,
        public ?string $sequenceId = null,
        public ?string $branchId = null,
        public ?string $documentType = null,
        public ?int $fiscalYear = null,
        public ?string $activityId = null,
        public ?string $userId = null,
    ) {}
}
