<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Enums;

/**
 * How the lines of a wave are grouped into pick tasks.
 */
enum PickingStrategy: string
{
    case Wave = 'wave';
    case Batch = 'batch';
    case Cluster = 'cluster';
    case Zone = 'zone';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
