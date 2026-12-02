<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Enums;

use Modules\IndustrialCostAccounting\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of an allocation run.
 */
enum RunStatus: string
{
    use HasValues;

    case DRAFT = 'DRAFT';
    case SIMULATED = 'SIMULATED';
    case CLOSED = 'CLOSED';
    case EXPORTED = 'EXPORTED';
}
