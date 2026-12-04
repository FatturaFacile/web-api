<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\ValueObjects;

/**
 * Outcome of the 1,000 point rule (ADR 1.1.3.6) for a transport unit.
 */
final readonly class PointsResult
{
    /**
     * @param  array<int, array{category: int, multiplier: int|null, net_quantity: float, points: float, lines: int}>  $categoryBreakdown  keyed by category 0 to 4
     * @param  list<array{key: string, label: string, category: int, net_quantity: float, points: float|null, exempted_quantity: bool}>  $lines
     * @param  list<array{code: string, context: array<string, mixed>}>  $warnings
     * @param  list<string>  $requirements  ORANGE_PLATES, ADR_EQUIPMENT_KIT, WRITTEN_INSTRUCTIONS, DRIVER_CFP_ADR
     */
    public function __construct(
        public float $totalPoints,
        public bool $requiresFullAdr,
        public bool $hasCategoryZero,
        public array $categoryBreakdown,
        public array $lines,
        public ?string $restrictiveTunnelCode,
        public float $limitedQuantityGrossKg,
        public bool $limitedQuantityLimitExceeded,
        public array $warnings,
        public array $requirements,
        public float $threshold,
    ) {}

    /** At or under the threshold and without category 0 goods: the transport is exempt from the full ADR. */
    public function isExempt(): bool
    {
        return ! $this->requiresFullAdr;
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(): array
    {
        return [
            'total_points' => $this->totalPoints,
            'threshold' => $this->threshold,
            'requires_full_adr' => $this->requiresFullAdr,
            'is_1000_points_exempt' => $this->isExempt(),
            'has_category_zero' => $this->hasCategoryZero,
            'category_breakdown' => array_values($this->categoryBreakdown),
            'lines' => $this->lines,
            'restrictive_tunnel_code' => $this->restrictiveTunnelCode,
            'limited_quantity_gross_kg' => $this->limitedQuantityGrossKg,
            'limited_quantity_limit_exceeded' => $this->limitedQuantityLimitExceeded,
            'warnings' => $this->warnings,
            'requirements' => $this->requirements,
        ];
    }
}
