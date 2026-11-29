<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * How the source records are aggregated into one value.
 */
enum AggregationMethod: string
{
    use HasValues;

    public const string LABEL_GROUP = 'AGGREGATION';

    case SUM_DEBIT = 'SUM_DEBIT';
    case SUM_CREDIT = 'SUM_CREDIT';
    case NET_BALANCE = 'NET_BALANCE';
    case HEADCOUNT = 'HEADCOUNT';
    case FTE_ETP = 'FTE_ETP';
    case HOURS_SUM = 'HOURS_SUM';
    case COUNT_DISTINCT = 'COUNT_DISTINCT';
}
