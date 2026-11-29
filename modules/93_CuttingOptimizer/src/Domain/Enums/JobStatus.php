<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Enums;

use Modules\CuttingOptimizer\Domain\Enums\Concerns\HasValues;

enum JobStatus: string
{
    use HasValues;

    case DRAFT = 'Draft';
    case SOLVED = 'Solved';
    case PARTIALLY_EXECUTED = 'PartiallyExecuted';
    case EXECUTED = 'Executed';
    case CANCELLED = 'Cancelled';

    public function isOpen(): bool
    {
        return $this === self::DRAFT || $this === self::SOLVED;
    }
}
