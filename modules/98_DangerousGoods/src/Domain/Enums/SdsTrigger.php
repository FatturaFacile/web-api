<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Domain\Enums;

use Modules\DangerousGoods\Domain\Enums\Concerns\HasValues;

enum SdsTrigger: string
{
    use HasValues;

    case FirstSupplyDdt = 'first_supply_ddt';
    case FirstSupplyInvoice = 'first_supply_invoice';
    case RevisionUpdate12m = 'revision_update_12m';
    case ManualResend = 'manual_resend';
}
