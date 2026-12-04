<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Country of the regulatory regime (Switzerland or Italy).
 */
enum CountryCode: string
{
    use HasValues;

    case CH = 'CH';
    case IT = 'IT';
}
