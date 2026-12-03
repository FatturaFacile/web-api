<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\PrintDesigner\Models\TemplateDataBindingField;

/**
 * @mixin TemplateDataBindingField
 */
final class BindingFieldResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'field_path' => $this->field_path,
            'path' => $this->path(),
            'category' => $this->category,
            'translation_key' => $this->translation_key,
            'data_type' => $this->data_type->value,
            'is_system' => $this->is_system,
            'calculation_formula' => $this->calculation_formula,
            'conditional_visibility_expression' => $this->conditional_visibility_expression,
            'localized_format_rule' => $this->localized_format_rule,
        ];
    }
}
