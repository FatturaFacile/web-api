<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\HumanResources\Enums\WorkLocation;
use Modules\HumanResources\Services\TimeTracking\TimeEventType;
use Modules\HumanResources\Services\TimeTracking\TimeRecordSource;

final class StoreTimeEventRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * Without `employee_id` and `occurred_at` it is the user clocking now; with one of them it is a manager entering a
     * record, which needs a reason.
     *
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'employee_id' => ['nullable', 'uuid'],
            'event_type' => ['required', Rule::enum(TimeEventType::class)],
            'source' => ['nullable', Rule::enum(TimeRecordSource::class)],
            'occurred_at' => ['bail', 'nullable', 'date', CorrectTimeEventRequest::notInTheFuture()],
            'note' => ['nullable', 'string', 'max:1000'],
            'work_location' => ['nullable', Rule::enum(WorkLocation::class)],
            'work_location_note' => ['nullable', 'string', 'max:255'],
            'gps_lat' => ['nullable', 'numeric', 'between:-90,90'],
            'gps_lng' => ['nullable', 'numeric', 'between:-180,180'],
            'gps_accuracy_meters' => ['nullable', 'numeric', 'min:0'],
            'reason' => [
                Rule::requiredIf(fn (): bool => $this->filled('occurred_at')
                    || ($this->filled('employee_id') && $this->input('employee_id') !== (string) $this->user()?->id)),
                'nullable',
                'string',
                'min:3',
                'max:1000',
            ],
        ];
    }
}
