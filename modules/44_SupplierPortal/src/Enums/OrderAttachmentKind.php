<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * What a technical file shared with the supplier is.
 */
enum OrderAttachmentKind: string
{
    case Drawing = 'drawing';
    case Specification = 'specification';
    case Certificate = 'certificate';
    case Other = 'other';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
