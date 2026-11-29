<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Lining / cladding of the basin.
 */
enum LiningType: string
{
    use HasValues;

    case REINFORCED_PVC = 'REINFORCED_PVC';
    case TILES_MOSAIC = 'TILES_MOSAIC';
    case FIBERGLASS = 'FIBERGLASS';
    case PAINTED_CONCRETE = 'PAINTED_CONCRETE';
    case STAINLESS_STEEL = 'STAINLESS_STEEL';
}
