<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum DeferralStatus: string
{
    use HasValues;

    case Pending = 'pending';
    case Posted = 'posted';
}
