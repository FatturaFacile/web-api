<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;

/**
 * Receivable (the customer owes us) or payable (we owe the supplier).
 */
enum EffectDirection: string
{
    use HasValues;

    case ATTIVO = 'ATTIVO';
    case PASSIVO = 'PASSIVO';
}
