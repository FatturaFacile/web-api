<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Direction of the cross-border axis a benchmark study applies to.
 */
enum JurisdictionAxis: string
{
    use HasValues;

    case CH_IT = 'CH_IT';
    case IT_CH = 'IT_CH';
    case DOMESTIC = 'DOMESTIC';
}
