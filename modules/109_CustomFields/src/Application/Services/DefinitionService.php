<?php

declare(strict_types=1);

namespace Modules\CustomFields\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Models\CustomFieldDefinition;
use Modules\CustomFields\Models\CustomFormLayout;

/**
 * Create, update, archive, restore and reorder of the custom field definitions, and the form layout of an entity. A change is effective for the very next
 * request: the catalog is flushed on every write.
 */
final class DefinitionService
{
    private const array COLUMNS = ['label', 'config', 'default_value', 'is_required', 'required_rule', 'visibility_rule', 'tab_key', 'section_key', 'position', 'grid_span', 'is_active', 'show_in_grid'];

    public function __construct(private readonly CustomFieldCatalog $catalog) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data): CustomFieldDefinition
    {
        $entity = CustomFieldEntity::from((string) $data['entity_type']);

        return DB::transaction(function () use ($data, $entity): CustomFieldDefinition {
            $definition = new CustomFieldDefinition;
            $definition->fill([
                ...array_intersect_key($data, array_flip(self::COLUMNS)),
                'entity_type' => $entity->value,
                'key' => (string) $data['key'],
                'type' => (string) $data['type'],
                'config' => $data['config'] ?? [],
                'position' => $data['position'] ?? ((int) CustomFieldDefinition::withTrashed()->where('entity_type', $entity->value)->max('position') + 1),
            ]);
            $definition->save();
            $this->catalog->flush();

            return $definition->refresh();
        });
    }

    /**
     * Entity, key and type are fixed: stored values depend on them.
     *
     * @param  array<string, mixed>  $data
     */
    public function update(CustomFieldDefinition $definition, array $data): CustomFieldDefinition
    {
        $definition->fill(array_intersect_key($data, array_flip(self::COLUMNS)))->save();
        $this->catalog->flush();

        return $definition->refresh();
    }

    public function archive(CustomFieldDefinition $definition): void
    {
        $definition->forceFill(['is_active' => false])->save();
        $definition->delete();
        $this->catalog->flush();
    }

    public function restore(CustomFieldDefinition $definition): CustomFieldDefinition
    {
        $definition->restore();
        $definition->forceFill(['is_active' => true])->save();
        $this->catalog->flush();

        return $definition->refresh();
    }

    /**
     * @param  list<array{id: string, position?: int, tab_key?: string|null, section_key?: string|null}>  $items
     */
    public function reorder(CustomFieldEntity $entity, array $items): void
    {
        DB::transaction(function () use ($entity, $items): void {
            foreach ($items as $index => $item) {
                CustomFieldDefinition::query()->where('entity_type', $entity->value)->whereKey($item['id'])->update([
                    'position' => $item['position'] ?? $index,
                    ...array_intersect_key($item, array_flip(['tab_key', 'section_key'])),
                ]);
            }
        });

        $this->catalog->flush();
    }

    /**
     * The saved layout of the entity, or one generated from the definitions (a single tab and section in the order of the fields).
     *
     * @return array<string, mixed>
     */
    public function layout(CustomFieldEntity $entity): array
    {
        $saved = CustomFormLayout::query()->where('entity_type', $entity->value)->first();
        $definitions = $this->catalog->definitions($entity);

        if ($saved !== null) {
            return $this->withUnplaced((array) $saved->layout, $definitions->pluck('key')->all());
        }

        return ['tabs' => [['key' => 'main', 'label' => 'CUSTOM_FIELDS.UI.default_tab', 'sections' => [[
            'key' => 'general', 'label' => 'CUSTOM_FIELDS.UI.default_section', 'collapsible' => false, 'collapsed' => false, 'columns' => 2, 'fields' => $definitions->pluck('key')->values()->all(),
        ]]]]];
    }

    /**
     * @param  array<string, mixed>  $layout
     */
    public function saveLayout(CustomFieldEntity $entity, array $layout): CustomFormLayout
    {
        $record = CustomFormLayout::query()->where('entity_type', $entity->value)->first() ?? new CustomFormLayout(['entity_type' => $entity->value]);
        $record->fill(['entity_type' => $entity->value, 'layout' => $layout])->save();

        return $record->refresh();
    }

    /**
     * Fields created after the layout was saved are appended to the last section so they never disappear from the form.
     *
     * @param  array<string, mixed>  $layout
     * @param  list<string>  $keys
     * @return array<string, mixed>
     */
    private function withUnplaced(array $layout, array $keys): array
    {
        $placed = [];

        foreach ((array) ($layout['tabs'] ?? []) as $tab) {
            foreach ((array) ($tab['sections'] ?? []) as $section) {
                array_push($placed, ...array_map('strval', (array) ($section['fields'] ?? [])));
            }
        }

        $missing = array_values(array_diff($keys, $placed));

        if ($missing !== [] && $layout['tabs'] !== []) {
            $lastTab = array_key_last($layout['tabs']);
            $lastSection = array_key_last($layout['tabs'][$lastTab]['sections'] ?? []);

            if ($lastSection !== null) {
                $layout['tabs'][$lastTab]['sections'][$lastSection]['fields'] = [...$layout['tabs'][$lastTab]['sections'][$lastSection]['fields'], ...$missing];
            }
        }

        return $layout;
    }
}
