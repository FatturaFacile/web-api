<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

/**
 * Levels of the ISO 14224 taxonomy used by the catalog: equipment class, failure mode, failure mechanism and failure cause.
 */
enum FailureCodeLevel: string
{
    use HasValues;

    case EquipmentClass = 'equipment_class';
    case FailureMode = 'failure_mode';
    case FailureMechanism = 'failure_mechanism';
    case FailureCause = 'failure_cause';
}
