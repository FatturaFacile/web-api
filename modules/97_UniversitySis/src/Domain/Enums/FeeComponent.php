<?php

declare(strict_types=1);

namespace Modules\UniversitySis\Domain\Enums;

use Modules\UniversitySis\Domain\Enums\Concerns\HasValues;

/**
 * Component of a fee assessment row.
 */
enum FeeComponent: string
{
    use HasValues;

    private const string LABEL_GROUP = 'FEE_COMPONENT';

    case Tuition = 'tuition';
    case RegionalTax = 'regional_tax';
    case StampDuty = 'stamp_duty';
    case SemesterFee = 'semester_fee';
    case AdminFee = 'admin_fee';
    case CiuContribution = 'ciu_contribution';
}
