<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Enums;

/**
 * Status of a self-billing agreement.
 *
 * DRAFT ─► PENDING_APPROVAL ─► ACTIVE ◄─► SUSPENDED
 *   ▲            │                │            │
 *   └────────────┘ (rejected)     ├─► EXPIRED  └─► TERMINATED
 *                                 └─► TERMINATED
 *
 * Only an ACTIVE agreement can bill. Approval is maker-checker: the approver is neither the author nor the submitter.
 */
enum AgreementStatus: string
{
    case Draft = 'DRAFT';
    case PendingApproval = 'PENDING_APPROVAL';
    case Active = 'ACTIVE';
    case Suspended = 'SUSPENDED';
    case Expired = 'EXPIRED';
    case Terminated = 'TERMINATED';

    /**
     * @return list<self>
     */
    public function transitions(): array
    {
        return match ($this) {
            self::Draft => [self::PendingApproval],
            self::PendingApproval => [self::Active, self::Draft],
            self::Active => [self::Suspended, self::Expired, self::Terminated],
            self::Suspended => [self::Active, self::Terminated, self::Expired],
            self::Expired, self::Terminated => [],
        };
    }

    public function canTransitionTo(self $target): bool
    {
        return in_array($target, $this->transitions(), true);
    }

    /**
     * Statuses the supplier may see on the portal: never an agreement still being drafted.
     *
     * @return list<string>
     */
    public static function visibleToSupplier(): array
    {
        return [self::PendingApproval->value, self::Active->value, self::Suspended->value, self::Expired->value, self::Terminated->value];
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $status): string => $status->value, self::cases());
    }
}
