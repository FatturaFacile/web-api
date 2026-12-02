<?php

declare(strict_types=1);

namespace Modules\IndustrialCostAccounting\Domain\Enums;

use Modules\IndustrialCostAccounting\Domain\Enums\Concerns\HasValues;

/**
 * Origin of the driver quantities.
 */
enum DriverSource: string
{
    use HasValues;

    case MANUAL = 'MANUAL';
    case MES_MOD061 = 'MES_MOD061';
    case WMS_MOD051 = 'WMS_MOD051';
    case PAYROLL_MOD075 = 'PAYROLL_MOD075';
    case GL_ACCOUNTS = 'GL_ACCOUNTS';
}
