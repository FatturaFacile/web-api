<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\Enums;

use Modules\JobCostAllocation\Domain\Enums\Concerns\HasValues;

/** Nature of an allocated amount: indirect labour and industrial overhead feed the 2nd margin, general and administrative the 3rd. */
enum PostingType: string
{
    use HasValues;

    case IndirectLabor = 'indirect_labor';
    case IndustrialOverhead = 'industrial_overhead';
    case GeneralAdmin = 'general_admin';
}
