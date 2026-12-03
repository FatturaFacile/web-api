<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BulkOperations\Services\Io\SpreadsheetReader;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;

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
            'entity' => ['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())],
            'format' => ['required', 'string', Rule::in(['csv', 'xlsx'])],
            'delimiter' => ['sometimes', 'string', Rule::in(SpreadsheetReader::DELIMITERS)],
            'bom' => ['sometimes', 'boolean'],
            'columns' => ['sometimes', 'array'],
            'columns.*' => ['string', 'max:100'],
            'filters' => ['sometimes', 'array'],
            'filters.*' => ['nullable'],
            'search' => ['sometimes', 'nullable', 'string', 'max:200'],
        ];
    }
}
