<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\Enums\SecoRegime;
use Modules\AttendanceTracking\Domain\Enums\TrackingMode;

/**
 * The labour regime profile of an employee. The waiver of art. 73a OLL 1 is checked by the profile service against the salary and the signed waiver.
 */
final class AttendanceProfileRequest extends FormRequest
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
        $tenantId = app(TenantContext::class)->getTenantId();

        return [
            'jurisdiction' => ['sometimes', Rule::enum(Jurisdiction::class)],
            'country_regime' => ['sometimes', Rule::enum(Jurisdiction::class)],
            'swiss_seco_regime' => ['nullable', Rule::enum(SecoRegime::class)],
            'tracking_mode' => ['sometimes', Rule::enum(TrackingMode::class)],
            'individual_waiver_signed' => ['sometimes', 'boolean'],
            'waiver_signed_at' => ['nullable', 'date'],
            'annual_gross_salary_chf' => ['nullable', 'numeric', 'min:0', 'max:100000000'],
            'weekly_contractual_minutes' => ['sometimes', 'integer', 'between:60,3600'],
            'contractual_weekly_minutes' => ['sometimes', 'integer', 'between:60,3600'],
            'contractual_daily_minutes' => ['nullable', 'integer', 'between:60,1440'],
            'swiss_max_weekly_legal_minutes' => ['sometimes', Rule::in([2700, 3000])],
            'is_cross_border_commuter' => ['sometimes', 'boolean'],
            'telework_max_percentage' => ['sometimes', 'numeric', 'between:0,100'],
            'meal_voucher_eligible' => ['sometimes', 'boolean'],
            'meal_voucher_min_worked_minutes' => ['sometimes', 'integer', 'between:0,1440'],
            'geofencing_required_onsite' => ['sometimes', 'boolean'],
            'allow_remote_smart_working' => ['sometimes', 'boolean'],
            'auto_deduct_mandatory_break' => ['sometimes', 'boolean'],
            'gps_consent_accepted_at' => ['nullable', 'date'],
            'badge_identifier' => ['nullable', 'string', 'max:120', Rule::unique('attendance_employee_profiles', 'badge_identifier')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('employeeId'), 'employee_id')],
        ];
    }
}
