<?php

declare(strict_types=1);

namespace Modules\SolarOm\Domain\Enums;

enum WorkOrderType: string
{
    case ModuleReplacement = 'module_replacement';
    case BypassDiodeReplacement = 'bypass_diode_replacement';
    case JunctionBoxRepair = 'junction_box_repair';
    case StringInspection = 'string_inspection';
    case Other = 'other';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
