<?php

declare(strict_types=1);

namespace Modules\QualityInspection\Domain\Enums;

use Modules\QualityInspection\Domain\Enums\Concerns\HasValues;

/**
 * Where a non-conformance was found.
 */
enum NcrSource: string
{
    use HasValues;

    case SUPPLIER_DEFECT = 'supplier_defect';
    case INTERNAL_PRODUCTION = 'internal_production';
    case CUSTOMER_COMPLAINT = 'customer_complaint';
}
