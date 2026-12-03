<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\OutpatientSurgeryClinic\Domain\Enums\CareSetting;
use Modules\OutpatientSurgeryClinic\Domain\Enums\Jurisdiction;
use Modules\OutpatientSurgeryClinic\Domain\Enums\TariffSystem;

/**
 * Book a surgical procedure: patient, intervention, room, bed, team, kit and time.
 */
final class ScheduleProcedureRequest extends FormRequest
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
            'patient_name' => ['required', 'string', 'max:160'],
            'patient_birth_date' => ['nullable', 'date', 'before:today'],
            'patient_insurance_number' => ['nullable', 'string', 'max:40'],
            'clinical_notes' => ['nullable', 'string', 'max:5000'],
            'customer_id' => ['nullable', 'uuid'],
            'jurisdiction' => ['nullable', Rule::enum(Jurisdiction::class)],
            'care_setting' => ['nullable', Rule::enum(CareSetting::class)],
            'tariff_system' => ['nullable', Rule::enum(TariffSystem::class)],
            'tariff_code' => ['nullable', 'string', 'max:40'],
            'procedure_name' => ['required', 'string', 'max:200'],
            'billable_amount' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
            'room_rental_amount' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
            'materials_amount' => ['nullable', 'numeric', 'min:0', 'max:10000000'],
            'operating_room_id' => ['required', 'uuid'],
            'recovery_room_id' => ['nullable', 'uuid'],
            'lead_surgeon_id' => ['required', 'uuid'],
            'assistant_surgeon_id' => ['nullable', 'uuid'],
            'anesthesiologist_id' => ['required', 'uuid'],
            'scrub_nurse_id' => ['required', 'uuid'],
            'sterile_instrument_kit_id' => ['nullable', 'uuid'],
            'surgery_start_at' => ['required', 'date'],
            'duration_minutes' => ['required', 'integer', 'min:5', 'max:1440'],
            'prep_minutes' => ['nullable', 'integer', 'min:0', 'max:240'],
            'recovery_minutes' => ['nullable', 'integer', 'min:0', 'max:2880'],
        ];
    }
}
