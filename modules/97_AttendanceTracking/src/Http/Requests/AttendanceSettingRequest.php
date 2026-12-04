<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\GeofenceEnforcementMode;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Services\RetentionPolicyService;

/**
 * Company-level attendance configuration (CH/IT default regime, standard hours, annual overtime cap,
 * geofence enforcement mode, GPS privacy disclosure key, and >= 5 years statutory retention lock).
 */
final class AttendanceSettingRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'default_country_regime' => ['sometimes', Rule::enum(Jurisdiction::class)],
            'standard_daily_minutes' => ['sometimes', 'integer', 'between:60,1440'],
            'standard_weekly_minutes' => ['sometimes', 'integer', 'between:60,3600'],
            'annual_overtime_cap_minutes' => ['sometimes', 'integer', 'between:0,60000'],
            'geofence_enforcement_mode' => ['sometimes', Rule::enum(GeofenceEnforcementMode::class)],
            'gps_privacy_disclosure_key' => ['sometimes', 'string', 'max:120'],
            'retention_lock_years' => ['sometimes', 'integer', 'min:'.RetentionPolicyService::MINIMUM_RETENTION_YEARS, 'max:50'],
        ];
    }
}
