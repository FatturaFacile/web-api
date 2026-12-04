<?php

declare(strict_types=1);

namespace Modules\Payroll\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The teleworking days an employee asks for, to be checked against the 25 % threshold before the approval.
 */
final class ValidateTeleworkRequestRequest extends FormRequest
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
            'start_date' => ['required', 'date_format:Y-m-d', 'after_or_equal:2024-01-01'],
            'end_date' => ['required', 'date_format:Y-m-d', 'after_or_equal:start_date', 'before_or_equal:'.(preg_match('/^\d{4}/', (string) $this->input('start_date'), $year) === 1 ? $year[0] : '2100').'-12-31'],
            'include_weekends' => ['sometimes', 'boolean'],
        ];
    }
}
