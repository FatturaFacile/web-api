<?php

declare(strict_types=1);

namespace Modules\ManufacturingCosting\Domain\Enums;

/**
 * Type of an immutable WIP posting of a production order cost ledger.
 */
enum LedgerEntryType: string
{
    case MaterialIssue = 'material_issue';
    case MaterialReturn = 'material_return';
    case LaborTime = 'labor_time';
    case MachineTime = 'machine_time';
    case SubcontractingReceipt = 'subcontracting_receipt';
    case OverheadAbsorption = 'overhead_absorption';
    case ByProductRecovery = 'by_product_recovery';
    case WipSettlement = 'wip_settlement';
    case VariancePosting = 'variance_posting';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
