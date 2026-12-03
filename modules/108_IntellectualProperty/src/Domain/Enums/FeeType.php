<?php

declare(strict_types=1);

namespace Modules\IntellectualProperty\Domain\Enums;

use Modules\IntellectualProperty\Domain\Enums\Concerns\HasValues;

enum FeeType: string
{
    use HasValues;

    case PATENT_ANNUITY = 'PATENT_ANNUITY';
    case TRADEMARK_RENEWAL = 'TRADEMARK_RENEWAL';
    case DESIGN_RENEWAL = 'DESIGN_RENEWAL';
    case PRIORITY_EXTENSION = 'PRIORITY_EXTENSION';
    case PCT_NATIONAL_ENTRY = 'PCT_NATIONAL_ENTRY';
    case EPO_VALIDATION = 'EPO_VALIDATION';
}
