<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\StrategicFinancialPlanning\Domain\Data\CapexItem;
use Modules\StrategicFinancialPlanning\Domain\Data\DebtFacility;
use Modules\StrategicFinancialPlanning\Domain\Data\DriverSet;
use Modules\StrategicFinancialPlanning\Domain\Data\EngineInput;
use Modules\StrategicFinancialPlanning\Domain\Data\HeadcountLine;
use Modules\StrategicFinancialPlanning\Domain\Data\OpeningBalance;
use Modules\StrategicFinancialPlanning\Domain\Services\AnnualRollup;
use Modules\StrategicFinancialPlanning\Domain\Services\CovenantEvaluator;
use Modules\StrategicFinancialPlanning\Domain\Services\MonteCarloSimulator;
use Modules\StrategicFinancialPlanning\Domain\Services\ScenarioMetrics;
use Modules\StrategicFinancialPlanning\Domain\Services\SensitivityAnalyzer;
use Modules\StrategicFinancialPlanning\Domain\Services\ThreeStatementEngine;
use Modules\StrategicFinancialPlanning\Models\FinancialPlan;
use Modules\StrategicFinancialPlanning\Models\FinancialScenario;
use Modules\StrategicFinancialPlanning\Models\ProjectedStatementMonthly;
use Modules\StrategicFinancialPlanning\Models\SolvencyAssessment;

/**
 * Runs a scenario: assembles the engine input from the plan, the scenario and the ad hoc driver changes of the workbench, projects
 * the three statements, evaluates covenants and statutory checks and optionally the tornado analysis, and persists the result.
 */
final readonly class SimulationService
{
    public function __construct(
        private ScenarioService $scenarios,
        private ThreeStatementEngine $engine,
        private CovenantEvaluator $evaluator,
        private AnnualRollup $rollup,
        private SensitivityAnalyzer $sensitivity,
        private MonteCarloSimulator $monteCarlo,
    ) {}

    /**
     * @param  array{drivers?: array<string, float|int|string>, overrides?: list<array<string, mixed>>|null, persist?: bool, with_sensitivity?: bool}  $options
     * @return array<string, mixed>
     */
    public function simulate(string $planId, string $scenarioId, array $options, ?string $userId): array
    {
        [$plan, $scenario] = $this->load($planId, $scenarioId);
        $input = $this->input($plan, $scenario, $options['drivers'] ?? [], $options['overrides'] ?? null);
        $run = $this->run($plan, $input);

        $result = [
            'plan' => $this->planSummary($plan),
            'scenario' => ['id' => $scenario->id, 'kind' => $scenario->kind->value, 'name' => $scenario->name],
            'drivers' => ['values' => $input->drivers->values, 'overrides' => $input->drivers->overrides],
            'opening' => $plan->opening_snapshot,
            'months' => $run['months'],
            'annual' => $this->rollup->rollup($run['months']),
            'kpis' => ScenarioMetrics::summarize($run['months'], $run['evaluation']['series']),
            'overall' => $run['evaluation']['overall'],
            'assessments' => $run['evaluation']['assessments'],
            'governance' => $run['evaluation']['governance'],
            'series' => $run['evaluation']['series'],
            'solver' => $run['meta'],
            'sensitivity' => ($options['with_sensitivity'] ?? true) ? $this->sensitivity->analyze($input) : null,
            'persisted' => false,
        ];

        if ($options['persist'] ?? false) {
            $this->persist($scenario, $input, $run, $userId);
            $result['persisted'] = true;
        }

        return $result;
    }

    /**
     * @param  array<string, float|int|string>  $drivers
     * @return array<string, mixed>
     */
    public function monteCarlo(string $planId, string $scenarioId, array $drivers, int $iterations, int $seed): array
    {
        [$plan, $scenario] = $this->load($planId, $scenarioId);

        return [
            'plan' => $this->planSummary($plan),
            'scenario' => ['id' => $scenario->id, 'kind' => $scenario->kind->value, 'name' => $scenario->name],
            'monte_carlo' => $this->monteCarlo->simulate($this->input($plan, $scenario, $drivers, null), $iterations, $seed),
        ];
    }

    /**
     * Side by side comparison of the scenarios of a plan: KPIs, statuses and the monthly closing cash and DSCR series.
     *
     * @param  list<string>|null  $scenarioIds
     * @return array<string, mixed>
     */
    public function compare(string $planId, ?array $scenarioIds): array
    {
        $plan = FinancialPlan::query()->findOrFail($planId);
        $query = FinancialScenario::query()->with('assumptions')->where('plan_id', $plan->id)->orderBy('sort_order');

        if ($scenarioIds !== null && $scenarioIds !== []) {
            $query->whereIn('id', $scenarioIds);
        }

        $rows = [];

        foreach ($query->get() as $scenario) {
            $input = $this->input($plan, $scenario, [], null);
            $run = $this->run($plan, $input);
            $annual = $this->rollup->rollup($run['months']);

            $rows[] = [
                'scenario' => ['id' => $scenario->id, 'kind' => $scenario->kind->value, 'name' => $scenario->name],
                'kpis' => ScenarioMetrics::summarize($run['months'], $run['evaluation']['series']),
                'overall' => $run['evaluation']['overall'],
                'assessments' => array_map(static fn (array $a): array => [
                    'code' => $a['code'], 'group' => $a['group'], 'status' => $a['status'], 'worst_value' => $a['worst_value'], 'first_breach_month' => $a['first_breach_month'],
                ], $run['evaluation']['assessments']),
                'annual' => array_map(static fn (array $year): array => [
                    'label' => $year['label'], 'revenue' => $year['income']['revenue'], 'ebitda' => $year['income']['ebitda'], 'net_income' => $year['income']['net_income'],
                    'closing_cash' => $year['cashflow']['closing_cash'], 'total_equity' => $year['balance']['total_equity'],
                ], $annual),
                'series' => [
                    'periods' => array_column($run['months'], 'period'),
                    'closing_cash' => array_column(array_column($run['months'], 'cashflow'), 'closing_cash'),
                    'dscr_6m' => $run['evaluation']['series']['dscr_6m'],
                    'dscr_12m' => $run['evaluation']['series']['dscr_12m'],
                    'liquidity' => $run['evaluation']['series']['min_liquidity'],
                ],
            ];
        }

        return ['plan' => $this->planSummary($plan), 'scenarios' => $rows];
    }

    /**
     * The persisted statements and assessments of a scenario (last saved run).
     *
     * @return array<string, mixed>
     */
    public function persisted(string $planId, string $scenarioId): array
    {
        [$plan, $scenario] = $this->load($planId, $scenarioId);
        $statements = $scenario->statements()->get();

        return [
            'plan' => $this->planSummary($plan),
            'scenario' => ['id' => $scenario->id, 'kind' => $scenario->kind->value, 'name' => $scenario->name],
            'calculated_at' => $statements->first()?->calculated_at?->toIso8601String(),
            'months' => $statements->map(static fn (ProjectedStatementMonthly $row): array => [
                'index' => $row->month_index, 'period' => $row->period->format('Y-m'), 'income' => $row->income, 'balance' => $row->balance,
                'cashflow' => $row->cashflow, 'debt' => $row->debt, 'iterations' => $row->solver_iterations,
            ])->all(),
            'assessments' => $scenario->assessments()->get()->map(static fn (SolvencyAssessment $row): array => [
                'code' => $row->code, 'group' => $row->assessment_group, 'status' => $row->status, 'worst_value' => $row->worst_value === null ? null : (float) $row->worst_value,
                'threshold' => $row->threshold === null ? null : (float) $row->threshold, 'first_warning_month' => $row->first_warning_month,
                'first_breach_month' => $row->first_breach_month, 'details' => $row->details,
            ])->all(),
        ];
    }

    /**
     * Engine input of a scenario with the ad hoc driver changes of the workbench layered on top.
     *
     * @param  array<string, float|int|string>  $drivers
     * @param  list<array<string, mixed>>|null  $overrides  replaces the stored month range overrides when given
     */
    public function input(FinancialPlan $plan, FinancialScenario $scenario, array $drivers = [], ?array $overrides = null): EngineInput
    {
        $set = $this->scenarios->driverSet($plan, $scenario);
        $values = array_replace($set->values, array_map('floatval', $drivers));
        $ranges = $set->overrides;

        if ($overrides !== null) {
            $ranges = [];

            foreach ($overrides as $override) {
                $ranges[(string) $override['driver_key']][] = ['from' => $override['month_from'] ?? null, 'to' => $override['month_to'] ?? null, 'value' => (float) $override['value']];
            }
        }

        return new EngineInput(
            $plan->jurisdiction,
            $plan->horizon_months,
            $plan->start_month->toImmutable()->startOfMonth(),
            OpeningBalance::fromAmounts((array) $plan->opening_snapshot),
            new DriverSet($values, $ranges),
            $this->mix($scenario),
            $plan->headcountLines->map(static fn ($l): HeadcountLine => new HeadcountLine($l->role, (float) $l->headcount, (float) $l->gross_annual_salary, $l->start_month, $l->end_month))->all(),
            $plan->capexItems->map(static fn ($c): CapexItem => new CapexItem($c->category, (float) $c->amount, $c->month, $c->useful_life_months, $c->depreciation_start_month))->all(),
            $plan->debtFacilities->map(static fn ($f): DebtFacility => new DebtFacility($f->name, (float) $f->principal, $f->start_month, $f->duration_months, $f->amortization, $f->benchmark, (float) $f->fixed_rate_pct, (float) $f->spread_bps))->all(),
        );
    }

    /**
     * @return array{0: FinancialPlan, 1: FinancialScenario}
     */
    public function load(string $planId, string $scenarioId): array
    {
        $plan = FinancialPlan::query()->with(['headcountLines', 'capexItems', 'debtFacilities', 'covenantThresholds'])->findOrFail($planId);
        $scenario = FinancialScenario::query()->with('assumptions')->where('plan_id', $plan->id)->findOrFail($scenarioId);

        return [$plan, $scenario];
    }

    /**
     * @return array{months: list<array<string, mixed>>, meta: array<string, mixed>, evaluation: array<string, mixed>}
     */
    public function run(FinancialPlan $plan, EngineInput $input): array
    {
        $projection = $this->engine->project($input);
        $thresholds = [];

        foreach ($plan->covenantThresholds as $row) {
            $thresholds[$row->code] = ['comparator' => $row->comparator, 'threshold' => (float) $row->threshold, 'margin' => (float) $row->warning_margin, 'active' => $row->is_active];
        }

        return [
            'months' => $projection['months'],
            'meta' => $projection['meta'],
            'evaluation' => $this->evaluator->evaluate($projection['months'], $plan->jurisdiction, $thresholds, (array) $plan->opening_snapshot),
        ];
    }

    /**
     * @return list<array{category: string, share_pct: float, volume_growth_delta_pct: float, price_index_delta_pct: float}>
     */
    private function mix(FinancialScenario $scenario): array
    {
        return array_map(static fn (array $row): array => [
            'category' => (string) ($row['category'] ?? ''),
            'share_pct' => (float) ($row['share_pct'] ?? 0),
            'volume_growth_delta_pct' => (float) ($row['volume_growth_delta_pct'] ?? 0),
            'price_index_delta_pct' => (float) ($row['price_index_delta_pct'] ?? 0),
        ], (array) $scenario->revenue_mix);
    }

    /**
     * @return array<string, mixed>
     */
    private function planSummary(FinancialPlan $plan): array
    {
        return [
            'id' => $plan->id, 'name' => $plan->name, 'jurisdiction' => $plan->jurisdiction->value, 'currency' => $plan->currency,
            'horizon_months' => $plan->horizon_months, 'start_month' => $plan->start_month->format('Y-m'),
        ];
    }

    /**
     * @param  array{months: list<array<string, mixed>>, meta: array<string, mixed>, evaluation: array<string, mixed>}  $run
     */
    private function persist(FinancialScenario $scenario, EngineInput $input, array $run, ?string $userId): void
    {
        DB::transaction(function () use ($scenario, $input, $run, $userId): void {
            $this->scenarios->saveDrivers($scenario, $input->drivers->values, $this->flattenOverrides($input->drivers->overrides), $userId);
            $scenario->statements()->forceDelete();
            $scenario->assessments()->forceDelete();
            $now = now();

            foreach ($run['months'] as $month) {
                ProjectedStatementMonthly::query()->create([
                    'scenario_id' => $scenario->id, 'month_index' => $month['index'], 'period' => $month['period'].'-01', 'income' => $month['income'],
                    'balance' => $month['balance'], 'cashflow' => $month['cashflow'], 'debt' => $month['debt'], 'ending_cash' => $month['cashflow']['closing_cash'],
                    'ebitda' => $month['income']['ebitda'], 'net_income' => $month['income']['net_income'], 'balance_check' => $month['balance']['check'],
                    'solver_iterations' => $month['iterations'], 'calculated_at' => $now, 'created_by' => $userId, 'updated_by' => $userId,
                ]);
            }

            foreach ($run['evaluation']['assessments'] as $assessment) {
                SolvencyAssessment::query()->create([
                    'scenario_id' => $scenario->id, 'code' => $assessment['code'], 'assessment_group' => $assessment['group'], 'status' => $assessment['status'],
                    'worst_value' => $assessment['worst_value'], 'threshold' => $assessment['threshold'], 'first_warning_month' => $assessment['first_warning_month'],
                    'first_breach_month' => $assessment['first_breach_month'], 'details' => $assessment, 'evaluated_at' => $now, 'created_by' => $userId, 'updated_by' => $userId,
                ]);
            }
        });
    }

    /**
     * @param  array<string, list<array{from: int|null, to: int|null, value: float}>>  $overrides
     * @return list<array<string, mixed>>
     */
    private function flattenOverrides(array $overrides): array
    {
        $rows = [];

        foreach ($overrides as $key => $ranges) {
            foreach ($ranges as $range) {
                $rows[] = ['driver_key' => $key, 'month_from' => $range['from'], 'month_to' => $range['to'], 'value' => $range['value']];
            }
        }

        return $rows;
    }
}
