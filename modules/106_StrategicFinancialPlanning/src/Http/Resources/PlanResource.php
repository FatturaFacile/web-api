<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\StrategicFinancialPlanning\Models\FinancialPlan;

/**
 * @mixin FinancialPlan
 */
final class PlanResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name' => $this->name,
            'description' => $this->description,
            'jurisdiction' => $this->jurisdiction->value,
            'currency' => $this->currency,
            'fx_chf_eur' => $this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur,
            'horizon_months' => $this->horizon_months,
            'start_month' => $this->start_month->toDateString(),
            'status' => $this->status->value,
            'opening_source' => $this->opening_source->value,
            'opening_as_of' => $this->opening_as_of?->toDateString(),
            'opening' => $this->opening_snapshot,
            'scenarios_count' => $this->whenCounted('scenarios'),
            'scenarios' => ScenarioResource::collection($this->whenLoaded('scenarios')),
            'headcount' => $this->whenLoaded('headcountLines', fn (): array => $this->headcountLines->map(static fn ($l): array => [
                'id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary,
                'start_month' => $l->start_month, 'end_month' => $l->end_month,
            ])->all()),
            'capex' => $this->whenLoaded('capexItems', fn (): array => $this->capexItems->map(static fn ($c): array => [
                'id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months,
                'depreciation_start_month' => $c->depreciation_start_month,
            ])->all()),
            'debts' => $this->whenLoaded('debtFacilities', fn (): array => $this->debtFacilities->map(static fn ($f): array => [
                'id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months,
                'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps,
            ])->all()),
            'covenants' => $this->whenLoaded('covenantThresholds', fn (): array => $this->covenantThresholds->map(static fn ($t): array => [
                'id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin,
                'is_active' => $t->is_active,
            ])->all()),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
