<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\ValueObjects;

use Modules\WorkshopTireShop\Domain\Enums\AlertSeverity;
use Modules\WorkshopTireShop\Domain\Enums\WheelPosition;

/**
 * Structured warning about the tread depth of one wheel.
 */
final readonly class TreadAlert
{
    public const string BELOW_LEGAL_MINIMUM = 'tread.below_legal_minimum';

    public const string BELOW_WINTER_RECOMMENDED = 'tread.below_winter_recommended';

    public function __construct(
        public WheelPosition $position,
        public string $code,
        public AlertSeverity $severity,
        public float $depthMm,
        public float $thresholdMm,
    ) {}

    /**
     * @return array{code: string, severity: string, position: string, position_code: string, depth_mm: float, threshold_mm: float}
     */
    public function toArray(): array
    {
        return [
            'code' => $this->code, 'severity' => $this->severity->value, 'position' => $this->position->value, 'position_code' => $this->position->labelCode(),
            'depth_mm' => $this->depthMm, 'threshold_mm' => $this->thresholdMm,
        ];
    }
}
