<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * State of one receivable inside a remittance batch.
 */
enum ItemStatus: string
{
    use HasValues;

    case PENDING = 'PENDING';
    case PRESENTED = 'PRESENTED';
    case COLLECTED = 'COLLECTED';
    case UNPAID_RETURNED = 'UNPAID_RETURNED';
    case RECALLED = 'RECALLED';

    /** An item that still blocks its installment from a new remittance. */
    public function isActive(): bool
    {
        return $this === self::PENDING || $this === self::PRESENTED;
    }
}
