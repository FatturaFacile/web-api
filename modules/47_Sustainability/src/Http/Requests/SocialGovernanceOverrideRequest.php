<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * A manual correction of the social and governance metrics (for example the board diversity the ERP does not hold): the corrected
 * values and the reason that stays on the snapshot for the audit.
 */
final class SocialGovernanceOverrideRequest extends FormRequest
{
    /**
     * Access is decided by the module.access middleware and the policy.
     */
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $percent = ['nullable', 'numeric', 'min:-100', 'max:100'];

        return [
            'reason' => ['required', 'string', 'min:3', 'max:1000'],
            'headcount' => ['nullable', 'integer', 'min:0', 'max:10000000'],
            'fte' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
            'female_count' => ['nullable', 'integer', 'min:0', 'max:10000000'],
            'male_count' => ['nullable', 'integer', 'min:0', 'max:10000000'],
            'other_gender_count' => ['nullable', 'integer', 'min:0', 'max:10000000'],
            'gender_pay_gap_unadjusted_percent' => $percent,
            'gender_pay_gap_adjusted_percent' => $percent,
            'turnover_rate_percent' => ['nullable', 'numeric', 'min:0', 'max:1000'],
            'training_hours_per_employee' => ['nullable', 'numeric', 'min:0', 'max:10000'],
            'recordable_injuries' => ['nullable', 'integer', 'min:0', 'max:1000000'],
            'hours_worked' => ['nullable', 'numeric', 'min:0', 'max:999999999999'],
            'lost_days' => ['nullable', 'integer', 'min:0', 'max:10000000'],
            'ltifr' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'severity_rate' => ['nullable', 'numeric', 'min:0', 'max:1000000'],
            'model_231_compliance_score' => ['nullable', 'numeric', 'min:0', 'max:100'],
            'whistleblowing_audit_status' => ['nullable', Rule::in(['not_available', 'not_audited', 'compliant', 'findings_open'])],
            'board_female_percent' => ['nullable', 'numeric', 'min:0', 'max:100'],
        ];
    }
}
