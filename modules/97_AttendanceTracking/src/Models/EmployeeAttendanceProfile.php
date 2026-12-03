<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\TrackingMode;
use Modules\HumanResources\Models\Employee;

/**
 * The labour regime of an employee: the jurisdiction, the SECO recording regime, the contractual week, the legal weekly cap, the cross-border
 * commuter flag and the meal voucher and geofence rules.
 *
 * @property string $employee_id
 * @property Jurisdiction $jurisdiction
 * @property SecoRegime|null $swiss_seco_regime
 * @property bool $individual_waiver_signed
 * @property CarbonInterface|null $waiver_signed_at
 * @property string|null $annual_gross_salary_chf
 * @property int $weekly_contractual_minutes
 * @property int|null $contractual_daily_minutes
 * @property int $swiss_max_weekly_legal_minutes
 * @property bool $is_cross_border_commuter
 * @property string $telework_max_percentage
 * @property bool $meal_voucher_eligible
 * @property int $meal_voucher_min_worked_minutes
 * @property bool $geofencing_required_onsite
 * @property bool $allow_remote_smart_working
 * @property bool $auto_deduct_mandatory_break
 * @property string|null $badge_identifier
 * @property CarbonInterface|null $gps_consent_accepted_at
 */
final class EmployeeAttendanceProfile extends BaseEnterpriseModel
{
    protected $table = 'attendance_employee_profiles';

    protected function casts(): array
    {
        return [
            'jurisdiction' => Jurisdiction::class,
            'swiss_seco_regime' => SecoRegime::class,
            'individual_waiver_signed' => 'boolean',
            'waiver_signed_at' => 'datetime',
            'annual_gross_salary_chf' => 'decimal:2',
            'weekly_contractual_minutes' => 'integer',
            'contractual_daily_minutes' => 'integer',
            'swiss_max_weekly_legal_minutes' => 'integer',
            'is_cross_border_commuter' => 'boolean',
            'telework_max_percentage' => 'decimal:2',
            'meal_voucher_eligible' => 'boolean',
            'meal_voucher_min_worked_minutes' => 'integer',
            'geofencing_required_onsite' => 'boolean',
            'allow_remote_smart_working' => 'boolean',
            'auto_deduct_mandatory_break' => 'boolean',
            'gps_consent_accepted_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<Employee, $this> */
    public function employee(): BelongsTo
    {
        return $this->belongsTo(Employee::class, 'employee_id');
    }

    /**
     * The regime that applies: a Swiss employee records fully unless the profile says otherwise, an Italian one always records fully.
     */
    public function effectiveRegime(): ?SecoRegime
    {
        if ($this->jurisdiction !== Jurisdiction::Switzerland) {
            return null;
        }

        return $this->swiss_seco_regime ?? SecoRegime::FullArt73;
    }

    public function trackingMode(): TrackingMode
    {
        return TrackingMode::fromSecoRegime($this->effectiveRegime());
    }

    public function dailyContractualMinutes(): int
    {
        if ($this->contractual_daily_minutes !== null && $this->contractual_daily_minutes > 0) {
            return $this->contractual_daily_minutes;
        }

        return (int) round($this->weekly_contractual_minutes / 5);
    }
}
