<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\ValueObjects;

use Modules\SoftwareMspOperations\Domain\Enums\MultiplierMode;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Enums\TimeBand;

/**
 * Rules a prepaid-hours contract applies to the time worked on a ticket.
 */
final readonly class DeductionPolicy
{
    /**
     * @param  int  $incrementMinutes  worked time is rounded up to a multiple of this (1 = no rounding)
     * @param  int  $graceMinutes  a call up to this many minutes is free (0 = no grace)
     * @param  array<string, string>  $bandMultipliers  multiplier per time band value
     * @param  array<string, string>  $priorityMultipliers  multiplier per priority value
     */
    public function __construct(
        public int $incrementMinutes,
        public int $graceMinutes,
        public array $bandMultipliers,
        public array $priorityMultipliers,
        public MultiplierMode $mode = MultiplierMode::HIGHEST,
    ) {}

    public function bandMultiplier(TimeBand $band): string
    {
        return $this->bandMultipliers[$band->value] ?? '1';
    }

    public function priorityMultiplier(TicketPriority $priority): string
    {
        return $this->priorityMultipliers[$priority->value] ?? '1';
    }
}
