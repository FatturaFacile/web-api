<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum BillingSource: string
{
    case OmFee = 'om_fee';
    case SlaSettlement = 'sla_settlement';
    case WashingCampaign = 'washing_campaign';
    case ComplianceService = 'compliance_service';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
