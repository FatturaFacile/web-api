<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

/**
 * Outcome of writing one batch of articles.
 */
final readonly class BatchResult
{
    /**
     * @param  list<array<string, mixed>>  $diffRows  price changes worth a diff report row
     * @param  list<array{line: int, message: string}>  $errors
     */
    public function __construct(
        public int $inserted = 0,
        public int $updated = 0,
        public int $skipped = 0,
        public int $compared = 0,
        public int $changed = 0,
        public int $aboveThreshold = 0,
        public array $diffRows = [],
        public array $errors = [],
    ) {}
}
