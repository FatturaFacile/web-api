<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PluginMarketplace\Http\Requests\Concerns\TranslatesValidation;

/**
 * Install a plugin: the plugin, the consent to its scopes and outbound hosts, and the initial settings.
 */
final class InstallPluginRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'plugin_id' => ['required', 'string', 'max:120'],
            'accepted_permissions' => ['present', 'array'],
            'accepted_permissions.*' => ['string', 'max:60'],
            'accepted_domains' => ['present', 'array'],
            'accepted_domains.*' => ['string', 'max:253'],
            'settings' => ['nullable', 'array'],
        ];
    }
}
