<?php

declare(strict_types=1);

namespace Modules\Procurement\Enums;

/**
 * Review state of a supplier order confirmation. A confirmation within the tolerance is accepted automatically; one
 * beyond it waits for a buyer, and reaches the order (promised date, price) only once approved.
 */
enum ConfirmationReviewStatus: string
{
    case Pending = 'pending';
    case Approved = 'approved';
    case Rejected = 'rejected';
    case AutoAccepted = 'auto_accepted';

    /**
     * Whether the confirmation is applied to the order: its promised dates and quantities are the ones of the order.
     */
    public function isApplied(): bool
    {
        return $this === self::Approved || $this === self::AutoAccepted;
    }
}
