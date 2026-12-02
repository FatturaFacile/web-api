<?php

declare(strict_types=1);

namespace Modules\JobCostAllocation\Domain\Enums;

use Modules\JobCostAllocation\Domain\Enums\Concerns\HasValues;

enum AllocationRunStatus: string
{
    use HasValues;

    case DraftSimulation = 'draft_simulation';
    case Consolidated = 'consolidated';
    case Reversed = 'reversed';

    public function isDraft(): bool
    {
        return $this === self::DraftSimulation;
    }
}
