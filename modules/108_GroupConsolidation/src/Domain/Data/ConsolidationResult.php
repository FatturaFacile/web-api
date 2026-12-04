<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Data;

/**
 * What a consolidation run produces, before anything is stored.
 */
final readonly class ConsolidationResult
{
    /**
     * @param  array<string, TranslationResult>  $translations
     * @param  list<JournalDraft>  $journals  Automatic journals of the phases 1 to 3, in booking order
     * @param  list<array<string, mixed>>  $pairs  Reciprocal matching of the intercompany pairs
     * @param  array<string, array{kind: string, initial_difference: string, fair_value_stepup: string, rows: list<array<string, mixed>>}>  $schedules  First consolidation differences by node
     * @param  list<array<string, mixed>>  $lotItems  Unrealized profit computed for every lot
     * @param  array{upi: string, dta: string, goodwill: string, nci: string, cta: string}  $totals
     * @param  list<array{code: string, params: array<string, scalar>}>  $warnings
     */
    public function __construct(
        public array $translations,
        public array $journals,
        public array $pairs,
        public array $schedules,
        public array $lotItems,
        public array $totals,
        public array $warnings,
    ) {}
}
