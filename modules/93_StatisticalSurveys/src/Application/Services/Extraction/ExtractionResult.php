<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

/**
 * The raw value of one mapped field (before the official rounding) and its lineage: the reproducible source query and the summary of the records behind
 * the value.
 */
final readonly class ExtractionResult
{
    /**
     * @param  array<string, mixed>  $lineage
     */
    public function __construct(
        public float $value,
        public array $lineage,
    ) {}
}
