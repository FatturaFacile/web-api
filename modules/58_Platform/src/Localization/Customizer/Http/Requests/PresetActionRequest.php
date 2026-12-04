<?php

declare(strict_types=1);

namespace Modules\Platform\Localization\Customizer\Http\Requests;

use Illuminate\Validation\Rule;

/**
 * Apply, roll back or preview a vertical terminology preset.
 */
final class PresetActionRequest extends CustomizerRequest
{
    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'overwrite_manual_overrides' => ['sometimes', 'boolean'],
            'locale' => ['nullable', 'string', Rule::in([...$this->customizerLocales(), 'en'])],
        ];
    }
}
