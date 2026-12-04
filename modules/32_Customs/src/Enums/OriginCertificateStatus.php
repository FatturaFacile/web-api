<?php

declare(strict_types=1);

namespace Modules\Customs\Enums;

/**
 * An issued certificate is valid until it is cancelled, or replaced by a new one (a duplicate or a correction).
 */
enum OriginCertificateStatus: string
{
    case Issued = 'issued';
    case Cancelled = 'cancelled';
    case Replaced = 'replaced';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
