<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use Illuminate\Database\Eloquent\Model;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Enums\CustomFieldType;

/**
 * Serialises the custom fields of a record for the API resources: the stored values (formulas included) and the resolved display values (labels of the
 * referenced records, the option labels of selects), so a client renders a record without further lookups.
 */
final class CustomFieldPresenter
{
    public function __construct(
        private readonly CustomFieldCatalog $catalog,
        private readonly ReferenceResolver $references,
    ) {}

    /**
     * @return array{custom_fields: array<string, mixed>, custom_fields_display: array<string, mixed>}
     */
    public function present(CustomFieldEntity $entity, Model $record): array
    {
        $raw = $record->getAttribute('custom_fields');
        $values = is_array($raw) ? $raw : [];
        $definitions = $this->catalog->definitions($entity);
        $display = [];
        $wanted = [];

        foreach ($definitions as $definition) {
            $value = $values[$definition->key] ?? null;

            if ($value === null) {
                continue;
            }

            match ($definition->fieldType()) {
                CustomFieldType::EntityReference => $wanted[(string) $definition->setting('target_entity', '')][] = (string) $value,
                CustomFieldType::Select, CustomFieldType::Multiselect => $display[$definition->key] = $this->optionLabels($definition->setting('options', []), $value),
                CustomFieldType::Formula => $display[$definition->key] = $value,
                default => null,
            };
        }

        $labels = [];

        foreach ($wanted as $target => $ids) {
            if (in_array($target, ReferenceResolver::targets(), true)) {
                $labels[$target] = $this->references->labels($target, array_values(array_unique($ids)));
            }
        }

        foreach ($definitions as $definition) {
            if ($definition->fieldType() === CustomFieldType::EntityReference && isset($values[$definition->key])) {
                $display[$definition->key] = $labels[(string) $definition->setting('target_entity', '')][(string) $values[$definition->key]] ?? null;
            }
        }

        return ['custom_fields' => $values === [] ? (object) [] : $values, 'custom_fields_display' => $display === [] ? (object) [] : $display];
    }

    /**
     * @param  array<int, mixed>  $options
     * @return string|list<string>
     */
    private function optionLabels(array $options, mixed $value): string|array
    {
        $labels = [];

        foreach ($options as $option) {
            if (is_array($option) && isset($option['value'])) {
                $labels[(string) $option['value']] = (string) ($option['label'] ?? $option['value']);
            }
        }

        if (is_array($value)) {
            return array_values(array_map(static fn (mixed $item): string => $labels[(string) $item] ?? (string) $item, $value));
        }

        return $labels[(string) $value] ?? (string) $value;
    }
}
