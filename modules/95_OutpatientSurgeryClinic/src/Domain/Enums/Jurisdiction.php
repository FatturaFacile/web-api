<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Domain\Enums;

use Modules\OutpatientSurgeryClinic\Domain\Enums\Concerns\HasValues;

/**
 * Regulatory jurisdiction of the clinic.
 */
enum Jurisdiction: string
{
    use HasValues;

    case CH = 'CH';
    case IT = 'IT';
}
