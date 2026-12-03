<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\Services;

use DateTimeImmutable;
use Modules\PluginMarketplace\Domain\Enums\CircuitState;
use Modules\PluginMarketplace\Domain\ValueObjects\CircuitSnapshot;

/**
 * Transitions of the circuit breaker, free of any storage: the failures counted in a row open the circuit at the threshold; after the cool-down the next
 * call is a HALF_OPEN probe whose success closes the circuit and whose failure opens it again.
 */
final class CircuitBreakerPolicy
{
    public function __construct(private readonly int $failureThreshold, private readonly int $cooldownSeconds) {}

    public function failureThreshold(): int
    {
        return $this->failureThreshold;
    }

    public function cooldownSeconds(): int
    {
        return $this->cooldownSeconds;
    }

    /** Whether the plugin can be called now (an OPEN circuit past its cool-down can be probed). */
    public function isAvailable(CircuitSnapshot $snapshot, DateTimeImmutable $now): bool
    {
        return match ($snapshot->state) {
            CircuitState::Closed, CircuitState::HalfOpen => true,
            CircuitState::Open => $this->cooldownElapsed($snapshot, $now),
        };
    }

    /** The snapshot to run the next call with: an OPEN circuit past its cool-down becomes HALF_OPEN. */
    public function beforeCall(CircuitSnapshot $snapshot, DateTimeImmutable $now): CircuitSnapshot
    {
        if ($snapshot->state === CircuitState::Open && $this->cooldownElapsed($snapshot, $now)) {
            return new CircuitSnapshot(CircuitState::HalfOpen, $snapshot->consecutiveFailures, $snapshot->openedAt);
        }

        return $snapshot;
    }

    public function onSuccess(): CircuitSnapshot
    {
        return CircuitSnapshot::closed();
    }

    public function onFailure(CircuitSnapshot $snapshot, DateTimeImmutable $now): CircuitSnapshot
    {
        $failures = $snapshot->consecutiveFailures + 1;

        if ($snapshot->state === CircuitState::HalfOpen || $failures >= $this->failureThreshold) {
            return new CircuitSnapshot(CircuitState::Open, $failures, $now);
        }

        return new CircuitSnapshot($snapshot->state, $failures, $snapshot->openedAt);
    }

    private function cooldownElapsed(CircuitSnapshot $snapshot, DateTimeImmutable $now): bool
    {
        return $snapshot->openedAt === null || $now->getTimestamp() - $snapshot->openedAt->getTimestamp() >= $this->cooldownSeconds;
    }
}
