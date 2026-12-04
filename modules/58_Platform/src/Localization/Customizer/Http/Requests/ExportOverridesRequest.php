<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * Export of the overrides (or of the whole dictionary) as JSON, XLIFF or CSV.
 */
final class ExportOverridesRequest extends CustomizerRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'format' => ['required', 'string', Rule::in(['json', 'xliff', 'csv'])],
            'locale' => [Rule::requiredIf(fn (): bool => $this->input('format') === 'xliff' && $this->input('xliff_version') === '2.0'), 'nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])],
            'module' => ['nullable', 'string', 'max:60'],
            'scope' => ['sometimes', 'string', Rule::in(['overrides', 'all'])],
            'xliff_version' => ['sometimes', 'string', Rule::in(['1.2', '2.0'])],
        ];
    }
}
