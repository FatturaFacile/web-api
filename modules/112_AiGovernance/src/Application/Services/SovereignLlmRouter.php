<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\FeatureCode;
use Modules\AiGovernance\Domain\Enums\RegionCode;
use Modules\AiGovernance\Domain\Exceptions\SovereigntyPolicyViolationException;
use Modules\AiGovernance\Domain\Services\SovereigntyRule;
use Modules\AiGovernance\Models\TenantAiPolicy;
use Modules\AiGovernance\Models\TenantLlmRoutingPolicy;

/**
 * Chooses the model route of a request from the data sensitivity class, the tenant policy and the routing rules of the tenant. Confidential and
 * restricted data (HR, health, legal) only reach a model on infrastructure of the company or a Swiss / EU deployment with zero data retention; when no
 * route satisfies the rules the router fails closed: it never falls back to a cloud provider that the rules exclude.
 */
final class SovereignLlmRouter
{
    /**
     * @throws SovereigntyPolicyViolationException when no active route is compliant
     */
    public function resolve(TenantAiPolicy $policy, DataSensitivityClass $class, FeatureCode $feature): ResolvedRoute
    {
        $rows = TenantLlmRoutingPolicy::query()
            ->where('tenant_id', $policy->tenant_id)
            ->where('data_sensitivity_class', $class->value)
            ->where('is_active', true)
            ->get()
            ->filter(static fn (TenantLlmRoutingPolicy $row): bool => $row->feature_module === null || $row->feature_module === $feature)
            // A rule written for the feature wins over the rule of the whole class.
            ->sortBy(static fn (TenantLlmRoutingPolicy $row): int => $row->feature_module === null ? 1 : 0);

        foreach ($rows as $row) {
            $route = $this->primaryRoute($row);

            if ($this->isCompliant($policy, $class, $route)) {
                return $route;
            }
        }

        throw new SovereigntyPolicyViolationException($class);
    }

    /**
     * The fallback of the rule a route came from, when it exists and obeys the same rules.
     */
    public function fallbackOf(ResolvedRoute $primary, TenantAiPolicy $policy, DataSensitivityClass $class): ?ResolvedRoute
    {
        $row = TenantLlmRoutingPolicy::query()->where('tenant_id', $policy->tenant_id)->find($primary->routingPolicyId);

        if ($row === null || $row->fallback_provider === null) {
            return null;
        }

        $route = $this->fallbackRoute($row);

        return $this->isCompliant($policy, $class, $route) ? $route : null;
    }

    public function isCompliant(TenantAiPolicy $policy, DataSensitivityClass $class, ResolvedRoute $route): bool
    {
        return SovereigntyRule::allows(
            $class,
            $route->sovereignLocal,
            $route->region,
            $route->zeroDataRetention,
            $policy->allowedRegionList(),
            $policy->zero_data_retention_enforced,
        );
    }

    public function primaryRoute(TenantLlmRoutingPolicy $row): ResolvedRoute
    {
        return new ResolvedRoute(
            routingPolicyId: (string) $row->getKey(),
            provider: $row->primary_provider,
            model: $row->model_name,
            endpoint: $row->endpoint_url,
            region: $row->region_code,
            sovereignLocal: $row->is_sovereign_local,
            zeroDataRetention: $row->zero_data_retention,
            maxTokens: $row->max_tokens_per_request,
            temperatureCap: (float) $row->temperature_cap,
            isFallback: false,
            apiKey: $row->encrypted_api_key,
        );
    }

    public function fallbackRoute(TenantLlmRoutingPolicy $row): ResolvedRoute
    {
        $provider = $row->fallback_provider ?? $row->primary_provider;

        return new ResolvedRoute(
            routingPolicyId: (string) $row->getKey(),
            provider: $provider,
            model: $row->fallback_model_name ?? $row->model_name,
            endpoint: $row->fallback_endpoint_url,
            region: $row->fallback_region_code ?? $provider->defaultRegion(),
            sovereignLocal: $provider->isLocal(),
            zeroDataRetention: $row->fallback_zero_data_retention,
            maxTokens: $row->max_tokens_per_request,
            temperatureCap: (float) $row->temperature_cap,
            isFallback: true,
            apiKey: $row->encrypted_api_key,
        );
    }

    /**
     * What a route would be for the sandbox: the compliant route, or the reason there is none.
     *
     * @return array<string, mixed>
     */
    public function preview(TenantAiPolicy $policy, DataSensitivityClass $class, FeatureCode $feature): array
    {
        try {
            $route = $this->resolve($policy, $class, $feature);
        } catch (SovereigntyPolicyViolationException) {
            return ['allowed' => false, 'reason' => 'no_sovereign_route', 'route' => null];
        }

        return ['allowed' => true, 'reason' => null, 'route' => $route->describe()];
    }

    /**
     * Whether a region is a Swiss or EU region (the only ones that confidential data may reach in the cloud).
     */
    public static function isSovereignRegion(RegionCode $region): bool
    {
        return in_array($region, [RegionCode::CH, RegionCode::EU], true);
    }
}
