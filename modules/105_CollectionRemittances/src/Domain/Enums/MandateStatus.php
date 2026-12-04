<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * Lifecycle of a direct debit mandate.
 */
enum MandateStatus: string
{
    use HasValues;

    case DRAFT = 'DRAFT';
    case PENDING_SIGNATURE = 'PENDING_SIGNATURE';
    case ACTIVE = 'ACTIVE';
    case SUSPENDED = 'SUSPENDED';
    case REVOKED = 'REVOKED';
    case EXPIRED = 'EXPIRED';
}
