<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use Modules\Wms\Scanning\Models\WmsScannerDevice;
use Modules\Wms\Scanning\Models\WmsScannerProfile;

/**
 * Registry of the scanning devices: registration (a device that registers again keeps its record and assignments), heartbeat
 * telemetry and the profile a device is given when none was chosen (the default profile of its driver).
 */
final class ScannerDeviceService
{
    /**
     * Registers a device or refreshes the record of one that is already known.
     *
     * @param  array<string, mixed>  $data  device_uid, name, vendor_driver, model, os_version, app_version, warehouse_id, profile_id...
     */
    public function register(string $tenantId, array $data, ?string $ip): WmsScannerDevice
    {
        $device = WmsScannerDevice::withTrashed()->where('tenant_id', $tenantId)->where('device_uid', $data['device_uid'])->first();

        if ($device?->trashed()) {
            $device->restore();
        }

        $attributes = array_filter([
            'name' => $data['name'] ?? null,
            'vendor_driver' => $data['vendor_driver'] ?? null,
            'model' => $data['model'] ?? null,
            'os_version' => $data['os_version'] ?? null,
            'app_version' => $data['app_version'] ?? null,
            'warehouse_id' => $data['warehouse_id'] ?? null,
            'warehouse_zone_id' => $data['warehouse_zone_id'] ?? null,
            'profile_id' => $data['profile_id'] ?? null,
            'assigned_user_id' => $data['assigned_user_id'] ?? null,
        ], static fn (mixed $value): bool => $value !== null);

        if ($device === null) {
            $device = WmsScannerDevice::query()->create($attributes + [
                'tenant_id' => $tenantId,
                'device_uid' => $data['device_uid'],
                'name' => $data['name'] ?? $data['device_uid'],
                'status' => WmsScannerDevice::STATUS_ACTIVE,
                'registered_at' => now(),
                'last_heartbeat_at' => now(),
                'last_ip' => $ip,
            ]);
        } else {
            $device->fill($attributes + ['last_heartbeat_at' => now(), 'last_ip' => $ip])->save();
        }

        if ($device->profile_id === null) {
            $profile = $this->defaultProfile($tenantId, (string) $device->vendor_driver);

            if ($profile !== null) {
                $device->update(['profile_id' => $profile->id]);
            }
        }

        return $device->refresh();
    }

    /**
     * Stores the telemetry of a heartbeat: battery, charging state, connectivity and the free-form details.
     *
     * @param  array<string, mixed>  $data  battery_level, is_charging, connectivity, app_version, telemetry
     */
    public function heartbeat(WmsScannerDevice $device, array $data, ?string $ip): WmsScannerDevice
    {
        $device->fill(array_filter([
            'battery_level' => $data['battery_level'] ?? null,
            'connectivity' => $data['connectivity'] ?? null,
            'app_version' => $data['app_version'] ?? null,
            'telemetry' => $data['telemetry'] ?? null,
        ], static fn (mixed $value): bool => $value !== null));

        if (array_key_exists('is_charging', $data)) {
            $device->is_charging = (bool) $data['is_charging'];
        }

        $device->last_heartbeat_at = now();
        $device->last_ip = $ip;
        $device->save();

        return $device->refresh();
    }

    private function defaultProfile(string $tenantId, string $driver): ?WmsScannerProfile
    {
        return WmsScannerProfile::query()
            ->where('tenant_id', $tenantId)
            ->where('vendor_driver', $driver)
            ->where('is_active', true)
            ->orderByDesc('is_default')
            ->orderBy('code')
            ->first();
    }
}
