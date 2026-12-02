<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Replaces the headcount plan (planned hires and exits by role).
 */
final class ReplaceHeadcountRequest extends FormRequest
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
        return [
            'lines' => ['present', 'array', 'max:200'],
            'lines.*.role' => ['required', 'string', 'max:120'],
            'lines.*.headcount' => ['required', 'numeric', 'min:-1000', 'max:1000', 'not_in:0'],
            'lines.*.gross_annual_salary' => ['required', 'numeric', 'min:0', 'max:10000000'],
            'lines.*.start_month' => ['required', 'integer', 'min:1', 'max:60'],
            'lines.*.end_month' => ['nullable', 'integer', 'min:1', 'max:60', 'gte:lines.*.start_month'],
        ];
    }
}
