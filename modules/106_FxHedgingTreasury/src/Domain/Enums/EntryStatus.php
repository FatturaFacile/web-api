<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * State of a generated accounting entry.
 */
enum EntryStatus: string
{
    use HasValues;

    case Proposed = 'proposed';
    case Posted = 'posted';
}
