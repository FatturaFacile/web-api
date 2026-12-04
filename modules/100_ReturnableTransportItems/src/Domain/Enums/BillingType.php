<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Domain\Enums;

use Modules\ReturnableTransportItems\Domain\Enums\Concerns\HasValues;

enum BillingType: string
{
    use HasValues;

    case MonthlyDemurrageRental = 'monthly_demurrage_rental';
    case LostAssetBuyout = 'lost_asset_buyout';
}
