<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Domain\Enums;

use Modules\BillsPortfolio\Domain\Enums\Concerns\HasValues;

/**
 * Where the recovery of a returned effect stands.
 */
enum RecoveryStatus: string
{
    use HasValues;

    case APERTO = 'APERTO';
    case RIADDEBITATO = 'RIADDEBITATO';
    case IN_RECUPERO_LEGALE = 'IN_RECUPERO_LEGALE';
    case CHIUSO = 'CHIUSO';
}
