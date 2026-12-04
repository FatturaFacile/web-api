<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Enums;

/**
 * Consent of a company to take part in a purchasing consortium: invited by the coordinator, then accepted or declined by the company itself; an accepted
 * member can withdraw. Only accepted members contribute demand and receive an allocation.
 */
enum ConsortiumMemberStatus: string
{
    case Invited = 'INVITED';
    case Accepted = 'ACCEPTED';
    case Declined = 'DECLINED';
    case Withdrawn = 'WITHDRAWN';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
