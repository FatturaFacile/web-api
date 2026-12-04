<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * Kind of bank return.
 */
enum ReturnType: string
{
    use HasValues;

    case UNPAID_RIBA = 'UNPAID_RIBA';
    case SDD_R_TRANSACTION = 'SDD_R_TRANSACTION';
    case CH_LSV_REJECTION = 'CH_LSV_REJECTION';
}
