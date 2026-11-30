<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\ValueObjects;

use Modules\SoftwareMspOperations\Domain\Enums\SlaPhase;
use Modules\SoftwareMspOperations\Domain\Enums\TargetOutcome;

/**
 * State of the two SLA targets of a ticket at a moment: elapsed (pauses excluded), remaining, share of the target used and the outcome.
 */
final readonly class SlaSnapshot
{
    public function __construct(
        public SlaPhase $phase,
        public int $frtTargetMinutes,
        public int $frtElapsedMinutes,
        public TargetOutcome $frtOutcome,
        public bool $frtWarning,
        public int $resolutionTargetMinutes,
        public int $resolutionElapsedMinutes,
        public TargetOutcome $resolutionOutcome,
        public bool $resolutionWarning,
    ) {}

    public function frtRemainingMinutes(): int
    {
        return $this->frtTargetMinutes - $this->frtElapsedMinutes;
    }

    public function resolutionRemainingMinutes(): int
    {
        return $this->resolutionTargetMinutes - $this->resolutionElapsedMinutes;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'phase' => $this->phase->value,
            'frt' => [
                'target_minutes' => $this->frtTargetMinutes,
                'elapsed_minutes' => $this->frtElapsedMinutes,
                'remaining_minutes' => $this->frtRemainingMinutes(),
                'outcome' => $this->frtOutcome->value,
                'warning' => $this->frtWarning,
            ],
            'resolution' => [
                'target_minutes' => $this->resolutionTargetMinutes,
                'elapsed_minutes' => $this->resolutionElapsedMinutes,
                'remaining_minutes' => $this->resolutionRemainingMinutes(),
                'outcome' => $this->resolutionOutcome->value,
                'warning' => $this->resolutionWarning,
            ],
        ];
    }
}
