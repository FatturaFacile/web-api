<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use Modules\Wms\Scanning\Enums\ConflictPolicy;
use Modules\Wms\Scanning\Models\WmsScannerDevice;
use Modules\Wms\Scanning\Models\WmsScanSyncSetting;

/**
 * The conflict policy of a terminal: the one of its scanner profile, else the company setting, else the configured default
 * (manual). Everything is read inside the given company.
 */
final class ScanConflictPolicyService
{
    /**
     * The policy that applies to the device with this uid.
     */
    public function forDevice(string $tenantId, string $deviceUid): ConflictPolicy
    {
        $device = WmsScannerDevice::query()->with('profile')->where('tenant_id', $tenantId)->where('device_uid', $deviceUid)->first();
        $profilePolicy = $device?->profile?->conflict_policy;

        if ($profilePolicy !== null && ConflictPolicy::tryFrom($profilePolicy) !== null) {
            return ConflictPolicy::from($profilePolicy);
        }

        return $this->forTenant($tenantId);
    }

    /**
     * The company-wide policy.
     */
    public function forTenant(string $tenantId): ConflictPolicy
    {
        $stored = WmsScanSyncSetting::query()->where('tenant_id', $tenantId)->value('conflict_policy');

        return $stored !== null ? ConflictPolicy::fromStored((string) $stored) : ConflictPolicy::fromStored((string) config('wms_scanning.conflict_policy', 'manual'));
    }

    /**
     * The settings row of the company (a new unsaved one carrying the default when none was saved yet).
     */
    public function setting(string $tenantId): WmsScanSyncSetting
    {
        return WmsScanSyncSetting::query()->where('tenant_id', $tenantId)->first()
            ?? (new WmsScanSyncSetting(['tenant_id' => $tenantId, 'conflict_policy' => $this->forTenant($tenantId)->value]));
    }

    public function update(string $tenantId, ConflictPolicy $policy): WmsScanSyncSetting
    {
        $setting = WmsScanSyncSetting::query()->updateOrCreate(['tenant_id' => $tenantId], ['conflict_policy' => $policy->value]);

        return $setting->refresh();
    }
}
