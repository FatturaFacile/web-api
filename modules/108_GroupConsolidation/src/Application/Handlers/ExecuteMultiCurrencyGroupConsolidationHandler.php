<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\GroupConsolidation\Application\Commands\ExecuteMultiCurrencyGroupConsolidationCommand;
use Modules\GroupConsolidation\Application\Services\ConsolidationDictionary;
use Modules\GroupConsolidation\Application\Services\InputLoader;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Application\Services\ValidationService;
use Modules\GroupConsolidation\Domain\Data\ConsolidationResult;
use Modules\GroupConsolidation\Domain\Data\JournalDraft;
use Modules\GroupConsolidation\Domain\Data\TranslatedLine;
use Modules\GroupConsolidation\Domain\Enums\PerimeterStatus;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Services\ConsolidationEngine;
use Modules\GroupConsolidation\Models\ConsCurrencyTranslationRun;
use Modules\GroupConsolidation\Models\ConsEliminationJournal;
use Modules\GroupConsolidation\Models\ConsEliminationJournalLine;
use Modules\GroupConsolidation\Models\ConsGoodwillSchedule;
use Modules\GroupConsolidation\Models\ConsInventoryProfitElimination;
use Modules\GroupConsolidation\Models\ConsPerimeter;

/**
 * Executes a consolidation: validates the perimeter, runs the engine and stores the translation worksheets, the numbered elimination journals, the goodwill
 * schedules and the unrealized profit of the lots. Manual (GAAP adjustment) journals and the impairments recorded by the user are kept; everything the engine
 * produced earlier is replaced, so the run can be repeated.
 */
final readonly class ExecuteMultiCurrencyGroupConsolidationHandler
{
    public function __construct(
        private PerimeterGuard $guard,
        private ValidationService $validation,
        private InputLoader $loader,
        private ConsolidationEngine $engine,
        private ConsolidationDictionary $dictionary,
    ) {}

    /**
     * @return array{perimeter: ConsPerimeter, journals_count: int, totals: array<string, string>, warnings: list<array{code: string, params: array<string, scalar>}>}
     */
    public function handle(ExecuteMultiCurrencyGroupConsolidationCommand $command): array
    {
        return DB::transaction(function () use ($command): array {
            $perimeter = ConsPerimeter::query()->whereKey($command->perimeterId)->lockForUpdate()->first();

            if ($perimeter === null) {
                throw GroupConsolidationException::notFound('perimeter_not_found');
            }

            $this->guard->assertEditable($perimeter);

            $report = $this->validation->check($perimeter);

            if (! $report['ready']) {
                $blocking = array_values(array_filter($report['checks'], static fn (array $check): bool => $check['severity'] === 'error' && ! $check['ok'] && $check['node_id'] !== null));
                $first = $blocking[0] ?? null;

                throw GroupConsolidationException::unprocessable('validation_failed', ['errors' => count($blocking), 'first' => $first['code'] ?? 'validation_failed']);
            }

            $nodes = $this->loader->nodes($perimeter);
            $result = $this->engine->run(
                $nodes,
                $this->loader->packages($perimeter),
                $this->loader->rates($perimeter, $nodes),
                $perimeter->presentation_currency,
                (string) $perimeter->fx_tolerance,
                (string) $perimeter->in_transit_tolerance,
                $this->loader->lots($perimeter),
                (int) $perimeter->fiscal_year,
                $this->loader->impairments($perimeter),
            );

            $reasons = ConsGoodwillSchedule::query()->where('perimeter_id', $perimeter->id)->whereNotNull('impairment_reason')->get()
                ->mapWithKeys(fn (ConsGoodwillSchedule $row): array => [$row->node_id.'|'.$row->fiscal_year => $row->impairment_reason]);

            $this->clearPreviousRun($perimeter);
            $this->storeTranslations($perimeter, $result);

            $journalsCount = 0;

            if (! $command->translateOnly) {
                $journalsCount = $this->storeJournals($perimeter, $result);
                $this->storeSchedules($perimeter, $result, $reasons->all());
                $this->storeLotAmounts($perimeter, $result);
            }

            $status = $command->translateOnly ? PerimeterStatus::Translated : PerimeterStatus::Eliminated;

            if ($command->finalize && ! $command->translateOnly) {
                $status = PerimeterStatus::Finalized;
            }

            $perimeter->update([
                'status' => $status,
                'executed_at' => now(),
                'finalized_at' => $status === PerimeterStatus::Finalized ? now() : null,
                'finalized_by' => $status === PerimeterStatus::Finalized ? $command->userId : null,
            ]);

            $warnings = $result->warnings;
            $this->guard->audit($perimeter, 'executed', ['status' => $status->value, 'journals' => $journalsCount, 'totals' => $result->totals, 'warnings' => count($warnings)], $command->userId);

            return [
                'perimeter' => ConsPerimeter::query()->withCount('nodes')->whereKey($perimeter->id)->firstOrFail(),
                'journals_count' => $journalsCount,
                'totals' => $result->totals,
                'warnings' => $warnings,
            ];
        });
    }

    private function clearPreviousRun(ConsPerimeter $perimeter): void
    {
        ConsCurrencyTranslationRun::query()->where('perimeter_id', $perimeter->id)->forceDelete();

        foreach (ConsEliminationJournal::query()->where('perimeter_id', $perimeter->id)->where('is_automatic', true)->get() as $journal) {
            ConsEliminationJournalLine::query()->where('journal_id', $journal->id)->forceDelete();
            $journal->forceDelete();
        }

        ConsGoodwillSchedule::query()->where('perimeter_id', $perimeter->id)->forceDelete();
    }

    private function storeTranslations(ConsPerimeter $perimeter, ConsolidationResult $result): void
    {
        foreach ($result->translations as $translation) {
            ConsCurrencyTranslationRun::query()->create([
                'tenant_id' => $perimeter->tenant_id,
                'perimeter_id' => $perimeter->id,
                'node_id' => $translation->nodeId,
                'local_currency' => $translation->localCurrency,
                'presentation_currency' => $translation->presentationCurrency,
                'closing_rate' => $translation->rates->closing,
                'average_rate' => $translation->rates->average,
                'historical_rate' => $translation->rates->historical,
                'opening_rate' => $translation->rates->opening,
                'assets_translated' => $translation->assets,
                'liabilities_translated' => $translation->liabilities,
                'equity_translated' => $translation->equity,
                'net_income_translated' => $translation->netIncome,
                'net_assets_closing' => $translation->netAssetsClosing,
                'cta' => $translation->cta,
                'lines' => array_map(static fn (TranslatedLine $line): array => $line->toArray(), $translation->lines),
                'opening_lines' => array_map(static fn (TranslatedLine $line): array => $line->toArray(), $translation->openingLines),
                'executed_at' => now(),
            ]);
        }
    }

    private function storeJournals(ConsPerimeter $perimeter, ConsolidationResult $result): int
    {
        $locale = app()->getLocale();
        $sequence = ConsEliminationJournal::query()->where('perimeter_id', $perimeter->id)->where('is_automatic', true)->count();
        $count = 0;

        /** @var JournalDraft $draft */
        foreach ($result->journals as $draft) {
            $sequence++;
            $count++;

            $journal = ConsEliminationJournal::query()->create([
                'tenant_id' => $perimeter->tenant_id,
                'perimeter_id' => $perimeter->id,
                'number' => sprintf('ELIM-%d-%04d', $perimeter->fiscal_year, $sequence),
                'phase' => $draft->phase->value,
                'description' => $this->description($draft, $locale),
                'description_key' => 'CONS.JOURNAL.'.strtoupper($draft->descriptionKey),
                'description_params' => $draft->descriptionParams === [] ? null : $draft->descriptionParams,
                'is_automatic' => true,
                'rationale' => $draft->rationale,
                'node_id' => $draft->nodeId,
            ]);

            foreach ($draft->lines as $index => $line) {
                ConsEliminationJournalLine::query()->create([
                    'tenant_id' => $perimeter->tenant_id,
                    'journal_id' => $journal->id,
                    'line_no' => $index + 1,
                    'account_code' => $line->accountCode,
                    'account_name' => $this->dictionary->accountName($line->accountCode, $locale),
                    'node_id' => $line->nodeId,
                    'counterparty_node_id' => $line->counterpartyNodeId,
                    'debit' => $line->debit(),
                    'credit' => $line->credit(),
                    'fx_rate' => $line->fxRate,
                    'formula' => $line->formula,
                    'source_ref' => $line->sourceRef,
                    'is_variance' => $line->isVariance,
                ]);
            }
        }

        return $count;
    }

    private function description(JournalDraft $draft, string $locale): string
    {
        $key = 'CONS.JOURNAL.'.strtoupper($draft->descriptionKey);
        $texts = $this->dictionary->texts($locale);

        if (isset($texts[$key])) {
            return $this->dictionary->text($key, $locale, $draft->descriptionParams);
        }

        return (string) __('group_consolidation.journals.'.$draft->descriptionKey, array_map('strval', $draft->descriptionParams));
    }

    /**
     * @param  array<string, string>  $reasons  Impairment reasons by "node|year"
     */
    private function storeSchedules(ConsPerimeter $perimeter, ConsolidationResult $result, array $reasons): void
    {
        foreach ($result->schedules as $nodeId => $schedule) {
            foreach ($schedule['rows'] as $row) {
                ConsGoodwillSchedule::query()->create([
                    'tenant_id' => $perimeter->tenant_id,
                    'perimeter_id' => $perimeter->id,
                    'node_id' => $nodeId,
                    'fiscal_year' => $row['fiscal_year'],
                    'kind' => $schedule['kind'],
                    'initial_difference' => $schedule['initial_difference'],
                    'fair_value_stepup' => $schedule['fair_value_stepup'],
                    'opening' => $row['opening'],
                    'amortization' => $row['amortization'],
                    'impairment' => $row['impairment'],
                    'accumulated_amortization' => $row['accumulated_amortization'],
                    'net_book_value' => $row['net_book_value'],
                    'impairment_reason' => $reasons[$nodeId.'|'.$row['fiscal_year']] ?? null,
                ]);
            }
        }
    }

    private function storeLotAmounts(ConsPerimeter $perimeter, ConsolidationResult $result): void
    {
        foreach ($result->lotItems as $item) {
            ConsInventoryProfitElimination::query()->where('perimeter_id', $perimeter->id)->whereKey($item['id'])->update([
                'upi_amount' => $item['upi_amount'],
                'dta_amount' => $item['dta_amount'],
                'depreciation_adjustment' => $item['depreciation_adjustment'],
            ]);
        }
    }
}
