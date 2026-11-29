<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Services;

use DateTimeImmutable;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\Periodicity;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;

/**
 * Statutory delivery calendar of the surveys of one reference year. Participation is compulsory and sanctionable under the Swiss Federal Statistics Act
 * (LStat, RS 431.01, art. 15) and under D.Lgs. 322/1989 (art. 7 and 11) for the surveys of the National Statistical Program (PSN). The deadlines are the
 * usual collection windows of the offices and can be adjusted on every obligation.
 */
final class DeadlineCalendar
{
    public function __construct(private readonly SurveyCatalog $catalog = new SurveyCatalog) {}

    /**
     * @param  list<Authority>  $authorities
     * @return list<array{authority: Authority, survey_code: SurveyCode, periodicity: Periodicity, reference_year: int, reference_period: string, mandatory_deadline: string, is_sanctionable: bool}>
     */
    public function forYear(int $year, array $authorities): array
    {
        $rows = [];

        foreach (SurveyCode::cases() as $survey) {
            if (! in_array($survey->authority(), $authorities, true)) {
                continue;
            }

            foreach ($this->periods($survey, $year) as [$period, $deadline]) {
                $rows[] = [
                    'authority' => $survey->authority(),
                    'survey_code' => $survey,
                    'periodicity' => $this->catalog->periodicity($survey),
                    'reference_year' => $year,
                    'reference_period' => $period,
                    'mandatory_deadline' => $deadline->format('Y-m-d'),
                    'is_sanctionable' => true,
                ];
            }
        }

        return $rows;
    }

    /**
     * @return list<array{0: string, 1: DateTimeImmutable}>
     */
    private function periods(SurveyCode $survey, int $year): array
    {
        $periods = [];

        switch ($this->catalog->periodicity($survey)) {
            case Periodicity::BIENNIAL_EVEN_YEARS:
                if ($year % 2 === 0) {
                    $periods[] = [(string) $year, new DateTimeImmutable("{$year}-12-15")];
                }
                break;
            case Periodicity::ANNUAL:
                $periods[] = [(string) $year, new DateTimeImmutable(($year + 1).'-06-30')];
                break;
            case Periodicity::QUARTERLY:
                for ($quarter = 1; $quarter <= 4; $quarter++) {
                    $end = new DateTimeImmutable(sprintf('%d-%02d-01', $year, $quarter * 3))->modify('last day of this month');
                    $periods[] = ["{$year}-Q{$quarter}", $end->modify('+'.$this->offsetDays($survey).' days')];
                }
                break;
            case Periodicity::MONTHLY:
                for ($month = 1; $month <= 12; $month++) {
                    $end = new DateTimeImmutable(sprintf('%d-%02d-01', $year, $month))->modify('last day of this month');
                    $periods[] = [sprintf('%d-%02d', $year, $month), $end->modify('+'.$this->offsetDays($survey).' days')];
                }
                break;
        }

        return $periods;
    }

    /**
     * Days between the end of the reference period and the delivery deadline.
     */
    private function offsetDays(SurveyCode $survey): int
    {
        return match ($survey) {
            SurveyCode::BESTA => 35,
            SurveyCode::HESTA => 10,
            SurveyCode::ISTAT_VELA => 45,
            SurveyCode::ISTAT_FOI => 25,
            SurveyCode::ISTAT_DETT => 20,
            default => 30,
        };
    }
}
