<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\ValueObjects;

use Modules\Procurement\Support\Decimal;

/**
 * A vendor rating score: a decimal string between 0 and 100 with two decimals.
 */
final readonly class Score
{
    private function __construct(public string $value) {}

    /**
     * Normalises any numeric string to two decimals and clamps it to 0..100.
     */
    public static function of(string $value): self
    {
        $rounded = Decimal::round($value, 2);

        if (Decimal::cmp($rounded, '0', 2) < 0) {
            $rounded = Decimal::of('0', 2);
        }

        if (Decimal::cmp($rounded, '100', 2) > 0) {
            $rounded = Decimal::of('100', 2);
        }

        return new self($rounded);
    }

    public function atLeast(string $threshold): bool
    {
        return Decimal::cmp($this->value, $threshold, 2) >= 0;
    }

    public function minus(self $other): string
    {
        return Decimal::sub($this->value, $other->value, 2);
    }

    public function __toString(): string
    {
        return $this->value;
    }
}
