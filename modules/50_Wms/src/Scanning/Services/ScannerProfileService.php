<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Services;

use Illuminate\Support\Facades\DB;
use Modules\Wms\Scanning\Models\WmsScannerProfile;

/**
 * Saves scanner hardware profiles. Only one profile per driver is the default: the one saved as default takes the flag from the others.
 */
final class ScannerProfileService
{
    /**
     * @param  array<string, mixed>  $data
     */
    public function create(string $tenantId, array $data): WmsScannerProfile
    {
        return DB::transaction(function () use ($tenantId, $data): WmsScannerProfile {
            $profile = WmsScannerProfile::query()->create([...$data, 'tenant_id' => $tenantId]);
            $this->keepSingleDefault($profile);

            return $profile->refresh();
        });
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(WmsScannerProfile $profile, array $data): WmsScannerProfile
    {
        return DB::transaction(function () use ($profile, $data): WmsScannerProfile {
            $profile->update($data);
            $this->keepSingleDefault($profile);

            return $profile->refresh();
        });
    }

    private function keepSingleDefault(WmsScannerProfile $profile): void
    {
        if ($profile->is_default) {
            WmsScannerProfile::query()
                ->where('tenant_id', $profile->tenant_id)
                ->where('vendor_driver', $profile->vendor_driver)
                ->where('id', '!=', $profile->id)
                ->update(['is_default' => false]);
        }
    }
}
