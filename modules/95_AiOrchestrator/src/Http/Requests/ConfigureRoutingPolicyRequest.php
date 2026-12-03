<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Http\Requests;

use Illuminate\Foundation\Http\FormRequest;
use Illuminate\Validation\Rule;
use Modules\AiOrchestrator\Application\Commands\ConfigureTenantAiRoutingPolicyCommand;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;

/**
 * Routing of one task capability. The module access rule (config/permissions.php, ai_orchestrator write) decides who may call it; the
 * domain rules (residency, keys, endpoint) are checked by ConfigureTenantAiRoutingPolicyValidator.
 */
final class ConfigureRoutingPolicyRequest extends FormRequest
{
    public function authorize(): bool
    {
        return true;
    }

    /**
     * @return array<string, mixed>
     */
    public function rules(): array
    {
        return [
            'primary_provider' => ['required', Rule::in(AiProvider::values())],
            'model_identifier' => ['required', 'string', 'max:160'],
            'fallback_provider' => ['nullable', Rule::in(AiProvider::values())],
            'fallback_model_identifier' => ['nullable', 'string', 'max:160'],
            'endpoint_base_url' => ['nullable', 'string', 'max:500'],
            'api_key' => ['nullable', 'string', 'max:500'],
            'remove_api_key' => ['sometimes', 'boolean'],
            'fallback_endpoint_base_url' => ['nullable', 'string', 'max:500'],
            'fallback_api_key' => ['nullable', 'string', 'max:500'],
            'remove_fallback_api_key' => ['sometimes', 'boolean'],
            'data_residency_mode' => ['required', Rule::in(DataResidencyMode::values())],
            'enable_pii_scrubbing_before_cloud_call' => ['sometimes', 'boolean'],
            'is_active' => ['sometimes', 'boolean'],
        ];
    }

    public function toCommand(string $tenantId, ?string $userId, TaskCapability $capability): ConfigureTenantAiRoutingPolicyCommand
    {
        return new ConfigureTenantAiRoutingPolicyCommand(
            tenantId: $tenantId,
            userId: $userId,
            capability: $capability,
            primaryProvider: AiProvider::from((string) $this->input('primary_provider')),
            modelIdentifier: (string) $this->input('model_identifier'),
            fallbackProvider: $this->filled('fallback_provider') ? AiProvider::from((string) $this->input('fallback_provider')) : null,
            fallbackModelIdentifier: $this->filled('fallback_model_identifier') ? (string) $this->input('fallback_model_identifier') : null,
            endpointBaseUrl: $this->filled('endpoint_base_url') ? (string) $this->input('endpoint_base_url') : null,
            apiKey: $this->filled('api_key') ? (string) $this->input('api_key') : null,
            removeApiKey: $this->boolean('remove_api_key'),
            fallbackEndpointBaseUrl: $this->filled('fallback_endpoint_base_url') ? (string) $this->input('fallback_endpoint_base_url') : null,
            fallbackApiKey: $this->filled('fallback_api_key') ? (string) $this->input('fallback_api_key') : null,
            removeFallbackApiKey: $this->boolean('remove_fallback_api_key'),
            dataResidencyMode: DataResidencyMode::from((string) $this->input('data_residency_mode')),
            enablePiiScrubbingBeforeCloudCall: $this->boolean('enable_pii_scrubbing_before_cloud_call', true),
            isActive: $this->boolean('is_active', true),
        );
    }
}
