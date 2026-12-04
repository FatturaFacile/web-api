<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * How a party share is computed.
 */
enum FeeRuleType: string
{
    use HasValues;

    case PERCENTAGE = 'percentage';
    case FIXED = 'fixed';
}
