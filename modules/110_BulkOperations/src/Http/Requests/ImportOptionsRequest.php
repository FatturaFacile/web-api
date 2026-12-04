<?php

declare(strict_types=1);

namespace Modules\BulkOperations\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\BulkOperations\Domain\Enums\DedupeStrategy;
use Modules\BulkOperations\Domain\Enums\UpdateMode;
use Modules\BulkOperations\Services\Io\SpreadsheetReader;
use Modules\BulkOperations\Services\Quality\QualityCatalog;

/**
 * Options of the preview and of the start of an import: column mapping, duplicate detection and normalizers.
 */
final class ImportOptionsRequest extends FormRequest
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
            'mapping' => ['sometimes', 'array'],
            'mapping.*' => ['nullable', 'string', 'max:100'],
            'delimiter' => ['sometimes', 'string', Rule::in(SpreadsheetReader::DELIMITERS)],
            'encoding' => ['sometimes', 'string', Rule::in(SpreadsheetReader::ENCODINGS)],
            'dedupe_key' => ['sometimes', 'nullable', 'string', 'max:60'],
            'dedupe_strategy' => ['sometimes', 'string', Rule::enum(DedupeStrategy::class)],
            'update_mode' => ['sometimes', 'string', Rule::enum(UpdateMode::class)],
            'normalizations' => ['sometimes', 'nullable', 'array'],
            'normalizations.*' => ['string', Rule::in(array_keys(QualityCatalog::Normalizers))],
            'sample_size' => ['sometimes', 'integer', 'min:1', 'max:100'],
            'full_dry_run' => ['sometimes', 'boolean'],
        ];
    }
}
