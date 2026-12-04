<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Enums;

/**
 * Immutable milestones of a truck in the yard, in order.
 */
enum DwellMilestone: string
{
    case ArrivedAtGate = 'ARRIVED_AT_GATE';
    case CalledToDock = 'CALLED_TO_DOCK';
    case OperationsStarted = 'OPERATIONS_STARTED';
    case OperationsCompleted = 'OPERATIONS_COMPLETED';
    case ExitedGate = 'EXITED_GATE';

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
