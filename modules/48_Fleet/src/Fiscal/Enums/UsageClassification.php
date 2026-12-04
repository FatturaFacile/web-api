<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Enums;

/**
 * Fiscal usage of the vehicle: it decides the share of VAT (Art. 19-bis1 DPR 633/72) and of the cost (Art. 164 TUIR) that is deductible in Italy.
 */
enum UsageClassification: string
{
    case ExclusiveBusiness = 'exclusive_business';
    case MixedEmployeeAssigned = 'mixed_employee_assigned';
    case UnassignedBusiness = 'unassigned_business';
    case CommercialAgent = 'commercial_agent';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
