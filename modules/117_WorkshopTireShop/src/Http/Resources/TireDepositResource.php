<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\WorkshopTireShop\Application\Services\DepositDocuments;
use Modules\WorkshopTireShop\Models\TireDeposit;

/**
 * @mixin TireDeposit
 */
final class TireDepositResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'deposit_code' => $this->deposit_code,
            'vehicle_id' => $this->vehicle_id,
            'license_plate' => $this->whenLoaded('vehicle', fn (): ?string => $this->vehicle?->license_plate),
            'customer_id' => $this->customer_id,
            'customer_name' => $this->whenLoaded('customer', fn (): string => $this->customer === null ? '' : trim((string) ($this->customer->company_name ?: $this->customer->first_name.' '.$this->customer->last_name))),
            'season_type' => $this->season_type->value,
            'tire_brand' => $this->tire_brand,
            'tire_model' => $this->tire_model,
            'tire_size' => $this->tire_size,
            'dot_code' => $this->dot_code,
            'tread_depth_fl_mm' => $this->tread_depth_fl_mm === null ? null : (float) $this->tread_depth_fl_mm,
            'tread_depth_fr_mm' => $this->tread_depth_fr_mm === null ? null : (float) $this->tread_depth_fr_mm,
            'tread_depth_rl_mm' => $this->tread_depth_rl_mm === null ? null : (float) $this->tread_depth_rl_mm,
            'tread_depth_rr_mm' => $this->tread_depth_rr_mm === null ? null : (float) $this->tread_depth_rr_mm,
            'with_rims' => $this->with_rims,
            'rim_type' => $this->rim_type->value,
            'rim_condition_notes' => $this->rim_condition_notes,
            'warehouse_location_bin_id' => $this->warehouse_location_bin_id,
            'bin_barcode' => $this->bin_barcode,
            'storage_fee_tariff_id' => $this->storage_fee_tariff_id,
            'status' => $this->status->value,
            'allowed_transitions' => array_map(static fn ($status): string => $status->value, $this->status->allowedTransitions()),
            'checked_in_at' => $this->checked_in_at->toIso8601String(),
            'picking_requested_at' => $this->picking_requested_at?->toIso8601String(),
            'picking_due_at' => $this->picking_due_at?->toIso8601String(),
            'picking_work_order_id' => $this->picking_work_order_id,
            'prepared_at' => $this->prepared_at?->toIso8601String(),
            'checked_out_at' => $this->checked_out_at?->toIso8601String(),
            'warnings' => app(DepositDocuments::class)->warnings((array) $this->warnings_json),
            'notes' => $this->notes,
        ];
    }
}
