<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum AnnuityPaymentStatus: string
{
    use HasValues;

    case UPCOMING = 'UPCOMING';
    case DUE_SOON = 'DUE_SOON';
    case IN_GRACE_PERIOD = 'IN_GRACE_PERIOD';
    case PAID = 'PAID';
    case WAIVED_ABANDONED = 'WAIVED_ABANDONED';
    case LAPSED = 'LAPSED';
}
