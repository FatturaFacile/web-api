<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Enums;

/**
 * Predictability dimension of the ABC x XYZ matrix: X = regular demand, Y = seasonal / oscillating, Z = erratic or intermittent.
 */
enum XyzClass: string
{
    case X = 'X';
    case Y = 'Y';
    case Z = 'Z';
}
