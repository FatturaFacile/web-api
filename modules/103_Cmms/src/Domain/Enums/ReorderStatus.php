<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum ReorderStatus: string
{
    use HasValues;

    case Pending = 'pending';
    case Approved = 'approved';
    case Converted = 'converted';
    case Rejected = 'rejected';
}
