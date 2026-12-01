<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Queries;

use Illuminate\Database\Eloquent\Builder;
use Modules\JobCostAllocation\Application\Services\JobCostDictionary;
use Modules\JobCostAllocation\Domain\Enums\AllocationRunStatus;
use Modules\JobCostAllocation\Models\JobFullCostSnapshot;
use OpenSpout\Common\Entity\Row;
use OpenSpout\Writer\XLSX\Writer;

/**
 * Year-end work in progress valuation (rimanenze di lavori in corso, OIC 23 / Swiss GAAP FER 22): for every job still open at the closing date, the cost
 * accumulated since the start of the first consolidated month, split by the cost the standards allow to carry (direct costs, indirect labour, industrial
 * overhead) and the general and administrative overhead that stays a period cost. Exported as JSON, CSV or XLSX.
 */
final class ExportYearEndWipValuationQuery
{
    private const array AMOUNTS = ['revenue', 'direct_materials', 'direct_labor', 'subcontracting', 'indirect_labor', 'industrial_overhead', 'general_admin'];

    private const array COLUMNS = ['project_number', 'project_name', 'status', 'progress_percentage', 'revenue', 'direct_materials', 'direct_labor', 'subcontracting', 'indirect_labor', 'industrial_overhead', 'general_admin', 'wip_valuation', 'framework'];

    public function __construct(private readonly JobCostDictionary $dictionary) {}

    /**
     * @return array{year: int, framework: string|null, rows: list<array<string, string|null>>, totals: array<string, string>}
     */
    public function execute(int $year): array
    {
        $snapshots = JobFullCostSnapshot::query()
            ->whereNull('reversed_at')
            ->whereHas('run', static fn (Builder $run) => $run->where('status', AllocationRunStatus::Consolidated->value))
            ->whereRaw('(period_year * 100 + period_month) <= ?', [$year * 100 + 12])
            ->orderBy('period_year')->orderBy('period_month')
            ->get();

        $jobs = [];

        foreach ($snapshots as $snapshot) {
            $job = $jobs[$snapshot->project_id] ?? array_fill_keys(self::AMOUNTS, '0.00');

            foreach (self::AMOUNTS as $line) {
                $job[$line] = bcadd($job[$line], (string) $snapshot->getAttribute('act_'.$line), 2);
            }

            $job['project_number'] = (string) $snapshot->project_number;
            $job['project_name'] = (string) $snapshot->project_name;
            $job['status'] = (string) $snapshot->project_status;
            $job['progress_percentage'] = bcadd((string) $snapshot->progress_percentage, '0', 2);
            $job['framework'] = $snapshot->wip_framework;
            $job['open'] = $snapshot->wip_eligible;
            $jobs[$snapshot->project_id] = $job;
        }

        $rows = [];
        $totals = ['wip_valuation' => '0.00', 'general_admin' => '0.00'];
        $framework = null;

        foreach ($jobs as $job) {
            if (! $job['open']) {
                continue;
            }

            $valuation = bcadd(bcadd(bcadd(bcadd($job['direct_materials'], $job['direct_labor'], 2), $job['subcontracting'], 2), $job['indirect_labor'], 2), $job['industrial_overhead'], 2);
            $framework ??= $job['framework'];
            $totals['wip_valuation'] = bcadd($totals['wip_valuation'], $valuation, 2);
            $totals['general_admin'] = bcadd($totals['general_admin'], $job['general_admin'], 2);

            $rows[] = array_intersect_key($job, array_flip(self::COLUMNS)) + ['wip_valuation' => $valuation];
        }

        usort($rows, static fn (array $a, array $b): int => strcmp((string) $a['project_number'], (string) $b['project_number']));

        return ['year' => $year, 'framework' => $framework, 'rows' => array_map(static fn (array $row): array => array_replace(array_fill_keys(self::COLUMNS, null), $row), $rows), 'totals' => $totals];
    }

    /**
     * @return array{content: string, mime: string, filename: string}
     */
    public function file(int $year, string $format, ?string $locale): array
    {
        $data = $this->execute($year);
        $name = 'wip-valuation-'.$year;

        if ($format === 'json') {
            return ['content' => (string) json_encode($data, JSON_PRETTY_PRINT | JSON_UNESCAPED_UNICODE), 'mime' => 'application/json', 'filename' => $name.'.json'];
        }

        $labels = $this->dictionary->phrases($locale, 'JOBCOST.EXPORT.');
        $header = array_map(static fn (string $column): string => $labels[strtoupper($column)] ?? $column, self::COLUMNS);
        $lines = array_map(static fn (array $row): array => array_map(static fn (string $column): string => (string) ($row[$column] ?? ''), self::COLUMNS), $data['rows']);

        return $format === 'xlsx'
            ? ['content' => $this->xlsx($header, $lines), 'mime' => 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet', 'filename' => $name.'.xlsx']
            : ['content' => $this->csv($header, $lines), 'mime' => 'text/csv; charset=UTF-8', 'filename' => $name.'.csv'];
    }

    /**
     * @param  list<string>  $header
     * @param  list<list<string>>  $lines
     */
    private function csv(array $header, array $lines): string
    {
        $stream = fopen('php://temp', 'r+');

        if ($stream === false) {
            return '';
        }

        fwrite($stream, "\xEF\xBB\xBF");
        fputcsv($stream, $header, ';', '"', '');

        foreach ($lines as $line) {
            fputcsv($stream, $line, ';', '"', '');
        }

        rewind($stream);
        $content = (string) stream_get_contents($stream);
        fclose($stream);

        return $content;
    }

    /**
     * @param  list<string>  $header
     * @param  list<list<string>>  $lines
     */
    private function xlsx(array $header, array $lines): string
    {
        $path = tempnam(sys_get_temp_dir(), 'wip');
        $writer = new Writer;
        $writer->openToFile($path);
        $writer->addRow(Row::fromValues($header));

        foreach ($lines as $line) {
            $writer->addRow(Row::fromValues($line));
        }

        $writer->close();
        $content = (string) file_get_contents($path);
        unlink($path);

        return $content;
    }
}
