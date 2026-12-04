<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Enums;

/**
 * The vertical lift module (VLM) makers the WMS has a gateway driver for.
 */
enum VlmVendor: string
{
    case Modula = 'modula';
    case Kardex = 'kardex';
    case Haenel = 'haenel';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
