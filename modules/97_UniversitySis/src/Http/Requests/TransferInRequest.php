<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Validate the credits of a student coming from another university.
 */
final class TransferInRequest extends FormRequest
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
            'institution' => ['required', 'string', 'max:160'],
            'notes' => ['nullable', 'string', 'max:2000'],
            'items' => ['required', 'array', 'min:1', 'max:200'],
            'items.*.course_module_id' => ['required', 'uuid'],
            'items.*.credits' => ['nullable', 'integer', 'between:1,60'],
            'items.*.grade' => ['nullable', 'numeric', 'between:0,30'],
            'items.*.cum_laude' => ['sometimes', 'boolean'],
        ];
    }
}
