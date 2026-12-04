<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

/**
 * Level of the functional hierarchy: plant (stabilimento) > department (reparto) > line (linea) > machine (macchina) > sub-assembly (sottogruppo).
 */
enum HierarchyLevel: string
{
    use HasValues;

    case Plant = 'plant';
    case Department = 'department';
    case Line = 'line';
    case Machine = 'machine';
    case Subassembly = 'subassembly';

    public function depth(): int
    {
        return match ($this) {
            self::Plant => 0,
            self::Department => 1,
            self::Line => 2,
            self::Machine => 3,
            self::Subassembly => 4,
        };
    }
}
