<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Enums;

use Modules\MultiBranch\Domain\Enums\Concerns\HasValues;

enum FiscalJurisdiction: string
{
    use HasValues;

    case It = 'IT';
    case Ch = 'CH';

    /** Any country other than Switzerland and Liechtenstein follows the Italian rules (the tenant default is Italy). */
    public static function fromCountry(?string $country): self
    {
        return in_array(strtoupper((string) $country), ['CH', 'LI'], true) ? self::Ch : self::It;
    }
}
