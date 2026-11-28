<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Post repair checklist and the ready for pickup message.
 */
final class CompleteRepairRequest extends FormRequest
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
            'results' => ['required', 'array'],
            'results.*' => ['nullable', Rule::in(['ok', 'fail', 'na'])],
            'battery_health_percent' => ['nullable', 'integer', 'between:0,100'],
            'cosmetic_notes' => ['nullable', 'string', 'max:2000'],
            'override_reason' => ['nullable', 'string', 'max:255'],
        ];
    }
}
