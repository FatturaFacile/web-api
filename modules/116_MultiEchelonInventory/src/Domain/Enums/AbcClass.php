<?php

declare(strict_types=1);

namespace Modules\MultiEchelonInventory\Domain\Enums;

/**
 * Value dimension of the ABC x XYZ matrix: A = the items that make up the first share of the ranking metric, C = the long tail.
 */
enum AbcClass: string
{
    case A = 'A';
    case B = 'B';
    case C = 'C';
}
