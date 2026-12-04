<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Where an unrealized profit lot comes from.
 */
enum LotSource: string
{
    use ListsValues;

    case Manual = 'manual';
    case Wms = 'wms';
    case Intercompany = 'intercompany';
    case Import = 'import';

}
