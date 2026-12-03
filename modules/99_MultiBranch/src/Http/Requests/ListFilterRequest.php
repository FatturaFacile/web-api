<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/** Filters of the list endpoints (the filters that do not apply to an endpoint are ignored). */
final class ListFilterRequest extends FormRequest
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
            'search' => ['sometimes', 'nullable', 'string', 'max:100'],
            'is_active' => ['sometimes', 'boolean'],
            'branch_type' => ['sometimes', 'string', 'max:60'],
            'branch_id' => ['sometimes', 'uuid'],
            'document_type' => ['sometimes', 'string', 'max:40'],
            'fiscal_year' => ['sometimes', 'integer', 'between:2000,2100'],
            'currency_code' => ['sometimes', 'string', 'size:3'],
            'per_page' => ['sometimes', 'integer', 'between:1,100'],
        ];
    }
}
