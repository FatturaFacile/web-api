<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Enums;

use Modules\IndustrialEam\Domain\Enums\Concerns\HasValues;

/**
 * Work order lifecycle. Open > Assigned > LotoLocked (lockout/tagout permit signed) > InProgress <> PendingParts > Completed > VerifiedClosed; a work order that is
 * not finished can be cancelled. Starting a work order that requires LOTO needs the signed permit (checked by the domain rules, not by this table).
 */
enum WorkOrderStatus: string
{
    use HasValues;

    case Open = 'Open';
    case Assigned = 'Assigned';
    case LotoLocked = 'LotoLocked';
    case InProgress = 'InProgress';
    case PendingParts = 'PendingParts';
    case Completed = 'Completed';
    case VerifiedClosed = 'VerifiedClosed';
    case Cancelled = 'Cancelled';

    /**
     * @return list<self>
     */
    public function allowedNext(): array
    {
        return match ($this) {
            self::Open => [self::Assigned, self::LotoLocked, self::InProgress, self::Cancelled],
            self::Assigned => [self::LotoLocked, self::InProgress, self::Cancelled],
            self::LotoLocked => [self::InProgress, self::Cancelled],
            self::InProgress => [self::PendingParts, self::Completed, self::Cancelled],
            self::PendingParts => [self::InProgress, self::Cancelled],
            self::Completed => [self::VerifiedClosed],
            self::VerifiedClosed, self::Cancelled => [],
        };
    }

    public function canMoveTo(self $next): bool
    {
        return in_array($next, $this->allowedNext(), true);
    }

    public function isFinal(): bool
    {
        return $this === self::VerifiedClosed || $this === self::Cancelled;
    }

    public function isOpen(): bool
    {
        return ! $this->isFinal() && $this !== self::Completed;
    }
}
