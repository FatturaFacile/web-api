<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\ValueObjects;

use Illuminate\Support\Str;
use InvalidArgumentException;
use Stringable;

/**
 * Identifier of a group cash pool structure (UUID).
 */
final readonly class PoolId implements Stringable
{
    private function __construct(public string $value) {}

    public static function fromString(string $value): self
    {
        if (! Str::isUuid($value)) {
            throw new InvalidArgumentException("Invalid PoolId [{$value}].");
        }

        return new self(strtolower($value));
    }

    public function equals(self $other): bool
    {
        return $this->value === $other->value;
    }

    public function __toString(): string
    {
        return $this->value;
    }
}
