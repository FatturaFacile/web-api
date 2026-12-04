<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Domain\Enums;

/**
 * Lifecycle of an NSO order in the internal tracking (Ricevuto, Accettato, Rifiutato, Modificato, Annullato, Fatturato).
 */
enum NsoOrderStatus: string
{
    case Received = 'received';
    case Accepted = 'accepted';
    case Rejected = 'rejected';
    case Modified = 'modified';
    case Cancelled = 'cancelled';
    case Invoiced = 'invoiced';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
