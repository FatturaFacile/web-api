<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Closure;
use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Illuminate\Validation\Validator;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Application\Services\DefinitionConfigValidator;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Domain\Enums\CustomFieldType;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;
use Modules\CustomFields\Models\CustomFieldDefinition;

/**
 * Create (POST) or update (PUT) of a custom field definition. The entity, the key and the type are fixed at creation: stored values depend on them.
 */
final class SaveCustomFieldDefinitionRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $creating = $this->isMethod('POST');

        return [
            'entity_type' => [$creating ? 'required' : 'sometimes', Rule::in(CustomFieldEntity::values())],
            'key' => [$creating ? 'required' : 'sometimes', 'string', 'regex:/^[a-z][a-z0-9_]{0,62}$/', function (string $attribute, mixed $value, Closure $fail) use ($creating): void {
                if (! $creating) {
                    return;
                }

                $entity = CustomFieldEntity::tryFrom((string) $this->input('entity_type'));
                $reserved = $entity !== null && (in_array($value, [...$entity->standardFields(), 'custom'], true)
                    || CustomFieldDefinition::withTrashed()->where('entity_type', $entity->value)->where('key', $value)->exists());

                if ($reserved) {
                    $fail(app(CustomFieldsDictionary::class)->error('key_taken'));
                }
            }],
            'label' => ['required', 'string', 'max:160'],
            'type' => [$creating ? 'required' : 'sometimes', Rule::in(CustomFieldType::values())],
            'config' => ['nullable', 'array'],
            'default_value' => ['nullable'],
            'is_required' => ['sometimes', 'boolean'],
            'required_rule' => ['nullable', 'array'],
            'visibility_rule' => ['nullable', 'array'],
            'tab_key' => ['nullable', 'string', 'max:64'],
            'section_key' => ['nullable', 'string', 'max:64'],
            'position' => ['sometimes', 'integer', 'min:0'],
            'grid_span' => ['sometimes', 'integer', 'between:1,12'],
            'is_active' => ['sometimes', 'boolean'],
            'show_in_grid' => ['sometimes', 'boolean'],
        ];
    }

    public function after(): array
    {
        return [function (Validator $validator): void {
            if ($validator->errors()->isNotEmpty()) {
                return;
            }

            $routeId = $this->route('id');
            $existing = is_string($routeId) ? CustomFieldDefinition::query()->find($routeId) : null;
            $entity = CustomFieldEntity::tryFrom((string) ($existing->entity_type ?? $this->input('entity_type')));
            $type = CustomFieldType::tryFrom((string) ($existing->type ?? $this->input('type')));

            if ($entity === null || $type === null) {
                return;
            }

            $config = (array) ($this->input('config') ?? $existing->config ?? []);
            $errors = app(DefinitionConfigValidator::class)->validate($entity, $type, (string) ($existing->key ?? $this->input('key')), $config, [
                'visibility_rule' => $this->input('visibility_rule'),
                'required_rule' => $this->input('required_rule'),
            ]);

            foreach ($errors as $field => $message) {
                $validator->errors()->add($field, $message);
            }
        }];
    }
}
