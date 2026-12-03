<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\AttendanceSetting;

/**
 * @mixin AttendanceSetting
 */
final class AttendanceSettingResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->exists ? $this->id : null,
            'is_default' => ! $this->exists,
            'default_country_regime' => $this->default_country_regime->value,
            'standard_daily_minutes' => $this->standard_daily_minutes,
            'standard_weekly_minutes' => $this->standard_weekly_minutes,
            'annual_overtime_cap_minutes' => $this->annual_overtime_cap_minutes,
            'geofence_enforcement_mode' => $this->geofence_enforcement_mode->value,
            'gps_privacy_disclosure_key' => $this->gps_privacy_disclosure_key,
            'retention_lock_years' => $this->retention_lock_years,
        ];
    }
}
