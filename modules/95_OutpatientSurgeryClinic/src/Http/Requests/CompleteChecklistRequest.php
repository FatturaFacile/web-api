<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Sign a phase of the WHO Surgical Safety Checklist with the answers of its items.
 */
final class CompleteChecklistRequest extends FormRequest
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
            'items' => ['required', 'array', 'min:1'],
            'items.*.key' => ['required', 'string', 'max:60'],
            'items.*.checked' => ['required', 'boolean'],
            'items.*.note' => ['nullable', 'string', 'max:255'],
        ];
    }
}
