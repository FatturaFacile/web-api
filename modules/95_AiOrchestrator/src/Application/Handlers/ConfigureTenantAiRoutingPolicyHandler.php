<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Handlers;

use Illuminate\Support\Facades\DB;
use Modules\AiOrchestrator\Application\Commands\ConfigureTenantAiRoutingPolicyCommand;
use Modules\AiOrchestrator\Application\Services\RoutingPolicyBootstrapper;
use Modules\AiOrchestrator\Application\Validators\ConfigureTenantAiRoutingPolicyValidator;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Infrastructure\Services\AiSemanticCache;
use Modules\AiOrchestrator\Infrastructure\Services\RoutingPolicyRepository;
use Modules\AiOrchestrator\Infrastructure\Services\TenantRunner;
use Modules\AiOrchestrator\Models\TenantAiProviderRouting;

/**
 * Saves the routing of a capability. Keys are encrypted by the model cast and kept out of the audit ledger; a key of another provider is
 * never carried over to a new provider. A new policy inherits the budget and the privacy settings of the company; the answers cached
 * for the company are dropped, because the model may have changed.
 */
final readonly class ConfigureTenantAiRoutingPolicyHandler
{
    public function __construct(
        private TenantRunner $runner,
        private RoutingPolicyRepository $policies,
        private RoutingPolicyBootstrapper $bootstrapper,
        private ConfigureTenantAiRoutingPolicyValidator $validator,
        private AiSemanticCache $cache,
    ) {}

    public function handle(ConfigureTenantAiRoutingPolicyCommand $command): TenantAiProviderRouting
    {
        return $this->runner->run($command->tenantId, function () use ($command): TenantAiProviderRouting {
            $existing = $this->policies->find($command->tenantId, $command->capability);
            $this->validator->validate($command, $existing);

            $policy = DB::transaction(function () use ($command, $existing): TenantAiProviderRouting {
                $policy = $existing ?? new TenantAiProviderRouting($this->bootstrapper->defaults($command->tenantId, $command->capability, $this->policies->all($command->tenantId)->first()));

                $policy->fill([
                    'primary_provider' => $command->primaryProvider,
                    'model_identifier' => trim($command->modelIdentifier),
                    'endpoint_base_url' => $this->endpoint($command->primaryProvider, $command->endpointBaseUrl),
                    'encrypted_api_key' => $this->key($command->apiKey, $command->removeApiKey, $existing?->primary_provider === $command->primaryProvider ? $existing->encrypted_api_key : null),
                    'fallback_provider' => $command->fallbackProvider,
                    'fallback_model_identifier' => $command->fallbackProvider === null ? null : trim($command->fallbackModelIdentifier ?? $command->modelIdentifier),
                    'fallback_endpoint_base_url' => $command->fallbackProvider === null ? null : $this->endpoint($command->fallbackProvider, $command->fallbackEndpointBaseUrl),
                    'fallback_encrypted_api_key' => $command->fallbackProvider === null
                        ? null
                        : $this->key($command->fallbackApiKey, $command->removeFallbackApiKey, $existing?->fallback_provider === $command->fallbackProvider ? $existing->fallback_encrypted_api_key : null),
                    'data_residency_mode' => $command->dataResidencyMode,
                    'enable_pii_scrubbing_before_cloud_call' => $command->enablePiiScrubbingBeforeCloudCall,
                    'is_active' => $command->isActive,
                ])->save();

                return $policy;
            });

            $this->cache->flushTenant($command->tenantId);

            return $policy->refresh();
        });
    }

    /**
     * A local server without an endpoint gets the conventional one; a cloud vendor keeps null (its public host) unless the endpoint is
     * a different, explicit one (a regional host, an Azure resource, a gateway).
     */
    private function endpoint(AiProvider $provider, ?string $configured): ?string
    {
        $configured = $configured === null ? '' : rtrim(trim($configured), '/');

        if ($configured === '') {
            return $provider->isLocal() ? $provider->defaultBaseUrl() : null;
        }

        return $provider->isCloud() && $configured === $provider->defaultBaseUrl() ? null : $configured;
    }

    private function key(?string $given, bool $remove, ?string $kept): ?string
    {
        if ($remove) {
            return null;
        }

        return $given !== null && $given !== '' ? $given : $kept;
    }
}
