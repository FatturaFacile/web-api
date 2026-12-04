<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Http\Requests\Concerns;

use Illuminate\Validation\Rules\Enum;
use Illuminate\Validation\Rules\In;
use Modules\PluginMarketplace\Application\Services\PluginDictionary;

/**
 * Validation texts of the plugin requests come from the translation store (PLUGINS.VAL.<rule> and PLUGINS.FIELD.<field>), never from literals: every rule of
 * a request has its text in the seeded dictionary (it, en, de, fr).
 */
trait TranslatesValidation
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, string>
     */
    public function messages(): array
    {
        $texts = app(PluginDictionary::class)->prefixed('PLUGINS.VAL.');
        $messages = [];

        foreach ($this->rules() as $field => $rules) {
            foreach ((array) $rules as $rule) {
                $name = match (true) {
                    is_string($rule) => strtok($rule, ':'),
                    $rule instanceof In => 'in',
                    $rule instanceof Enum => 'enum',
                    default => null,
                };

                if (is_string($name) && isset($texts[$name])) {
                    $messages[$field.'.'.$name] = $texts[$name];
                }
            }
        }

        return $messages;
    }

    /**
     * @return array<string, string>
     */
    public function attributes(): array
    {
        return app(PluginDictionary::class)->prefixed('PLUGINS.FIELD.');
    }
}
