<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Enterprise;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Enterprise\Models\WmsCarrierService;

/**
 * A carrier service level with its cut-off, volumetric divisor and rate card.
 *
 * @mixin WmsCarrierService
 */
final class CarrierServiceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'shipping_carrier_id' => $this->shipping_carrier_id,
            'code' => $this->code,
            'name' => $this->name,
            'cutoff_time' => $this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null,
            'volumetric_divisor' => $this->volumetric_divisor,
            'max_weight_kg' => $this->max_weight_kg,
            'transit_days' => $this->transit_days,
            'tracking_url_template' => $this->tracking_url_template,
            'currency' => $this->currency,
            'rate_card' => $this->rate_card ?? [],
            'is_active' => $this->is_active,
            'carrier' => $this->whenLoaded('carrier', fn (): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
