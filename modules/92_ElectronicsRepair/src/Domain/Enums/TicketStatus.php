<?php

declare(strict_types=1);

namespace Modules\ElectronicsRepair\Domain\Enums;

use Modules\ElectronicsRepair\Domain\Enums\Concerns\ListsValues;

/**
 * Lifecycle of a repair ticket, one column of the technician kanban board. READY_FOR_PICKUP and DELIVERED are reached only through the
 * post repair and delivery commands, never by dragging a card.
 */
enum TicketStatus: string
{
    use ListsValues;

    case INTAKE = 'intake';
    case WAITING_PARTS = 'waiting_parts';
    case IN_PROGRESS = 'in_progress';
    case IN_MICROSOLDERING = 'in_microsoldering';
    case WAITING_QUOTE_APPROVAL = 'waiting_quote_approval';
    case READY_FOR_PICKUP = 'ready_for_pickup';
    case DELIVERED = 'delivered';
    case ABANDONED = 'abandoned';

    /** The device is still in the shop and the customer can still be reached for a decision. */
    public function isOpen(): bool
    {
        return ! in_array($this, [self::DELIVERED, self::ABANDONED], true);
    }

    /** The bench work is going on (the ticket can take parts and a quote update). */
    public function isOnBench(): bool
    {
        return in_array($this, [self::INTAKE, self::WAITING_PARTS, self::IN_PROGRESS, self::IN_MICROSOLDERING, self::WAITING_QUOTE_APPROVAL], true);
    }

    /**
     * @return list<self>
     */
    public function manualTargets(): array
    {
        return match ($this) {
            self::INTAKE => [self::WAITING_PARTS, self::IN_PROGRESS, self::IN_MICROSOLDERING, self::WAITING_QUOTE_APPROVAL, self::ABANDONED],
            self::WAITING_PARTS => [self::IN_PROGRESS, self::IN_MICROSOLDERING, self::WAITING_QUOTE_APPROVAL, self::ABANDONED],
            self::IN_PROGRESS => [self::WAITING_PARTS, self::IN_MICROSOLDERING, self::WAITING_QUOTE_APPROVAL, self::ABANDONED],
            self::IN_MICROSOLDERING => [self::WAITING_PARTS, self::IN_PROGRESS, self::WAITING_QUOTE_APPROVAL, self::ABANDONED],
            self::WAITING_QUOTE_APPROVAL => [self::WAITING_PARTS, self::IN_PROGRESS, self::IN_MICROSOLDERING, self::ABANDONED],
            self::READY_FOR_PICKUP => [self::IN_PROGRESS, self::ABANDONED],
            self::DELIVERED, self::ABANDONED => [],
        };
    }

    public function canMoveTo(self $target): bool
    {
        return in_array($target, $this->manualTargets(), true);
    }
}
