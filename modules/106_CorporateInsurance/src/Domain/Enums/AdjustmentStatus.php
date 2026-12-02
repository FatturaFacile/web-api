<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum AdjustmentStatus: string
{
    use HasValues;

    case Draft = 'DRAFT';
    case Certified = 'CERTIFIED';
    case Submitted = 'SUBMITTED';
    case InvoicedSettled = 'INVOICED_SETTLED';
}
