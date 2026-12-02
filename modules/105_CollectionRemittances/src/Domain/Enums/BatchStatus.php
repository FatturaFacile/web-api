<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * Lifecycle of a remittance batch.
 */
enum BatchStatus: string
{
    use HasValues;

    case DRAFT = 'DRAFT';
    case VALIDATED = 'VALIDATED';
    case FILE_GENERATED = 'FILE_GENERATED';
    case SUBMITTED_TO_BANK = 'SUBMITTED_TO_BANK';
    case PARTIALLY_SETTLED = 'PARTIALLY_SETTLED';
    case SETTLED = 'SETTLED';
    case CLOSED_WITH_UNPAIDS = 'CLOSED_WITH_UNPAIDS';
}
