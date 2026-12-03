<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Illuminate\Database\Eloquent\Builder;
use Modules\AiGovernance\Application\DTOs\LlmRequest;
use Modules\AiGovernance\Application\DTOs\ResolvedRoute;
use Modules\AiGovernance\Application\Services\Concerns\RunsInTenant;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\LlmProvider;
use Modules\AiGovernance\Domain\Enums\RegionCode;
use Modules\AiGovernance\Domain\Exceptions\AiGovernanceRuleException;
use Modules\AiGovernance\Domain\Exceptions\ProviderUnavailableException;
use Modules\AiGovernance\Domain\Services\SovereigntyRule;
use Modules\AiGovernance\Infrastructure\Llm\LlmProviderFactory;
use Modules\AiGovernance\Models\TenantLlmRoutingPolicy;

/**
 * The routing rules of the sovereign router: listing, safe saving (a rule that would send confidential data to a non sovereign model is refused when
 * it is written, not only when it is used), removal and the connection test.
 */
final class RoutingPolicyService
{
    use RunsInTenant;

    public function __construct(
        private readonly AiPolicyService $policies,
        private readonly SovereignLlmRouter $router,
        private readonly LlmProviderFactory $providers,
    ) {}

    /**
     * @param  array<string, mixed>  $filters  data_sensitivity_class, feature_module, is_active
     * @return list<TenantLlmRoutingPolicy>
     */
    public function list(string $tenantId, array $filters = []): array
    {
        $this->policies->forTenant($tenantId);

        return TenantLlmRoutingPolicy::query()
            ->where('tenant_id', $tenantId)
            ->when(isset($filters['data_sensitivity_class']), static fn (Builder $q) => $q->where('data_sensitivity_class', $filters['data_sensitivity_class']))
            ->when(isset($filters['feature_module']), static fn (Builder $q) => $q->where('feature_module', $filters['feature_module']))
            ->when(isset($filters['is_active']), static fn (Builder $q) => $q->where('is_active', filter_var($filters['is_active'], FILTER_VALIDATE_BOOLEAN)))
            ->orderBy('data_sensitivity_class')
            ->orderBy('created_at')
            ->get()
            ->all();
    }

    public function find(string $tenantId, string $id): TenantLlmRoutingPolicy
    {
        return TenantLlmRoutingPolicy::query()->where('tenant_id', $tenantId)->findOrFail($id);
    }

    /**
     * @param  array<string, mixed>  $data  validated payload
     */
    public function create(string $tenantId, array $data, ?string $userId): TenantLlmRoutingPolicy
    {
        $data = $this->complete($data);
        $this->assertSafe($tenantId, $data);

        return $this->inTenant($tenantId, static fn (): TenantLlmRoutingPolicy => TenantLlmRoutingPolicy::query()->create($data + ['tenant_id' => $tenantId, 'created_by' => $userId]));
    }

    /**
     * @param  array<string, mixed>  $data  validated payload; an empty api key keeps the stored one
     */
    public function update(string $tenantId, string $id, array $data): TenantLlmRoutingPolicy
    {
        $row = $this->find($tenantId, $id);
        $merged = $this->complete(array_merge($row->only([
            'data_sensitivity_class', 'primary_provider', 'fallback_provider', 'region_code', 'fallback_region_code', 'is_sovereign_local', 'zero_data_retention',
            'fallback_zero_data_retention', 'is_active',
        ]), $data));
        $this->assertSafe($tenantId, $merged);

        if (($data['encrypted_api_key'] ?? null) === null || $data['encrypted_api_key'] === '') {
            unset($merged['encrypted_api_key'], $data['encrypted_api_key']);
        }

        return $this->inTenant($tenantId, function () use ($row, $data, $merged): TenantLlmRoutingPolicy {
            $row->fill(array_merge($data, array_intersect_key($merged, array_flip(['region_code', 'fallback_region_code', 'is_sovereign_local']))))->save();

            return $row->refresh();
        });
    }

    public function delete(string $tenantId, string $id): void
    {
        $this->inTenant($tenantId, fn () => $this->find($tenantId, $id)->delete());
    }

    /**
     * Sends a one word prompt to the primary route of the rule (and the fallback when there is one). It carries no business data.
     *
     * @return array<string, mixed>
     */
    public function test(string $tenantId, string $id): array
    {
        $row = $this->find($tenantId, $id);
        $results = [$this->probe('primary', $this->router->primaryRoute($row))];

        if ($row->fallback_provider !== null) {
            $results[] = $this->probe('fallback', $this->router->fallbackRoute($row));
        }

        return ['ok' => collect($results)->every(static fn (array $r): bool => $r['ok']), 'results' => $results];
    }

    /**
     * @param  array<string, mixed>  $data
     * @return array<string, mixed>
     */
    private function complete(array $data): array
    {
        $primary = $this->enum(LlmProvider::class, $data['primary_provider'] ?? null);

        if ($primary instanceof LlmProvider) {
            $data['is_sovereign_local'] = (bool) ($data['is_sovereign_local'] ?? $primary->isLocal());
            $data['region_code'] = $data['region_code'] ?? $primary->defaultRegion()->value;

            if ($data['is_sovereign_local'] && ! $primary->isLocal()) {
                throw AiGovernanceRuleException::because('cloud_provider_not_local');
            }
        }

        $fallback = $this->enum(LlmProvider::class, $data['fallback_provider'] ?? null);

        if ($fallback instanceof LlmProvider) {
            $data['fallback_region_code'] = $data['fallback_region_code'] ?? $fallback->defaultRegion()->value;
        }

        return $data;
    }

    /**
     * @param  array<string, mixed>  $data
     */
    private function assertSafe(string $tenantId, array $data): void
    {
        $class = $this->enum(DataSensitivityClass::class, $data['data_sensitivity_class'] ?? null);
        $primary = $this->enum(LlmProvider::class, $data['primary_provider'] ?? null);
        $region = $this->enum(RegionCode::class, $data['region_code'] ?? null);

        if (! $class instanceof DataSensitivityClass || ! $primary instanceof LlmProvider || ! $region instanceof RegionCode) {
            return;
        }

        if (! $this->safeForClass($class, (bool) ($data['is_sovereign_local'] ?? false), $region, (bool) ($data['zero_data_retention'] ?? false))) {
            throw AiGovernanceRuleException::because('unsafe_primary_route', 422, ['class' => $class->value]);
        }

        $fallback = $this->enum(LlmProvider::class, $data['fallback_provider'] ?? null);

        if ($fallback instanceof LlmProvider) {
            $fallbackRegion = $this->enum(RegionCode::class, $data['fallback_region_code'] ?? null) ?? $fallback->defaultRegion();

            if (! $this->safeForClass($class, $fallback->isLocal(), $fallbackRegion instanceof RegionCode ? $fallbackRegion : $fallback->defaultRegion(), (bool) ($data['fallback_zero_data_retention'] ?? false))) {
                throw AiGovernanceRuleException::because('unsafe_fallback_route', 422, ['class' => $class->value]);
            }
        }
    }

    private function safeForClass(DataSensitivityClass $class, bool $local, RegionCode $region, bool $zdr): bool
    {
        // Region and enforcement of the tenant are checked at runtime by the router; here the rule of the class itself.
        return SovereigntyRule::allows($class, $local, $region, $zdr, ['CH', 'EU', 'GLOBAL']);
    }

    /**
     * @return array<string, mixed>
     */
    private function probe(string $which, ResolvedRoute $route): array
    {
        try {
            $completion = $this->providers->for($route->provider)->complete(new LlmRequest('ping', null, 8, 0.0), $route);

            return ['which' => $which, 'ok' => true, 'provider' => $route->provider->value, 'model' => $route->model, 'latency_ms' => $completion->latencyMs, 'error' => null];
        } catch (ProviderUnavailableException $exception) {
            return ['which' => $which, 'ok' => false, 'provider' => $route->provider->value, 'model' => $route->model, 'latency_ms' => null, 'error' => $exception->reason];
        }
    }

    /**
     * @template T of \BackedEnum
     *
     * @param  class-string<T>  $enum
     * @return T|null
     */
    private function enum(string $enum, mixed $value): mixed
    {
        if ($value instanceof $enum) {
            return $value;
        }

        return is_string($value) ? $enum::tryFrom($value) : null;
    }
}
