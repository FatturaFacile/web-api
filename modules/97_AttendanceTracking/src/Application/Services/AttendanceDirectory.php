<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Application\Services;

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Exceptions\AttendanceException;
use Modules\AttendanceTracking\Models\AttendanceSetting;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;
use Modules\HumanResources\Models\Employee;

/**
 * Finds the employee of a user and the attendance profile of an employee. An employee without a stored profile gets the default of the
 * establishment (the country of the company decides Switzerland or Italy), so a company can start punching before it configures anybody.
 */
final class AttendanceDirectory
{
    private const int DEFAULT_WEEK_MINUTES_ITALY = 2400;

    private const int DEFAULT_WEEK_MINUTES_SWITZERLAND = 2520;

    public function __construct(private readonly TenantContext $tenants) {}

    /**
     * @throws AttendanceException employee_not_linked
     */
    public function employeeOfUser(User $user): Employee
    {
        $employee = Employee::query()->where('user_id', (string) $user->getKey())->whereNull('termination_date')->first()
            ?? Employee::query()->where('user_id', (string) $user->getKey())->first();

        if (! $employee instanceof Employee) {
            throw AttendanceException::because('employee_not_linked', [], 404);
        }

        return $employee;
    }

    /**
     * The id of the employee record of a user, or null for a user without one (an administrator who is not on the payroll).
     */
    public function employeeIdOfUserOrNull(User $user): ?string
    {
        $id = Employee::query()->where('user_id', (string) $user->getKey())->value('id');

        return $id === null ? null : (string) $id;
    }

    /**
     * @throws AttendanceException employee_not_found
     */
    public function employee(string $employeeId): Employee
    {
        $employee = Employee::query()->find($employeeId);

        if (! $employee instanceof Employee) {
            throw AttendanceException::because('employee_not_found', [], 404);
        }

        return $employee;
    }

    public function profile(string $employeeId): EmployeeAttendanceProfile
    {
        $stored = EmployeeAttendanceProfile::query()->where('employee_id', $employeeId)->first();

        return $stored instanceof EmployeeAttendanceProfile ? $stored : $this->defaultProfile($employeeId);
    }

    public function defaultProfile(string $employeeId): EmployeeAttendanceProfile
    {
        $tenant = $this->tenants->getTenant();
        $setting = AttendanceSetting::query()->first();
        $jurisdiction = $setting instanceof AttendanceSetting
            ? $setting->default_country_regime
            : Jurisdiction::fromCountry($tenant?->country);
        $employee = Employee::query()->find($employeeId);
        $fte = $employee instanceof Employee && (float) $employee->fte_ratio > 0 ? (float) $employee->fte_ratio : 1.0;
        $base = $setting instanceof AttendanceSetting
            ? $setting->standard_weekly_minutes
            : ($jurisdiction === Jurisdiction::Switzerland ? self::DEFAULT_WEEK_MINUTES_SWITZERLAND : self::DEFAULT_WEEK_MINUTES_ITALY);
        $daily = $setting instanceof AttendanceSetting
            ? (int) round($setting->standard_daily_minutes * $fte)
            : (int) round(($base * $fte) / 5);

        return new EmployeeAttendanceProfile([
            'employee_id' => $employeeId,
            'jurisdiction' => $jurisdiction,
            'swiss_seco_regime' => null,
            'weekly_contractual_minutes' => (int) round($base * $fte),
            'contractual_daily_minutes' => $daily,
            'swiss_max_weekly_legal_minutes' => 2700,
            'is_cross_border_commuter' => false,
            'telework_max_percentage' => '25.00',
            'meal_voucher_eligible' => false,
            'meal_voucher_min_worked_minutes' => 360,
            'geofencing_required_onsite' => false,
            'allow_remote_smart_working' => true,
            'auto_deduct_mandatory_break' => false,
            'individual_waiver_signed' => false,
            'waiver_signed_at' => null,
            'gps_consent_accepted_at' => null,
        ]);
    }
}
