<?php

declare(strict_types=1);

namespace Modules\PluginMarketplace\Domain\ValueObjects;

use DateTimeImmutable;
use Modules\PluginMarketplace\Domain\Enums\CircuitState;

/**
 * Immutable state of a circuit breaker (state, consecutive failures, opening time).
 */
final readonly class CircuitSnapshot
{
    public function __construct(
        public CircuitState $state,
        public int $consecutiveFailures,
        public ?DateTimeImmutable $openedAt,
    ) {}

    public static function closed(): self
    {
        return new self(CircuitState::Closed, 0, null);
    }
}
