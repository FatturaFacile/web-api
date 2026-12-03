<?php

declare(strict_types=1);

namespace Modules\DynamicMultiCurrencyPricing\Domain\Enums;

use Modules\DynamicMultiCurrencyPricing\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a margin protection alert: blocked until a manager unlocks or rejects it.
 */
enum MarginAlertStatus: string
{
    use HasValues;

    case BLOCKED = 'BLOCKED';
    case APPROVED_OVERRIDE = 'APPROVED_OVERRIDE';
    case REJECTED = 'REJECTED';
}
