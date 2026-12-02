<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\TrackingMode;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;

/**
 * The labour regime profile of an employee. The waiver of the time recording (art. 73a OLL 1) is only valid for an employee with an annual gross
 * salary above CHF 120,000 who signed the individual waiver; an Italian employee has no SECO regime.
 */
final class AttendanceProfileService
{
    private const array COLUMNS = [
        'jurisdiction', 'swiss_seco_regime', 'individual_waiver_signed', 'waiver_signed_at', 'annual_gross_salary_chf',
        'weekly_contractual_minutes', 'contractual_daily_minutes', 'swiss_max_weekly_legal_minutes',
        'is_cross_border_commuter', 'telework_max_percentage', 'meal_voucher_eligible', 'meal_voucher_min_worked_minutes',
        'geofencing_required_onsite', 'allow_remote_smart_working', 'auto_deduct_mandatory_break', 'badge_identifier',
        'gps_consent_accepted_at',
    ];

    public function __construct(private readonly AttendanceDirectory $directory) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, EmployeeAttendanceProfile>
     */
    public function paginate(array $filters, int $perPage): LengthAwarePaginator
    {
        return EmployeeAttendanceProfile::query()->with('employee')
            ->when(! empty($filters['jurisdiction']), static fn ($query) => $query->where('jurisdiction', strtoupper((string) $filters['jurisdiction'])))
            ->when(! empty($filters['country_regime']), static fn ($query) => $query->where('jurisdiction', strtoupper((string) $filters['country_regime'])))
            ->when(! empty($filters['seco_regime']), static fn ($query) => $query->where('swiss_seco_regime', (string) $filters['seco_regime']))
            ->orderBy('created_at')
            ->paginate($perPage);
    }

    /**
     * The stored profile, or the default of the establishment when none was saved.
     *
     * @throws AttendanceException employee_not_found
     */
    public function show(string $employeeId): EmployeeAttendanceProfile
    {
        $this->directory->employee($employeeId);

        return $this->directory->profile($employeeId)->loadMissing('employee');
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws AttendanceException
     */
    public function save(string $employeeId, array $data): EmployeeAttendanceProfile
    {
        $this->directory->employee($employeeId);
        $current = $this->directory->profile($employeeId);

        if (isset($data['country_regime']) && ! isset($data['jurisdiction'])) {
            $data['jurisdiction'] = $data['country_regime'];
        }

        if (isset($data['contractual_weekly_minutes']) && ! isset($data['weekly_contractual_minutes'])) {
            $data['weekly_contractual_minutes'] = $data['contractual_weekly_minutes'];
        }

        if (isset($data['tracking_mode']) && ! array_key_exists('swiss_seco_regime', $data)) {
            $data['swiss_seco_regime'] = TrackingMode::from((string) $data['tracking_mode'])->toSecoRegime()->value;
        }

        $attributes = array_intersect_key($data, array_flip(self::COLUMNS));

        if (! empty($attributes['waiver_signed_at']) && ! array_key_exists('individual_waiver_signed', $attributes)) {
            $attributes['individual_waiver_signed'] = true;
        }

        if (($attributes['individual_waiver_signed'] ?? false) === true && empty($attributes['waiver_signed_at']) && $current->waiver_signed_at === null) {
            $attributes['waiver_signed_at'] = CarbonImmutable::now('UTC');
        }

        if (array_key_exists('individual_waiver_signed', $attributes) && $attributes['individual_waiver_signed'] === false) {
            $attributes['waiver_signed_at'] = null;
        }

        $merged = array_merge($current->only(self::COLUMNS), $attributes);

        $jurisdiction = $merged['jurisdiction'] instanceof Jurisdiction ? $merged['jurisdiction'] : Jurisdiction::from((string) $merged['jurisdiction']);
        $regime = $merged['swiss_seco_regime'] instanceof SecoRegime ? $merged['swiss_seco_regime'] : ($merged['swiss_seco_regime'] === null ? null : SecoRegime::from((string) $merged['swiss_seco_regime']));

        if ($jurisdiction === Jurisdiction::Italy) {
            $attributes['swiss_seco_regime'] = null;
            $regime = null;
        }

        if ($regime === SecoRegime::WaiverArt73a) {
            $salary = (float) ($merged['annual_gross_salary_chf'] ?? 0);

            if ($salary <= SecoRegime::WAIVER_MIN_ANNUAL_SALARY || ! (bool) ($merged['individual_waiver_signed'] ?? false)) {
                throw AttendanceException::because('waiver_requirements_not_met', ['minimum_salary' => SecoRegime::WAIVER_MIN_ANNUAL_SALARY]);
            }
        }

        return EmployeeAttendanceProfile::query()->updateOrCreate(['employee_id' => $employeeId], $attributes + ($current->exists ? [] : $current->only(self::COLUMNS)))->load('employee');
    }

    /**
     * Records explicit GDPR / Art. 4 L. 300/1970 employee consent for punch-time GPS verification.
     *
     * @throws AttendanceException employee_not_found
     */
    public function acceptGpsConsent(string $employeeId): EmployeeAttendanceProfile
    {
        $this->directory->employee($employeeId);
        $current = $this->directory->profile($employeeId);

        $attributes = ['gps_consent_accepted_at' => CarbonImmutable::now('UTC')];

        return EmployeeAttendanceProfile::query()->updateOrCreate(
            ['employee_id' => $employeeId],
            $attributes + ($current->exists ? [] : $current->only(self::COLUMNS)),
        )->load('employee');
    }
}
