<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Domain\Enums;

use Modules\StrategicFinancialPlanning\Domain\Enums\Concerns\HasValues;

/**
 * Accounting and statutory regime of the plan: Italian OIC / Art. 2086 c.c. or Swiss Swiss GAAP FER / Art. 716a and 725 CO.
 */
enum Jurisdiction: string
{
    use HasValues;

    case IT_OIC = 'IT_OIC';
    case CH_FER = 'CH_FER';
}
