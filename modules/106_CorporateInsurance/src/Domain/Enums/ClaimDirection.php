<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum ClaimDirection: string
{
    use HasValues;

    case ActiveDamageSuffered = 'ACTIVE_DAMAGE_SUFFERED';
    case PassiveThirdPartyLiability = 'PASSIVE_THIRD_PARTY_LIABILITY';
}
