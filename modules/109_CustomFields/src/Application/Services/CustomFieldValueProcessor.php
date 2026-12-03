<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use Illuminate\Database\Eloquent\Model;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Enums\CustomFieldType;
use Modules\CustomFields\Domain\Formula\FormulaEvaluator;
use Modules\CustomFields\Domain\Formula\FormulaException;
use Modules\CustomFields\Models\CustomFieldDefinition;

/**
 * Turns the custom_fields payload of an entity into the stored shape: unknown and computed keys are dropped, scalars are cast to the type of the field,
 * defaults fill the missing values of a new record and the formula fields are evaluated server side from the standard fields and the other custom fields.
 */
final class CustomFieldValueProcessor
{
    public function __construct(
        private readonly CustomFieldCatalog $catalog,
        private readonly FormulaEvaluator $formulas,
    ) {}

    /**
     * Stored value of a record about to be saved.
     *
     * @return array<string, mixed>|null null when the entity has no custom field and no stored value
     */
    public function forModel(CustomFieldEntity $entity, Model $model): ?array
    {
        $raw = $model->getAttribute('custom_fields');
        $values = is_array($raw) ? $raw : [];

        if ($model->exists && $model->isDirty('custom_fields')) {
            // An update names only the values it changes: the others keep their stored value, and an empty value clears the field.
            $original = $model->getOriginal('custom_fields');
            $merged = is_array($original) ? $original : [];

            foreach ($values as $key => $value) {
                if ($value === null || $value === '' || $value === []) {
                    unset($merged[$key]);
                } else {
                    $merged[$key] = $value;
                }
            }

            $values = $merged;
        }

        $definitions = $this->catalog->definitions($entity);

        if ($definitions->isEmpty()) {
            return $values === [] ? null : $values;
        }

        $standard = [];

        foreach ($entity->standardFields() as $column) {
            $standard[$column] = $model->getAttribute($column);
        }

        return $this->finalize($entity, $standard, $values, ! $model->exists) ?: null;
    }

    /**
     * @param  array<string, mixed>  $standard  standard fields of the entity (formulas and rules read them)
     * @param  array<string, mixed>  $values  custom values as given
     * @return array<string, mixed>
     */
    public function finalize(CustomFieldEntity $entity, array $standard, array $values, bool $creating): array
    {
        $definitions = $this->catalog->definitions($entity);
        $known = $definitions->pluck('key')->all();
        // Values of archived fields are kept untouched; only the active fields are normalised.
        $kept = array_diff_key($values, array_flip($known));
        $clean = $this->normalise($entity, $values);

        if ($creating) {
            foreach ($definitions as $definition) {
                if (! $definition->fieldType()->isComputed() && ! array_key_exists($definition->key, $clean) && $definition->default_value !== null && $definition->default_value !== []) {
                    $clean[$definition->key] = $this->cast($definition, $definition->default_value);
                }
            }
        }

        $formulaFields = $definitions->filter(static fn (CustomFieldDefinition $definition): bool => $definition->fieldType() === CustomFieldType::Formula);

        // Formulas may read each other: evaluate in passes until no value changes (a cycle is rejected when the definition is saved).
        for ($pass = 0; $pass <= $formulaFields->count(); $pass++) {
            $changed = false;

            foreach ($formulaFields as $definition) {
                $value = $this->evaluate($definition, $this->context($standard, $clean));

                if (($clean[$definition->key] ?? null) !== $value) {
                    $changed = true;
                }

                if ($value === null) {
                    unset($clean[$definition->key]);
                } else {
                    $clean[$definition->key] = $value;
                }
            }

            if (! $changed) {
                break;
            }
        }

        return $kept + $clean;
    }

    /**
     * @param  array<string, mixed>  $values
     * @return array<string, mixed>
     */
    public function normalise(CustomFieldEntity $entity, array $values): array
    {
        $clean = [];

        foreach ($this->catalog->definitions($entity) as $definition) {
            if ($definition->fieldType()->isComputed() || ! array_key_exists($definition->key, $values)) {
                continue;
            }

            $value = $this->cast($definition, $values[$definition->key]);

            if ($value !== null) {
                $clean[$definition->key] = $value;
            }
        }

        return $clean;
    }

    /**
     * @param  array<string, mixed>  $standard
     * @param  array<string, mixed>  $custom
     * @return array<string, mixed>
     */
    public function context(array $standard, array $custom): array
    {
        return $standard + $custom + ['custom' => $custom];
    }

    /**
     * @param  array<string, mixed>  $context
     */
    public function evaluate(CustomFieldDefinition $definition, array $context): int|float|string|bool|null
    {
        $expression = (string) $definition->setting('expression', '');

        try {
            $result = $this->formulas->evaluate($expression, $context);
        } catch (FormulaException) {
            return null;
        }

        $precision = $definition->setting('precision');

        return is_numeric($result) && $precision !== null && ! is_string($result) ? round((float) $result, (int) $precision) : $result;
    }

    public function cast(CustomFieldDefinition $definition, mixed $value): mixed
    {
        if ($value === null || $value === '' || $value === []) {
            return null;
        }

        return match ($definition->fieldType()) {
            CustomFieldType::Number => $this->castNumber($definition, $value),
            CustomFieldType::Boolean => filter_var($value, FILTER_VALIDATE_BOOLEAN, FILTER_NULL_ON_FAILURE),
            CustomFieldType::Multiselect => is_array($value) ? array_values(array_unique(array_map(static fn (mixed $item): string => (string) $item, $value))) : [(string) $value],
            CustomFieldType::Formula => null,
            default => is_scalar($value) ? (string) $value : null,
        };
    }

    private function castNumber(CustomFieldDefinition $definition, mixed $value): int|float|null
    {
        if (! is_numeric($value)) {
            return null;
        }

        $precision = (int) $definition->setting('precision', 0);

        return $precision === 0 ? (int) round((float) $value) : round((float) $value, $precision);
    }
}
