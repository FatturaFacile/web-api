<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AttendanceTracking\Domain\Enums\ClockChannel;
use Modules\AttendanceTracking\Domain\Enums\WorkMode;

/**
 * The daily entry of the simplified recording (art. 73b OLL 1): the total duration of one day.
 */
final class SimplifiedDailyRequest extends FormRequest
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
            'work_date' => ['required', 'date_format:Y-m-d'],
            'duration_minutes' => ['required', 'integer', 'min:0', 'max:1440'],
            'work_mode' => ['required', Rule::enum(WorkMode::class)],
            'channel' => ['nullable', Rule::in([ClockChannel::Web->value, ClockChannel::MobileApp->value])],
        ];
    }
}
