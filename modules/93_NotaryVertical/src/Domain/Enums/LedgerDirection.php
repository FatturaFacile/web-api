<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Direction of a movement.
 */
enum LedgerDirection: string
{
    use HasValues;

    case IN = 'in';
    case OUT = 'out';
}
