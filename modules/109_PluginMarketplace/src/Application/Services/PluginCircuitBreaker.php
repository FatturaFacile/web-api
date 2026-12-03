<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Application\Services;

use DateTimeImmutable;
use Illuminate\Support\Carbon;
use Modules\PluginMarketplace\Domain\Repositories\TenantInstalledPluginRepository;
use Modules\PluginMarketplace\Domain\Services\CircuitBreakerPolicy;
use Modules\PluginMarketplace\Domain\ValueObjects\CircuitSnapshot;
use Modules\PluginMarketplace\Models\TenantInstalledPlugin;

/**
 * Persists the circuit breaker of an installed plugin: failures in a row open it (the plugin is skipped, the core keeps working), after the cool-down one
 * HALF_OPEN probe decides whether it closes again, and the administrator can reset it by hand.
 */
final class PluginCircuitBreaker
{
    public function __construct(
        private readonly CircuitBreakerPolicy $policy,
        private readonly TenantInstalledPluginRepository $installed,
    ) {}

    public function policy(): CircuitBreakerPolicy
    {
        return $this->policy;
    }

    public function isAvailable(TenantInstalledPlugin $installed): bool
    {
        return $this->policy->isAvailable($this->snapshot($installed), $this->now());
    }

    /** Called right before an execution: moves an OPEN circuit past its cool-down to HALF_OPEN. */
    public function beforeCall(TenantInstalledPlugin $installed): void
    {
        $current = $this->snapshot($installed);
        $next = $this->policy->beforeCall($current, $this->now());

        if ($next->state !== $current->state) {
            $this->apply($installed, $next);
        }
    }

    public function recordSuccess(TenantInstalledPlugin $installed): void
    {
        $snapshot = $this->snapshot($installed);

        if ($snapshot->consecutiveFailures > 0 || $snapshot->state !== CircuitSnapshot::closed()->state) {
            $this->apply($installed, $this->policy->onSuccess());
        }
    }

    public function recordFailure(TenantInstalledPlugin $installed): void
    {
        $this->apply($installed, $this->policy->onFailure($this->snapshot($installed), $this->now()));
    }

    public function reset(TenantInstalledPlugin $installed): void
    {
        $this->apply($installed, CircuitSnapshot::closed());
    }

    private function snapshot(TenantInstalledPlugin $installed): CircuitSnapshot
    {
        return new CircuitSnapshot(
            $installed->circuit_breaker_state,
            $installed->consecutive_failures,
            $installed->circuit_opened_at === null ? null : DateTimeImmutable::createFromInterface($installed->circuit_opened_at),
        );
    }

    private function apply(TenantInstalledPlugin $installed, CircuitSnapshot $snapshot): void
    {
        $installed->circuit_breaker_state = $snapshot->state;
        $installed->consecutive_failures = $snapshot->consecutiveFailures;
        $installed->circuit_opened_at = $snapshot->openedAt === null ? null : Carbon::instance($snapshot->openedAt);
        $this->installed->save($installed);
    }

    private function now(): DateTimeImmutable
    {
        return DateTimeImmutable::createFromInterface(Carbon::now());
    }
}
