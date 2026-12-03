<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * Records a goodwill write-down of an entity.
 */
final class RecordImpairmentRequest extends FormRequest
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
            'amount' => ['required', 'numeric', 'gt:0'],
            'reason' => ['required', 'string', 'max:255'],
            'fiscal_year' => ['nullable', 'integer', 'min:2000', 'max:2100'],
        ];
    }
}
