<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Values;

/**
 * One physical piece to cut (a demand item expanded by its quantity). Dimensions in millimetres:
 * `length` runs along the bar / the sheet X axis (grain axis), `width` across it.
 */
final readonly class Piece
{
    /**
     * @param  list<array{0: float, 1: float}>|null  $polygon  closed contour of the true shape, origin independent
     */
    public function __construct(
        public string $itemId,
        public int $index,
        public float $length,
        public float $width = 0.0,
        public float $leftAngle = 90.0,
        public float $rightAngle = 90.0,
        public string $grain = 'None',
        public ?array $polygon = null,
        public ?string $reference = null,
        public ?string $assembly = null,
    ) {}

    public function flipped(): self
    {
        return new self($this->itemId, $this->index, $this->length, $this->width, $this->rightAngle, $this->leftAngle, $this->grain, $this->polygon, $this->reference, $this->assembly);
    }

    public function hasMiter(): bool
    {
        return abs($this->leftAngle - 90.0) > 0.001 || abs($this->rightAngle - 90.0) > 0.001;
    }

    public function area(): float
    {
        return $this->length * $this->width;
    }
}
