<?php

declare(strict_types=1);

namespace Modules\Sustainability\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Sustainability\Models\EsgActivityRecord;
use Modules\Sustainability\Support\GhgCategory;

/**
 * A carbon emission entry with its audit trail: the frozen factor, the formula, the source document and the verification.
 *
 * @mixin EsgActivityRecord
 */
final class EmissionEntryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $metadata = $this->audit_trail_metadata ?? [];
        $factor = $this->relationLoaded('emissionFactor') ? $this->emissionFactor : null;

        return [
            'id' => $this->id,
            'reporting_period_id' => $this->reporting_period_id,
            'scope' => $this->scope,
            'scope_code' => GhgCategory::scopeCodeOf($this->scope),
            'category' => $this->category,
            'ghg_category' => GhgCategory::codeOf($this->category),
            'calculation_method' => $this->calculation_method,
            'origin' => $this->origin,
            'activity_type' => $this->activity_type,
            'activity_date' => $this->activity_date->toDateString(),
            'activity_quantity' => $this->quantity,
            'activity_unit' => $this->unit,
            'source_document_type' => $this->source_type,
            'source_document_id' => $this->source_id,
            'source_document_number' => $this->source_document_number,
            'source_document_date' => $this->source_document_date?->toDateString(),
            'emission_factor_id' => $this->emission_factor_id,
            'applied_factor_value' => $this->factor_kg_co2e_per_unit,
            'factor_code' => $this->factor_code,
            'factor_version' => $this->factor_version,
            'factor_source' => $this->factor_source,
            'factor' => $factor === null ? null : [
                'source_database' => $factor->source_database,
                'region' => $factor->region,
                'source_year' => $factor->source_year,
                'source_reference_url' => $factor->source_reference_url,
                'market_based_kg_co2e_per_unit' => $factor->market_based_kg_co2e_per_unit,
            ],
            'co2e_kg' => $this->co2e_kg,
            'market_based_co2e_kg' => $this->market_based_co2e_kg,
            'formula' => $metadata['formula']['expression'] ?? null,
            'data_quality' => $this->data_quality,
            'site' => $this->site,
            'reference' => $this->reference,
            'notes' => $this->notes,
            'is_verified' => $this->is_verified,
            'verified_by' => $this->verified_by,
            'verified_at' => $this->verified_at?->toIso8601String(),
            'audit_trail_metadata' => $metadata,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
