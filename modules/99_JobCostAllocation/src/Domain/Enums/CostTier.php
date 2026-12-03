<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\Enums;

use Modules\JobCostAllocation\Domain\Enums\Concerns\HasValues;

/** Where an overhead pool lands in the margin ladder: technical / industrial overhead hits the 2nd margin, general and administrative the 3rd. */
enum CostTier: string
{
    use HasValues;

    case IndustrialOverhead = 'industrial_overhead';
    case GeneralAdmin = 'general_admin';

    public function postingType(): PostingType
    {
        return match ($this) {
            self::IndustrialOverhead => PostingType::IndustrialOverhead,
            self::GeneralAdmin => PostingType::GeneralAdmin,
        };
    }
}
