<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Handlers;

use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\AiOrchestrator\Application\Commands\SetTenantAiDataResidencyCommand;
use Modules\AiOrchestrator\Application\Services\RoutingPolicyBootstrapper;
use Modules\AiOrchestrator\Domain\Exceptions\AiOrchestratorException;
use Modules\AiOrchestrator\Infrastructure\Services\AiSemanticCache;
use Modules\AiOrchestrator\Infrastructure\Services\TenantRunner;
use Modules\AiOrchestrator\Models\TenantAiProviderRouting;

/**
 * Applies a data residency mode to the routing of every capability. The change is refused (nothing is saved) while a capability still
 * routes, as primary or fallback, to a provider the new mode does not allow: the administrator moves those capabilities first.
 */
final readonly class SetTenantAiDataResidencyHandler
{
    public function __construct(
        private TenantRunner $runner,
        private RoutingPolicyBootstrapper $bootstrapper,
        private AiSemanticCache $cache,
    ) {}

    /**
     * @return Collection<int, TenantAiProviderRouting>
     */
    public function handle(SetTenantAiDataResidencyCommand $command): Collection
    {
        return $this->runner->run($command->tenantId, function () use ($command): Collection {
            $policies = DB::transaction(function () use ($command): Collection {
                $policies = $this->bootstrapper->ensureAll($command->tenantId);
                $conflicts = [];

                foreach ($policies as $policy) {
                    if (! $command->mode->allows($policy->primary_provider, $policy->endpoint_base_url)
                        || ($policy->fallback_provider !== null && ! $command->mode->allows($policy->fallback_provider, $policy->fallback_endpoint_base_url))) {
                        $conflicts[] = $policy->task_capability->value;
                    }
                }

                if ($conflicts !== []) {
                    throw AiOrchestratorException::because('residency_conflicts', ['mode' => $command->mode->value, 'capabilities' => implode(', ', $conflicts)]);
                }

                foreach ($policies as $policy) {
                    $policy->forceFill(['data_residency_mode' => $command->mode])->save();
                }

                return $policies;
            });

            $this->cache->flushTenant($command->tenantId);

            return $policies->each->refresh();
        });
    }
}
