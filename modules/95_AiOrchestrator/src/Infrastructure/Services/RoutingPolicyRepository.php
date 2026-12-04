<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Infrastructure\Services;

use Illuminate\Support\Collection;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Domain\ValueObjects\ProviderEndpoint;
use Modules\AiOrchestrator\Models\TenantAiProviderRouting;

/**
 * Reads the routing policies of a company (the tenant scope of the model applies) and turns a policy into the endpoints to call.
 */
final class RoutingPolicyRepository
{
    public function active(string $tenantId, TaskCapability $capability): ?TenantAiProviderRouting
    {
        return TenantAiProviderRouting::query()
            ->where('tenant_id', $tenantId)
            ->where('task_capability', $capability->value)
            ->where('is_active', true)
            ->first();
    }

    public function find(string $tenantId, TaskCapability $capability): ?TenantAiProviderRouting
    {
        return TenantAiProviderRouting::query()->where('tenant_id', $tenantId)->where('task_capability', $capability->value)->first();
    }

    /**
     * @return Collection<int, TenantAiProviderRouting>
     */
    public function all(string $tenantId): Collection
    {
        return TenantAiProviderRouting::query()->where('tenant_id', $tenantId)->get();
    }

    public function primaryEndpoint(TenantAiProviderRouting $policy): ProviderEndpoint
    {
        return new ProviderEndpoint(
            $policy->primary_provider,
            $policy->model_identifier,
            $this->baseUrl($policy->primary_provider, $policy->endpoint_base_url),
            $policy->encrypted_api_key,
        );
    }

    public function fallbackEndpoint(TenantAiProviderRouting $policy): ?ProviderEndpoint
    {
        $provider = $policy->fallback_provider;

        if ($provider === null) {
            return null;
        }

        return new ProviderEndpoint(
            $provider,
            $policy->fallback_model_identifier ?? $policy->model_identifier,
            $this->baseUrl($provider, $policy->fallback_endpoint_base_url),
            $policy->fallback_encrypted_api_key,
        );
    }

    /**
     * A local endpoint configured anywhere in the company (primary or fallback of the policy first, then the other capabilities): the
     * place a budget overrun degrades to. The model is the local one of the policy when it has one, otherwise the platform default of
     * the capability.
     */
    public function localEndpointFor(string $tenantId, TaskCapability $capability, ?TenantAiProviderRouting $policy): ?ProviderEndpoint
    {
        if ($policy !== null) {
            foreach ([$this->primaryEndpoint($policy), $this->fallbackEndpoint($policy)] as $endpoint) {
                if ($endpoint !== null && $endpoint->provider->isLocal()) {
                    return $endpoint;
                }
            }
        }

        foreach ($this->all($tenantId) as $other) {
            if (! $other->is_active) {
                continue;
            }

            foreach ([$this->primaryEndpoint($other), $this->fallbackEndpoint($other)] as $endpoint) {
                if ($endpoint !== null && $endpoint->provider->isLocal()) {
                    return $endpoint->withModel($this->defaultLocalModel($capability));
                }
            }
        }

        return null;
    }

    public function defaultLocalModel(TaskCapability $capability): string
    {
        return (string) config('ai_orchestrator.local_defaults.'.$capability->value, 'llama3.3:70b');
    }

    private function baseUrl(AiProvider $provider, ?string $configured): string
    {
        return $configured !== null && trim($configured) !== '' ? rtrim(trim($configured), '/') : $provider->defaultBaseUrl();
    }
}
