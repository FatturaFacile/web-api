<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Domain\Enums;

/**
 * The four groups of the intent permission matrix of a linking.
 */
enum VoiceIntentCategory: string
{
    case ExecutiveFinance = 'executive_finance';
    case TimeAttendance = 'time_attendance';
    case CrmService = 'crm_service';
    case WarehousePick = 'warehouse_pick';
    case Security = 'security';

    /**
     * @return list<self>
     */
    public static function configurable(): array
    {
        return [self::ExecutiveFinance, self::TimeAttendance, self::CrmService, self::WarehousePick];
    }
}
