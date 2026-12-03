<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\ValueObjects;

use Carbon\CarbonImmutable;

/**
 * What happened to a ticket since it was opened, as far as its SLA timers care: the response, the resolution and the pauses (the clock stops while the
 * ticket waits for the customer; an open pause has no end).
 */
final readonly class SlaProgress
{
    /**
     * @param  list<array{from: CarbonImmutable, to: CarbonImmutable|null}>  $pauses
     */
    public function __construct(
        public CarbonImmutable $startedAt,
        public ?CarbonImmutable $firstResponseAt = null,
        public ?CarbonImmutable $resolvedAt = null,
        public array $pauses = [],
    ) {}

    public function isPaused(): bool
    {
        foreach ($this->pauses as $pause) {
            if ($pause['to'] === null) {
                return true;
            }
        }

        return false;
    }
}
