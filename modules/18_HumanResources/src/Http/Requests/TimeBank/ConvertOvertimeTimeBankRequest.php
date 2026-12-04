<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\TimeBank;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Converts the overtime of a month (YYYY-MM) into time off credits.
 */
final class ConvertOvertimeTimeBankRequest extends FormRequest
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
            'employee_id' => ['required', 'uuid'],
            'month' => ['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'],
        ];
    }
}
