<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Domain\Enums;

use Modules\PoolWellness\Domain\Enums\Concerns\HasValues;

/**
 * Regulatory profile the water is judged against.
 */
enum StandardProfile: string
{
    use HasValues;

    case NONE_PRIVATE = 'NONE_PRIVATE';
    case UNI_10637_CLASS_A = 'UNI_10637_CLASS_A';
    case UNI_10637_CLASS_B = 'UNI_10637_CLASS_B';
    case UNI_10637_CLASS_C = 'UNI_10637_CLASS_C';
    case SIA_385_9 = 'SIA_385_9';
}
