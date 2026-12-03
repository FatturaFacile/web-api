<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\ClockEventType;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * One swipe at a department kiosk: the badge, QR or NFC payload and, optionally, the action the employee chose. The instant is the server time.
 */
final class KioskClockRequest extends FormRequest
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
            'badge_identifier' => ['required', 'string', 'max:120'],
            'event_type' => ['nullable', Rule::in([ClockEventType::ClockIn->value, ClockEventType::BreakStart->value, ClockEventType::BreakEnd->value, ClockEventType::ClockOut->value])],
            'work_mode' => ['nullable', Rule::enum(WorkMode::class)],
            'external_id' => ['nullable', 'string', 'max:80'],
        ];
    }
}
