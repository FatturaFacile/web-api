<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Requests;

use App\Models\Translation;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BulkOperations\Services\Io\SpreadsheetReader;

/**
 * Query of the template download: file format, CSV delimiter, byte order mark and the language of the headers.
 */
final class TemplateRequest extends FormRequest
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
            'format' => ['sometimes', 'string', Rule::in(['csv', 'xlsx'])],
            'delimiter' => ['sometimes', 'string', Rule::in(SpreadsheetReader::DELIMITERS)],
            'bom' => ['sometimes', 'boolean'],
            'locale' => ['sometimes', 'string', Rule::in(array_merge(Translation::SUPPORTED_LOCALES, array_keys(Translation::REGIONAL_LOCALES)))],
        ];
    }
}
