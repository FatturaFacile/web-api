<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Validator;
use Modules\CustomFields\Application\Services\CustomFieldCatalog;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;

/**
 * Tabs, collapsible sections and field order of the custom fields form of an entity (the entity is in the route).
 */
final class SaveCustomFormLayoutRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'layout' => ['required', 'array'],
            'layout.tabs' => ['required', 'array', 'min:1', 'max:20'],
            'layout.tabs.*.key' => ['required', 'string', 'regex:/^[a-z][a-z0-9_]{0,62}$/', 'distinct'],
            'layout.tabs.*.label' => ['required', 'string', 'max:120'],
            'layout.tabs.*.sections' => ['required', 'array', 'max:30'],
            'layout.tabs.*.sections.*.key' => ['required', 'string', 'regex:/^[a-z][a-z0-9_]{0,62}$/'],
            'layout.tabs.*.sections.*.label' => ['nullable', 'string', 'max:120'],
            'layout.tabs.*.sections.*.collapsible' => ['sometimes', 'boolean'],
            'layout.tabs.*.sections.*.collapsed' => ['sometimes', 'boolean'],
            'layout.tabs.*.sections.*.columns' => ['sometimes', 'integer', 'between:1,4'],
            'layout.tabs.*.sections.*.fields' => ['present', 'array'],
            'layout.tabs.*.sections.*.fields.*' => ['string', 'distinct:strict'],
        ];
    }

    public function after(): array
    {
        return [function (Validator $validator): void {
            $entity = CustomFieldEntity::tryFrom((string) $this->route('entity'));

            if ($entity === null || $validator->errors()->isNotEmpty()) {
                return;
            }

            $known = app(CustomFieldCatalog::class)->definitions($entity)->pluck('key')->all();

            foreach ((array) $this->input('layout.tabs') as $tab) {
                foreach ((array) ($tab['sections'] ?? []) as $section) {
                    foreach ((array) ($section['fields'] ?? []) as $field) {
                        if (! in_array($field, $known, true)) {
                            $validator->errors()->add('layout.tabs', app(CustomFieldsDictionary::class)->error('layout_unknown_field', ['key' => (string) $field]));
                        }
                    }
                }
            }
        }];
    }
}
