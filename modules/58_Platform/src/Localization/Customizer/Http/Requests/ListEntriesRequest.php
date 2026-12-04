<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * Filters of the dictionary explorer.
 */
final class ListEntriesRequest extends CustomizerRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'search' => ['nullable', 'string', 'max:200'],
            'key' => ['nullable', 'string', 'max:255'],
            'module_scope' => ['nullable', 'string', 'max:60'],
            'locale' => ['nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])],
            'overridden_only' => ['sometimes', 'boolean'],
            'fiscal_protected' => ['sometimes', 'boolean'],
            'page' => ['sometimes', 'integer', 'min:1'],
            'per_page' => ['sometimes', 'integer', 'min:1', 'max:200'],
        ];
    }
}
