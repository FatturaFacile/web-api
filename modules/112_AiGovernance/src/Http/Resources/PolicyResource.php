<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AiGovernance\Models\TenantAiPolicy;

/**
 * @mixin TenantAiPolicy
 */
final class PolicyResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'is_ai_enabled' => $this->is_ai_enabled,
            'default_redaction_mode' => $this->default_redaction_mode->value,
            'vault_ttl_seconds' => $this->vault_ttl_seconds,
            'require_hitl_for_accounting' => $this->require_hitl_for_accounting,
            'require_hitl_for_tax' => $this->require_hitl_for_tax,
            'require_hitl_for_hr' => $this->require_hitl_for_hr,
            'zero_data_retention_enforced' => $this->zero_data_retention_enforced,
            'allowed_regions' => $this->allowedRegionList(),
            'pii_entity_rules' => $this->pii_entity_rules,
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
