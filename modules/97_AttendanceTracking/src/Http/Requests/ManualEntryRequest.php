<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Support\Facades\Gate;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;
use Modules\AttendanceTracking\Models\EmployeeAttendanceProfile;

/**
 * A punch entered by the personnel office for an employee. The reason is mandatory: it goes to the immutable audit log.
 */
final class ManualEntryRequest extends FormRequest
{
    public function authorize(): bool
    {
        return Gate::allows('manage', EmployeeAttendanceProfile::class);
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'employee_id' => ['required', 'uuid'],
            'event_type' => ['required', Rule::in([ClockEventType::ClockIn->value, ClockEventType::ClockOut->value, ClockEventType::BreakStart->value, ClockEventType::BreakEnd->value])],
            'occurred_at' => ['required', 'date'],
            'work_mode' => ['nullable', Rule::enum(WorkMode::class)],
            'reason' => ['required', 'string', 'min:5', 'max:1000'],
        ];
    }
}
