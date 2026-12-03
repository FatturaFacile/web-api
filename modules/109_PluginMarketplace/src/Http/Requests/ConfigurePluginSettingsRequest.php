<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PluginMarketplace\Http\Requests\Concerns\TranslatesValidation;

/**
 * Replace the settings of an installed plugin; the content is validated against the JSON schema of the plugin by the command handler.
 */
final class ConfigurePluginSettingsRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'settings' => ['required', 'array'],
        ];
    }
}
