<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\StatisticalSurveys\Models\MappingRule;

/**
 * @mixin MappingRule
 */
final class MappingRuleResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'authority' => $this->authority->value,
            'survey_code' => $this->survey_code->value,
            'section_code' => $this->section_code,
            'field_code' => $this->field_code,
            'source_domain' => $this->source_domain->value,
            'source_filter_criteria' => $this->source_filter_criteria ?? (object) [],
            'aggregation_method' => $this->aggregation_method->value,
            'rounding_rule' => $this->rounding_rule->value,
            'sign_multiplier' => $this->sign_multiplier,
            'is_system_default' => $this->is_system_default,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
