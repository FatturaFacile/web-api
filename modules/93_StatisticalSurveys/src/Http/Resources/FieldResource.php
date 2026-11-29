<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\FieldUnit;
use Modules\StatisticalSurveys\Domain\Enums\LineageKind;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Models\FieldValue;

/**
 * One questionnaire cell with its raw, official, overridden and declared value and the mapping rule that produced it.
 *
 * @mixin FieldValue
 */
final class FieldResource extends JsonResource
{
    public function __construct($resource, private readonly ?Authority $authority = null, private readonly ?SurveyCode $survey = null)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $lineage = (array) $this->drilldown_lineage;
        $mapped = isset($lineage['domain']);
        $unit = FieldUnit::tryFrom($this->unit);

        return [
            'id' => $this->id,
            'section_code' => $this->section_code,
            'field_code' => $this->field_code,
            'field_label_key' => $this->field_label_key,
            'unit' => $unit !== null && $this->authority !== null ? $unit->resolve($this->authority) : $this->unit,
            'computed_raw_value' => (float) $this->computed_raw_value,
            'rounded_official_value' => (float) $this->rounded_official_value,
            'manual_override_value' => $this->manual_override_value === null ? null : (float) $this->manual_override_value,
            'effective_value' => $this->effectiveValue(),
            'override_reason' => $this->override_reason,
            'is_overridden' => $this->is_overridden,
            'has_plausibility_flag' => $this->has_plausibility_flag,
            'has_drilldown' => $mapped && ($lineage['kind'] ?? LineageKind::NONE->value) !== LineageKind::NONE->value,
            'mapping' => $mapped ? [
                'id' => $lineage['rule_id'] ?? null,
                'authority' => $this->authority?->value,
                'survey_code' => $this->survey?->value,
                'section_code' => $this->section_code,
                'field_code' => $this->field_code,
                'source_domain' => $lineage['domain'],
                'source_filter_criteria' => $lineage['criteria'] ?? (object) [],
                'aggregation_method' => $lineage['aggregation'] ?? null,
                'rounding_rule' => $lineage['rounding'] ?? null,
                'sign_multiplier' => $lineage['sign'] ?? 1,
                'is_system_default' => ($lineage['rule_origin'] ?? 'catalog') !== 'tenant',
                'created_at' => null,
            ] : null,
        ];
    }
}
