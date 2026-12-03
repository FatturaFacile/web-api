<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum AssetLevel: string
{
    use HasValues;

    case Plant = 'plant';
    case ProductionLine = 'production_line';
    case Machine = 'machine';
    case SubAssembly = 'sub_assembly';
    case Component = 'component';

    /** Depth of the level in the hierarchy: a child must sit on a deeper level than its parent (levels may be skipped). */
    public function rank(): int
    {
        return match ($this) {
            self::Plant => 1,
            self::ProductionLine => 2,
            self::Machine => 3,
            self::SubAssembly => 4,
            self::Component => 5,
        };
    }
}
