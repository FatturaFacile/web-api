<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\AttendanceTracking\Domain\Enums\GeofenceEnforcementMode;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Services\RetentionPolicyService;

/**
 * Per-tenant attendance configuration: default legal regime (CH / IT), standard daily & weekly hours,
 * Italian annual overtime cap (default 250h), geofence enforcement mode, GPS privacy disclosure text key,
 * and minimum 5-year statutory retention lock (Art. 46 LL / Art. 73 OLL 1).
 *
 * @property Jurisdiction $default_country_regime
 * @property int $standard_daily_minutes
 * @property int $standard_weekly_minutes
 * @property int $annual_overtime_cap_minutes
 * @property GeofenceEnforcementMode $geofence_enforcement_mode
 * @property string $gps_privacy_disclosure_key
 * @property int $retention_lock_years
 */
final class AttendanceSetting extends BaseEnterpriseModel
{
    protected $table = 'attendance_settings';

    protected static function booted(): void
    {
        self::saving(static function (self $setting): void {
            if ((int) $setting->retention_lock_years < RetentionPolicyService::MINIMUM_RETENTION_YEARS) {
                $setting->retention_lock_years = RetentionPolicyService::MINIMUM_RETENTION_YEARS;
            }
        });
    }

    protected function casts(): array
    {
        return [
            'default_country_regime' => Jurisdiction::class,
            'standard_daily_minutes' => 'integer',
            'standard_weekly_minutes' => 'integer',
            'annual_overtime_cap_minutes' => 'integer',
            'geofence_enforcement_mode' => GeofenceEnforcementMode::class,
            'retention_lock_years' => 'integer',
        ];
    }
}
