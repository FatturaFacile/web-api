<?php

declare(strict_types=1);

namespace Modules\WorkshopTireShop\Domain\Enums;

use Modules\WorkshopTireShop\Domain\Enums\Concerns\HasValues;

/**
 * Life cycle of a work order: draft -> booked -> checked_in -> in_progress -> completed -> invoiced; a work order is cancelled before the invoice.
 */
enum WorkOrderStatus: string
{
    use HasValues;

    case DRAFT = 'draft';
    case BOOKED = 'booked';
    case CHECKED_IN = 'checked_in';
    case IN_PROGRESS = 'in_progress';
    case COMPLETED = 'completed';
    case INVOICED = 'invoiced';
    case CANCELLED = 'cancelled';

    /**
     * @return list<self>
     */
    public function allowedTransitions(): array
    {
        return match ($this) {
            self::DRAFT => [self::BOOKED, self::CANCELLED],
            self::BOOKED => [self::CHECKED_IN, self::DRAFT, self::CANCELLED],
            self::CHECKED_IN => [self::IN_PROGRESS, self::CANCELLED],
            self::IN_PROGRESS => [self::COMPLETED, self::CANCELLED],
            self::COMPLETED => [self::INVOICED],
            self::INVOICED, self::CANCELLED => [],
        };
    }

    public function canTransitionTo(self $target): bool
    {
        return in_array($target, $this->allowedTransitions(), true);
    }

    /**
     * Whether the work order still holds its bay, its courtesy car and its tire set for its window.
     */
    public function holdsResources(): bool
    {
        return in_array($this, [self::BOOKED, self::CHECKED_IN, self::IN_PROGRESS], true);
    }

    /**
     * Whether the lines and the schedule can still be changed.
     */
    public function isEditable(): bool
    {
        return ! in_array($this, [self::INVOICED, self::CANCELLED], true);
    }

    /**
     * @return list<string>
     */
    public static function holdingValues(): array
    {
        return array_map(static fn (self $case): string => $case->value, array_values(array_filter(self::cases(), static fn (self $case): bool => $case->holdsResources())));
    }
}
