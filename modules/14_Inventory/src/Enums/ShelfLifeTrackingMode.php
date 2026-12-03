<?php

declare(strict_types=1);

namespace Modules\Inventory\Enums;

/**
 * How an item's stock leaves the warehouse with respect to dates. `fefo_strict` forbids any pick out of expiry order
 * unless a manager overrides it; `fefo` only warns.
 */
enum ShelfLifeTrackingMode: string
{
    case None = 'none';
    case Fifo = 'fifo';
    case Fefo = 'fefo';
    case FefoStrict = 'fefo_strict';

    public function isFefo(): bool
    {
        return $this === self::Fefo || $this === self::FefoStrict;
    }

    public function pickingStrategy(): ?PickingStrategy
    {
        return match ($this) {
            self::None => null,
            self::Fifo => PickingStrategy::Fifo,
            self::Fefo, self::FefoStrict => PickingStrategy::Fefo,
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
