<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\OutpatientSurgeryClinic\Domain\Enums\FlowType;

/**
 * Regulatory flow to generate and its options.
 */
final class ExportRequest extends FormRequest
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
            'flow' => ['required', Rule::enum(FlowType::class)],
            'period' => ['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/'],
            'payment_traceable' => ['nullable', 'boolean'],
            'patient_opposition' => ['nullable', 'boolean'],
            'payment_date' => ['nullable', 'date'],
            'private_practice' => ['nullable', 'boolean'],
            'diagnosis_code' => ['nullable', 'string', 'max:12'],
        ];
    }
}
