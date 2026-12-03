<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of an allocation run.
 */
enum RunStatus: string
{
    use HasValues;

    case DRAFT = 'DRAFT';
    case SIMULATED = 'SIMULATED';
    case APPROVED = 'APPROVED';
    case INVOICED = 'INVOICED';
    case REVERSED = 'REVERSED';
}
