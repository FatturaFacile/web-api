<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests\Concerns;

use Illuminate\Validation\Rules\Enum;
use Illuminate\Validation\Rules\In;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;

/**
 * Validation texts of the module requests come from the translation store (CUSTOM_FIELDS.VAL.<rule> and CUSTOM_FIELDS.FIELD.<field>), never from literals.
 * Authorisation is the module access rule of the route plus the tenant scope of the models.
 */
trait TranslatesCustomFieldsValidation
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
        $texts = app(CustomFieldsDictionary::class)->prefixed('CUSTOM_FIELDS.VAL.');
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
        return app(CustomFieldsDictionary::class)->prefixed('CUSTOM_FIELDS.FIELD.');
    }
}
