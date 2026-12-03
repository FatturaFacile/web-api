<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;

/**
 * The month and, optionally, the employee and the jurisdiction of a read: the monthly timesheet and the approvals queue.
 */
final class PeriodQueryRequest extends FormRequest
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
            'year' => ['nullable', 'integer', 'between:2000,2100'],
            'month' => ['nullable', 'integer', 'between:1,12'],
            'employee_id' => ['nullable', 'uuid'],
            'jurisdiction' => ['nullable', Rule::enum(Jurisdiction::class)],
        ];
    }
}
