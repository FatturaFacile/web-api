<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum AwardPaymentStatus: string
{
    use HasValues;

    case CALCULATED = 'CALCULATED';
    case APPROVED = 'APPROVED';
    case PAID = 'PAID';
}
