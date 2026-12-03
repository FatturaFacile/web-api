<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;

/**
 * @mixin EmployeeAttendanceProfile
 */
final class ProfileResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->exists ? $this->id : null,
            'is_default' => ! $this->exists,
            'employee_id' => $this->employee_id,
            'employee' => $this->whenLoaded('employee', fn (): EmployeeSummaryResource => new EmployeeSummaryResource($this->employee)),
            'jurisdiction' => $this->jurisdiction->value,
            'country_regime' => $this->jurisdiction->value,
            'timezone' => $this->jurisdiction->timezone(),
            'swiss_seco_regime' => $this->swiss_seco_regime?->value,
            'effective_regime' => $this->effectiveRegime()?->value,
            'tracking_mode' => $this->trackingMode()->value,
            'individual_waiver_signed' => $this->individual_waiver_signed,
            'waiver_signed_at' => $this->waiver_signed_at?->toIso8601String(),
            'annual_gross_salary_chf' => $this->annual_gross_salary_chf === null ? null : (float) $this->annual_gross_salary_chf,
            'weekly_contractual_minutes' => $this->weekly_contractual_minutes,
            'contractual_weekly_minutes' => $this->weekly_contractual_minutes,
            'contractual_daily_minutes' => $this->dailyContractualMinutes(),
            'swiss_max_weekly_legal_minutes' => $this->swiss_max_weekly_legal_minutes,
            'is_cross_border_commuter' => $this->is_cross_border_commuter,
            'telework_max_percentage' => (float) $this->telework_max_percentage,
            'meal_voucher_eligible' => $this->meal_voucher_eligible,
            'meal_voucher_min_worked_minutes' => $this->meal_voucher_min_worked_minutes,
            'geofencing_required_onsite' => $this->geofencing_required_onsite,
            'allow_remote_smart_working' => $this->allow_remote_smart_working,
            'auto_deduct_mandatory_break' => $this->auto_deduct_mandatory_break,
            'gps_consent_accepted_at' => $this->gps_consent_accepted_at?->toIso8601String(),
            'badge_identifier' => $this->badge_identifier,
        ];
    }
}
