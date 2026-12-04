<?php

declare(strict_types=1);

namespace Modules\RmaEngine\Domain\Enums;

/**
 * Lifecycle of an RMA authorization. The allowed moves are the single source of truth of the state machine:
 * Requested -> Approved | Rejected, Approved -> InTransit | Received, InTransit -> Received, Received -> Inspected, Inspected -> Settled.
 */
enum RmaStatus: string
{
    case Requested = 'requested';
    case Approved = 'approved';
    case InTransit = 'in_transit';
    case Received = 'received';
    case Inspected = 'inspected';
    case Settled = 'settled';
    case Rejected = 'rejected';

    /**
     * @return list<self>
     */
    public function allowedTargets(): array
    {
        return match ($this) {
            self::Requested => [self::Approved, self::Rejected],
            self::Approved => [self::InTransit, self::Received],
            self::InTransit => [self::Received],
            self::Received => [self::Inspected],
            self::Inspected => [self::Settled],
            self::Settled, self::Rejected => [],
        };
    }

    public function canMoveTo(self $target): bool
    {
        return in_array($target, $this->allowedTargets(), true);
    }

    public function isTerminal(): bool
    {
        return $this->allowedTargets() === [];
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
