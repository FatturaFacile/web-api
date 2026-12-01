<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

enum AgreementType: string
{
    use HasValues;

    case ConsignmentCallOffStock = 'consignment_call_off_stock';
    case GoodsOnApproval = 'goods_on_approval';
    case LoanForUse = 'loan_for_use';
}
