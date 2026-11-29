<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Anti money laundering risk class of a dossier.
 */
enum RiskLevel: string
{
    use HasValues;

    case LOW = 'low';
    case MEDIUM = 'medium';
    case HIGH = 'high';
}
