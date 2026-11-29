<?php

declare(strict_types=1);

namespace Modules\CuttingOptimizer\Domain\Enums;

use Modules\CuttingOptimizer\Domain\Enums\Concerns\HasValues;

enum OptimizationType: string
{
    use HasValues;

    case LINEAR_1D = '1D_Linear';
    case GUILLOTINE_2D = '2D_Guillotine';
    case TRUE_SHAPE_2D = '2D_TrueShapeDxf';

    public function isLinear(): bool
    {
        return $this === self::LINEAR_1D;
    }

    /**
     * Stock kind required by the type.
     */
    public function stockKind(): StockKind
    {
        return $this->isLinear() ? StockKind::LINEAR : StockKind::SHEET;
    }
}
