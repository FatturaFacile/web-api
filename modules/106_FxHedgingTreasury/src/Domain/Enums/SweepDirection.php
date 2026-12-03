<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Direction of a sweep transfer relative to the master account.
 */
enum SweepDirection: string
{
    use HasValues;

    case Upstream = 'upstream';
    case Downstream = 'downstream';
    case Virtual = 'virtual';
    case None = 'none';
}
