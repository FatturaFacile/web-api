<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum TaskType: string
{
    use HasValues;

    case Measurement = 'measurement';
    case Boolean = 'boolean';
    case Text = 'text';
}
