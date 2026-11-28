<?php

declare(strict_types=1);

namespace Modules\EyewearManufacturing\Domain\Enums;

/**
 * Stage of the chained subcontracting workflow of a frame, in production order.
 */
enum ProductionStage: string
{
    case CNC_MILLING = 'CNC_MILLING';
    case TUMBLING = 'TUMBLING';
    case CORE_WIRE_INSERTION = 'CORE_WIRE_INSERTION';
    case SOLDERING = 'SOLDERING';
    case PLATING_COLORING = 'PLATING_COLORING';
    case LENS_EDGING_ASSEMBLY = 'LENS_EDGING_ASSEMBLY';
    case LASER_MARKING_QC = 'LASER_MARKING_QC';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public function order(): int
    {
        return (int) array_search($this, self::cases(), true) + 1;
    }

    public function expectedScrapPercent(): float
    {
        return (float) config('eyewear.stage_scrap_percent.'.$this->value, 0.0);
    }

    public function days(): int
    {
        return (int) config('eyewear.stage_days.'.$this->value, 1);
    }

    /** The stages that follow this one in the chain. */
    public function next(): ?self
    {
        return self::cases()[$this->order()] ?? null;
    }
}
