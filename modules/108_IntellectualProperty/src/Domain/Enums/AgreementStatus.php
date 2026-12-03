<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum AgreementStatus: string
{
    use HasValues;

    case DRAFT = 'DRAFT';
    case ACTIVE = 'ACTIVE';
    case SUSPENDED = 'SUSPENDED';
    case EXPIRED = 'EXPIRED';
    case TERMINATED = 'TERMINATED';
}
