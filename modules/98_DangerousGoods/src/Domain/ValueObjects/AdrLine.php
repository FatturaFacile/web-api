<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\ValueObjects;

use Modules\DangerousGoods\Domain\Enums\QuantityBasis;

/**
 * A dangerous goods line of a transport unit (delivery note, order draft, multi-drop tour): the ADR classification of the product and the quantity moved.
 * The quantity is expressed in sales units; the net content of one unit and its density turn it into the quantity of the 1,000 point rule (ADR 1.1.3.6.3):
 * kilograms for solids and liquefied gases, litres for liquids and compressed gases, net explosive mass for the articles of class 1.
 */
final readonly class AdrLine
{
    /**
     * @param  list<string>  $labels  subsidiary danger labels (without the main class)
     * @param  array<string, string>  $properShippingNames  by language (it, de, fr, en)
     * @param  array<string, string>  $technicalNames  by language, for the N.O.S. entries
     */
    public function __construct(
        public string $key,
        public ?string $productId,
        public string $label,
        public string $unNumber,
        public string $hazardClass,
        public array $labels,
        public ?string $packingGroup,
        public ?string $classificationCode,
        public int $transportCategory,
        public ?string $tunnelCode,
        public QuantityBasis $basis,
        public float $quantity,
        public float $contentPerUnit = 1.0,
        public ?QuantityBasis $contentUnit = null,
        public ?float $densityKgL = null,
        public bool $isLimitedQuantity = false,
        public bool $isExceptedQuantity = false,
        public bool $environmentallyHazardous = false,
        public ?float $netExplosiveMassKg = null,
        public array $properShippingNames = [],
        public array $technicalNames = [],
    ) {}

    /** Limited (ADR 3.4) and excepted (ADR 3.5) quantities stay out of the 1,000 point sum. */
    public function isExemptedQuantity(): bool
    {
        return $this->isLimitedQuantity || $this->isExceptedQuantity;
    }

    /** True when the unit of the content differs from the basis of the category and there is no density to convert it. */
    public function needsDensity(): bool
    {
        return ! $this->usesExplosiveMass() && ($this->contentUnit ?? $this->basis) !== $this->basis && ($this->densityKgL === null || $this->densityKgL <= 0.0);
    }

    /** Net quantity in the basis of the 1,000 point rule (kg or litres). */
    public function netQuantity(): float
    {
        if ($this->usesExplosiveMass()) {
            return round($this->quantity * (float) $this->netExplosiveMassKg, 6);
        }

        return round($this->convert($this->quantity * $this->contentPerUnit, $this->contentUnit ?? $this->basis, $this->basis), 6);
    }

    /** Net mass in kilograms (litres go through the density; without it one litre counts as one kilogram). */
    public function netMassKg(): float
    {
        if ($this->usesExplosiveMass()) {
            return round($this->quantity * (float) $this->netExplosiveMassKg, 6);
        }

        return round($this->convert($this->quantity * $this->contentPerUnit, $this->contentUnit ?? $this->basis, QuantityBasis::Kilograms), 6);
    }

    private function usesExplosiveMass(): bool
    {
        return str_starts_with($this->hazardClass, '1') && $this->netExplosiveMassKg !== null && $this->netExplosiveMassKg > 0.0;
    }

    private function convert(float $value, QuantityBasis $from, QuantityBasis $to): float
    {
        if ($from === $to) {
            return $value;
        }

        $density = $this->densityKgL !== null && $this->densityKgL > 0.0 ? $this->densityKgL : 1.0;

        return $from === QuantityBasis::Litres ? $value * $density : $value / $density;
    }
}
