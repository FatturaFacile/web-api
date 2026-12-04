<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum StatementStatus: string
{
    use HasValues;

    case DRAFT = 'DRAFT';
    case CONFIRMED = 'CONFIRMED';
    case INVOICED = 'INVOICED';
    case SETTLED = 'SETTLED';
    case DISPUTED = 'DISPUTED';
}
