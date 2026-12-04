<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Enums;

/**
 * The guided warehouse flows a terminal runs. `Lookup` is a plain scan outside any flow (the inspector).
 */
enum ScanWorkflow: string
{
    case Lookup = 'lookup';
    case Receiving = 'receiving';
    case Putaway = 'putaway';
    case Picking = 'picking';
    case Packing = 'packing';
    case InventoryCount = 'inventory_count';
    case Transfer = 'transfer';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    /**
     * The flows that post stock or change a record (everything but the inspector).
     *
     * @return list<string>
     */
    public static function guided(): array
    {
        return array_values(array_map(
            static fn (self $case): string => $case->value,
            array_filter(self::cases(), static fn (self $case): bool => $case !== self::Lookup),
        ));
    }
}
