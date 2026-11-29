<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Reporting frequency of a survey.
 */
enum Periodicity: string
{
    use HasValues;

    public const string LABEL_GROUP = 'PERIODICITY';

    case MONTHLY = 'MONTHLY';
    case QUARTERLY = 'QUARTERLY';
    case ANNUAL = 'ANNUAL';
    case BIENNIAL_EVEN_YEARS = 'BIENNIAL_EVEN_YEARS';
}
