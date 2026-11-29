<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PoolWellness\Models\SeasonalContract;

/**
 * @mixin SeasonalContract
 */
final class ContractResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'number' => $this->number,
            'installation_id' => $this->installation_id,
            'installation_name' => $this->relationLoaded('installation') ? $this->installation->name : null,
            'customer_id' => $this->customer_id,
            'contract_type' => $this->contract_type->value,
            'contract_tier' => $this->contract_tier->value,
            'status' => $this->status->value,
            'season_year' => $this->season_year,
            'starts_on' => $this->starts_on->toDateString(),
            'ends_on' => $this->ends_on->toDateString(),
            'price_net' => (float) $this->price_net,
            'vat_rate' => (float) $this->vat_rate,
            'currency' => $this->currency,
            'includes_opening' => $this->includes_opening,
            'includes_winterizing' => $this->includes_winterizing,
            'weekly_visits_count' => $this->weekly_visits_count,
            'visit_frequency' => $this->visit_frequency->value,
            'shock_treatments_included' => $this->shock_treatments_included,
            'chemicals_included' => $this->chemicals_included,
            'bills_extra_consumables' => $this->bills_extra_consumables,
            'notes' => $this->notes,
            'visits_planned' => (int) ($this->visits_planned_count ?? 0),
            'visits_completed' => (int) ($this->visits_completed_count ?? 0),
        ];
    }
}
