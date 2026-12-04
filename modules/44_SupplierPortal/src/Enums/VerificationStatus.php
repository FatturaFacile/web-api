<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Enums;

/**
 * Verification status of a supplier document as the dossier shows it. It maps the stored submission status: submitted is
 * PENDING_REVIEW, accepted is APPROVED (EXPIRED once past its expiry date), rejected is REJECTED, expired is EXPIRED.
 * A replaced document is SUPERSEDED and only appears in the history.
 */
enum VerificationStatus: string
{
    case PendingReview = 'PENDING_REVIEW';
    case Approved = 'APPROVED';
    case Rejected = 'REJECTED';
    case Expired = 'EXPIRED';
    case Superseded = 'SUPERSEDED';

    /**
     * The stored statuses that map to this verification status.
     *
     * @return list<string>
     */
    public function storedStatuses(): array
    {
        return match ($this) {
            self::PendingReview => ['submitted'],
            self::Approved => ['accepted'],
            self::Rejected => ['rejected'],
            self::Expired => ['expired'],
            self::Superseded => ['superseded'],
        };
    }

    /**
     * @return list<string>
     */
    public static function values(): array
    {
        return array_map(static fn (self $case): string => $case->value, self::cases());
    }
}
