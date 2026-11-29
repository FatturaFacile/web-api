<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Enums;

/**
 * Lifecycle of a load unit (LPN / SSCC).
 */
enum LoadUnitStatus: string
{
    case Created = 'created';
    case Open = 'open';
    case Sealed = 'sealed';
    case Stored = 'stored';
    case InTransit = 'in_transit';
    case Staged = 'staged';
    case Shipped = 'shipped';
    case Consumed = 'consumed';
    case Damaged = 'damaged';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /**
     * States in which the content of the unit can still change.
     *
     * @return list<string>
     */
    public static function editable(): array
    {
        return [self::Created->value, self::Open->value, self::Stored->value];
    }

    /**
     * Final states: the unit no longer holds stock in the warehouse.
     *
     * @return list<string>
     */
    public static function terminal(): array
    {
        return [self::Shipped->value, self::Consumed->value];
    }
}
