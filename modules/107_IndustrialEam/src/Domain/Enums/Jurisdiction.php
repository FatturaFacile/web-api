<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

enum Jurisdiction: string
{
    use HasValues;

    case ChSuva = 'CH_SUVA';
    case ItDlgs81 = 'IT_DLGS81';

    public static function forCountry(?string $country): self
    {
        return strtoupper((string) $country) === 'CH' ? self::ChSuva : self::ItDlgs81;
    }
}
