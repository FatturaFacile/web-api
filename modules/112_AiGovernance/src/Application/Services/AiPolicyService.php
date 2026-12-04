<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Application\Services;

use Illuminate\Support\Facades\DB;
use Modules\AiGovernance\Application\Services\Concerns\RunsInTenant;
use Modules\AiGovernance\Domain\Enums\DataSensitivityClass;
use Modules\AiGovernance\Domain\Enums\LlmProvider;
use Modules\AiGovernance\Domain\Enums\PiiEntityType;
use Modules\AiGovernance\Domain\Enums\RedactionMode;
use Modules\AiGovernance\Domain\Enums\RegionCode;
use Modules\AiGovernance\Models\TenantAiPolicy;
use Modules\AiGovernance\Models\TenantLlmRoutingPolicy;

/**
 * The AI policy of a company. A company that never opened the settings gets safe defaults (strict redaction, human review for accounting, tax and HR,
 * CH and EU only) and baseline routes (a local Ollama model for every class, a Swiss region Azure deployment ready to be activated).
 */
final class AiPolicyService
{
    use RunsInTenant;

    public function forTenant(string $tenantId): TenantAiPolicy
    {
        return $this->inTenant($tenantId, function () use ($tenantId): TenantAiPolicy {
            $policy = TenantAiPolicy::query()->where('tenant_id', $tenantId)->first();

            if ($policy === null) {
                $policy = TenantAiPolicy::query()->create(array_merge(['tenant_id' => $tenantId], $this->defaults()));
            }

            $this->ensurePresets($tenantId);

            return $policy;
        });
    }

    /**
     * @param  array<string, mixed>  $data  validated payload
     */
    public function update(string $tenantId, array $data, ?string $userId): TenantAiPolicy
    {
        $policy = $this->forTenant($tenantId);

        return $this->inTenant($tenantId, function () use ($policy, $data, $userId): TenantAiPolicy {
            if (isset($data['pii_entity_rules'])) {
                $data['pii_entity_rules'] = $this->normaliseRules((array) $data['pii_entity_rules']);
            }

            $policy->fill($data + [])->forceFill(['updated_by' => $userId])->save();

            return $policy->refresh();
        });
    }

    /**
     * Idempotent: only a company without any routing rule (deleted ones included) receives the baseline.
     */
    public function ensurePresets(string $tenantId): void
    {
        $this->inTenant($tenantId, function () use ($tenantId): void {
            if (TenantLlmRoutingPolicy::query()->withTrashed()->where('tenant_id', $tenantId)->exists()) {
                return;
            }

            $local = (array) config('ai_governance.presets.local');
            $cloud = (array) config('ai_governance.presets.cloud');

            DB::transaction(function () use ($tenantId, $local, $cloud): void {
                foreach (DataSensitivityClass::cases() as $class) {
                    TenantLlmRoutingPolicy::query()->create([
                        'tenant_id' => $tenantId,
                        'data_sensitivity_class' => $class,
                        'primary_provider' => LlmProvider::from((string) $local['provider']),
                        'model_name' => (string) $local['model'],
                        'endpoint_url' => (string) $local['endpoint'],
                        'region_code' => RegionCode::from((string) $local['region']),
                        'is_sovereign_local' => true,
                        'zero_data_retention' => true,
                        'is_active' => true,
                    ]);
                }

                // The cloud option needs the key of the company: it stays inactive until the DPO activates it.
                foreach ([DataSensitivityClass::PUBLIC, DataSensitivityClass::INTERNAL] as $class) {
                    TenantLlmRoutingPolicy::query()->create([
                        'tenant_id' => $tenantId,
                        'data_sensitivity_class' => $class,
                        'primary_provider' => LlmProvider::from((string) $cloud['provider']),
                        'model_name' => (string) $cloud['model'],
                        'endpoint_url' => (string) $cloud['endpoint'],
                        'region_code' => RegionCode::from((string) $cloud['region']),
                        'is_sovereign_local' => false,
                        'zero_data_retention' => true,
                        'is_active' => false,
                    ]);
                }
            });
        });
    }

    /**
     * @return array<string, mixed>
     */
    public function defaults(): array
    {
        return [
            'is_ai_enabled' => true,
            'default_redaction_mode' => RedactionMode::STRICT,
            'vault_ttl_seconds' => (int) config('ai_governance.vault.default_ttl_seconds', 300),
            'require_hitl_for_accounting' => true,
            'require_hitl_for_tax' => true,
            'require_hitl_for_hr' => true,
            'zero_data_retention_enforced' => false,
            'allowed_regions' => ['CH', 'EU'],
            'pii_entity_rules' => $this->normaliseRules([]),
        ];
    }

    /**
     * Every detector has an entry; unknown kinds are dropped.
     *
     * @param  array<string, mixed>  $rules
     * @return array<string, array{enabled: bool, patterns: list<string>}>
     */
    public function normaliseRules(array $rules): array
    {
        $normalised = [];

        foreach (PiiEntityType::values() as $type) {
            $rule = (array) ($rules[$type] ?? []);
            $normalised[$type] = [
                'enabled' => (bool) ($rule['enabled'] ?? true),
                'patterns' => array_values(array_filter((array) ($rule['patterns'] ?? []), 'is_string')),
            ];
        }

        return $normalised;
    }
}
