<?php

declare(strict_types=1);

namespace Modules\Invoicing\Http\Requests;

use App\Services\Sales\DocumentNumberingService;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;

final class StoreNumberingSeriesRequest extends FormRequest
{
    /** Letters, digits and the separators an invoice number may carry. */
    public const string PrefixPattern = '/^[A-Za-z0-9\-\/_.]{0,20}$/';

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
            'document_type' => ['required', 'string', Rule::in(DocumentNumberingService::documentTypes())],
            'fiscal_year' => ['required', 'integer', 'min:2000', 'max:2100'],
            'prefix' => ['nullable', 'string', 'regex:'.self::PrefixPattern],
            'padding' => ['nullable', 'integer', 'min:1', 'max:10'],
            'next_number' => ['nullable', 'integer', 'min:1', 'max:999999999'],
        ];
    }
}
