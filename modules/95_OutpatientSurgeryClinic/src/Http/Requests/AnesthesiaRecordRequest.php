<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Digital anaesthesia chart.
 */
final class AnesthesiaRecordRequest extends FormRequest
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
            'asa_class' => ['nullable', 'integer', 'min:1', 'max:6'],
            'technique' => ['nullable', 'string', 'max:60'],
            'airway' => ['nullable', 'string', 'max:60'],
            'vitals' => ['nullable', 'array', 'max:500'],
            'vitals.*.at' => ['required_with:vitals', 'date'],
            'vitals.*.heart_rate' => ['nullable', 'integer', 'min:0', 'max:300'],
            'vitals.*.systolic' => ['nullable', 'integer', 'min:0', 'max:350'],
            'vitals.*.diastolic' => ['nullable', 'integer', 'min:0', 'max:250'],
            'vitals.*.spo2' => ['nullable', 'integer', 'min:0', 'max:100'],
            'vitals.*.temperature' => ['nullable', 'numeric', 'min:20', 'max:45'],
            'notes' => ['nullable', 'string', 'max:5000'],
        ];
    }
}
