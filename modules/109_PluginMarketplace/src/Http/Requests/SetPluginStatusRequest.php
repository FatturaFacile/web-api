<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\PluginMarketplace\Http\Requests\Concerns\TranslatesValidation;

/**
 * Enable or disable an installed plugin.
 */
final class SetPluginStatusRequest extends FormRequest
{
    use TranslatesValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'enabled' => ['required', 'boolean'],
        ];
    }
}
