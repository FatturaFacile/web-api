<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum Exclusivity: string
{
    use HasValues;

    case EXCLUSIVE = 'EXCLUSIVE';
    case NON_EXCLUSIVE = 'NON_EXCLUSIVE';
    case SOLE = 'SOLE';
}
