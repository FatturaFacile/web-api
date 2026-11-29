<?php

declare(strict_types=1);

use Modules\StatisticalSurveys\Application\Services\Export\ExportDocument;
use Modules\StatisticalSurveys\Application\Services\Export\OfficialFileWriter;
use Modules\StatisticalSurveys\Domain\Enums\Authority;
use Modules\StatisticalSurveys\Domain\Enums\CheckSeverity;
use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;
use Modules\StatisticalSurveys\Domain\Enums\FieldUnit;
use Modules\StatisticalSurveys\Domain\Enums\PlausibilityStatus;
use Modules\StatisticalSurveys\Domain\Enums\RoundingRule;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\Services\DeadlineCalendar;
use Modules\StatisticalSurveys\Domain\Services\FormulaEvaluator;
use Modules\StatisticalSurveys\Domain\Services\RoundingPolicy;
use Modules\StatisticalSurveys\Domain\Services\SurveyCatalog;
use Modules\StatisticalSurveys\Domain\Services\SurveyPlausibilityValidatorService;
use Modules\StatisticalSurveys\Domain\ValueObjects\CheckResult;
use Modules\StatisticalSurveys\Domain\ValueObjects\ReferencePeriod;

test('every survey has unique fields and its derived totals read earlier fields', function (): void {
    $catalog = new SurveyCatalog;
    $formulas = new FormulaEvaluator;

    foreach (SurveyCode::cases() as $survey) {
        $seen = [];

        foreach ($catalog->fields($survey) as $field) {
            expect(array_key_exists($field->field, $seen))->toBeFalse();

            foreach ($formulas->components($field) as $component) {
                expect(array_key_exists($component, $seen))->toBeTrue();
            }

            $seen[$field->field] = true;
            expect($field->isDerived() || $field->domain !== null)->toBeTrue();
        }
    }
});

test('the surveys know their authority, periodicity and official formats', function (): void {
    $catalog = new SurveyCatalog;

    expect(SurveyCode::LSE_RSS->authority())->toBe(Authority::UST_BFS_CH)
        ->and(SurveyCode::ISTAT_VELA->authority())->toBe(Authority::ISTAT_IT)
        ->and($catalog->periodicity(SurveyCode::LSE_RSS)->value)->toBe('BIENNIAL_EVEN_YEARS')
        ->and($catalog->periodicity(SurveyCode::HESTA)->value)->toBe('MONTHLY')
        ->and($catalog->periodicity(SurveyCode::BESTA)->value)->toBe('QUARTERLY')
        ->and($catalog->periodicity(SurveyCode::WS)->value)->toBe('ANNUAL')
        ->and($catalog->defaultFormat(SurveyCode::LSE_RSS))->toBe(ExportFormat::SWISSDEC_ELM_XML)
        ->and($catalog->defaultFormat(SurveyCode::ISTAT_FOI))->toBe(ExportFormat::ISTAT_INDATA_XML)
        ->and($catalog->formats(SurveyCode::ISTAT_SCI_PMI))->toContain(ExportFormat::ISTAT_XLSX);
});

test('the money unit follows the currency of the authority', function (): void {
    expect(FieldUnit::MONEY->resolve(Authority::UST_BFS_CH))->toBe('CHF')
        ->and(FieldUnit::MONEY->resolve(Authority::ISTAT_IT))->toBe('EUR')
        ->and(FieldUnit::HOURS->resolve(Authority::ISTAT_IT))->toBe('HOURS');
});

test('the official rounding rules round half away from zero', function (): void {
    $policy = new RoundingPolicy;

    expect($policy->round(12.345, RoundingRule::EXACT_2_DECIMALS))->toBe(12.35)
        ->and($policy->round(12.5, RoundingRule::NEAREST_INTEGER))->toBe(13.0)
        ->and($policy->round(-12.5, RoundingRule::NEAREST_INTEGER))->toBe(-13.0)
        ->and($policy->round(1499.99, RoundingRule::THOUSANDS_CHF))->toBe(1000.0)
        ->and($policy->round(1500.0, RoundingRule::THOUSANDS_EUR))->toBe(2000.0)
        ->and($policy->round(74.96, RoundingRule::PERCENTAGE_1_DECIMAL))->toBe(75.0)
        ->and(RoundingRule::THOUSANDS_CHF->scale())->toBe(1000)
        ->and(RoundingRule::NEAREST_INTEGER->scale())->toBe(1);
});

test('the reference periods resolve to their data window', function (): void {
    $quarter = ReferencePeriod::forSurvey(SurveyCode::BESTA, '2026-Q3');
    $month = ReferencePeriod::forSurvey(SurveyCode::ISTAT_FOI, '2026-02');
    $year = ReferencePeriod::forSurvey(SurveyCode::WS, '2026');
    $wages = ReferencePeriod::forSurvey(SurveyCode::LSE_RSS, '2026');

    expect($quarter->from->format('Y-m-d'))->toBe('2026-07-01')
        ->and($quarter->to->format('Y-m-d'))->toBe('2026-09-30')
        ->and($quarter->months())->toBe(3)
        ->and($month->to->format('Y-m-d'))->toBe('2026-02-28')
        ->and($year->days())->toBe(365)
        ->and($year->months())->toBe(12)
        // the wage structure survey reads the payroll of October
        ->and($wages->from->format('Y-m-d'))->toBe('2026-10-01')
        ->and($wages->to->format('Y-m-d'))->toBe('2026-10-31')
        ->and($wages->fullYear()->from->format('Y-m-d'))->toBe('2026-01-01')
        ->and(ReferencePeriod::isValid('2026-Q5'))->toBeFalse()
        ->and(ReferencePeriod::isValid('2026-13'))->toBeFalse()
        ->and(ReferencePeriod::isValid('2026-Q4'))->toBeTrue();
});

test('an unsupported reference period is refused', function (): void {
    ReferencePeriod::forSurvey(SurveyCode::WS, 'Q3-2026');
})->throws(InvalidArgumentException::class);

test('the statutory calendar lists the periods of each survey with sanctionable deadlines', function (): void {
    $calendar = new DeadlineCalendar;
    $swiss = $calendar->forYear(2026, [Authority::UST_BFS_CH]);
    $italian = $calendar->forYear(2027, [Authority::ISTAT_IT]);
    $bySurvey = static fn (array $rows, SurveyCode $s): array => array_values(array_filter($rows, static fn (array $r): bool => $r['survey_code'] === $s));

    expect($swiss)->toHaveCount(18)
        ->and($bySurvey($swiss, SurveyCode::LSE_RSS))->toHaveCount(1)
        ->and($calendar->forYear(2027, [Authority::UST_BFS_CH]))->toHaveCount(17)
        ->and($bySurvey($swiss, SurveyCode::BESTA)[0]['mandatory_deadline'])->toBe('2026-05-05')
        ->and($bySurvey($swiss, SurveyCode::WS)[0]['mandatory_deadline'])->toBe('2027-06-30')
        ->and($bySurvey($italian, SurveyCode::ISTAT_VELA)[3]['reference_period'])->toBe('2027-Q4')
        ->and($bySurvey($italian, SurveyCode::ISTAT_VELA)[0]['mandatory_deadline'])->toBe('2027-05-15')
        ->and($bySurvey($italian, SurveyCode::ISTAT_FOI))->toHaveCount(12)
        ->and(array_unique(array_column($italian, 'is_sanctionable')))->toBe([true]);
});

test('the formulas sum signed fields and divide with a zero guard', function (): void {
    $catalog = new SurveyCatalog;
    $formulas = new FormulaEvaluator;
    $valueAdded = $catalog->field(SurveyCode::WS, 'gross_value_added');
    $average = $catalog->field(SurveyCode::LSE_RSS, 'standardized_gross_avg');

    expect($formulas->evaluate($valueAdded, ['operating_revenue' => 900.0, 'inventory_changes' => 20.0, 'goods_materials' => 400.0, 'external_services' => 100.0]))->toBe(420.0)
        ->and($formulas->evaluate($average, ['standardized_gross_total' => 11000.0, 'employees_total' => 2.0]))->toBe(5500.0)
        ->and($formulas->evaluate($average, ['standardized_gross_total' => 11000.0, 'employees_total' => 0.0]))->toBe(0.0)
        ->and($formulas->components($average))->toBe(['standardized_gross_total', 'employees_total']);
});

/**
 * @param  list<CheckResult>  $results
 */
function ssCheck(array $results, string $code): ?object
{
    foreach ($results as $result) {
        if ($result->code === $code) {
            return $result;
        }
    }

    return null;
}

test('the value added must equal revenues less intermediate costs', function (): void {
    $validator = new SurveyPlausibilityValidatorService;
    $values = ['operating_revenue' => 900000.0, 'inventory_changes' => 0.0, 'goods_materials' => 400000.0, 'external_services' => 100000.0, 'gross_value_added' => 400000.0];

    expect(ssCheck($validator->validate(SurveyCode::WS, $values), 'VALUE_ADDED')->severity)->toBe(CheckSeverity::OK);

    $broken = ssCheck($validator->validate(SurveyCode::WS, ['gross_value_added' => 450000.0] + $values), 'VALUE_ADDED');

    expect($broken->severity)->toBe(CheckSeverity::ERROR)
        ->and($broken->expected)->toBe(400000.0)
        ->and($broken->actual)->toBe(450000.0)
        ->and($broken->isBlocking())->toBeTrue()
        ->and($broken->messageKey)->toBe('STATSURVEY.PLAUS.VALUE_ADDED.FAIL')
        ->and($broken->hintKey)->toBe('STATSURVEY.PLAUS.VALUE_ADDED.HINT');
});

test('the geographic split of the FOI turnover and orders must add up without drift', function (): void {
    $validator = new SurveyPlausibilityValidatorService;
    $ok = ['turnover_domestic' => 900.0, 'turnover_eurozone' => 2000.0, 'turnover_extra_eu' => 500.0, 'turnover_total' => 3400.0, 'orders_domestic' => 10.0, 'orders_eurozone' => 20.0, 'orders_extra_eu' => 30.0, 'orders_total' => 60.0];

    expect(ssCheck($validator->validate(SurveyCode::ISTAT_FOI, $ok), 'GEO_SPLIT_TURNOVER')->severity)->toBe(CheckSeverity::OK);

    $results = $validator->validate(SurveyCode::ISTAT_FOI, ['turnover_total' => 3401.0, 'orders_total' => 61.0] + $ok);

    expect(ssCheck($results, 'GEO_SPLIT_TURNOVER')->severity)->toBe(CheckSeverity::ERROR)
        ->and(ssCheck($results, 'GEO_SPLIT_ORDERS')->severity)->toBe(CheckSeverity::ERROR)
        ->and($validator->statusOf($results))->toBe(PlausibilityStatus::FAILED);
});

test('the fixed assets roll forward must close', function (): void {
    $validator = new SurveyPlausibilityValidatorService;
    $values = ['opening_net_value' => 100000.0, 'fa_acquisitions' => 30000.0, 'fa_revaluations' => 0.0, 'fa_disposals' => 10000.0, 'fa_depreciation' => 20000.0, 'closing_net_value' => 100000.0];

    expect(ssCheck($validator->validate(SurveyCode::ISTAT_SCI_PMI, $values), 'FIXED_ASSETS_ROLLFORWARD')->severity)->toBe(CheckSeverity::OK)
        ->and(ssCheck($validator->validate(SurveyCode::ISTAT_SCI_PMI, ['closing_net_value' => 90000.0] + $values), 'FIXED_ASSETS_ROLLFORWARD')->severity)->toBe(CheckSeverity::ERROR);
});

test('the weekly hours per FTE must stay between 35 and 48', function (): void {
    $validator = new SurveyPlausibilityValidatorService;

    expect(ssCheck($validator->validate(SurveyCode::LSE_RSS, ['weekly_hours_total' => 82.0, 'fte_total' => 2.0, 'employees_total' => 2.0]), 'FTE_HOURS')->severity)->toBe(CheckSeverity::OK);

    $low = ssCheck($validator->validate(SurveyCode::LSE_RSS, ['weekly_hours_total' => 60.0, 'fte_total' => 2.0, 'employees_total' => 2.0]), 'FTE_HOURS');

    expect($low->severity)->toBe(CheckSeverity::WARNING)
        ->and($low->actual)->toBe(30.0)
        ->and($low->expected)->toBe(35.0);
});

test('paid staff must have a positive average wage inside the plausible bounds', function (): void {
    $validator = new SurveyPlausibilityValidatorService(new SurveyCatalog, ['lse_monthly_wage_min' => 1500.0, 'lse_monthly_wage_max' => 60000.0]);
    $base = ['employees_total' => 2.0, 'fte_total' => 2.0, 'weekly_hours_total' => 80.0];

    expect(ssCheck($validator->validate(SurveyCode::LSE_RSS, ['standardized_gross_total' => 0.0] + $base), 'LABOR_COST_PER_FTE')->severity)->toBe(CheckSeverity::ERROR)
        ->and(ssCheck($validator->validate(SurveyCode::LSE_RSS, ['standardized_gross_total' => 2000.0] + $base), 'LABOR_COST_PER_FTE')->severity)->toBe(CheckSeverity::WARNING)
        ->and(ssCheck($validator->validate(SurveyCode::LSE_RSS, ['standardized_gross_total' => 11000.0] + $base), 'LABOR_COST_PER_FTE')->severity)->toBe(CheckSeverity::OK);
});

test('the vacancies are never negative and do not exceed half of the staff', function (): void {
    $validator = new SurveyPlausibilityValidatorService;
    $base = ['headcount_total' => 10.0, 'headcount_male' => 5.0, 'headcount_female' => 5.0, 'headcount_full_time' => 10.0, 'headcount_part_time_1' => 0.0, 'headcount_part_time_2' => 0.0];

    $fine = $validator->validate(SurveyCode::BESTA, ['vacancies_open' => 5.0] + $base);
    $many = $validator->validate(SurveyCode::BESTA, ['vacancies_open' => 6.0] + $base);
    $negative = $validator->validate(SurveyCode::BESTA, ['vacancies_open' => -1.0] + $base);

    expect(ssCheck($fine, 'VACANCY_RATE')->severity)->toBe(CheckSeverity::OK)
        ->and(ssCheck($many, 'VACANCY_RATE')->severity)->toBe(CheckSeverity::WARNING)
        ->and($validator->statusOf($many))->toBe(PlausibilityStatus::WARNINGS)
        ->and(ssCheck($negative, 'VACANCY_NEGATIVE')->severity)->toBe(CheckSeverity::ERROR)
        ->and($validator->statusOf($negative))->toBe(PlausibilityStatus::FAILED)
        ->and($validator->statusOf($validator->validate(SurveyCode::BESTA, ['vacancies_open' => 1.0] + $base)))->toBe(PlausibilityStatus::PASSED);
});

test('the occupancy of the beds cannot exceed 100 percent', function (): void {
    $validator = new SurveyPlausibilityValidatorService;

    expect(ssCheck($validator->validate(SurveyCode::HESTA, ['occupancy_rate' => 87.5, 'arrivals_total' => 10.0, 'overnights_total' => 30.0]), 'OCCUPANCY_RATE')->severity)->toBe(CheckSeverity::OK)
        ->and(ssCheck($validator->validate(SurveyCode::HESTA, ['occupancy_rate' => 104.0, 'arrivals_total' => 10.0, 'overnights_total' => 30.0]), 'OCCUPANCY_RATE')->severity)->toBe(CheckSeverity::ERROR)
        ->and(ssCheck($validator->validate(SurveyCode::HESTA, ['occupancy_rate' => 50.0, 'arrivals_total' => 40.0, 'overnights_total' => 30.0]), 'ARRIVALS_VS_OVERNIGHTS')->severity)->toBe(CheckSeverity::WARNING);
});

test('a negative figure that is not a signed movement is reported', function (): void {
    $validator = new SurveyPlausibilityValidatorService;
    $results = $validator->validate(SurveyCode::ISTAT_FOI, ['turnover_domestic' => -5.0, 'turnover_eurozone' => 0.0, 'turnover_extra_eu' => 0.0, 'turnover_total' => -5.0]);
    $check = ssCheck($results, 'NEGATIVE_VALUES');

    expect($check->severity)->toBe(CheckSeverity::WARNING)
        ->and($check->fieldCodes)->toBe(['turnover_domestic', 'turnover_total']);
});

test('the official files are rendered in XML, CSV and XLSX', function (): void {
    $writer = new OfficialFileWriter;
    $fields = [
        ['section' => 'FOI_TURNOVER', 'field' => 'turnover_domestic', 'unit' => 'EUR', 'scale' => 1, 'value' => 900.0, 'raw' => 900.0, 'overridden' => false],
        ['section' => 'FOI_TURNOVER', 'field' => 'turnover_total', 'unit' => 'EUR', 'scale' => 1, 'value' => 900.5, 'raw' => 900.5, 'overridden' => true],
    ];
    $document = fn (ExportFormat $format): ExportDocument => new ExportDocument(
        SurveyCode::ISTAT_FOI, Authority::ISTAT_IT, $format, '2026-12', 3, '2027-01-18T09:00:00+00:00',
        ['name' => 'Rossi & Figli', 'legal_name' => 'Rossi & Figli Srl', 'vat_number' => 'IT01234567897', 'uid_number' => '', 'fiscal_code' => '', 'country' => 'IT'], $fields,
    );

    $xml = $writer->render($document(ExportFormat::ISTAT_INDATA_XML));
    $esurvey = $writer->render($document(ExportFormat::UST_ESURVEY_XML));
    $csv = $writer->render($document(ExportFormat::ISTAT_CSV));

    expect(simplexml_load_string($xml))->not->toBeFalse()
        ->and($xml)->toContain('rilevazione="ISTAT_FOI"')
        ->and($xml)->toContain('versione="3"')
        ->and($xml)->toContain('Rossi &amp; Figli')
        ->and($xml)->toContain('<Campo code="turnover_total" unit="EUR" scale="1">900.5</Campo>')
        ->and($esurvey)->toContain('<eSurvey authority="BFS" survey="ISTAT_FOI"')
        ->and($csv)->toContain("F;ISTAT_FOI;2026-12;FOI_TURNOVER;turnover_domestic;EUR;1;900\n")
        ->and(substr($writer->render($document(ExportFormat::ISTAT_XLSX)), 0, 2))->toBe('PK');
});

test('the export formats have an extension and a MIME type', function (): void {
    expect(ExportFormat::SWISSDEC_ELM_XML->extension())->toBe('xml')
        ->and(ExportFormat::UST_CSV->mimeType())->toBe('text/csv')
        ->and(ExportFormat::ISTAT_XLSX->extension())->toBe('xlsx')
        ->and(ExportFormat::ISTAT_XLSX->mimeType())->toContain('spreadsheetml');
});
