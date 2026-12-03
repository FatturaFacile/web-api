<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum InventionCategory: string
{
    use HasValues;

    case SERVICE_INVENTION = 'SERVICE_INVENTION';
    case COMPANY_INVENTION = 'COMPANY_INVENTION';
    case OCCASIONAL_INVENTION = 'OCCASIONAL_INVENTION';
}
