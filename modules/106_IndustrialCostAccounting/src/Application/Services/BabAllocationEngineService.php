<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Application\Services;

use Illuminate\Support\Carbon;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\IndustrialCostAccounting\Application\Commands\ExecuteStepDownCostCenterAllocationCommand;
use Modules\IndustrialCostAccounting\Domain\Enums\AllocationMethod;
use Modules\IndustrialCostAccounting\Domain\Enums\CostCenterCategory;
use Modules\IndustrialCostAccounting\Domain\Enums\RunStatus;
use Modules\IndustrialCostAccounting\Domain\Exceptions\IndustrialCostException;
use Modules\IndustrialCostAccounting\Domain\Services\CascadeAllocator;
use Modules\IndustrialCostAccounting\Domain\Services\VarianceCalculator;
use Modules\IndustrialCostAccounting\Models\CostAllocationCascadeRun;
use Modules\IndustrialCostAccounting\Models\CostCenterDriverMatrix;
use Modules\IndustrialCostAccounting\Models\CostCenterPeriodResult;
use Modules\IndustrialCostAccounting\Models\IndustrialCostCenter;

/**
 * BAB (Betriebsabrechnungsbogen) engine: primary costs per center (pools or ERP actuals), imputed costs of the chosen standard, the secondary
 * allocation by step-down waterfall or reciprocal linear system, the per-center results with their variances and the analytical journal entries.
 * A simulation is stored as SIMULATED (a new simulation replaces the previous one of the same period); a commit closes the period.
 */
final class BabAllocationEngineService
{
    public function __construct(
        private readonly MethodologyResolver $methodologies,
        private readonly ErpDriverCollectorService $collector,
    ) {}

    public function execute(ExecuteStepDownCostCenterAllocationCommand $command): CostAllocationCascadeRun
    {
        $commit = $command->mode === ExecuteStepDownCostCenterAllocationCommand::COMMIT;

        if ($commit && CostAllocationCascadeRun::query()
            ->where('period_year', $command->year)->where('period_month', $command->month)
            ->where('accounting_standard', $command->standard->value)
            ->whereIn('status', [RunStatus::CLOSED->value, RunStatus::EXPORTED->value])->exists()) {
            throw IndustrialCostException::conflict('period_already_closed', ['year' => $command->year, 'month' => $command->month]);
        }

        $centers = IndustrialCostCenter::query()->where('is_active', true)->orderBy('allocation_order')->orderBy('code')->get();

        if ($centers->where('category', CostCenterCategory::ProductionDirect)->isEmpty()) {
            throw IndustrialCostException::unprocessable('no_production_center');
        }

        $strategy = $this->methodologies->for($command->standard);
        $erp = $command->collectFromErp ? $this->collector->collect($command->year, $command->month) : ['by_center' => [], 'totals' => []];

        $primary = [];
        $inputs = [];

        foreach ($centers as $center) {
            $fixed = (float) $center->fixed_cost_pool;
            $variable = $erp['by_center'][$center->id]['gl_cost'] ?? (float) $center->variable_cost_pool;
            $imputed = $strategy->imputedCosts((float) $center->kalkulatorische_depreciation_delta, (float) $center->invested_capital_base, (float) $center->kalkulatorische_interest_rate);
            $hours = $command->hours[$center->id] ?? [];
            $actualHours = (float) ($hours['actual_hours'] ?? $erp['by_center'][$center->id]['hours'] ?? 0.0);

            $inputs[$center->id] = [
                'fixed' => round($fixed, 4), 'variable' => round($variable, 4), 'imputed' => $imputed, 'actual_hours' => $actualHours,
                'standard_hours_allowed' => (float) ($hours['standard_hours_allowed'] ?? $actualHours),
            ];
            $primary[$center->id] = round($fixed + $variable + $imputed['total'], 4);
        }

        $weights = $this->weights($command->year, $command->month);
        $cascadeCenters = $centers->map(static fn (IndustrialCostCenter $c): array => [
            'id' => $c->id, 'category' => $c->category, 'order' => (int) $c->allocation_order, 'primary' => $primary[$c->id],
        ])->values()->all();

        $cascade = $command->method === AllocationMethod::RECIPROCAL_MATRIX
            ? CascadeAllocator::reciprocal($cascadeCenters, $weights)
            : CascadeAllocator::stepDown($cascadeCenters, $weights);

        return DB::transaction(function () use ($command, $commit, $centers, $inputs, $primary, $cascade): CostAllocationCascadeRun {
            // A simulation replaces the previous drafts of the same period, standard and method.
            CostAllocationCascadeRun::query()
                ->where('period_year', $command->year)->where('period_month', $command->month)
                ->where('accounting_standard', $command->standard->value)->where('allocation_method', $command->method->value)
                ->whereIn('status', [RunStatus::DRAFT->value, RunStatus::SIMULATED->value])->get()->each->delete();

            $code = $centers->mapWithKeys(static fn (IndustrialCostCenter $c): array => [$c->id => $c->code])->all();
            $run = CostAllocationCascadeRun::query()->create([
                'period_year' => $command->year,
                'period_month' => $command->month,
                'accounting_standard' => $command->standard,
                'allocation_method' => $command->method,
                'status' => $commit ? RunStatus::CLOSED : RunStatus::SIMULATED,
                'hours_input_json' => array_map(static fn (array $i): array => ['actual_hours' => $i['actual_hours'], 'standard_hours_allowed' => $i['standard_hours_allowed']], $inputs),
                'executed_by' => $command->executedBy,
                'closed_at' => $commit ? now() : null,
            ]);

            $adjustments = [];

            foreach ($centers as $center) {
                $input = $inputs[$center->id];
                $net = $cascade['net'][$center->id];
                $isProduction = $center->category === CostCenterCategory::ProductionDirect;
                $variance = $isProduction
                    ? VarianceCalculator::decompose($net, $input['actual_hours'], $input['standard_hours_allowed'], (float) $center->capacity_normal_hours, (float) $center->standard_hourly_rate, (float) $center->fixed_cost_pool)
                    : ['price' => 0.0, 'efficiency' => 0.0, 'volume' => 0.0, 'actual_rate' => 0.0];

                if ($input['imputed']['total'] !== 0.0) {
                    $adjustments[] = ['cost_center' => $center->code, 'depreciation_delta' => $input['imputed']['depreciation'], 'imputed_interest' => $input['imputed']['interest'], 'total' => $input['imputed']['total']];
                }

                CostCenterPeriodResult::query()->create([
                    'run_id' => $run->id,
                    'cost_center_id' => $center->id,
                    'primary_fixed_costs' => $input['fixed'],
                    'primary_variable_costs' => $input['variable'],
                    'kalkulatorische_costs' => $input['imputed']['total'],
                    'secondary_received_costs' => $cascade['received'][$center->id],
                    'secondary_ceded_costs' => $cascade['ceded'][$center->id],
                    'total_allocated_cost' => $net,
                    'actual_hours' => $input['actual_hours'],
                    'standard_hours_allowed' => $input['standard_hours_allowed'],
                    'capacity_normal_hours' => $center->capacity_normal_hours,
                    'actual_hourly_rate' => $variance['actual_rate'],
                    'standard_hourly_rate' => $center->standard_hourly_rate,
                    'price_variance' => $variance['price'],
                    'efficiency_variance' => $variance['efficiency'],
                    'volume_absorption_variance' => $variance['volume'],
                ]);
            }

            $run->update([
                'step_down_allocations_json' => $this->audit($command->method, $cascade, $code, $primary),
                'kalkulatorische_adjustments_json' => $adjustments,
                'analytical_journal_entries_json' => $this->journal($command, $centers, $inputs, $cascade),
            ]);

            return $run->load('results.costCenter');
        });
    }

    /**
     * Weight of every source → target pair of the period: a fixed percentage wins over the driver volume.
     *
     * @return array<string, array<string, float>>
     */
    private function weights(int $year, int $month): array
    {
        $weights = [];

        foreach (CostCenterDriverMatrix::query()->where('period_year', $year)->where('period_month', $month)->get() as $cell) {
            $weight = $cell->allocation_percentage !== null ? (float) $cell->allocation_percentage : (float) $cell->driver_quantity;
            $weights[$cell->source_cost_center_id][$cell->target_cost_center_id] = ($weights[$cell->source_cost_center_id][$cell->target_cost_center_id] ?? 0.0) + $weight;
        }

        return $weights;
    }

    /**
     * Full BAB audit trail: the waterfall steps or the reciprocal exchange, with center codes.
     *
     * @param  array<string, mixed>  $cascade
     * @param  array<string, string>  $code
     * @param  array<string, float>  $primary
     * @return array<string, mixed>
     */
    private function audit(AllocationMethod $method, array $cascade, array $code, array $primary): array
    {
        return [
            'method' => $method->value,
            'primary_costs' => array_map(static fn (string $id): array => ['cost_center' => $code[$id], 'amount' => $primary[$id]], array_combine(array_keys($primary), array_keys($primary))),
            'transfers' => array_map(static fn (array $t): array => ['from' => $code[$t['from']], 'to' => $code[$t['to']], 'amount' => $t['amount'], 'share' => $t['share'], 'step' => $t['step']], $cascade['transfers']),
            'gross_service_costs' => array_map(static fn (string $id): array => ['cost_center' => $code[$id], 'amount' => $cascade['gross'][$id]], array_keys($cascade['ceded'])),
            'unallocated' => $cascade['unallocated'],
        ];
    }

    /**
     * Double-entry analytical (extra-accounting) postings: cost element → center, center → center, production center → WIP cost object.
     *
     * @param  Collection<int, IndustrialCostCenter>  $centers
     * @param  array<string, array<string, mixed>>  $inputs
     * @param  array<string, mixed>  $cascade
     * @return list<array<string, mixed>>
     */
    private function journal(ExecuteStepDownCostCenterAllocationCommand $command, $centers, array $inputs, array $cascade): array
    {
        $date = Carbon::create($command->year, $command->month, 1)->endOfMonth()->toDateString();
        $code = $centers->mapWithKeys(static fn (IndustrialCostCenter $c): array => [$c->id => $c->code])->all();
        $entries = [];
        $add = static function (string $kind, array $debit, array $credit, float $amount, string $description) use (&$entries, $date): void {
            if (abs($amount) < 0.00005) {
                return;
            }

            $entries[] = ['sequence' => count($entries) + 1, 'date' => $date, 'kind' => $kind, 'debit' => $debit, 'credit' => $credit, 'amount' => round($amount, 4), 'description' => $description];
        };

        foreach ($centers as $center) {
            $input = $inputs[$center->id];
            $element = $center->gl_account_prefix !== null && $center->gl_account_prefix !== '' ? $center->gl_account_prefix : 'PRIMARY';
            $add('primary', ['type' => 'cost_center', 'code' => $center->code], ['type' => 'cost_element', 'code' => $element], $input['fixed'] + $input['variable'], 'primary');
            $add('imputed', ['type' => 'cost_center', 'code' => $center->code], ['type' => 'cost_element', 'code' => 'KALK'], $input['imputed']['total'], 'imputed');
        }

        foreach ($cascade['transfers'] as $transfer) {
            $add('secondary', ['type' => 'cost_center', 'code' => $code[$transfer['to']]], ['type' => 'cost_center', 'code' => $code[$transfer['from']]], $transfer['amount'], 'secondary');
        }

        foreach ($centers->where('category', CostCenterCategory::ProductionDirect) as $center) {
            $add('absorption', ['type' => 'cost_object', 'code' => 'WIP'], ['type' => 'cost_center', 'code' => $center->code], $cascade['net'][$center->id], 'absorption');
        }

        return $entries;
    }
}
