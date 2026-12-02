<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Enums;

use Modules\StrategicFinancialPlanning\Domain\Enums\Concerns\HasValues;

/**
 * Preset scenarios seeded with every plan, plus the custom CFO scenarios.
 */
enum ScenarioKind: string
{
    use HasValues;

    case BASE = 'base';
    case OPTIMISTIC = 'optimistic';
    case STRESS = 'stress';
    case CUSTOM = 'custom';
}
