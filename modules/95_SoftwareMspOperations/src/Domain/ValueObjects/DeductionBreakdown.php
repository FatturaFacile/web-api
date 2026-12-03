<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\ValueObjects;

use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Enums\TimeBand;

/**
 * Result of a deduction: raw minutes worked, the grace applied, the rounded minutes, the multiplier and the hours taken from the balance.
 */
final readonly class DeductionBreakdown
{
    public function __construct(
        public int $rawMinutes,
        public bool $graceApplied,
        public int $roundedMinutes,
        public TimeBand $band,
        public TicketPriority $priority,
        public string $bandMultiplier,
        public string $priorityMultiplier,
        public string $multiplier,
        public string $deductedHours,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'raw_minutes' => $this->rawMinutes,
            'grace_applied' => $this->graceApplied,
            'rounded_minutes' => $this->roundedMinutes,
            'time_band' => $this->band->value,
            'priority' => $this->priority->value,
            'band_multiplier' => (float) $this->bandMultiplier,
            'priority_multiplier' => (float) $this->priorityMultiplier,
            'multiplier' => (float) $this->multiplier,
            'deducted_hours' => (float) $this->deductedHours,
        ];
    }
}
