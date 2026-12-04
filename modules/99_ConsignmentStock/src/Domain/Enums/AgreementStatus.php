<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

enum AgreementStatus: string
{
    use HasValues;

    case Active = 'active';
    case Suspended = 'suspended';
    case Terminated = 'terminated';
}
