<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum AgreementDirection: string
{
    use HasValues;

    case LICENSING_IN = 'LICENSING_IN';
    case LICENSING_OUT = 'LICENSING_OUT';
}
