<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

final class TerminateEmployeeRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    public function rules(): array
    {
        return [
            'termination_date' => ['required', 'date'],
            'reason' => ['required', 'string', 'max:1000'],
            'start_offboarding' => ['nullable', 'boolean'],
            'notice_given_on' => ['nullable', 'date_format:Y-m-d'],
            'terminated_by' => ['nullable', 'in:employer,employee'],
            'offboarding_template_id' => ['nullable', 'uuid', TenantScopedRules::exists('hr_onboarding_templates')],
        ];
    }
}
