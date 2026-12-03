<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests\MasterData;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Starts (suspend, start parental leave) or ends (reinstate, end parental leave) a status period of an employee.
 * A suspension needs a reason; the end day of a period is optional while it is open.
 */
final class EmployeeStatusPeriodRequest extends FormRequest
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
        $isSuspension = $this->routeIs('api.v1.hr.employees.suspend');

        return [
            'effective_date' => ['sometimes', 'date_format:Y-m-d'],
            'ends_on' => ['sometimes', 'nullable', 'date_format:Y-m-d', 'after_or_equal:effective_date'],
            'reason' => [$isSuspension ? 'required' : 'sometimes', 'nullable', 'string', 'min:3', 'max:255'],
        ];
    }
}
