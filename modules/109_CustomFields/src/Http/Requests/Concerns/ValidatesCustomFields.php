<?php

declare(strict_types=1);

namespace Modules\CustomFields\Http\Requests\Concerns;

use Illuminate\Foundation\Http\FormRequest;
use Modules\CustomFields\Application\Services\CustomFieldRuleBuilder;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;

/**
 * Add to a Store / Update FormRequest of an entity with custom fields: `...$this->customFieldRules(CustomFieldEntity::Customer)` inside rules() validates the
 * `custom_fields` payload against the active definitions of the company, and customFieldAttributes() names each field by its label in the messages.
 * When the route carries the id of the record (an update), its stored custom values join the context of the conditional rules and a payload without
 * `custom_fields` is left alone.
 *
 * @mixin FormRequest
 */
trait ValidatesCustomFields
{
    /**
     * @return array<string, mixed>
     */
    protected function customFieldRules(CustomFieldEntity $entity): array
    {
        $id = $this->route('id');
        $stored = [];

        if (is_string($id) && $id !== '') {
            $class = $entity->modelClass();
            $record = $class::query()->find($id);
            $stored = $record === null ? [] : (array) $record->getAttribute('custom_fields');
        }

        return app(CustomFieldRuleBuilder::class)->rules($entity, $this->all(), $stored, is_string($id) && $id !== '');
    }

    /**
     * @return array<string, string>
     */
    protected function customFieldAttributes(CustomFieldEntity $entity): array
    {
        return app(CustomFieldRuleBuilder::class)->attributes($entity);
    }
}
