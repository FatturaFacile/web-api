<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Sterilisation cycle of an instrument kit.
 */
final class SterilizeKitRequest extends FormRequest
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
            'autoclave_ref' => ['required', 'string', 'max:60'],
            'cycle_type' => ['nullable', 'string', 'max:30'],
            'temperature_celsius' => ['nullable', 'numeric', 'min:0', 'max:200'],
            'duration_minutes' => ['nullable', 'integer', 'min:1', 'max:600'],
            'started_at' => ['nullable', 'date'],
            'completed_at' => ['nullable', 'date'],
            'passed' => ['nullable', 'boolean'],
            'biological_indicator_lot' => ['nullable', 'string', 'max:60'],
        ];
    }
}
