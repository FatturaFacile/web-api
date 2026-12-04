<?php

declare(strict_types=1);

namespace Modules\HumanResources\Enums;

/**
 * The Italian permesso di soggiorno types of non-EU employees.
 */
enum ResidencePermitType: string
{
    case Employment = 'employment';
    case SelfEmployment = 'self_employment';
    case FamilyReasons = 'family_reasons';
    case Study = 'study';
    case Research = 'research';
    case EuLongTerm = 'eu_long_term';
    case EuBlueCard = 'eu_blue_card';
    case Other = 'other';

    /**
     * The EU long-term residence permit has no expiry of its own to renew every few years; the other types expire.
     */
    public function expires(): bool
    {
        return $this !== self::EuLongTerm;
    }
}
