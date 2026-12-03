<?php

declare(strict_types=1);

namespace Modules\Cmms\Domain\Enums;

use Modules\Cmms\Domain\Enums\Concerns\HasValues;

enum ReadingSource: string
{
    use HasValues;

    case Manual = 'manual';
    case Iot = 'iot';
    case Mes = 'mes';
}
