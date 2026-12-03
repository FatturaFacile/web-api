<?php

declare(strict_types=1);

namespace Modules\AiGovernance\Providers;

use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Gate;
use Illuminate\Support\Facades\Log;
use Illuminate\Support\ServiceProvider;
use Modules\AiGovernance\Domain\Events\TokenBudgetThresholdReachedEvent;
use Modules\AiGovernance\Domain\Services\ReversiblePiiDetectorAndRedactor;
use Modules\AiGovernance\Infrastructure\Llm\LlmProviderFactory;
use Modules\AiGovernance\Models\TenantAiPolicy;
use Modules\AiGovernance\Policies\AiGovernancePolicy;

/**
 * Mod 208 — AI governance and PII gateway (nLPD / GDPR / EU AI Act): reversible pseudonymisation proxy, sovereign LLM router, token budgets and the
 * immutable transparency register with the human in the loop workflow (Issue #454).
 */
final class AiGovernanceServiceProvider extends ServiceProvider
{
    public function register(): void
    {
        $this->app->singleton(ReversiblePiiDetectorAndRedactor::class);
        $this->app->singleton(LlmProviderFactory::class);
    }

    public function boot(): void
    {
        $this->loadRoutesFrom(__DIR__.'/../../routes/api.php');

        // The abilities (view, managePolicies, ...) are asked against the policy anchor, no record is involved.
        Gate::policy(TenantAiPolicy::class, AiGovernancePolicy::class);

        Event::listen(TokenBudgetThresholdReachedEvent::class, static function (TokenBudgetThresholdReachedEvent $event): void {
            Log::notice('AI token budget threshold reached', [
                'tenant_id' => $event->tenantId,
                'budget_id' => $event->budgetId,
                'level' => $event->level,
                'percent' => $event->percent,
                'measure' => $event->measure,
                'billing_period' => $event->billingPeriod,
            ]);
        });
    }
}
