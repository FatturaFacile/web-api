<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * Import of an uploaded file of overrides; `dry_run` (default true) previews without writing.
 */
final class ImportOverridesRequest extends CustomizerRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'file' => ['required', 'file', 'max:5120', 'extensions:json,xlf,xliff,xml,csv,txt'],
            'format' => ['sometimes', 'string', Rule::in(['json', 'xliff', 'csv'])],
            'dry_run' => ['sometimes', 'boolean'],
            'acknowledge_fiscal_warning' => ['sometimes', 'boolean'],
            'strict' => ['sometimes', 'boolean'],
        ];
    }

    /**
     * The declared format, otherwise the one of the file extension.
     */
    public function fileFormat(): string
    {
        if ($this->filled('format')) {
            return (string) $this->input('format');
        }

        return match (strtolower((string) $this->file('file')?->getClientOriginalExtension())) {
            'xlf', 'xliff', 'xml' => 'xliff',
            'csv', 'txt' => 'csv',
            default => 'json',
        };
    }
}
