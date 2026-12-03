<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Domain\Enums;

use Modules\CorporateInsurance\Domain\Enums\Concerns\HasValues;

enum PolicyCategory: string
{
    use HasValues;

    case RctRco = 'RCT_RCO';
    case ProductLiability = 'PRODUCT_LIABILITY';
    case PropertyAllRisks = 'PROPERTY_ALL_RISKS';
    case Electronics = 'ELECTRONICS';
    case CyberRisk = 'CYBER_RISK';
    case FleetRcaKasko = 'FLEET_RCA_KASKO';
    case GoodsInTransit = 'GOODS_IN_TRANSIT';
    case TradeCredit = 'TRADE_CREDIT';
    case DAndO = 'D_AND_O';
    case LainfUvg = 'LAINF_UVG';
    case IgmKtg = 'IGM_KTG';
    case Other = 'OTHER';
}
