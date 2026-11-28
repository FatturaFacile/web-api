<?php

declare(strict_types=1);

namespace Modules\SolarOm\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SolarOm\Models\Campaign;

/**
 * @mixin Campaign
 */
final class CampaignResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'plant_id' => $this->plant_id,
            'code' => $this->code,
            'campaign_type' => $this->campaign_type,
            'cleaning_method' => $this->cleaning_method,
            'status' => $this->status,
            'proposal_reason' => $this->proposal_reason,
            'scheduled_date' => $this->scheduled_date?->toDateString(),
            'executed_on' => $this->executed_on?->toDateString(),
            'water_conductivity_us_cm' => $this->water_conductivity_us_cm,
            'water_quality_ok' => $this->water_quality_ok,
            'cost' => $this->cost,
            'currency' => $this->currency,
            'pr_7d_pre_cleaning' => $this->pr_7d_pre_cleaning,
            'pr_7d_post_cleaning' => $this->pr_7d_post_cleaning,
            'pr_gain_percent' => $this->pr_gain_percent,
            'recovered_kwh' => $this->recovered_kwh,
            'roi_payback_days' => $this->roi_payback_days,
            'certification' => $this->certification,
            'certified_at' => $this->certified_at?->toIso8601String(),
            'invoice_id' => $this->invoice_id,
            'notes' => $this->notes,
            'plant' => $this->whenLoaded('plant', fn (): array => ['id' => $this->plant->id, 'code' => $this->plant->code, 'name' => $this->plant->name]),
        ];
    }
}
