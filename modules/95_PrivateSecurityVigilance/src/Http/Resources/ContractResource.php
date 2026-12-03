<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrivateSecurityVigilance\Models\VigilanceContract;

/**
 * @mixin VigilanceContract
 */
final class ContractResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'contract_code' => $this->contract_code,
            'customer_name' => $this->customer_name,
            'customer_id' => $this->customer_id,
            'site_id' => $this->site_id,
            'service_category' => $this->service_category->value,
            'start_date' => $this->start_date->toDateString(),
            'end_date' => $this->end_date?->toDateString(),
            'billing_cycle' => $this->billing_cycle->value,
            'recurring_fee_amount' => $this->recurring_fee_amount,
            'currency' => $this->currency,
            'vat_rate' => $this->vat_rate,
            'included_free_callouts_per_period' => (int) $this->included_free_callouts_per_period,
            'extra_callout_unit_price' => $this->extra_callout_unit_price,
            'false_alarm_surcharge_amount' => $this->false_alarm_surcharge_amount,
            'sla_target_minutes' => (int) $this->sla_target_minutes,
            'status' => $this->status->value,
            'site' => $this->whenLoaded('site', fn (): ?array => $this->site === null ? null : ['id' => (string) $this->site->id, 'name' => $this->site->name]),
        ];
    }
}
