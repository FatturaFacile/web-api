<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Application\Services;

use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\StrategicFinancialPlanning\Domain\Data\DriverSet;
use Modules\StrategicFinancialPlanning\Domain\Data\OpeningBalance;
use Modules\StrategicFinancialPlanning\Domain\Enums\ScenarioKind;
use Modules\StrategicFinancialPlanning\Domain\Services\DriverCatalog;
use Modules\StrategicFinancialPlanning\Models\FinancialPlan;
use Modules\StrategicFinancialPlanning\Models\FinancialScenario;
use Modules\StrategicFinancialPlanning\Models\ScenarioAssumption;

/**
 * Scenarios of a plan: the preset set (base, optimistic, stress), custom CFO scenarios cloned from another one, and their drivers
 * (a global value per driver plus optional month range overrides).
 */
final class ScenarioService
{
    /** Drivers that follow the opening balance sheet and are rebased when the opening balance changes. */
    private const array DERIVED = [
        'base_monthly_revenue', 'gross_margin_pct', 'opex_monthly', 'base_monthly_personnel_cost', 'dso', 'dpo', 'dio', 'overdraft_limit', 'min_cash_buffer',
    ];

    public function seedPresets(FinancialPlan $plan, ?string $userId): void
    {
        $defaults = DriverCatalog::defaults($plan->jurisdiction, OpeningBalance::fromAmounts((array) $plan->opening_snapshot));

        foreach ([ScenarioKind::BASE, ScenarioKind::OPTIMISTIC, ScenarioKind::STRESS] as $order => $kind) {
            $scenario = FinancialScenario::query()->create([
                'plan_id' => $plan->id, 'kind' => $kind, 'name' => null, 'sort_order' => $order, 'created_by' => $userId, 'updated_by' => $userId,
            ]);
            $values = $defaults;

            foreach (DriverCatalog::presetDeltas($kind) as $key => $delta) {
                $values[$key] += $delta;
            }

            $this->writeValues($scenario, $values, $userId);
        }
    }

    /**
     * @param  array<string, mixed>  $data  name, optional copy_from (scenario id of the same plan)
     */
    public function create(string $planId, array $data, ?string $userId): FinancialScenario
    {
        $plan = FinancialPlan::query()->findOrFail($planId);
        $source = isset($data['copy_from'])
            ? FinancialScenario::query()->where('plan_id', $plan->id)->findOrFail((string) $data['copy_from'])
            : FinancialScenario::query()->where('plan_id', $plan->id)->where('kind', ScenarioKind::BASE)->first();

        return DB::transaction(function () use ($plan, $data, $source, $userId): FinancialScenario {
            $scenario = FinancialScenario::query()->create([
                'plan_id' => $plan->id, 'kind' => ScenarioKind::CUSTOM, 'name' => $data['name'],
                'sort_order' => ((int) FinancialScenario::query()->where('plan_id', $plan->id)->max('sort_order')) + 1,
                'revenue_mix' => $source?->revenue_mix, 'created_by' => $userId, 'updated_by' => $userId,
            ]);

            if ($source !== null) {
                $set = $this->driverSet($plan, $source);
                $this->writeValues($scenario, $set->values, $userId);

                foreach ($set->overrides as $key => $ranges) {
                    foreach ($ranges as $range) {
                        $this->writeOverride($scenario, $key, $range, $userId);
                    }
                }
            } else {
                $this->writeValues($scenario, DriverCatalog::defaults($plan->jurisdiction, OpeningBalance::fromAmounts((array) $plan->opening_snapshot)), $userId);
            }

            return $this->find($plan->id, $scenario->id);
        });
    }

    public function find(string $planId, string $id): FinancialScenario
    {
        return FinancialScenario::query()->with('assumptions')->where('plan_id', $planId)->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data  name, revenue_mix, drivers (key => value), overrides (list of {driver_key, value, month_from, month_to})
     */
    public function update(string $planId, string $id, array $data, ?string $userId): FinancialScenario
    {
        $scenario = FinancialScenario::query()->where('plan_id', $planId)->findOrFail($id);

        DB::transaction(function () use ($scenario, $data, $userId): void {
            $changes = ['updated_by' => $userId];

            if (array_key_exists('name', $data) && $scenario->kind === ScenarioKind::CUSTOM) {
                $changes['name'] = $data['name'];
            }

            if (array_key_exists('revenue_mix', $data)) {
                $changes['revenue_mix'] = $data['revenue_mix'] === [] ? null : $data['revenue_mix'];
            }

            $scenario->fill($changes)->save();

            if (isset($data['drivers']) || isset($data['overrides'])) {
                $this->saveDrivers($scenario, (array) ($data['drivers'] ?? []), isset($data['overrides']) ? (array) $data['overrides'] : null, $userId);
            }
        });

        return $this->find($planId, $scenario->id);
    }

    public function delete(string $planId, string $id): void
    {
        $scenario = FinancialScenario::query()->where('plan_id', $planId)->findOrFail($id);

        if ($scenario->kind !== ScenarioKind::CUSTOM) {
            throw ValidationException::withMessages(['scenario' => __('strategic_financial_planning.errors.preset_not_deletable')]);
        }

        DB::transaction(function () use ($scenario): void {
            $scenario->statements()->forceDelete();
            $scenario->assessments()->forceDelete();
            $scenario->assumptions()->forceDelete();
            $scenario->forceDelete();
        });
    }

    /**
     * Stored drivers of a scenario completed with the catalog defaults of the plan.
     */
    public function driverSet(FinancialPlan $plan, FinancialScenario $scenario): DriverSet
    {
        $values = DriverCatalog::defaults($plan->jurisdiction, OpeningBalance::fromAmounts((array) $plan->opening_snapshot));
        $overrides = [];

        foreach ($scenario->assumptions as $row) {
            if ($row->month_from === null && $row->month_to === null) {
                $values[$row->driver_key] = (float) $row->value;
            } else {
                $overrides[$row->driver_key][] = ['from' => $row->month_from, 'to' => $row->month_to, 'value' => (float) $row->value];
            }
        }

        return new DriverSet($values, $overrides);
    }

    /**
     * Saves the global values (and, when given, replaces the month range overrides) of a scenario.
     *
     * @param  array<string, float|int|string>  $values
     * @param  list<array<string, mixed>>|null  $overrides
     */
    public function saveDrivers(FinancialScenario $scenario, array $values, ?array $overrides, ?string $userId): void
    {
        foreach ($values as $key => $value) {
            $row = ScenarioAssumption::query()->where('scenario_id', $scenario->id)->where('driver_key', $key)->whereNull('month_from')->whereNull('month_to')->first();

            if ($row === null) {
                ScenarioAssumption::query()->create(['scenario_id' => $scenario->id, 'driver_key' => $key, 'value' => $value, 'created_by' => $userId, 'updated_by' => $userId]);
            } else {
                $row->fill(['value' => $value, 'updated_by' => $userId])->save();
            }
        }

        if ($overrides !== null) {
            ScenarioAssumption::query()->where('scenario_id', $scenario->id)->where(static fn ($q) => $q->whereNotNull('month_from')->orWhereNotNull('month_to'))->forceDelete();

            foreach ($overrides as $range) {
                $this->writeOverride($scenario, (string) $range['driver_key'], ['from' => $range['month_from'] ?? null, 'to' => $range['month_to'] ?? null, 'value' => (float) $range['value']], $userId);
            }
        }
    }

    /** Recomputes the run rate drivers of every scenario of the plan from its (new) opening balance. */
    public function rebaseDerivedDrivers(FinancialPlan $plan, ?string $userId): void
    {
        $defaults = DriverCatalog::defaults($plan->jurisdiction, OpeningBalance::fromAmounts((array) $plan->opening_snapshot));

        foreach (FinancialScenario::query()->where('plan_id', $plan->id)->get() as $scenario) {
            $values = [];

            foreach (self::DERIVED as $key) {
                $values[$key] = $defaults[$key] + ($scenario->kind === ScenarioKind::CUSTOM ? 0.0 : (DriverCatalog::presetDeltas($scenario->kind)[$key] ?? 0.0));
            }

            $this->saveDrivers($scenario, $values, null, $userId);
        }
    }

    /**
     * @param  array<string, float>  $values
     */
    private function writeValues(FinancialScenario $scenario, array $values, ?string $userId): void
    {
        foreach ($values as $key => $value) {
            ScenarioAssumption::query()->create([
                'scenario_id' => $scenario->id, 'driver_key' => $key, 'value' => round($value, 4), 'created_by' => $userId, 'updated_by' => $userId,
            ]);
        }
    }

    /**
     * @param  array{from: int|null, to: int|null, value: float}  $range
     */
    private function writeOverride(FinancialScenario $scenario, string $key, array $range, ?string $userId): void
    {
        ScenarioAssumption::query()->create([
            'scenario_id' => $scenario->id, 'driver_key' => $key, 'value' => $range['value'], 'month_from' => $range['from'], 'month_to' => $range['to'],
            'created_by' => $userId, 'updated_by' => $userId,
        ]);
    }
}
