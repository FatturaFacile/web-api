<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GroupConsolidation\Models\ConsPerimeter;

/**
 * @mixin ConsPerimeter
 */
final class PerimeterResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'holding_tenant_id' => $this->holding_tenant_id !== null ? (string) $this->holding_tenant_id : null,
            'presentation_currency' => $this->presentation_currency,
            'accounting_standard' => $this->accounting_standard->value,
            'fiscal_year' => (int) $this->fiscal_year,
            'period_start' => $this->period_start->toDateString(),
            'period_end' => $this->period_end->toDateString(),
            'status' => $this->status->value,
            'fx_tolerance' => (string) $this->fx_tolerance,
            'in_transit_tolerance' => (string) $this->in_transit_tolerance,
            'nodes_count' => (int) ($this->nodes_count ?? 0),
            'executed_at' => $this->executed_at?->toIso8601String(),
            'finalized_at' => $this->finalized_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
