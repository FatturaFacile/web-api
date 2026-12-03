<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\TimeBank;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The opening balance of an employee when the time bank starts.
 */
final class OpeningTimeBankRequest extends FormRequest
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
            'minutes' => ['required', 'integer', 'between:-100000,100000'],
            'as_of' => ['required', 'date_format:Y-m-d'],
            'reason' => ['required', 'string', 'min:3', 'max:1000'],
        ];
    }
}
