<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Intercompany transfer whose margin is still unrealized for the group.
 */
enum LotKind: string
{
    use ListsValues;

    case Inventory = 'inventory';
    case FixedAsset = 'fixed_asset';

}
