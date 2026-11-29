<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Values;

/**
 * A stock candidate: a commercial bar/sheet type (unlimited or limited availability) or one concrete reusable remnant.
 */
final readonly class StockUnit
{
    public const string PROFILE = 'PROFILE';

    public const string REMNANT = 'REMNANT';

    /**
     * @param  list<array{x: float, y: float, width: float, height: float, type?: string}>  $defects  surface defect boxes (sheet coordinates)
     */
    public function __construct(
        public string $key,
        public string $source,
        public string $refId,
        public float $length,
        public float $width,
        public float $thickness,
        public float $unitCost,
        public ?int $available = null,
        public array $defects = [],
        public ?string $barcode = null,
    ) {}

    public function isRemnant(): bool
    {
        return $this->source === self::REMNANT;
    }

    public function area(): float
    {
        return $this->length * max($this->width, 0.0);
    }

    /**
     * Value of one millimetre (1D) or square millimetre (2D) of this stock; used to value generated remnants.
     */
    public function unitValuePerMeasure(bool $linear): float
    {
        $measure = $linear ? $this->length : $this->area();

        return $measure > 0 ? $this->unitCost / $measure : 0.0;
    }
}
