<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

/**
 * Preview of the FX clause of a price list in one of the PDF languages.
 */
final class ClausePreviewRequest extends FormRequest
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
            'locale' => ['nullable', 'string', Rule::in(['it', 'de', 'fr', 'en'])],
        ];
    }
}
