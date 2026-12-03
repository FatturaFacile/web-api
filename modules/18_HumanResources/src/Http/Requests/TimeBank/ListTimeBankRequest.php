<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\TimeBank;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Reading the time bank: the ledger of an employee (the authenticated user without employee_id).
 */
final class ListTimeBankRequest extends FormRequest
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
            'employee_id' => ['sometimes', 'uuid'],
            'from' => ['sometimes', 'date_format:Y-m-d'],
            'to' => ['sometimes', 'date_format:Y-m-d', 'after_or_equal:from'],
        ];
    }
}
