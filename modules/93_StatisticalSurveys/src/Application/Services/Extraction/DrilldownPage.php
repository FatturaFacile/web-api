<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

/**
 * One page of the analytical drill-down: the columns (translation keys), the underlying source records and the total number of records.
 */
final readonly class DrilldownPage
{
    /**
     * @param  list<array{key: string, label_key: string, type: string}>  $columns
     * @param  list<array<string, mixed>>  $rows
     */
    public function __construct(
        public array $columns,
        public array $rows,
        public int $total,
    ) {}
}
