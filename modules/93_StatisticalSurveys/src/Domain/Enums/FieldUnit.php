<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Unit of a questionnaire field (MONEY is the currency of the authority).
 */
enum FieldUnit: string
{
    use HasValues;

    public const string LABEL_GROUP = 'UNIT';

    case MONEY = 'MONEY';
    case COUNT = 'COUNT';
    case PERCENT = 'PERCENT';
    case HOURS = 'HOURS';
    case FTE = 'FTE';
    case YEARS = 'YEARS';

    public function resolve(Authority $authority): string
    {
        return $this === self::MONEY ? $authority->currency() : $this->value;
    }
}
