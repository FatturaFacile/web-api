<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CustomFields\Application\Services\CustomFieldRuleBuilder;
use Modules\CustomFields\Application\Services\CustomFieldsDictionary;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\CustomFields\Http\Requests\Concerns\TranslatesCustomFieldsValidation;

/**
 * Sets the custom field values of one record of any entity (customer, product, quote, invoice, delivery note); the entity is in the route.
 */
final class SaveRecordCustomFieldsRequest extends FormRequest
{
    use TranslatesCustomFieldsValidation;

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        $entity = CustomFieldEntity::tryFrom((string) $this->route('entity'));

        if ($entity === null) {
            return ['custom_fields' => ['required', 'array']];
        }

        $class = $entity->modelClass();
        $record = $class::query()->find((string) $this->route('id'));
        $rules = app(CustomFieldRuleBuilder::class)->rules($entity, $this->all(), (array) ($record?->getAttribute('custom_fields') ?? []), $record !== null);
        $rules['custom_fields'] = ['required', ...array_filter($rules['custom_fields'], static fn (mixed $rule): bool => $rule !== 'sometimes')];

        return $rules;
    }

    /**
     * @return array<string, string>
     */
    public function attributes(): array
    {
        $entity = CustomFieldEntity::tryFrom((string) $this->route('entity'));

        return ($entity === null ? [] : app(CustomFieldRuleBuilder::class)->attributes($entity)) + app(CustomFieldsDictionary::class)->prefixed('CUSTOM_FIELDS.FIELD.');
    }
}
