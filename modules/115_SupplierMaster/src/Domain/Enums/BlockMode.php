<?php

declare(strict_types=1);

namespace Modules\SupplierMaster\Domain\Enums;

/**
 * What the purchase order guard does when a supplier fails a check at one stage of the order.
 */
enum BlockMode: string
{
    case Off = 'off';
    case Warn = 'warn';
    case Block = 'block';
}
