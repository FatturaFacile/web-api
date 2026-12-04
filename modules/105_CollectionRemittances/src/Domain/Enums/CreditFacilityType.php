<?php

declare(strict_types=1);

namespace Modules\CollectionRemittances\Domain\Enums;

use Modules\CollectionRemittances\Domain\Enums\Concerns\HasValues;

/**
 * Facility of a bank credit line (castelletto).
 */
enum CreditFacilityType: string
{
    use HasValues;

    case SBF_RIBA = 'SBF_RIBA';
    case INVOICE_ADVANCE = 'INVOICE_ADVANCE';
    case FACTORING_PRO_SOLUTO = 'FACTORING_PRO_SOLUTO';
    case FACTORING_PRO_SOLVENDO = 'FACTORING_PRO_SOLVENDO';
}
