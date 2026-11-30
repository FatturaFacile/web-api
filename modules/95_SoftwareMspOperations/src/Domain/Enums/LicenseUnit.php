<?php

declare(strict_types=1);

namespace Modules\SoftwareMspOperations\Domain\Enums;

use Modules\SoftwareMspOperations\Domain\Enums\Concerns\HasValues;

/**
 * Unit a cloud subscription is counted in.
 */
enum LicenseUnit: string
{
    use HasValues;

    case SEAT = 'seat';
    case GB = 'gb';
}
