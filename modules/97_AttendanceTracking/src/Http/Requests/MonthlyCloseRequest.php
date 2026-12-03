<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\OvertimeCompensationMode;

/**
 * The monthly close: the month, the employees (all by default), the default compensation of the overtime and the allocation of single employees.
 */
final class MonthlyCloseRequest extends FormRequest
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
            'year' => ['required', 'integer', 'between:2000,2100'],
            'month' => ['required', 'integer', 'between:1,12'],
            'employee_ids' => ['nullable', 'array', 'min:1', 'max:1000'],
            'employee_ids.*' => ['uuid', 'distinct'],
            'default_mode' => ['nullable', Rule::enum(OvertimeCompensationMode::class)],
            'allocations' => ['nullable', 'array', 'max:1000'],
            'allocations.*.employee_id' => ['required', 'uuid', 'distinct'],
            'allocations.*.mode' => ['required', Rule::enum(OvertimeCompensationMode::class)],
            'allocations.*.approved_minutes' => ['nullable', 'integer', 'min:0', 'max:100000'],
        ];
    }
}
