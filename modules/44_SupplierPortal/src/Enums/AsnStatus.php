<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * Status of an advance shipping notice: DRAFT -> SUBMITTED -> RECEIVING -> RECEIVED, with CANCELLED possible until the
 * warehouse starts receiving.
 */
enum AsnStatus: string
{
    case Draft = 'DRAFT';
    case Submitted = 'SUBMITTED';
    case Receiving = 'RECEIVING';
    case Received = 'RECEIVED';
    case Cancelled = 'CANCELLED';

    /**
     * @return list<self>
     */
    public function transitions(): array
    {
        return match ($this) {
            self::Draft => [self::Submitted, self::Cancelled],
            self::Submitted => [self::Receiving, self::Received, self::Cancelled],
            self::Receiving => [self::Received],
            self::Received, self::Cancelled => [],
        };
    }

    public function canTransitionTo(self $target): bool
    {
        return in_array($target, $this->transitions(), true);
    }

    /**
     * Only a draft can be edited by the supplier.
     */
    public function isEditable(): bool
    {
        return $this === self::Draft;
    }

    /**
     * Statuses in which the shipment is on its way and the goods still count against the open quantity of the order.
     *
     * @return list<self>
     */
    public static function inTransit(): array
    {
        return [self::Submitted, self::Receiving];
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
