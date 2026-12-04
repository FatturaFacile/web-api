<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use Illuminate\Support\Collection;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Enums\CustomFieldType;
use Modules\CustomFields\Domain\Formula\FormulaEvaluator;
use Modules\CustomFields\Domain\Formula\FormulaException;
use Modules\CustomFields\Domain\Rules\ConditionEvaluator;
use Modules\CustomFields\Models\CustomFieldDefinition;

/**
 * Type specific checks of a custom field definition that plain validation rules cannot express: select options, number bounds, text pattern that compiles,
 * formulas that parse and only read fields that exist (no cycle between formulas), reference targets and the fields read by the conditional rules.
 */
final class DefinitionConfigValidator
{
    public function __construct(
        private readonly FormulaEvaluator $formulas,
        private readonly ConditionEvaluator $conditions,
        private readonly CustomFieldsDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $config
     * @param  array<string, mixed>  $rules  visibility_rule / required_rule as given
     * @return array<string, string> message by field path of the request
     */
    public function validate(CustomFieldEntity $entity, CustomFieldType $type, string $key, array $config, array $rules = []): array
    {
        $errors = match ($type) {
            CustomFieldType::Select, CustomFieldType::Multiselect => $this->options($config),
            CustomFieldType::Number => $this->number($config),
            CustomFieldType::Text => $this->text($config),
            CustomFieldType::Formula => $this->formula($entity, $key, $config),
            CustomFieldType::EntityReference => in_array($config['target_entity'] ?? null, ReferenceResolver::targets(), true) ? [] : ['config.target_entity' => $this->dictionary->error('invalid_reference_target')],
            CustomFieldType::Date, CustomFieldType::Boolean => [],
        };

        $known = $this->existing($entity)->pluck('key')->push($key)->all();

        foreach (['visibility_rule', 'required_rule'] as $ruleName) {
            if (! isset($rules[$ruleName]) || ! is_array($rules[$ruleName])) {
                continue;
            }

            $fields = [];
            $problems = $this->conditions->problems($rules[$ruleName], $fields);

            foreach ($fields as $field) {
                if (! $this->isReadable($entity, $field, $known)) {
                    $problems[] = 'field';
                }
            }

            if ($problems !== []) {
                $errors[$ruleName] = $this->dictionary->error('invalid_rule');
            }
        }

        return $errors;
    }

    /**
     * @param  array<string, mixed>  $config
     * @return array<string, string>
     */
    private function options(array $config): array
    {
        $options = $config['options'] ?? null;

        if (! is_array($options) || $options === []) {
            return ['config.options' => $this->dictionary->error('options_required')];
        }

        $seen = [];

        foreach ($options as $option) {
            $value = is_array($option) ? ($option['value'] ?? null) : null;

            if (! is_scalar($value) || trim((string) $value) === '' || mb_strlen((string) $value) > 100 || isset($seen[(string) $value])) {
                return ['config.options' => $this->dictionary->error('options_invalid')];
            }

            $seen[(string) $value] = true;
        }

        return [];
    }

    /**
     * @param  array<string, mixed>  $config
     * @return array<string, string>
     */
    private function number(array $config): array
    {
        $precision = $config['precision'] ?? 0;

        if (! is_numeric($precision) || (int) $precision < 0 || (int) $precision > 6) {
            return ['config.precision' => $this->dictionary->error('precision_invalid')];
        }

        if (isset($config['min'], $config['max']) && is_numeric($config['min']) && is_numeric($config['max']) && (float) $config['min'] > (float) $config['max']) {
            return ['config.max' => $this->dictionary->error('range_invalid')];
        }

        return [];
    }

    /**
     * @param  array<string, mixed>  $config
     * @return array<string, string>
     */
    private function text(array $config): array
    {
        $pattern = $config['pattern'] ?? null;

        if (is_string($pattern) && $pattern !== '' && (strlen($pattern) > 200 || @preg_match('~'.str_replace('~', '\~', $pattern).'~u', '') === false)) {
            return ['config.pattern' => $this->dictionary->error('pattern_invalid')];
        }

        return [];
    }

    /**
     * @param  array<string, mixed>  $config
     * @return array<string, string>
     */
    private function formula(CustomFieldEntity $entity, string $key, array $config): array
    {
        $expression = (string) ($config['expression'] ?? '');

        try {
            $variables = $this->formulas->variables($expression);
        } catch (FormulaException $exception) {
            return ['config.expression' => $this->dictionary->error('formula_'.$exception->getMessage())];
        }

        $existing = $this->existing($entity);
        $known = $existing->pluck('key')->all();

        foreach ($variables as $variable) {
            $custom = str_starts_with($variable, 'custom.') ? substr($variable, 7) : $variable;

            if ($custom === $key) {
                return ['config.expression' => $this->dictionary->error('formula_self_reference')];
            }

            if (! in_array($variable, $entity->standardFields(), true) && ! in_array($custom, $known, true)) {
                return ['config.expression' => $this->dictionary->error('formula_unknown_variable', ['name' => $variable])];
            }
        }

        if ($this->hasCycle($existing, $key, $variables)) {
            return ['config.expression' => $this->dictionary->error('formula_cycle')];
        }

        return [];
    }

    /**
     * @param  Collection<int, CustomFieldDefinition>  $existing
     * @param  list<string>  $variables
     */
    private function hasCycle(Collection $existing, string $key, array $variables): bool
    {
        $graph = [];

        foreach ($existing as $definition) {
            if ($definition->fieldType() === CustomFieldType::Formula && $definition->key !== $key) {
                try {
                    $graph[$definition->key] = array_map(static fn (string $name): string => str_starts_with($name, 'custom.') ? substr($name, 7) : $name, $this->formulas->variables((string) $definition->setting('expression', '')));
                } catch (FormulaException) {
                    $graph[$definition->key] = [];
                }
            }
        }

        $graph[$key] = array_map(static fn (string $name): string => str_starts_with($name, 'custom.') ? substr($name, 7) : $name, $variables);
        $visiting = [];
        $visit = function (string $node) use (&$visit, &$visiting, $graph): bool {
            if (isset($visiting[$node])) {
                return true;
            }

            $visiting[$node] = true;

            foreach ($graph[$node] ?? [] as $next) {
                if (isset($graph[$next]) && $visit($next)) {
                    return true;
                }
            }

            unset($visiting[$node]);

            return false;
        };

        return $visit($key);
    }

    /**
     * @param  list<string>  $known
     */
    private function isReadable(CustomFieldEntity $entity, string $field, array $known): bool
    {
        if (str_starts_with($field, 'custom.')) {
            return in_array(substr($field, 7), $known, true);
        }

        return in_array($field, $entity->standardFields(), true);
    }

    /**
     * @return Collection<int, CustomFieldDefinition>
     */
    private function existing(CustomFieldEntity $entity): Collection
    {
        return CustomFieldDefinition::withTrashed()->where('entity_type', $entity->value)->get();
    }
}
