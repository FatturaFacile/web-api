<?php

declare(strict_types=1);

namespace Modules\Wms\Http\Resources\Scanning;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Wms\Scanning\Models\WmsScannerDevice;

/**
 * A scanning device with its profile, assignment and the telemetry of its last heartbeat.
 *
 * @mixin WmsScannerDevice
 */
final class ScannerDeviceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'device_uid' => $this->device_uid,
            'name' => $this->name,
            'vendor_driver' => $this->vendor_driver,
            'model' => $this->model,
            'os_version' => $this->os_version,
            'app_version' => $this->app_version,
            'status' => $this->status,
            'warehouse_id' => $this->warehouse_id,
            'warehouse_zone_id' => $this->warehouse_zone_id,
            'profile_id' => $this->profile_id,
            'assigned_user_id' => $this->assigned_user_id,
            'battery_level' => $this->battery_level,
            'is_charging' => $this->is_charging,
            'connectivity' => $this->connectivity,
            'is_online' => $this->isOnline((int) config('wms_scanning.heartbeat_stale_minutes', 5)),
            'last_ip' => $this->last_ip,
            'registered_at' => $this->registered_at?->toIso8601String(),
            'last_heartbeat_at' => $this->last_heartbeat_at?->toIso8601String(),
            'telemetry' => $this->telemetry ?? (object) [],
            'profile' => $this->whenLoaded('profile', fn (): ?array => $this->profile !== null ? ['id' => $this->profile->id, 'code' => $this->profile->code, 'name' => $this->profile->name] : null),
            'warehouse' => $this->whenLoaded('warehouse', fn (): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'name' => $this->warehouse->name] : null),
        ];
    }
}
