<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Domain\Enums;

use Modules\PrintDesigner\Domain\Enums\Concerns\HasValues;

enum Orientation: string
{
    use HasValues;

    case PORTRAIT = 'portrait';
    case LANDSCAPE = 'landscape';
}
