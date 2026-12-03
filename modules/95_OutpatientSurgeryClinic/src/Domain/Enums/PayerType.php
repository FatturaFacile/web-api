<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Kind of payer of a claim.
 */
enum PayerType: string
{
    use HasValues;

    case LAMAL = 'lamal';
    case LAINF = 'lainf';
    case LCA = 'lca';
    case FASI = 'fasi';
    case FASDAC = 'fasdac';
    case UNISALUTE = 'unisalute';
    case PREVIMEDICAL = 'previmedical';
    case SELF_PAY = 'self_pay';
}
