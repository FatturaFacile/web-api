<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Extraction;

use Illuminate\Database\Query\Builder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;
use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;

/**
 * Shared mechanics of the extractors. A concrete extractor only builds the base query of the source records with the columns `id`, `subject_key` (what a
 * headcount counts) and `amount` (what a sum adds up) plus its display columns; the aggregation, the lineage and the paginated drill-down come from here.
 * The tenant scope is applied explicitly because the queries read the tables directly.
 */
abstract class AbstractExtractor implements SourceExtractor
{
    private const int SAMPLE_IDS = 25;

    /** @var array<string, bool> */
    private static array $softDeletes = [];

    abstract protected function kind(ExtractionSpec $spec): LineageKind;

    /**
     * @return list<array{key: string, label_key: string, type: string}>
     */
    abstract protected function columns(ExtractionSpec $spec): array;

    /**
     * Base query of the source records, or null when a table of the source is not installed.
     */
    abstract protected function query(ExtractionSpec $spec): ?Builder;

    /**
     * True when the amount of a row needs date arithmetic that is done in PHP (the aggregation and the drill-down then read the rows one by one).
     */
    protected function computesInPhp(ExtractionSpec $spec): bool
    {
        return false;
    }

    protected function rowAmount(object $row, ExtractionSpec $spec): float
    {
        return (float) ($row->amount ?? 0);
    }

    final public function extract(ExtractionSpec $spec): ExtractionResult
    {
        $query = $this->query($spec);

        if ($query === null) {
            return new ExtractionResult(0.0, $this->lineage($spec, 0, [], 0.0, false));
        }

        if ($this->computesInPhp($spec)) {
            $total = 0.0;
            $count = 0;
            $ids = [];

            foreach (DB::query()->fromSub(clone $query, 'src')->orderBy('src.id')->cursor() as $row) {
                $total += $this->rowAmount($row, $spec);
                $count++;

                if (count($ids) < self::SAMPLE_IDS) {
                    $ids[] = (string) $row->id;
                }
            }
        } elseif (in_array($spec->aggregation, [AggregationMethod::HEADCOUNT, AggregationMethod::COUNT_DISTINCT], true)) {
            $count = (int) DB::query()->fromSub(clone $query, 'src')->selectRaw('COUNT(DISTINCT src.subject_key) as v')->value('v');
            $total = (float) $count;
            $ids = $this->sampleIds($query);
        } else {
            $row = DB::query()->fromSub(clone $query, 'src')->selectRaw('COALESCE(SUM(src.amount), 0) as v, COUNT(*) as n')->first();
            $total = (float) ($row->v ?? 0);
            $count = (int) ($row->n ?? 0);
            $ids = $this->sampleIds($query);
        }

        $value = $this->scale($total, $spec);

        return new ExtractionResult($value, $this->lineage($spec, $count, $ids, $total, true));
    }

    final public function drilldown(ExtractionSpec $spec, int $page, int $perPage): DrilldownPage
    {
        $query = $this->query($spec);
        $columns = $this->columns($spec);

        if ($query === null) {
            return new DrilldownPage($columns, [], 0);
        }

        $base = DB::query()->fromSub(clone $query, 'src');
        $total = (clone $base)->count();
        $rows = [];

        foreach ((clone $base)->orderBy('src.id')->forPage($page, $perPage)->get() as $row) {
            $record = (array) $row;
            $amount = $this->computesInPhp($spec) ? $this->rowAmount($row, $spec) : (float) ($record['amount'] ?? 0);
            $record['amount'] = round($amount * $spec->sign, 4);
            unset($record['subject_key']);
            $rows[] = $record;
        }

        return new DrilldownPage($columns, $rows, $total);
    }

    /**
     * @return array<string, mixed>
     */
    protected function lineage(ExtractionSpec $spec, int $count, array $ids, float $rawTotal, bool $available): array
    {
        return [
            'kind' => $available ? $this->kind($spec)->value : LineageKind::NONE->value,
            'domain' => $spec->domain->value,
            'available' => $available,
            'from' => $spec->fromDate(),
            'to' => $spec->toDate(),
            'criteria' => $spec->criteria,
            'aggregation' => $spec->aggregation->value,
            'sign' => $spec->sign,
            'record_count' => $count,
            'sample_ids' => $ids,
            'summary' => ['raw_total' => round($rawTotal, 4), 'months' => $spec->months()],
        ];
    }

    private function scale(float $total, ExtractionSpec $spec): float
    {
        $divisor = (float) $spec->criterion('divide_by', 1);

        if ($spec->criterion('monthly_average') === true) {
            $divisor = max(1.0, $divisor * $spec->months());
        }

        return ($divisor > 0 ? $total / $divisor : $total) * $spec->sign;
    }

    /**
     * @return list<string>
     */
    private function sampleIds(Builder $query): array
    {
        return DB::query()->fromSub(clone $query, 'src')->orderBy('src.id')->limit(self::SAMPLE_IDS)->pluck('src.id')->map(static fn (mixed $id): string => (string) $id)->all();
    }

    /**
     * Tenant scoped table; the soft delete filter is added when the table has the column.
     */
    protected function table(string $table, string $alias, ExtractionSpec $spec): Builder
    {
        $query = DB::table("{$table} as {$alias}")->where("{$alias}.tenant_id", $spec->tenantId);

        if (self::$softDeletes[$table] ??= Schema::hasColumn($table, 'deleted_at')) {
            $query->whereNull("{$alias}.deleted_at");
        }

        return $query;
    }

    /**
     * @param  list<string>  $tables
     */
    protected function hasTables(array $tables): bool
    {
        foreach ($tables as $table) {
            if (! Schema::hasTable($table)) {
                return false;
            }
        }

        return true;
    }

    /**
     * @return array{key: string, label_key: string, type: string}
     */
    protected function col(string $key, string $type = 'text'): array
    {
        return ['key' => $key, 'label_key' => 'STATSURVEY.COL.'.$key, 'type' => $type];
    }
}
