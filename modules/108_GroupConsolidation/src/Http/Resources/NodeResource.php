<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\GroupConsolidation\Models\ConsSubsidiaryNode;

/**
 * @mixin ConsSubsidiaryNode
 */
final class NodeResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $package = $this->relationLoaded('package') ? $this->package : null;

        return [
            'id' => (string) $this->id,
            'perimeter_id' => (string) $this->perimeter_id,
            'parent_node_id' => $this->parent_node_id !== null ? (string) $this->parent_node_id : null,
            'code' => $this->code,
            'name' => $this->name,
            'company_tenant_id' => $this->company_tenant_id !== null ? (string) $this->company_tenant_id : null,
            'is_external' => (bool) $this->is_external,
            'country' => $this->country,
            'functional_currency' => $this->functional_currency,
            'direct_ownership_pct' => (string) $this->direct_ownership_pct,
            'effective_ownership_pct' => (string) $this->effective_ownership_pct,
            'nci_pct' => (string) $this->nci_pct,
            'consolidation_method' => $this->consolidation_method->value,
            'acquisition_date' => $this->acquisition_date?->toDateString(),
            'acquisition_cost' => (string) $this->acquisition_cost,
            'net_equity_at_acquisition' => (string) $this->net_equity_at_acquisition,
            'fair_value_stepup' => (string) $this->fair_value_stepup,
            'goodwill_policy' => $this->goodwill_policy->value,
            'goodwill_amortization_years' => $this->goodwill_amortization_years,
            'tax_rate_pct' => (string) $this->tax_rate_pct,
            'has_package' => $package !== null,
            'package_source' => $package?->source->value,
            'package_balanced' => $package?->is_balanced,
            'children' => $this->whenLoaded('children', fn () => self::collection($this->children)->resolve($request)),
        ];
    }
}
