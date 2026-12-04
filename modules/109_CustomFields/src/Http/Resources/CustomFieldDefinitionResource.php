<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CustomFields\Models\CustomFieldDefinition;

/**
 * @mixin CustomFieldDefinition
 */
final class CustomFieldDefinitionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'entity_type' => $this->entity_type,
            'key' => $this->key,
            'label' => $this->label,
            'type' => $this->type,
            'config' => (object) ($this->config ?? []),
            'default_value' => $this->default_value,
            'is_required' => $this->is_required,
            'required_rule' => $this->required_rule,
            'visibility_rule' => $this->visibility_rule,
            'tab_key' => $this->tab_key,
            'section_key' => $this->section_key,
            'position' => $this->position,
            'grid_span' => $this->grid_span,
            'is_active' => $this->is_active,
            'show_in_grid' => $this->show_in_grid,
            'archived_at' => $this->deleted_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
