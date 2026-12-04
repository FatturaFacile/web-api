<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\GrantsInnovation\Domain\Enums\ContributionType;
use Modules\GrantsInnovation\Http\Requests\Concerns\TranslatesValidation;

/**
 * Book the hours of an employee on a project for a month.
 */
final class SaveTimesheetRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'project_id' => ['required', 'uuid'],
            'employee_id' => ['required', 'uuid'],
            'period_year' => ['required', 'integer', 'between:2000,2100'],
            'period_month' => ['required', 'integer', 'between:1,12'],
            'contribution_type' => ['required', Rule::enum(ContributionType::class)],
            'role_category' => ['nullable', 'string', 'max:30'],
            'hours_logged' => ['required', 'numeric', 'min:0', 'max:744'],
            'worked_hours' => ['nullable', 'numeric', 'min:0', 'max:744'],
            'gross_salary' => ['nullable', 'numeric', 'min:0'],
            'social_contributions' => ['nullable', 'numeric', 'min:0'],
            'tfr_accrual' => ['nullable', 'numeric', 'min:0'],
            'extra_month_accruals' => ['nullable', 'numeric', 'min:0'],
            'extra_months' => ['nullable', 'integer', 'between:0,2'],
        ];
    }
}
