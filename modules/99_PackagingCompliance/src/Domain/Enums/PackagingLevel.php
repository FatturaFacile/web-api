<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Domain\Enums;

use Modules\PackagingCompliance\Domain\Enums\Concerns\HasValues;

/**
 * Packaging level: primary (unit pack), secondary (carton / box), tertiary (pallet, shrink wrap).
 */
enum PackagingLevel: string
{
    use HasValues;

    case Primary = 'PRIMARY';
    case Secondary = 'SECONDARY';
    case Tertiary = 'TERTIARY';
}
