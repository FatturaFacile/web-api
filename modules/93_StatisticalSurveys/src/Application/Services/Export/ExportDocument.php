<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Application\Services\Export;

use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;

/**
 * Format independent content of an official delivery: the respondent, the survey and period, the declared figure of every field (already in the
 * official unit and scale) and, for the wage structure survey, the anonymised employee records.
 */
final readonly class ExportDocument
{
    /**
     * @param  array<string, string>  $respondent  name, legal_name, vat_number, uid_number, fiscal_code, country
     * @param  list<array{section: string, field: string, unit: string, scale: int, value: float, raw: float, overridden: bool}>  $fields
     * @param  list<array<string, string|float|int|null>>  $records
     */
    public function __construct(
        public SurveyCode $survey,
        public Authority $authority,
        public ExportFormat $format,
        public string $period,
        public int $runNumber,
        public string $generatedAt,
        public array $respondent,
        public array $fields,
        public array $records = [],
    ) {}

    /**
     * Fields grouped by section, in questionnaire order.
     *
     * @return array<string, list<array{section: string, field: string, unit: string, scale: int, value: float, raw: float, overridden: bool}>>
     */
    public function sections(): array
    {
        $sections = [];

        foreach ($this->fields as $field) {
            $sections[$field['section']][] = $field;
        }

        return $sections;
    }

    /**
     * Number in the dot decimal notation of the official files.
     */
    public static function number(float $value): string
    {
        $text = number_format($value, 4, '.', '');

        return rtrim(rtrim($text, '0'), '.') === '' ? '0' : rtrim(rtrim($text, '0'), '.');
    }
}
