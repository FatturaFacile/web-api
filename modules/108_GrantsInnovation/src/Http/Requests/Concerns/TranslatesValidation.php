<?php

declare(strict_types=1);

namespace Modules\GrantsInnovation\Http\Requests\Concerns;

use Illuminate\Validation\Rules\Enum;
use Illuminate\Validation\Rules\In;
use Modules\GrantsInnovation\Application\Services\GrantsDictionary;

/**
 * Validation texts of the grants requests come from the translation store (GRANTS.VAL.<rule> and GRANTS.FIELD.<field>), never from the files of the
 * framework or from literals: every rule of a request has its text in the seeded dictionary (it, en, de, fr).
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
        $texts = app(GrantsDictionary::class)->prefixed('GRANTS.VAL.');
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
        return app(GrantsDictionary::class)->prefixed('GRANTS.FIELD.');
    }
}
