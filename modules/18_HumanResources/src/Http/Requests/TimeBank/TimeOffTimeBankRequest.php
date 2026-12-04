<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\TimeBank;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Time off taken against the time bank.
 */
final class TimeOffTimeBankRequest extends FormRequest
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
            'date' => ['required', 'date_format:Y-m-d'],
            'minutes' => ['required', 'integer', 'min:1', 'max:100000'],
            'reason' => ['sometimes', 'nullable', 'string', 'max:1000'],
        ];
    }
}
