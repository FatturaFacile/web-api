<?php

declare(strict_types=1);

namespace Modules\Payroll\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A calendar year, optionally with the regime filter of the municipal compensation. Read access is checked by the controller.
 */
final class FrontierYearRequest extends FormRequest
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
            'year' => ['sometimes', 'integer', 'between:2024,2100'],
            'regime' => ['sometimes', 'string', 'in:old,new,all'],
            'search' => ['sometimes', 'nullable', 'string', 'max:120'],
        ];
    }

    public function year(): int
    {
        return (int) ($this->validated('year') ?? now()->year);
    }
}
