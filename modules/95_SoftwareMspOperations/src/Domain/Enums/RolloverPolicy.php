<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * What happens to the unused hours when a contract is renewed.
 */
enum RolloverPolicy: string
{
    use HasValues;

    case NONE = 'none';
    case FULL = 'full';
    case CAPPED = 'capped';
}
