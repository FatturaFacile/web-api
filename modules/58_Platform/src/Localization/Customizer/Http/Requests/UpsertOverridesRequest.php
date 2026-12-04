<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Requests;

use Illuminate\Validation\Rule;
use Modules\Platform\Localization\Customizer\Application\Services\OverrideValidator;

/**
 * Batch upsert of overrides across one or several locales.
 */
final class UpsertOverridesRequest extends CustomizerRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'overrides' => ['required', 'array', 'min:1', 'max:500'],
            'overrides.*.resource_key' => ['required', 'string', 'max:255'],
            'overrides.*.locale_code' => ['required', 'string', Rule::in([...$this->customizerLocales(), 'en'])],
            'overrides.*.value' => ['required', 'string', 'max:'.OverrideValidator::MAX_LENGTH],
            'acknowledge_fiscal_warning' => ['sometimes', 'boolean'],
        ];
    }

    /**
     * @return list<array{resource_key: string, locale_code: string, value: string}>
     */
    public function overrides(): array
    {
        /** @var list<array{resource_key: string, locale_code: string, value: string}> $overrides */
        $overrides = array_values((array) $this->validated('overrides'));

        return $overrides;
    }
}
