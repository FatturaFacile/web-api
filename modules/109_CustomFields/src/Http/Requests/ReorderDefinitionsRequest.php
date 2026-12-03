<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;

/**
 * New order of the custom fields of an entity, optionally moving a field to another tab or section.
 */
final class ReorderDefinitionsRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'entity_type' => ['required', Rule::in(CustomFieldEntity::values())],
            'items' => ['required', 'array', 'max:500'],
            'items.*.id' => ['required', 'uuid'],
            'items.*.position' => ['sometimes', 'integer', 'min:0'],
            'items.*.tab_key' => ['sometimes', 'nullable', 'string', 'max:64'],
            'items.*.section_key' => ['sometimes', 'nullable', 'string', 'max:64'],
        ];
    }
}
