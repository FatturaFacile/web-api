<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\DocumentRequirement;

/**
 * A required supplier document type.
 *
 * @mixin DocumentRequirement
 */
final class DocumentRequirementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'code' => $this->code,
            'name' => $this->name,
            'country' => $this->country,
            'is_mandatory' => $this->is_mandatory,
            'requires_expiry' => $this->requires_expiry,
            'validity_days' => $this->validity_days,
            'alert_days' => $this->alert_days,
            'is_active' => $this->is_active,
            'sort_order' => $this->sort_order,
            'criticality' => $this->criticality,
            'supplier_category_id' => $this->supplier_category_id,
            'legal_reference' => $this->legal_reference,
            'issuing_authority' => $this->issuing_authority,
            'alert_thresholds' => $this->alert_thresholds,
            'alert_steps' => $this->effectiveAlertSteps(),
            'name_key' => $this->name_key,
            'description_key' => $this->description_key,
        ];
    }
}
