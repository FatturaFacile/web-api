<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Parameters of an institutional export (the kind is in the route).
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
            'academic_year' => ['required_if:kind,ans_mur,sius_shis,ciu_invoice', 'nullable', 'string', 'regex:/^\d{4}\/\d{4}$/'],
            'tax_year' => ['required_if:kind,precompilato_730', 'nullable', 'integer', 'between:2000,2100'],
            'institution_code' => ['nullable', 'string', 'max:30'],
            'include_reported' => ['sometimes', 'boolean'],
        ];
    }

    protected function prepareForValidation(): void
    {
        $this->merge(['kind' => (string) $this->route('kind')]);
    }
}
