<?php

declare(strict_types=1);

namespace Modules\MasterDataManagement\Domain\Enums;

enum VatActiveStatus: string
{
    case Active = 'Active';
    case Inactive = 'Inactive';
    case Liquidation = 'Liquidation';
    case Ceased = 'Ceased';
    case Unknown = 'Unknown';

    /**
     * Maps a registry company status (Attiva, In Liquidazione, Cessata, aktiv, radiée…) to the normalised status.
     */
    public static function fromRegistryText(?string $text): self
    {
        $flat = mb_strtolower(trim((string) $text));

        return match (true) {
            $flat === '' => self::Unknown,
            (bool) preg_match('/liquidaz|liquidation|auflös|in liquid/u', $flat) => self::Liquidation,
            (bool) preg_match('/cessat|radiat|gelöscht|radi[eé]e|cancell|ceased|deleted|erlosch/u', $flat) => self::Ceased,
            (bool) preg_match('/inattiv|inactive|inaktiv|sospes/u', $flat) => self::Inactive,
            (bool) preg_match('/attiv|active|aktiv|actif|bestehend|existing/u', $flat) => self::Active,
            default => self::Unknown,
        };
    }
}
