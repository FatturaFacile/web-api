<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Consortium / scheme that owns a tariff: CONAI (Italy) and the Swiss advance recycling fee schemes (vRG / TAR).
 */
enum TariffScheme: string
{
    use HasValues;

    case Conai = 'CONAI';
    case Swico = 'SWICO';
    case Sens = 'SENS';
    case Inobat = 'INOBAT';
    case VetroSwiss = 'VETROSWISS';

    public function country(): string
    {
        return $this === self::Conai ? 'IT' : 'CH';
    }
}
