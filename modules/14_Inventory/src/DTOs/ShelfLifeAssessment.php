<?php

declare(strict_types=1);

namespace Modules\Inventory\DTOs;

use Modules\Inventory\Enums\ShelfLifeTrafficLight;

/**
 * The remaining life of a lot on a reference date. All figures are null when the lot has no governing date.
 */
final readonly class ShelfLifeAssessment
{
    public function __construct(
        public ?string $governingDate,
        public ?int $remainingDays,
        public ?int $totalDays,
        public ?float $residualPercent,
        public ?ShelfLifeTrafficLight $trafficLight,
    ) {}

    public function isExpired(): bool
    {
        return $this->remainingDays !== null && $this->remainingDays < 0;
    }

    /**
     * @return array{governing_date: ?string, remaining_days: ?int, total_days: ?int, residual_percent: ?float, traffic_light: ?string}
     */
    public function toArray(): array
    {
        return [
            'governing_date' => $this->governingDate,
            'remaining_days' => $this->remainingDays,
            'total_days' => $this->totalDays,
            'residual_percent' => $this->residualPercent,
            'traffic_light' => $this->trafficLight?->value,
        ];
    }
}
