<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * Discipline a task belongs to: containment (D3), corrective (D5), preventive (D7).
 */
enum ActionKind: string
{
    use HasValues;

    case CONTAINMENT = 'containment';
    case CORRECTIVE = 'corrective';
    case PREVENTIVE = 'preventive';
}
