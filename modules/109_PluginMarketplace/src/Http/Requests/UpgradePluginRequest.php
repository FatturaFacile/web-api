<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PluginMarketplace\Http\Requests\Concerns\TranslatesValidation;

/**
 * Upgrade an installed plugin: the new consent and the acceptance of a breaking (major) version.
 */
final class UpgradePluginRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'accepted_permissions' => ['present', 'array'],
            'accepted_permissions.*' => ['string', 'max:60'],
            'accepted_domains' => ['present', 'array'],
            'accepted_domains.*' => ['string', 'max:253'],
            'accept_breaking' => ['sometimes', 'boolean'],
            'settings' => ['nullable', 'array'],
        ];
    }
}
