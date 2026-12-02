<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * A batch of swipes from a hardware terminal. The terminal is authenticated by the token header, not by a user.
 */
final class TerminalEventsRequest extends FormRequest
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
            'events' => ['required', 'array', 'min:1', 'max:500'],
            'events.*.external_id' => ['nullable', 'string', 'max:80'],
            'events.*.badge_identifier' => ['required', 'string', 'max:120'],
            'events.*.event_type' => ['nullable', Rule::in([ClockEventType::ClockIn->value, ClockEventType::BreakStart->value, ClockEventType::BreakEnd->value, ClockEventType::ClockOut->value])],
            'events.*.occurred_at' => ['nullable', 'date'],
            'events.*.work_mode' => ['nullable', Rule::enum(WorkMode::class)],
        ];
    }
}
