<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * How a breached SLA target is compensated.
 */
enum PenaltyType: string
{
    use HasValues;

    case NONE = 'none';
    case PERCENT_OF_FEE = 'percent_of_fee';
    case FIXED = 'fixed';
}
