<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Services;

use App\Services\Tenancy\TenantContext;
use Modules\AttendanceTracking\Domain\Enums\GeofenceEnforcementMode;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Domain\Services\RetentionPolicyService;
use Modules\AttendanceTracking\Models\AttendanceSetting;

/**
 * Company-level attendance configuration (default CH/IT regime, standard daily/weekly minutes,
 * annual overtime cap, geofence enforcement policy, GPS privacy disclosure key, and 5-year retention lock).
 */
final class AttendanceSettingService
{
    private const array COLUMNS = [
        'default_country_regime',
        'standard_daily_minutes',
        'standard_weekly_minutes',
        'annual_overtime_cap_minutes',
        'geofence_enforcement_mode',
        'gps_privacy_disclosure_key',
        'retention_lock_years',
    ];

    public function __construct(
        private readonly TenantContext $tenants,
        private readonly RetentionPolicyService $retention,
    ) {}

    public function get(): AttendanceSetting
    {
        $stored = AttendanceSetting::query()->first();

        if ($stored instanceof AttendanceSetting) {
            return $stored;
        }

        $jurisdiction = Jurisdiction::fromCountry($this->tenants->getTenant()?->country);
        $weekly = $jurisdiction === Jurisdiction::Switzerland ? 2520 : 2400;
        $daily = (int) round($weekly / 5);

        return new AttendanceSetting([
            'default_country_regime' => $jurisdiction,
            'standard_daily_minutes' => $daily,
            'standard_weekly_minutes' => $weekly,
            'annual_overtime_cap_minutes' => 15000,
            'geofence_enforcement_mode' => GeofenceEnforcementMode::WarnOnly,
            'gps_privacy_disclosure_key' => 'TIMBRATURE.PRIVACY.GPS_DISCLOSURE',
            'retention_lock_years' => RetentionPolicyService::MINIMUM_RETENTION_YEARS,
        ]);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws AttendanceException
     */
    public function save(array $data): AttendanceSetting
    {
        $current = $this->get();
        $attributes = array_intersect_key($data, array_flip(self::COLUMNS));

        if (isset($attributes['retention_lock_years']) && (int) $attributes['retention_lock_years'] < RetentionPolicyService::MINIMUM_RETENTION_YEARS) {
            throw AttendanceException::because('retention_years_below_minimum', [
                'minimum_years' => RetentionPolicyService::MINIMUM_RETENTION_YEARS,
            ]);
        }

        $merged = array_merge($current->only(self::COLUMNS), $attributes);
        $merged['retention_lock_years'] = $this->retention->effectiveRetentionYears((int) ($merged['retention_lock_years'] ?? RetentionPolicyService::MINIMUM_RETENTION_YEARS));

        if ($current->exists) {
            $current->fill($merged)->save();

            return $current->refresh();
        }

        return AttendanceSetting::query()->create($merged);
    }
}
