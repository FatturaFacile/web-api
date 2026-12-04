<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\AiOrchestrator\Models\TenantAiProviderRouting;

/**
 * A routing policy as the console shows it. The API keys are never returned: only whether one is stored and its last four characters.
 *
 * @mixin TenantAiProviderRouting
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
            'task_capability' => $this->task_capability->value,
            'primary_provider' => $this->primary_provider->value,
            'model_identifier' => $this->model_identifier,
            'endpoint_base_url' => $this->endpoint_base_url,
            'has_api_key' => $this->hasApiKey(),
            'api_key_last4' => $this->apiKeyLastFour(),
            'fallback_provider' => $this->fallback_provider?->value,
            'fallback_model_identifier' => $this->fallback_model_identifier,
            'fallback_endpoint_base_url' => $this->fallback_endpoint_base_url,
            'has_fallback_api_key' => $this->hasFallbackApiKey(),
            'data_residency_mode' => $this->data_residency_mode->value,
            'enable_pii_scrubbing_before_cloud_call' => $this->enable_pii_scrubbing_before_cloud_call,
            'monthly_token_budget_cap_amount' => $this->monthly_token_budget_cap_amount,
            'budget_currency' => $this->budget_currency->value,
            'degrade_to_local_on_budget_exceeded' => $this->degrade_to_local_on_budget_exceeded,
            'is_active' => $this->is_active,
            'updated_at' => $this->updated_at?->toIso8601String(),
        ];
    }
}
