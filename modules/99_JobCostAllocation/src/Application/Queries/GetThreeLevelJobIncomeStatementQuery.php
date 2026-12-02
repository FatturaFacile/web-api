<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Application\Queries;

use Illuminate\Database\Eloquent\Builder;
use Modules\JobCostAllocation\Domain\Enums\AllocationRunStatus;
use Modules\JobCostAllocation\Domain\Services\ThreeLevelMarginCalculator;
use Modules\JobCostAllocation\Models\JobFullCostSnapshot;

/**
 * Three level job income statement: for each job order the standard and the actual of the consolidated months in the range, line by line, with the
 * variance (amount and percentage of the standard) and the margin ladder. Reversed runs never count.
 */
final class GetThreeLevelJobIncomeStatementQuery
{
    private const array LINES = ['revenue', 'direct_materials', 'direct_labor', 'subcontracting', 'indirect_labor', 'industrial_overhead', 'general_admin', 'first_margin', 'second_margin', 'third_margin'];

    public function __construct(private readonly ThreeLevelMarginCalculator $calculator) {}

    /**
     * @param  array{period_from?: string|null, period_to?: string|null, project_id?: string|null, customer_id?: string|null, project_manager_id?: string|null, status?: string|null}  $filters
     * @return array{period: array{from: string, to: string}, rows: list<array<string, mixed>>, totals: array<string, mixed>}
     */
    public function execute(array $filters): array
    {
        [$from, $to] = $this->range($filters);

        $snapshots = JobFullCostSnapshot::query()
            ->whereNull('reversed_at')
            ->whereHas('run', static fn (Builder $run) => $run->where('status', AllocationRunStatus::Consolidated->value))
            ->whereRaw('(period_year * 100 + period_month) >= ?', [$this->key($from)])
            ->whereRaw('(period_year * 100 + period_month) <= ?', [$this->key($to)])
            ->when($filters['project_id'] ?? null, static fn (Builder $query, string $id) => $query->where('project_id', $id))
            ->when($filters['customer_id'] ?? null, static fn (Builder $query, string $id) => $query->where('customer_id', $id))
            ->when($filters['project_manager_id'] ?? null, static fn (Builder $query, string $id) => $query->where('project_manager_id', $id))
            ->when($filters['status'] ?? null, static fn (Builder $query, string $status) => $query->where('project_status', $status))
            ->orderBy('period_year')->orderBy('period_month')
            ->get();

        $jobs = [];
        $total = $this->emptySums();

        foreach ($snapshots as $snapshot) {
            $jobs[$snapshot->project_id] ??= [
                'project_id' => $snapshot->project_id,
                'project_number' => $snapshot->project_number,
                'project_name' => $snapshot->project_name,
                'customer_id' => $snapshot->customer_id,
                'project_manager_id' => $snapshot->project_manager_id,
                'status' => $snapshot->project_status,
                'sums' => $this->emptySums(),
            ];

            $jobs[$snapshot->project_id]['project_number'] = $snapshot->project_number;
            $jobs[$snapshot->project_id]['status'] = $snapshot->project_status;

            foreach (['std', 'act'] as $basis) {
                foreach (self::LINES as $line) {
                    $value = (string) $snapshot->getAttribute($basis.'_'.$line);
                    $jobs[$snapshot->project_id]['sums'][$basis][$line] = bcadd($jobs[$snapshot->project_id]['sums'][$basis][$line], $value, 2);
                    $total[$basis][$line] = bcadd($total[$basis][$line], $value, 2);
                }
            }
        }

        usort($jobs, static fn (array $a, array $b): int => strcmp((string) $a['project_number'], (string) $b['project_number']));

        return [
            'period' => ['from' => $from, 'to' => $to],
            'rows' => array_map(fn (array $job): array => $this->row($job), $jobs),
            'totals' => $this->lines($total),
        ];
    }

    /**
     * @param  array<string, mixed>  $job
     * @return array<string, mixed>
     */
    private function row(array $job): array
    {
        $sums = $job['sums'];
        unset($job['sums']);

        return $job + ['lines' => $this->lines($sums)];
    }

    /**
     * @param  array{std: array<string, string>, act: array<string, string>}  $sums
     * @return array<string, mixed>
     */
    private function lines(array $sums): array
    {
        $lines = [];

        foreach (self::LINES as $line) {
            $variance = $this->calculator->variance($sums['std'][$line], $sums['act'][$line]);
            $lines[$line] = ['standard' => $sums['std'][$line], 'actual' => $sums['act'][$line], 'variance' => $variance['amount'], 'variance_pct' => $variance['percentage']];
        }

        $lines['margin_pct'] = [];

        foreach (['first_margin', 'second_margin', 'third_margin'] as $margin) {
            $lines['margin_pct'][$margin] = [
                'standard' => $this->pct($sums['std'][$margin], $sums['std']['revenue']),
                'actual' => $this->pct($sums['act'][$margin], $sums['act']['revenue']),
            ];
        }

        return $lines;
    }

    private function pct(string $part, string $revenue): ?string
    {
        return bccomp($revenue, '0', 2) === 0 ? null : bcdiv(bcmul($part, '100', 6), $revenue, 2);
    }

    /**
     * @return array{std: array<string, string>, act: array<string, string>}
     */
    private function emptySums(): array
    {
        return ['std' => array_fill_keys(self::LINES, '0.00'), 'act' => array_fill_keys(self::LINES, '0.00')];
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return array{0: string, 1: string}
     */
    private function range(array $filters): array
    {
        $year = now()->year;

        return [(string) ($filters['period_from'] ?? $year.'-01'), (string) ($filters['period_to'] ?? $year.'-12')];
    }

    private function key(string $period): int
    {
        [$year, $month] = array_map('intval', explode('-', $period));

        return $year * 100 + $month;
    }
}
