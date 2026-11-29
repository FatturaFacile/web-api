<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Official statistical survey (UST/BFS and ISTAT).
 */
enum SurveyCode: string
{
    use HasValues;

    public const string LABEL_GROUP = 'SURVEY';

    case LSE_RSS = 'LSE_RSS';
    case BESTA = 'BESTA';
    case WS = 'WS';
    case HESTA = 'HESTA';
    case ISTAT_SCI_PMI = 'ISTAT_SCI_PMI';
    case ISTAT_VELA = 'ISTAT_VELA';
    case ISTAT_FOI = 'ISTAT_FOI';
    case ISTAT_DETT = 'ISTAT_DETT';

    public function authority(): Authority
    {
        return match ($this) {
            self::LSE_RSS, self::BESTA, self::WS, self::HESTA => Authority::UST_BFS_CH,
            self::ISTAT_SCI_PMI, self::ISTAT_VELA, self::ISTAT_FOI, self::ISTAT_DETT => Authority::ISTAT_IT,
        };
    }
}
