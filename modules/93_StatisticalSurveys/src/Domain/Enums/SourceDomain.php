<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Operational data source a questionnaire field is extracted from.
 */
enum SourceDomain: string
{
    use HasValues;

    public const string LABEL_GROUP = 'SOURCE_DOMAIN';

    case ACCOUNTING_GL = 'ACCOUNTING_GL';
    case FIXED_ASSETS = 'FIXED_ASSETS';
    case HR_PAYROLL = 'HR_PAYROLL';
    case HR_TIME_ATTENDANCE = 'HR_TIME_ATTENDANCE';
    case HR_ATS_VACANCIES = 'HR_ATS_VACANCIES';
    case SALES_INVOICES = 'SALES_INVOICES';
    case SALES_ORDERS = 'SALES_ORDERS';
    case POS_RETAIL = 'POS_RETAIL';
    case HOSPITALITY_FRONT_DESK = 'HOSPITALITY_FRONT_DESK';
}
