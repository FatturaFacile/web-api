<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Enums;

use Modules\StrategicFinancialPlanning\Domain\Enums\Concerns\HasValues;

/**
 * Lifecycle of a financial plan.
 */
enum PlanStatus: string
{
    use HasValues;

    case DRAFT = 'draft';
    case ACTIVE = 'active';
    case ARCHIVED = 'archived';
}
