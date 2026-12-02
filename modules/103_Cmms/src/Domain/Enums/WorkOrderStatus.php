<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

/**
 * Lifecycle of a maintenance work order: draft → open → scheduled → in progress ⇄ waiting for parts → completed → closed, cancellable until completion.
 */
enum WorkOrderStatus: string
{
    use HasValues;

    case Draft = 'draft';
    case Open = 'open';
    case Scheduled = 'scheduled';
    case InProgress = 'in_progress';
    case WaitingParts = 'waiting_parts';
    case Completed = 'completed';
    case Closed = 'closed';
    case Cancelled = 'cancelled';

    /**
     * @return list<self>
     */
    public function next(): array
    {
        return match ($this) {
            self::Draft => [self::Open, self::Cancelled],
            self::Open => [self::Scheduled, self::InProgress, self::Cancelled],
            self::Scheduled => [self::Open, self::InProgress, self::Cancelled],
            self::InProgress => [self::WaitingParts, self::Completed, self::Cancelled],
            self::WaitingParts => [self::InProgress, self::Cancelled],
            self::Completed => [self::Closed, self::InProgress],
            self::Closed, self::Cancelled => [],
        };
    }

    public function canMoveTo(self $target): bool
    {
        return in_array($target, $this->next(), true);
    }

    /** A work order that still has work to do (counts as open in the dashboards). */
    public function isOpen(): bool
    {
        return in_array($this, [self::Draft, self::Open, self::Scheduled, self::InProgress, self::WaitingParts], true);
    }

    /**
     * @return list<string>
     */
    public static function openValues(): array
    {
        return array_values(array_map(static fn (self $status): string => $status->value, array_filter(self::cases(), static fn (self $status): bool => $status->isOpen())));
    }
}
