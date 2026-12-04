<?php

declare(strict_types=1);

namespace Modules\Wms\Scanning\Enums;

/**
 * What the server does with an offline event the rules refused, before it reaches the supervisor console.
 *
 *  - Manual: the event stays a conflict for a supervisor (the default).
 *  - ServerWins: the server state stands, the offline event is dropped.
 *  - LastWriteWins: the newer write by the client timestamp stands. A competing write of another device scanned later drops the
 *    event; otherwise the event is applied again with the overrides allowed.
 *  - MergeQuantities: a count event is applied again as an addition to the current count instead of a replacement.
 */
enum ConflictPolicy: string
{
    case Manual = 'manual';
    case ServerWins = 'server_wins';
    case LastWriteWins = 'last_write_wins';
    case MergeQuantities = 'merge_quantities';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }

    public static function fromStored(?string $value): self
    {
        return $value === null ? self::Manual : (self::tryFrom($value) ?? self::Manual);
    }
}
