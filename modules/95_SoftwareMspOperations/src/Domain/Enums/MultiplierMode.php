<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * How the time-band and the priority multiplier combine: the higher one wins, or they multiply.
 */
enum MultiplierMode: string
{
    use HasValues;

    case HIGHEST = 'highest';
    case STACK = 'stack';
}
