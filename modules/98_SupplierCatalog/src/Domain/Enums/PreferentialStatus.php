<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Domain\Enums;

use Modules\SupplierCatalog\Domain\Enums\Concerns\HasValues;

/**
 * Preferential origin status of a supplier article: none (standard duty), claimed (the supplier states the origin, no proof yet,
 * the duty stays standard) and certified (a valid proof of origin covers the article, the preferential duty applies).
 */
enum PreferentialStatus: string
{
    use HasValues;

    case NONE = 'none';
    case CLAIMED = 'claimed';
    case CERTIFIED = 'certified';
}
