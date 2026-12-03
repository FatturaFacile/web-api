<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;

/**
 * Jurisdiction and window of the due inspections tracker.
 */
final class DueInspectionsRequest extends FormRequest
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
            'jurisdiction' => ['nullable', Rule::in(Jurisdiction::values())],
            'days' => ['nullable', 'integer', 'min:1', 'max:3650'],
        ];
    }
}
