<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Domain\ValueObjects;

use DateTimeImmutable;

/**
 * Result of the calculation of a statutory term: the arithmetic due date and the date after the holiday roll-forward.
 */
final readonly class DeadlineComputation
{
    public function __construct(
        public DateTimeImmutable $startDate,
        public DateTimeImmutable $rawDueDate,
        public DateTimeImmutable $dueDate,
        public bool $calendarAdjusted,
    ) {}
}
