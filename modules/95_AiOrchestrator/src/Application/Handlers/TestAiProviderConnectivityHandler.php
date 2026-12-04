<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Handlers;

use Modules\AiOrchestrator\Application\Queries\TestAiProviderConnectivityQuery;
use Modules\AiOrchestrator\Application\Services\EndpointUrlGuard;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Domain\Exceptions\DataResidencyViolationException;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;
use Modules\AiOrchestrator\Infrastructure\Services\AiDriverRegistry;
use Modules\AiOrchestrator\Infrastructure\Services\RoutingPolicyRepository;
use Modules\AiOrchestrator\Infrastructure\Services\TenantRunner;

/**
 * Handshake with a provider: the server answers and the model exists, with the latency. The values of the form override the stored
 * policy; a blank key falls back to the stored key of the same provider. The residency mode applies to a test too (a strict local
 * company cannot test a cloud vendor: nothing may leave). The answer carries a stable error code and never the key or an upstream body.
 */
final readonly class TestAiProviderConnectivityHandler
{
    public function __construct(
        private TenantRunner $runner,
        private RoutingPolicyRepository $policies,
        private AiDriverRegistry $drivers,
        private EndpointUrlGuard $urls,
    ) {}

    /**
     * @return array{ok: bool, provider: string, model: string, reachable: bool, model_available: bool, latency_ms: int, error_code: string|null, available_models: list<string>}
     */
    public function handle(TestAiProviderConnectivityQuery $query): array
    {
        return $this->runner->run($query->tenantId, function () use ($query): array {
            $policy = $this->policies->find($query->tenantId, $query->capability);
            $fallback = $query->target === 'fallback';

            $storedProvider = $fallback ? $policy?->fallback_provider : $policy?->primary_provider;
            $provider = $query->provider ?? $storedProvider ?? throw AiOrchestratorException::because('routing_policy_missing', ['capability' => $query->capability->value], 404);

            $storedEndpoint = $fallback ? $policy?->fallback_endpoint_base_url : $policy?->endpoint_base_url;
            $endpointUrl = $query->endpointBaseUrl !== null && trim($query->endpointBaseUrl) !== '' ? rtrim(trim($query->endpointBaseUrl), '/') : ($provider === $storedProvider ? $storedEndpoint : null);

            $this->urls->assertValid($endpointUrl, $provider);

            $mode = $policy->data_residency_mode ?? DataResidencyMode::CloudAllowed;

            if (! $mode->allows($provider, $endpointUrl)) {
                throw DataResidencyViolationException::forProvider($provider->value, $mode->value);
            }

            $storedKey = $fallback ? $policy?->fallback_encrypted_api_key : $policy?->encrypted_api_key;
            $key = $query->apiKey !== null && $query->apiKey !== '' ? $query->apiKey : ($provider === $storedProvider ? $storedKey : null);
            $storedModel = $fallback ? ($policy->fallback_model_identifier ?? $policy?->model_identifier) : $policy?->model_identifier;
            $model = $query->model !== null && trim($query->model) !== '' ? trim($query->model) : ($storedModel ?? $this->policies->defaultLocalModel($query->capability));

            $endpoint = new ProviderEndpoint($provider, $model, $endpointUrl ?? $provider->defaultBaseUrl(), $key);

            if ($provider->requiresApiKey() && $endpoint->apiKey() === null) {
                return $this->result($provider, $model, false, false, 0, 'api_key_required', []);
            }

            $health = $this->drivers->driver($provider)->health($endpoint);

            return $this->result($provider, $model, $health->reachable, $health->modelAvailable, $health->latencyMs, $health->errorCode, $health->availableModels);
        });
    }

    /**
     * @param  list<string>  $models
     * @return array{ok: bool, provider: string, model: string, reachable: bool, model_available: bool, latency_ms: int, error_code: string|null, available_models: list<string>}
     */
    private function result(AiProvider $provider, string $model, bool $reachable, bool $available, int $latency, ?string $error, array $models): array
    {
        return [
            'ok' => $reachable && $available && $error === null,
            'provider' => $provider->value,
            'model' => $model,
            'reachable' => $reachable,
            'model_available' => $available,
            'latency_ms' => $latency,
            'error_code' => $error,
            'available_models' => $models,
        ];
    }
}
