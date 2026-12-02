<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Availability preview of a booking: nothing is saved.
 */
final class AvailabilityPreviewRequest extends FormRequest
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
        $required = 'required';

        return [
            'operating_room_id' => [$required, 'uuid'],
            'recovery_room_id' => ['nullable', 'uuid'],
            'lead_surgeon_id' => [$required, 'uuid'],
            'assistant_surgeon_id' => ['nullable', 'uuid'],
            'anesthesiologist_id' => [$required, 'uuid'],
            'scrub_nurse_id' => [$required, 'uuid'],
            'sterile_instrument_kit_id' => ['nullable', 'uuid'],
            'surgery_start_at' => [$required, 'date'],
            'duration_minutes' => [$required, 'integer', 'min:5', 'max:1440'],
            'prep_minutes' => ['nullable', 'integer', 'min:0', 'max:240'],
            'recovery_minutes' => ['nullable', 'integer', 'min:0', 'max:2880'],
            'ignore_procedure_id' => ['nullable', 'uuid'],
        ];
    }
}
