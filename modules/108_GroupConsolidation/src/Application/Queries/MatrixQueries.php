<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Queries;

use Modules\GroupConsolidation\Application\Services\ConsolidationDictionary;
use Modules\GroupConsolidation\Application\Services\InputLoader;
use Modules\GroupConsolidation\Application\Services\PerimeterGuard;
use Modules\GroupConsolidation\Application\Services\StoredState;
use Modules\GroupConsolidation\Domain\Chart\GroupChart;
use Modules\GroupConsolidation\Domain\Data\NodeInfo;
use Modules\GroupConsolidation\Domain\Data\TranslationResult;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\EliminationPhase;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Domain\Services\BalanceAggregator;
use Modules\GroupConsolidation\Domain\Services\StatementBuilder;
use Modules\GroupConsolidation\Domain\Support\Dec;
use Modules\GroupConsolidation\Models\ConsEliminationJournal;
use Modules\GroupConsolidation\Models\ConsInventoryProfitElimination;
use Modules\GroupConsolidation\Models\ConsPerimeter;

/**
 * Read model of the consolidation worksheet (Foglio di Lavoro): the matrix of group accounts by entity and elimination phase, the audit trail of a cell and
 * the consolidated financial statements derived from the final column. Everything is read from the stored results of the last run.
 */
final readonly class MatrixQueries
{
    private const array PhaseColumns = ['gaap', 'phase_1', 'phase_2', 'phase_3'];

    public function __construct(
        private PerimeterGuard $guard,
        private InputLoader $loader,
        private StoredState $state,
        private BalanceAggregator $aggregator,
        private StatementBuilder $statements,
        private ConsolidationDictionary $dictionary,
    ) {}

    /**
     * @return array{columns: list<array<string, mixed>>, rows: list<array<string, mixed>>, totals: array<string, string>}
     */
    public function matrix(string $perimeterId): array
    {
        $data = $this->compute($this->guard->find($perimeterId));

        return ['columns' => $data['columns'], 'rows' => $data['rows'], 'totals' => $data['totals']];
    }

    /**
     * @return array{balance_sheet: array<string, mixed>, income_statement: array<string, mixed>, cash_flow: array<string, mixed>, equity_changes: array<string, mixed>}
     */
    public function statements(string $perimeterId): array
    {
        $perimeter = $this->guard->find($perimeterId);
        $data = $this->compute($perimeter);

        $hints = [];

        foreach ($data['hints'] as $code => $nature) {
            $hints[(string) $code] = ['nature' => $nature, 'name' => null];
        }

        return $this->statements->build($data['final'], $data['opening'], $hints);
    }

    /**
     * Audit trail of one cell of the matrix: the journal lines behind an elimination column or the translation behind an entity column.
     *
     * @return array<string, mixed>
     */
    public function cell(string $perimeterId, string $accountCode, string $column): array
    {
        $perimeter = $this->guard->find($perimeterId);
        $data = $this->compute($perimeter);

        if (! isset($data['cells'][$column]) && ! in_array($column, ['aggregate', 'final'], true) && ! str_starts_with($column, 'n_')) {
            throw GroupConsolidationException::unprocessable('column_invalid');
        }

        $amount = Dec::norm($data['cells'][$column][$accountCode] ?? '0');
        $entries = [];
        $translation = null;

        if (str_starts_with($column, 'n_')) {
            $translation = $this->entityTranslation(substr($column, 2), $accountCode, $data['translations']);
        } elseif ($column !== 'aggregate') {
            $entries = $this->entries($data['journals'], $accountCode, $column === 'final' ? null : $column);
        }

        return ['account_code' => $accountCode, 'column' => $column, 'amount' => $amount, 'entries' => $entries, 'translation' => $translation];
    }

    /**
     * @return array<string, mixed>
     */
    private function compute(ConsPerimeter $perimeter): array
    {
        $this->state->assertExecuted($perimeter);

        $locale = app()->getLocale();
        $nodes = $this->loader->nodes($perimeter);
        $translations = $this->state->translations($perimeter);
        $journals = $this->state->journals($perimeter);

        $entity = $this->aggregator->entityBalances($translations);
        $aggregate = $this->aggregator->aggregate($entity, $nodes);

        $phases = array_fill_keys(self::PhaseColumns, []);

        foreach ($journals as $journal) {
            $column = $journal->phase->column();

            foreach ($journal->lines as $line) {
                $phases[$column][$line->account_code] = Dec::add($phases[$column][$line->account_code] ?? Dec::zero(), Dec::sub((string) $line->debit, (string) $line->credit));
            }
        }

        $final = $this->aggregator->combine($aggregate, ...array_values($phases));

        $hints = [];

        foreach ($translations as $translation) {
            foreach ($translation->lines as $line) {
                $hints[$line->groupCode] ??= $line->nature;
            }
        }

        $codes = array_unique(array_map('strval', [...array_keys($final), ...array_keys($aggregate), ...array_merge(...array_map('array_keys', array_values($entity) ?: [[]]))]));
        sort($codes, SORT_STRING);

        $columns = [];
        $cells = [];

        foreach ($nodes as $node) {
            $key = 'n_'.$node->id;
            $columns[] = [
                'key' => $key,
                'type' => 'entity',
                'node_id' => $node->id,
                'label' => $node->name,
                'currency' => $node->functionalCurrency,
                'share_pct' => bcadd(bcmul($node->share(), '100', 4), '0', 2),
            ];
            $cells[$key] = $entity[$node->id] ?? [];
        }

        foreach (['aggregate', 'gaap', 'phase_1', 'phase_2', 'phase_3', 'final'] as $type) {
            $columns[] = ['key' => $type, 'type' => $type];
        }

        $cells['aggregate'] = $aggregate;
        $cells['gaap'] = $phases['gaap'];
        $cells['phase_1'] = $phases['phase_1'];
        $cells['phase_2'] = $phases['phase_2'];
        $cells['phase_3'] = $phases['phase_3'];
        $cells['final'] = $final;

        $rows = [];
        $totals = array_fill_keys(array_keys($cells), Dec::zero());

        foreach ($codes as $code) {
            $nature = $hints[$code] ?? (GroupChart::definitions()[$code]['nature'] ?? AccountNature::Asset);
            $described = GroupChart::describe($code, $nature);
            $row = [];

            foreach ($cells as $key => $values) {
                $value = Dec::norm($values[$code] ?? '0');
                $row[$key] = $value;
                $totals[$key] = Dec::add($totals[$key], $value);
            }

            $known = GroupChart::isKnown($code);
            $rows[] = [
                'account_code' => $code,
                'account_name' => $known ? $this->dictionary->accountName($code, $locale) : $code,
                'label_key' => $known ? GroupChart::labelKey($code) : null,
                'nature' => $described['nature']->value,
                'section' => $described['section']->value,
                'cells' => $row,
            ];
        }

        return [
            'columns' => $columns,
            'rows' => $rows,
            'totals' => $totals,
            'cells' => $cells,
            'final' => $final,
            'opening' => $this->aggregator->openingBalances($translations, $nodes),
            'hints' => $hints,
            'journals' => $journals,
            'translations' => $translations,
            'nodes' => $nodes,
        ];
    }

    /**
     * @param  iterable<ConsEliminationJournal>  $journals
     * @return list<array<string, mixed>>
     */
    private function entries(iterable $journals, string $accountCode, ?string $column): array
    {
        $lots = ConsInventoryProfitElimination::query()->get()->keyBy(fn (ConsInventoryProfitElimination $lot): string => (string) $lot->id);
        $entries = [];

        foreach ($journals as $journal) {
            if ($column !== null && $journal->phase->column() !== $column) {
                continue;
            }

            foreach ($journal->lines as $line) {
                if ($line->account_code !== $accountCode) {
                    continue;
                }

                $lot = str_starts_with((string) $line->source_ref, 'lot:') ? ($lots[substr((string) $line->source_ref, 4)] ?? null) : null;

                $entries[] = [
                    'journal_id' => (string) $journal->id,
                    'number' => $journal->number,
                    'phase' => $journal->phase->value,
                    'description' => $journal->description,
                    'line_id' => (string) $line->id,
                    'node_id' => $line->node_id !== null ? (string) $line->node_id : null,
                    'counterparty_node_id' => $line->counterparty_node_id !== null ? (string) $line->counterparty_node_id : null,
                    'debit' => (string) $line->debit,
                    'credit' => (string) $line->credit,
                    'fx_rate' => $line->fx_rate !== null ? (string) $line->fx_rate : null,
                    'formula' => $line->formula,
                    'source_ref' => $line->source_ref,
                    'source_detail' => $lot === null ? null : [
                        'kind' => $lot->kind->value,
                        'source' => $lot->source->value,
                        'item_reference' => $lot->item_reference,
                        'lot_reference' => $lot->lot_reference,
                    ],
                ];
            }
        }

        return $entries;
    }

    /**
     * @param  array<string, TranslationResult>  $translations
     * @return array<string, mixed>|null
     */
    private function entityTranslation(string $nodeId, string $accountCode, array $translations): ?array
    {
        $translation = $translations[$nodeId] ?? null;

        if ($translation === null) {
            return null;
        }

        $local = Dec::zero();
        $translated = Dec::zero();
        $type = null;
        $rate = null;

        foreach ($translation->lines as $line) {
            if ($line->groupCode === $accountCode && ! $line->isMemo()) {
                $local = Dec::add($local, $line->local);
                $translated = Dec::add($translated, $line->translated);
                $type ??= $line->rateType->value;
                $rate ??= $line->rate;
            }
        }

        if ($accountCode === GroupChart::Cta && ! Dec::isZero($translation->cta)) {
            $translated = Dec::add($translated, $translation->ctaBalance());
            $type ??= 'cta';
            $rate ??= $translation->rates->closing;
        }

        if ($type === null) {
            return null;
        }

        return [
            'local_balance' => $local,
            'local_currency' => $translation->localCurrency,
            'rate_type_applied' => $type,
            'rate' => $rate,
            'translated_balance' => $translated,
        ];
    }
}
