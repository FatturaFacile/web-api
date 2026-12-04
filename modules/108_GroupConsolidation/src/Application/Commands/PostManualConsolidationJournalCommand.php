<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Commands;

/**
 * Posts a manual GAAP adjustment journal of a perimeter.
 */
final readonly class PostManualConsolidationJournalCommand
{
    /**
     * @param  list<array{account_code: string, node_id?: string|null, debit?: string|float|int|null, credit?: string|float|int|null}>  $lines
     */
    public function __construct(
        public string $perimeterId,
        public string $description,
        public ?string $rationale,
        public array $lines,
        public ?string $userId = null,
    ) {}
}
