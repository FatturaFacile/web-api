<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Administration route of a drug.
 */
enum DrugRoute: string
{
    use HasValues;

    case IV = 'iv';
    case IM = 'im';
    case SC = 'sc';
    case ORAL = 'oral';
    case INHALATION = 'inhalation';
    case EPIDURAL = 'epidural';
    case LOCAL = 'local';
    case TOPICAL = 'topical';
}
