<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * How the contribution is shown on the document: an itemized line per material / tariff, or only the legal legend (contribution settled).
 */
enum DisplayMode: string
{
    use HasValues;

    case Itemized = 'ITEMIZED';
    case Legend = 'LEGEND';
}
