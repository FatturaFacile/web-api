<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AiGovernance\Models\TenantLlmRoutingPolicy;

/**
 * The key of the provider is never returned: only whether one is stored.
 *
 * @mixin TenantLlmRoutingPolicy
 */
final class RoutingPolicyResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'data_sensitivity_class' => $this->data_sensitivity_class->value,
            'feature_module' => $this->feature_module?->value,
            'primary_provider' => $this->primary_provider->value,
            'fallback_provider' => $this->fallback_provider?->value,
            'model_name' => $this->model_name,
            'endpoint_url' => $this->endpoint_url,
            'region_code' => $this->region_code->value,
            'is_sovereign_local' => $this->is_sovereign_local,
            'zero_data_retention' => $this->zero_data_retention,
            'fallback_model_name' => $this->fallback_model_name,
            'fallback_endpoint_url' => $this->fallback_endpoint_url,
            'fallback_region_code' => $this->fallback_region_code?->value,
            'fallback_zero_data_retention' => $this->fallback_zero_data_retention,
            'has_api_key' => ($this->getRawOriginal('encrypted_api_key') ?? '') !== '',
            'max_tokens_per_request' => $this->max_tokens_per_request,
            'temperature_cap' => (float) $this->temperature_cap,
            'is_active' => $this->is_active,
            'is_sovereign' => $this->is_sovereign_local || ($this->zero_data_retention && in_array($this->region_code->value, ['CH', 'EU'], true)),
        ];
    }
}
