<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Enums;

use Modules\StatisticalSurveys\Domain\Enums\Concerns\HasValues;

/**
 * Official file format of a declaration.
 */
enum ExportFormat: string
{
    use HasValues;

    public const string LABEL_GROUP = 'EXPORT_FORMAT';

    case SWISSDEC_ELM_XML = 'SWISSDEC_ELM_XML';
    case UST_ESURVEY_XML = 'UST_ESURVEY_XML';
    case UST_CSV = 'UST_CSV';
    case ISTAT_INDATA_XML = 'ISTAT_INDATA_XML';
    case ISTAT_CSV = 'ISTAT_CSV';
    case ISTAT_XLSX = 'ISTAT_XLSX';

    public function extension(): string
    {
        return match ($this) {
            self::SWISSDEC_ELM_XML, self::UST_ESURVEY_XML, self::ISTAT_INDATA_XML => 'xml',
            self::UST_CSV, self::ISTAT_CSV => 'csv',
            self::ISTAT_XLSX => 'xlsx',
        };
    }

    public function mimeType(): string
    {
        return match ($this->extension()) {
            'xml' => 'application/xml',
            'csv' => 'text/csv',
            default => 'application/vnd.openxmlformats-officedocument.spreadsheetml.sheet',
        };
    }
}
