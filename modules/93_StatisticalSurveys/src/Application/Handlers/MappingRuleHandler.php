<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Handlers;

use App\Services\Tenancy\TenantContext;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\Exceptions\StatisticalSurveysException;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Domain\ValueObjects\FieldDefinition;
use Modules\StatisticalSurveys\Models\MappingRule;

/**
 * Customises the mapping rules of the company. A rule must target a mapped (not derived) field of the survey; the system defaults are read-only and are
 * overridden by creating a company rule for the same field.
 */
final class MappingRuleHandler
{
    public function __construct(private readonly SurveyCatalog $catalog, private readonly TenantContext $tenant) {}

    /**
     * @param  array<string, mixed>  $data
     */
    public function create(array $data, ?string $userId): MappingRule
    {
        $data['section_code'] = $this->assertTargetsMappedField($data)->section;

        if (MappingRule::query()->where('tenant_id', $this->tenant->getTenantId())->where('survey_code', $data['survey_code'])->where('field_code', $data['field_code'])->exists()) {
            throw StatisticalSurveysException::because('rule_exists', ['field' => $data['field_code']], 409);
        }

        return MappingRule::query()->create($data + ['tenant_id' => $this->tenant->getTenantId(), 'is_system_default' => false, 'created_by' => $userId]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function update(string $id, array $data, ?string $userId): MappingRule
    {
        $rule = $this->own($id);
        $data['section_code'] = $this->assertTargetsMappedField(array_merge($rule->only(['survey_code', 'field_code', 'authority']), array_map(static fn (mixed $v): mixed => $v instanceof \BackedEnum ? $v->value : $v, $data)))->section;
        $rule->fill($data + ['updated_by' => $userId])->save();

        return $rule->refresh();
    }

    public function delete(string $id): void
    {
        $this->own($id)->delete();
    }

    private function own(string $id): MappingRule
    {
        $rule = MappingRule::query()->find($id) ?? throw StatisticalSurveysException::because('rule_not_found', [], 404);

        if ($rule->is_system_default || $rule->tenant_id === null) {
            throw StatisticalSurveysException::because('rule_read_only', [], 403);
        }

        return $rule;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertTargetsMappedField(array $data): FieldDefinition
    {
        $survey = SurveyCode::from((string) ($data['survey_code'] instanceof \BackedEnum ? $data['survey_code']->value : $data['survey_code']));
        $authority = $data['authority'] instanceof \BackedEnum ? $data['authority']->value : (string) $data['authority'];

        if ($survey->authority()->value !== $authority) {
            throw StatisticalSurveysException::because('survey_authority_mismatch', ['survey' => $survey->value]);
        }

        $field = $this->catalog->field($survey, (string) $data['field_code']);

        if ($field === null || $field->isDerived()) {
            throw StatisticalSurveysException::because('field_not_mappable', ['field' => $data['field_code']]);
        }

        return $field;
    }
}
