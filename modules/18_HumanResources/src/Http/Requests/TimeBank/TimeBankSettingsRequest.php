<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\TimeBank;

use Illuminate\Foundation\Http\FormRequest;

/**
 * The cap and the credit lifetime of an employee's time bank (null removes a limit).
 */
final class TimeBankSettingsRequest extends FormRequest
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
            'cap_minutes' => ['present', 'nullable', 'integer', 'min:0', 'max:1000000'],
            'expiry_months' => ['present', 'nullable', 'integer', 'min:1', 'max:120'],
        ];
    }
}
