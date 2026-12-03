<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Services\Processing;

use Modules\BulkOperations\Domain\Enums\BulkRowStatus;

/**
 * One import row after mapping, normalization and validation.
 *
 * @phpstan-type Issue array{column: string|null, field: string|null, code: string, severity: string, params: array<string, scalar|null>}
 */
final class ProcessedRow
{
    /**
     * @param  array<string, string|null>  $raw  file column header => original cell
     * @param  array<string, mixed>  $attributes  database column => typed value (lookup fields resolved to their foreign key)
     * @param  array<string, mixed>  $defaults  column => value applied only when a new record is created
     * @param  array<string, string|null>  $display  field => normalized text shown in the preview
     * @param  list<array{column: string|null, field: string|null, code: string, severity: string, params: array<string, scalar|null>}>  $issues
     */
    public function __construct(
        public readonly int $rowNumber,
        public readonly array $raw,
        public array $attributes = [],
        public array $defaults = [],
        public array $display = [],
        public array $issues = [],
        public ?string $duplicateOf = null,
        public ?string $matchKey = null,
    ) {}

    public function hasErrors(): bool
    {
        foreach ($this->issues as $issue) {
            if ($issue['severity'] === 'error') {
                return true;
            }
        }

        return false;
    }

    public function hasWarnings(): bool
    {
        foreach ($this->issues as $issue) {
            if ($issue['severity'] === 'warning') {
                return true;
            }
        }

        return false;
    }

    public function status(): BulkRowStatus
    {
        return match (true) {
            $this->hasErrors() => BulkRowStatus::Error,
            $this->duplicateOf !== null => BulkRowStatus::Duplicate,
            $this->hasWarnings() => BulkRowStatus::Warning,
            default => BulkRowStatus::Valid,
        };
    }
}
