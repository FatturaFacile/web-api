<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum ClaimCostType: string
{
    use HasValues;

    case RepairInternal = 'REPAIR_INTERNAL';
    case RepairSupplierInvoice = 'REPAIR_SUPPLIER_INVOICE';
    case AppraisalFee = 'APPRAISAL_FEE';
    case SettlementReceipt = 'SETTLEMENT_RECEIPT';
    case Other = 'OTHER';
}
