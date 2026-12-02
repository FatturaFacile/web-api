<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\CorrectionReason;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * A justification of a missing punch. The time is the wall-clock time of the employee (no offset): it is read in the timezone of the
 * employee. A manager may file it for another employee.
 */
final class StoreCorrectionRequest extends FormRequest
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
        $simplified = ClockEventType::SimplifiedDailyEntry->value;

        return [
            'employee_id' => ['nullable', 'uuid'],
            'work_date' => ['required', 'date_format:Y-m-d'],
            'requested_event_type' => ['required', Rule::enum(ClockEventType::class)],
            'requested_timestamp' => ['nullable', 'required_unless:requested_event_type,'.$simplified, 'date_format:Y-m-d\TH:i,Y-m-d H:i,Y-m-d\TH:i:s,Y-m-d H:i:s'],
            'requested_duration_minutes' => ['nullable', 'required_if:requested_event_type,'.$simplified, 'integer', 'min:0', 'max:1440'],
            'requested_work_mode' => ['required', Rule::enum(WorkMode::class)],
            'reason_code' => ['required', Rule::enum(CorrectionReason::class)],
            'notes' => ['nullable', 'string', 'max:2000'],
        ];
    }
}
