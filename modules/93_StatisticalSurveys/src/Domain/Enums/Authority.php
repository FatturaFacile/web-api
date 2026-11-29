<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Statistical authority that collects the survey.
 */
enum Authority: string
{
    use HasValues;

    public const string LABEL_GROUP = 'AUTHORITY';

    case UST_BFS_CH = 'UST_BFS_CH';
    case ISTAT_IT = 'ISTAT_IT';

    public function currency(): string
    {
        return match ($this) {
            self::UST_BFS_CH => 'CHF',
            self::ISTAT_IT => 'EUR',
        };
    }
}
