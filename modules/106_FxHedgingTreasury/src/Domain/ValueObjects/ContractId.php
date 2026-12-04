<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\ValueObjects;

use Illuminate\Support\Str;
use InvalidArgumentException;
use Stringable;

/**
 * Identifier of an FX derivative contract (UUID).
 */
final readonly class ContractId implements Stringable
{
    private function __construct(public string $value) {}

    public static function fromString(string $value): self
    {
        if (! Str::isUuid($value)) {
            throw new InvalidArgumentException("Invalid ContractId [{$value}].");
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
