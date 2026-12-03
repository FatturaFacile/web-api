<?php

declare(strict_types=1);

namespace Modules\CustomFields\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Enums\CustomFieldType;

/**
 * Definition of one custom field of an entity (customer, product, quote, invoice, delivery note) of the company. Archiving (soft delete) hides the field
 * but keeps its stored values, and its key stays reserved.
 *
 * @property string $entity_type
 * @property string $key
 * @property string $label
 * @property string $type
 * @property array<string, mixed>|null $config
 * @property mixed $default_value
 * @property bool $is_required
 * @property array<string, mixed>|null $required_rule
 * @property array<string, mixed>|null $visibility_rule
 * @property string|null $tab_key
 * @property string|null $section_key
 * @property int $position
 * @property int $grid_span
 * @property bool $is_active
 * @property bool $show_in_grid
 */
final class CustomFieldDefinition extends BaseEnterpriseModel
{
    protected $table = 'custom_field_definitions';

    protected function casts(): array
    {
        return [
            'config' => 'array',
            'default_value' => 'array',
            'required_rule' => 'array',
            'visibility_rule' => 'array',
            'is_required' => 'boolean',
            'is_active' => 'boolean',
            'show_in_grid' => 'boolean',
            'position' => 'integer',
            'grid_span' => 'integer',
        ];
    }

    public function fieldType(): CustomFieldType
    {
        return CustomFieldType::from($this->type);
    }

    public function entity(): CustomFieldEntity
    {
        return CustomFieldEntity::from($this->entity_type);
    }

    /**
     * @return mixed value of a config entry
     */
    public function setting(string $name, mixed $default = null): mixed
    {
        return ($this->config ?? [])[$name] ?? $default;
    }

    /**
     * @return list<string> allowed values of a select / multiselect field
     */
    public function optionValues(): array
    {
        return array_values(array_map(
            static fn (mixed $option): string => (string) (is_array($option) ? ($option['value'] ?? '') : $option),
            (array) $this->setting('options', []),
        ));
    }
}
