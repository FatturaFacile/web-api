<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Enums;

/**
 * The legal framework an envelope is signed under.
 */
enum Jurisdiction: string
{
    case Eidas = 'eIDAS';
    case Zertes = 'ZertES';

    /** Cross-border CH-IT contracts: the signature has to satisfy ZertES and eIDAS together. */
    case Dual = 'DUAL';

    /**
     * The single frameworks a jurisdiction is made of: a provider issues a dual signature only when it can issue the tier under each.
     *
     * @return list<self>
     */
    public function components(): array
    {
        return $this === self::Dual ? [self::Eidas, self::Zertes] : [$this];
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $jurisdiction): string => $jurisdiction->value, self::cases());
    }
}
