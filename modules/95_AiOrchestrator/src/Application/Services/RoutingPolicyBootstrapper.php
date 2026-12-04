<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Services;

use Illuminate\Support\Collection;
use Modules\AiOrchestrator\Domain\Enums\AiProvider;
use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;
use Modules\AiOrchestrator\Domain\Enums\TaskCapability;
use Modules\AiOrchestrator\Infrastructure\Services\RoutingPolicyRepository;
use Modules\AiOrchestrator\Models\TenantAiProviderRouting;

/**
 * The company-wide settings (budget, residency) live on the policy of every capability. When a company sets one before it configured a
 * capability, the missing policies are created inactive and local (Ollama, the platform default model): they route nothing until an
 * administrator activates them, but they carry the settings, and a new policy inherits them.
 */
final readonly class RoutingPolicyBootstrapper
{
    public function __construct(private RoutingPolicyRepository $policies) {}

    /**
     * @return Collection<int, TenantAiProviderRouting>
     */
    public function ensureAll(string $tenantId): Collection
    {
        $existing = $this->policies->all($tenantId);
        $sibling = $existing->first();

        foreach (TaskCapability::cases() as $capability) {
            if ($existing->contains(fn (TenantAiProviderRouting $policy): bool => $policy->task_capability === $capability)) {
                continue;
            }

            TenantAiProviderRouting::query()->create($this->defaults($tenantId, $capability, $sibling));
        }

        return $this->policies->all($tenantId);
    }

    /**
     * Attributes of a new policy that inherit the company-wide settings from a sibling policy.
     *
     * @return array<string, mixed>
     */
    public function defaults(string $tenantId, TaskCapability $capability, ?TenantAiProviderRouting $sibling): array
    {
        return [
            'tenant_id' => $tenantId,
            'task_capability' => $capability->value,
            'primary_provider' => AiProvider::LocalOllama->value,
            'model_identifier' => $this->policies->defaultLocalModel($capability),
            'endpoint_base_url' => AiProvider::LocalOllama->defaultBaseUrl(),
            'data_residency_mode' => ($sibling->data_residency_mode ?? DataResidencyMode::CloudAllowed)->value,
            'enable_pii_scrubbing_before_cloud_call' => $sibling->enable_pii_scrubbing_before_cloud_call ?? true,
            'monthly_token_budget_cap_amount' => $sibling?->monthly_token_budget_cap_amount,
            'budget_currency' => $sibling->budget_currency->value ?? 'CHF',
            'degrade_to_local_on_budget_exceeded' => $sibling->degrade_to_local_on_budget_exceeded ?? true,
            'is_active' => false,
        ];
    }
}
