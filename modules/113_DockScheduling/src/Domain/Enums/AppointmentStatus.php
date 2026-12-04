<?php

declare(strict_types=1);

namespace Modules\DockScheduling\Domain\Enums;

/**
 * Life cycle of a dock appointment.
 */
enum AppointmentStatus: string
{
    case PendingCarrier = 'pending_carrier';
    case Confirmed = 'confirmed';
    case CheckedIn = 'checked_in';
    case InYardQueue = 'in_yard_queue';
    case CalledToDock = 'called_to_dock';
    case LoadingUnloading = 'loading_unloading';
    case Completed = 'completed';
    case NoShow = 'no_show';
    case Cancelled = 'cancelled';

    /**
     * Statuses that hold a slot on a dock: the completed, cancelled and no-show appointments free it.
     *
     * @return list<string>
     */
    public static function slotHolding(): array
    {
        return [self::Confirmed->value, self::CheckedIn->value, self::InYardQueue->value, self::CalledToDock->value, self::LoadingUnloading->value];
    }

    /**
     * Statuses of a truck that is physically in the yard.
     *
     * @return list<string>
     */
    public static function inYard(): array
    {
        return [self::CheckedIn->value, self::InYardQueue->value, self::CalledToDock->value, self::LoadingUnloading->value];
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
