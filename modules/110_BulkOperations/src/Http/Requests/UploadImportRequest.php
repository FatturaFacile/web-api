<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BulkOperations\Services\Io\SpreadsheetReader;
use Modules\BulkOperations\Services\Registry\BulkEntityRegistry;

final class UploadImportRequest extends FormRequest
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
            'file' => ['required', 'file', 'mimes:csv,txt,tsv,xlsx', 'max:51200'],
            'delimiter' => ['nullable', 'string', Rule::in(SpreadsheetReader::DELIMITERS)],
            'encoding' => ['nullable', 'string', Rule::in(SpreadsheetReader::ENCODINGS)],
        ];
    }
}
