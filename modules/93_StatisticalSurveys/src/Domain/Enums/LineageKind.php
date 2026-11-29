<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Kind of underlying records behind a computed value.
 */
enum LineageKind: string
{
    use HasValues;

    public const string LABEL_GROUP = 'LINEAGE_KIND';

    case GL_LINES = 'GL_LINES';
    case PAYSLIPS = 'PAYSLIPS';
    case EMPLOYEES = 'EMPLOYEES';
    case ASSETS = 'ASSETS';
    case INVOICES = 'INVOICES';
    case ORDERS = 'ORDERS';
    case VACANCIES = 'VACANCIES';
    case STAYS = 'STAYS';
    case POS_SALES = 'POS_SALES';
    case TIME = 'TIME';
    case SITES = 'SITES';
    case NONE = 'NONE';
}
