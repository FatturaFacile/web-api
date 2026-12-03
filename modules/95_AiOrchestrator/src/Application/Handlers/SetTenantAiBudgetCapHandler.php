<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Handlers;

use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Modules\AiOrchestrator\Application\Commands\SetTenantAiBudgetCapCommand;
use Modules\AiOrchestrator\Application\Services\RoutingPolicyBootstrapper;
use Modules\AiOrchestrator\Application\Validators\SetTenantAiBudgetCapValidator;
use Modules\AiOrchestrator\Infrastructure\Services\TenantRunner;
use Modules\AiOrchestrator\Models\TenantAiProviderRouting;

/**
 * Applies the monthly cap, its currency and the degrade-to-local switch to the routing of every capability of the company.
 */
final readonly class SetTenantAiBudgetCapHandler
{
    public function __construct(
        private TenantRunner $runner,
        private RoutingPolicyBootstrapper $bootstrapper,
        private SetTenantAiBudgetCapValidator $validator,
    ) {}

    /**
     * @return Collection<int, TenantAiProviderRouting>
     */
    public function handle(SetTenantAiBudgetCapCommand $command): Collection
    {
        $this->validator->validate($command);

        return $this->runner->run($command->tenantId, fn (): Collection => DB::transaction(function () use ($command): Collection {
            $policies = $this->bootstrapper->ensureAll($command->tenantId);

            foreach ($policies as $policy) {
                $policy->forceFill([
                    'monthly_token_budget_cap_amount' => $command->monthlyCap,
                    'budget_currency' => $command->currency,
                    'degrade_to_local_on_budget_exceeded' => $command->degradeToLocalOnBudgetExceeded,
                ])->save();
            }

            return $policies->each->refresh();
        }));
    }
}
