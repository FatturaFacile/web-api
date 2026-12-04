<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Vlm;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Models\WmsVlmDevice;

/**
 * A vertical lift module. The gateway token and the callback secret are never shown; the secret is returned once, when it is
 * created or rotated.
 *
 * @mixin WmsVlmDevice
 */
final class VlmDeviceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'warehouse_id' => $this->warehouse_id,
            'warehouse_zone_id' => $this->warehouse_zone_id,
            'code' => $this->code,
            'name' => $this->name,
            'vendor' => $this->vendor,
            'endpoint_url' => $this->endpoint_url,
            'status' => $this->status,
            'is_active' => $this->is_active,
            'settings' => $this->settings,
            'has_auth_token' => $this->auth_token !== null && $this->auth_token !== '',
            'has_callback_secret' => $this->callback_secret !== null && $this->callback_secret !== '',
            'callback_url' => route('api.v1.wms.vlm.callback', ['deviceId' => $this->id]),
            'last_seen_at' => $this->last_seen_at?->toIso8601String(),
            'last_error' => $this->last_error,
            'notes' => $this->notes,
            'warehouse' => $this->whenLoaded('warehouse', fn (): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null),
            'zone' => $this->whenLoaded('zone', fn (): ?array => $this->zone !== null ? ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name] : null),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
