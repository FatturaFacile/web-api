<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;

/**
 * A document to check against its schema without signing or sending it. The schema is detected from the document when omitted.
 */
final class XmlPreflightRequest extends FormRequest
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
            'xml' => ['required', 'string', 'max:5000000'],
            'schema' => ['sometimes', 'nullable', 'string', 'max:30'],
        ];
    }
}
