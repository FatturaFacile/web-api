<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\StrategicFinancialPlanning\Models\FinancialScenario;

/**
 * @mixin FinancialScenario
 */
final class ScenarioResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $values = [];
        $overrides = [];

        foreach ($this->assumptions as $row) {
            if ($row->month_from === null && $row->month_to === null) {
                $values[$row->driver_key] = (float) $row->value;
            } else {
                $overrides[] = ['driver_key' => $row->driver_key, 'value' => (float) $row->value, 'month_from' => $row->month_from, 'month_to' => $row->month_to];
            }
        }

        return [
            'id' => $this->id,
            'plan_id' => $this->plan_id,
            'kind' => $this->kind->value,
            'name' => $this->name,
            'sort_order' => $this->sort_order,
            'revenue_mix' => $this->revenue_mix ?? [],
            'drivers' => $values,
            'overrides' => $overrides,
        ];
    }
}
