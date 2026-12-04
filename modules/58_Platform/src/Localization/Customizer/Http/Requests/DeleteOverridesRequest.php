<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Requests;

use Illuminate\Contracts\Validation\Validator;
use Illuminate\Validation\Rule;

/**
 * Reset to the system default: single keys (one locale or all), a whole module scope, or every override of the tenant.
 */
final class DeleteOverridesRequest extends CustomizerRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'keys' => ['sometimes', 'array', 'min:1', 'max:500'],
            'keys.*' => ['required', 'string', 'max:255'],
            'locale_codes' => ['sometimes', 'array', 'min:1'],
            'locale_codes.*' => ['string', Rule::in([...$this->customizerLocales(), 'en'])],
            'module_scope' => ['sometimes', 'string', 'max:60'],
            'all' => ['sometimes', 'boolean'],
        ];
    }

    public function after(): array
    {
        return [
            function (Validator $validator): void {
                if (! $this->boolean('all') && ! $this->filled('keys') && ! $this->filled('module_scope')) {
                    $validator->errors()->add('keys', __('i18n_customizer.validation.reset_scope'));
                }
            },
        ];
    }

    /**
     * @return list<string>|null
     */
    public function keys(): ?array
    {
        return $this->filled('keys') ? array_values(array_map('strval', (array) $this->validated('keys'))) : null;
    }

    /**
     * @return list<string>|null
     */
    public function localeFilter(): ?array
    {
        return $this->filled('locale_codes') ? array_values(array_map('strval', (array) $this->validated('locale_codes'))) : null;
    }
}
