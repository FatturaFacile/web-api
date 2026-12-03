<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use Closure;
use Illuminate\Validation\Rule;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Enums\CustomFieldType;
use Modules\CustomFields\Domain\Rules\ConditionEvaluator;
use Modules\CustomFields\Models\CustomFieldDefinition;

/**
 * Builds the Laravel validation rules of the `custom_fields` payload of an entity from its active definitions: types, required and conditionally required
 * fields, min / max, text length and pattern, select options, multiselect options and entity references of the company. Computed (formula) values are
 * never accepted from the client. The keys that are not defined are rejected. Fields hidden by their visibility rule are not enforced.
 */
final class CustomFieldRuleBuilder
{
    public function __construct(
        private readonly CustomFieldCatalog $catalog,
        private readonly ConditionEvaluator $conditions,
        private readonly ReferenceResolver $references,
        private readonly CustomFieldsDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $input  the whole request payload (standard fields are the context of the conditional rules)
     * @param  array<string, mixed>  $stored  custom values already stored on the record (updates)
     * @return array<string, mixed>
     */
    public function rules(CustomFieldEntity $entity, array $input, array $stored = [], bool $updating = false): array
    {
        $definitions = $this->catalog->definitions($entity);
        $known = $definitions->pluck('key')->all();

        $rules = [
            'custom_fields' => ['sometimes', 'nullable', 'array', function (string $attribute, mixed $value, Closure $fail) use ($known): void {
                foreach (array_keys((array) $value) as $key) {
                    if (! in_array((string) $key, $known, true)) {
                        $fail($this->dictionary->error('unknown_custom_field', ['key' => (string) $key]));
                    }
                }
            }],
        ];

        $submitted = $input['custom_fields'] ?? null;
        $values = array_merge($stored, is_array($submitted) ? $submitted : []);
        $context = $input + ['custom' => $values];
        // An update that does not send custom_fields at all leaves them alone, so nothing is required of it.
        $enforceRequired = ! $updating || is_array($submitted);

        foreach ($definitions as $definition) {
            if ($definition->fieldType()->isComputed()) {
                continue;
            }

            $path = 'custom_fields.'.$definition->key;
            $visible = $this->conditions->passes($definition->visibility_rule, $context);
            $required = $enforceRequired && $visible && (
                ($definition->is_required)
                || ($definition->required_rule !== null && $this->conditions->passes($definition->required_rule, $context))
            );

            $presence = $required ? ['required'] : ['nullable'];

            if ($updating && $enforceRequired && $required && array_key_exists($definition->key, $stored) && ! array_key_exists($definition->key, (array) $submitted)) {
                $presence = ['sometimes', 'required'];
            }

            $rules[$path] = [...$presence, ...$this->typeRules($definition)];

            if ($definition->fieldType() === CustomFieldType::Multiselect) {
                $rules[$path.'.*'] = ['string', Rule::in($definition->optionValues())];
            }
        }

        return $rules;
    }

    /**
     * Attribute names of the rules (the label of each field), so the validation messages name the field the user sees.
     *
     * @return array<string, string>
     */
    public function attributes(CustomFieldEntity $entity): array
    {
        $names = [];

        foreach ($this->catalog->definitions($entity) as $definition) {
            $names['custom_fields.'.$definition->key] = $definition->label;
            $names['custom_fields.'.$definition->key.'.*'] = $definition->label;
        }

        return $names;
    }

    /**
     * @return list<mixed>
     */
    private function typeRules(CustomFieldDefinition $definition): array
    {
        return match ($definition->fieldType()) {
            CustomFieldType::Text => $this->textRules($definition),
            CustomFieldType::Number => $this->numberRules($definition),
            CustomFieldType::Date => [(bool) $definition->setting('include_time', false) ? 'date' : 'date_format:Y-m-d'],
            CustomFieldType::Boolean => ['boolean'],
            CustomFieldType::Select => ['string', Rule::in($definition->optionValues())],
            CustomFieldType::Multiselect => ['array'],
            CustomFieldType::EntityReference => ['string', $this->referenceRule((string) $definition->setting('target_entity', ''))],
            CustomFieldType::Formula => [],
        };
    }

    /**
     * @return list<mixed>
     */
    private function textRules(CustomFieldDefinition $definition): array
    {
        $rules = ['string', 'max:'.(int) $definition->setting('max_length', 2000)];

        if ($definition->setting('min_length') !== null) {
            $rules[] = 'min:'.(int) $definition->setting('min_length');
        }

        $pattern = $definition->setting('pattern');

        if (is_string($pattern) && $pattern !== '') {
            $rules[] = function (string $attribute, mixed $value, Closure $fail) use ($pattern): void {
                if (! is_string($value) || @preg_match('~'.str_replace('~', '\~', $pattern).'~u', $value) !== 1) {
                    $fail($this->dictionary->error('pattern_mismatch'));
                }
            };
        }

        return $rules;
    }

    /**
     * @return list<mixed>
     */
    private function numberRules(CustomFieldDefinition $definition): array
    {
        $precision = (int) $definition->setting('precision', 0);
        $rules = $precision === 0 ? ['numeric', 'integer'] : ['numeric', 'decimal:0,'.$precision];

        if ($definition->setting('min') !== null) {
            $rules[] = 'min:'.$definition->setting('min');
        }

        if ($definition->setting('max') !== null) {
            $rules[] = 'max:'.$definition->setting('max');
        }

        return $rules;
    }

    private function referenceRule(string $target): Closure
    {
        return function (string $attribute, mixed $value, Closure $fail) use ($target): void {
            if (! in_array($target, ReferenceResolver::targets(), true) || ! is_string($value) || ! $this->references->exists($target, $value)) {
                $fail($this->dictionary->error('invalid_reference'));
            }
        };
    }
}
