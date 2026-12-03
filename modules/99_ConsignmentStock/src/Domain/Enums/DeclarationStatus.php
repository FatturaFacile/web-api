<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Domain\Enums;

use Modules\ConsignmentStock\Domain\Enums\Concerns\HasValues;

enum DeclarationStatus: string
{
    use HasValues;

    case Draft = 'draft';
    case Posted = 'posted';
}
