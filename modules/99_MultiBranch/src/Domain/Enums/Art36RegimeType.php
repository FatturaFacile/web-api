<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\Enums;

use Modules\MultiBranch\Domain\Enums\Concerns\HasValues;

/** Regime of a separate VAT activity: mandatory (Art. 36 co. 2 and 4 DPR 633/72) or optional (Art. 36 co. 3). */
enum Art36RegimeType: string
{
    use HasValues;

    case Mandatory = 'Mandatory_Art36_Co2_4';
    case Optional = 'Optional_Art36_Co3';
}
