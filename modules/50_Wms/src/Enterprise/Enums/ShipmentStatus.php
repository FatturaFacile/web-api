<?php

declare(strict_types=1);

namespace Modules\Wms\Enterprise\Enums;

/**
 * Lifecycle of an outbound shipment: draft, labelled, put on a carrier manifest, dispatched.
 */
enum ShipmentStatus: string
{
    case Draft = 'draft';
    case Labelled = 'labelled';
    case Manifested = 'manifested';
    case Dispatched = 'dispatched';
    case Cancelled = 'cancelled';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
