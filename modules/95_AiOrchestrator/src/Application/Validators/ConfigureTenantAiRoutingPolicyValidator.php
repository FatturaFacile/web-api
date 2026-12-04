<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Validators;

use Modules\AiOrchestrator\Application\Commands\ConfigureTenantAiRoutingPolicyCommand;
use Modules\AiOrchestrator\Application\Services\EndpointUrlGuard;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Domain\Exceptions\DataResidencyViolationException;
use Modules\AiOrchestrator\Models\TenantAiProviderRouting;

/**
 * Domain rules of a routing policy that the shape validation of the request cannot see:
 *
 *  - the data residency mode refuses the primary and the fallback provider it does not allow, on save (the same rule is enforced again
 *    on every call): strict local mode accepts Ollama and vLLM only, the regional mode a cloud provider only with a regional endpoint;
 *  - Claude has no embedding model;
 *  - the endpoint is a safe URL (https for a cloud vendor);
 *  - a cloud provider needs an API key, given now or kept from a previous save of the same provider;
 *  - a fallback is a different route from the primary.
 */
final readonly class ConfigureTenantAiRoutingPolicyValidator
{
    public function __construct(private EndpointUrlGuard $urls) {}

    public function validate(ConfigureTenantAiRoutingPolicyCommand $command, ?TenantAiProviderRouting $existing): void
    {
        $mode = $command->dataResidencyMode;
        $primaryEndpoint = $this->endpointOrDefault($command->primaryProvider, $command->endpointBaseUrl);

        $this->urls->assertValid($command->endpointBaseUrl, $command->primaryProvider);

        if (! $mode->allows($command->primaryProvider, $primaryEndpoint === $command->primaryProvider->defaultBaseUrl() ? null : $primaryEndpoint)) {
            throw DataResidencyViolationException::forProvider($command->primaryProvider->value, $mode->value);
        }

        if ($command->capability->isEmbedding() && ! $command->primaryProvider->supportsEmbeddings()) {
            throw AiOrchestratorException::because('capability_not_supported', ['capability' => $command->capability->value, 'provider' => $command->primaryProvider->value]);
        }

        $primaryKeyKept = $existing !== null && $existing->primary_provider === $command->primaryProvider && $existing->hasApiKey() && ! $command->removeApiKey;

        if ($command->primaryProvider->requiresApiKey() && ! $command->removeApiKey && ($command->apiKey === null || $command->apiKey === '') && ! $primaryKeyKept) {
            throw AiOrchestratorException::because('api_key_required', ['provider' => $command->primaryProvider->value]);
        }

        if ($command->fallbackProvider === null) {
            return;
        }

        $fallback = $command->fallbackProvider;
        $fallbackModel = $command->fallbackModelIdentifier ?? $command->modelIdentifier;
        $this->urls->assertValid($command->fallbackEndpointBaseUrl, $fallback);

        if ($fallback === $command->primaryProvider && $fallbackModel === $command->modelIdentifier && ($command->fallbackEndpointBaseUrl ?? '') === ($command->endpointBaseUrl ?? '')) {
            throw AiOrchestratorException::because('fallback_same_as_primary');
        }

        if (! $mode->allows($fallback, $command->fallbackEndpointBaseUrl)) {
            throw DataResidencyViolationException::forProvider($fallback->value, $mode->value);
        }

        if ($command->capability->isEmbedding() && ! $fallback->supportsEmbeddings()) {
            throw AiOrchestratorException::because('capability_not_supported', ['capability' => $command->capability->value, 'provider' => $fallback->value]);
        }

        $fallbackKeyKept = $existing !== null && $existing->fallback_provider === $fallback && $existing->hasFallbackApiKey() && ! $command->removeFallbackApiKey;

        if ($fallback->requiresApiKey() && ! $command->removeFallbackApiKey && ($command->fallbackApiKey === null || $command->fallbackApiKey === '') && ! $fallbackKeyKept) {
            throw AiOrchestratorException::because('api_key_required', ['provider' => $fallback->value]);
        }
    }

    private function endpointOrDefault(AiProvider $provider, ?string $configured): string
    {
        return $configured !== null && trim($configured) !== '' ? rtrim(trim($configured), '/') : $provider->defaultBaseUrl();
    }
}
