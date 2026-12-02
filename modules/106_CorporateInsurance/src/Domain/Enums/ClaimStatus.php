<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum ClaimStatus: string
{
    use HasValues;

    case Open = 'OPEN';
    case UnderAppraisal = 'UNDER_APPRAISAL';
    case Approved = 'APPROVED';
    case PartiallySettled = 'PARTIALLY_SETTLED';
    case Closed = 'CLOSED';
    case Rejected = 'REJECTED';
}
