<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Commercial document an FX forward is allocated to.
 */
enum CommercialItemType: string
{
    use HasValues;

    case CustomerInvoice = 'customer_invoice';
    case SupplierInvoice = 'supplier_invoice';
    case SalesOrder = 'sales_order';
    case PurchaseOrder = 'purchase_order';
}
