<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\MarginDocumentType;

/**
 * The margin of the lines of a stored quote or sales order against today's spot rate.
 */
final class EvaluateMarginDocumentRequest extends FormRequest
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
            'document_type' => ['required', Rule::enum(MarginDocumentType::class)],
            'document_id' => ['required', 'uuid'],
        ];
    }
}
