<?php

declare(strict_types=1);

namespace Modules\TransferPricing\Domain\Enums;

use Modules\TransferPricing\Domain\Enums\Concerns\HasValues;

/**
 * A dossier documents one allocation run or a whole fiscal year.
 */
enum DossierScope: string
{
    use HasValues;

    case RUN = 'RUN';
    case FISCAL_YEAR = 'FISCAL_YEAR';
}
