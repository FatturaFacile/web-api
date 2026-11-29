<?php

declare(strict_types=1);

namespace Modules\StatisticalSurveys\Domain\Services;

use InvalidArgumentException;
use Modules\StatisticalSurveys\Domain\Enums\AggregationMethod as Agg;
use Modules\StatisticalSurveys\Domain\Enums\ExportFormat;
use Modules\StatisticalSurveys\Domain\Enums\FieldUnit as Unit;
use Modules\StatisticalSurveys\Domain\Enums\Periodicity;
use Modules\StatisticalSurveys\Domain\Enums\RoundingRule as Round;
use Modules\StatisticalSurveys\Domain\Enums\SourceDomain as Dom;
use Modules\StatisticalSurveys\Domain\Enums\SurveyCode;
use Modules\StatisticalSurveys\Domain\ValueObjects\FieldDefinition;

/**
 * The structure of every supported questionnaire: sections, fields, units, official rounding, the derived totals and the default (system) mapping rule
 * of each mapped field, for the Swiss KMU chart of accounts (ch_kmu_pme) and the Italian chart of accounts (it_general_ledger). Field codes are unique
 * concepts shared by the surveys; their labels are the `STATSURVEY.FIELD.<code>` translation keys and the section titles `STATSURVEY.SECTION.<section>`.
 *
 * Criteria vocabulary (read by the extractors in the application layer): `metric` selects the measure of a source domain, `accounts` lists the account code
 * prefixes per chart standard, `window` = YEAR widens the reference window to the whole year, `as_of` = START|END reads a point in time, `monthly_average`
 * divides by the months of the window.
 */
final class SurveyCatalog
{
    private const string CH = 'ch_kmu_pme';

    private const string IT = 'it_general_ledger';

    /** @var array<string, list<FieldDefinition>>|null */
    private static ?array $cache = null;

    /**
     * @return list<FieldDefinition>
     */
    public function fields(SurveyCode $survey): array
    {
        return self::definitions()[$survey->value] ?? throw new InvalidArgumentException("Unknown survey [{$survey->value}].");
    }

    public function field(SurveyCode $survey, string $fieldCode): ?FieldDefinition
    {
        foreach ($this->fields($survey) as $definition) {
            if ($definition->field === $fieldCode) {
                return $definition;
            }
        }

        return null;
    }

    /**
     * @return list<string>
     */
    public function sections(SurveyCode $survey): array
    {
        return array_values(array_unique(array_map(static fn (FieldDefinition $f): string => $f->section, $this->fields($survey))));
    }

    public function periodicity(SurveyCode $survey): Periodicity
    {
        return match ($survey) {
            SurveyCode::LSE_RSS => Periodicity::BIENNIAL_EVEN_YEARS,
            SurveyCode::BESTA, SurveyCode::ISTAT_VELA => Periodicity::QUARTERLY,
            SurveyCode::HESTA, SurveyCode::ISTAT_FOI, SurveyCode::ISTAT_DETT => Periodicity::MONTHLY,
            SurveyCode::WS, SurveyCode::ISTAT_SCI_PMI => Periodicity::ANNUAL,
        };
    }

    /**
     * @return list<ExportFormat>
     */
    public function formats(SurveyCode $survey): array
    {
        return match ($survey) {
            SurveyCode::LSE_RSS => [ExportFormat::SWISSDEC_ELM_XML, ExportFormat::UST_CSV],
            SurveyCode::BESTA, SurveyCode::WS, SurveyCode::HESTA => [ExportFormat::UST_ESURVEY_XML, ExportFormat::UST_CSV],
            SurveyCode::ISTAT_SCI_PMI, SurveyCode::ISTAT_VELA, SurveyCode::ISTAT_FOI, SurveyCode::ISTAT_DETT => [ExportFormat::ISTAT_INDATA_XML, ExportFormat::ISTAT_CSV, ExportFormat::ISTAT_XLSX],
        };
    }

    public function defaultFormat(SurveyCode $survey): ExportFormat
    {
        return $this->formats($survey)[0];
    }

    /**
     * @return array<string, list<FieldDefinition>>
     */
    private static function definitions(): array
    {
        return self::$cache ??= [
            SurveyCode::LSE_RSS->value => self::lse(),
            SurveyCode::BESTA->value => self::besta(),
            SurveyCode::WS->value => self::ws(),
            SurveyCode::HESTA->value => self::hesta(),
            SurveyCode::ISTAT_SCI_PMI->value => self::sciPmi(),
            SurveyCode::ISTAT_VELA->value => self::vela(),
            SurveyCode::ISTAT_FOI->value => self::foi(),
            SurveyCode::ISTAT_DETT->value => self::dett(),
        ];
    }

    /**
     * @param  array<string, mixed>  $criteria
     */
    private static function m(string $section, string $field, Unit $unit, Round $round, Dom $domain, array $criteria, Agg $agg, int $sign = 1): FieldDefinition
    {
        return new FieldDefinition($section, $field, $unit, $round, $domain, $criteria, $agg, $sign);
    }

    /**
     * @param  array<string, int>  $terms
     */
    private static function sum(string $section, string $field, Unit $unit, Round $round, array $terms): FieldDefinition
    {
        return new FieldDefinition($section, $field, $unit, $round, formula: ['type' => 'sum', 'terms' => $terms]);
    }

    private static function ratio(string $section, string $field, Unit $unit, Round $round, string $numerator, string $denominator, float $factor = 1.0): FieldDefinition
    {
        return new FieldDefinition($section, $field, $unit, $round, formula: ['type' => 'ratio', 'numerator' => $numerator, 'denominator' => $denominator, 'factor' => $factor]);
    }

    /**
     * @param  list<string>  $ch
     * @param  list<string>  $it
     * @return array<string, mixed>
     */
    private static function accounts(array $ch, array $it, array $extra = []): array
    {
        return ['accounts' => [self::CH => $ch, self::IT => $it]] + $extra;
    }

    /**
     * @return list<FieldDefinition>
     */
    private static function lse(): array
    {
        $s1 = 'LSE_WORKFORCE';
        $s2 = 'LSE_WORKING_TIME';
        $s3 = 'LSE_WAGES';
        $emp = fn (string $field, array $extra = []): FieldDefinition => self::m($s1, $field, Unit::COUNT, Round::NEAREST_INTEGER, Dom::HR_PAYROLL, ['metric' => 'employees'] + $extra, Agg::HEADCOUNT);
        $wage = fn (string $field, array $extra): FieldDefinition => self::m($s3, $field, Unit::MONEY, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'wage_lines'] + $extra, Agg::NET_BALANCE);

        return [
            $emp('employees_total'),
            $emp('employees_male', ['gender' => 'M']),
            $emp('employees_female', ['gender' => 'F']),
            $emp('permit_ch', ['permit' => 'CH']),
            $emp('permit_b', ['permit' => 'B']),
            $emp('permit_c', ['permit' => 'C']),
            $emp('permit_g', ['permit' => 'G']),
            $emp('permit_l', ['permit' => 'L']),
            self::m($s2, 'fte_total', Unit::FTE, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'fte'], Agg::FTE_ETP),
            self::m($s2, 'weekly_hours_total', Unit::HOURS, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'weekly_hours'], Agg::HOURS_SUM),
            self::m($s2, 'paid_hours_month', Unit::HOURS, Round::NEAREST_INTEGER, Dom::HR_PAYROLL, ['metric' => 'paid_hours'], Agg::HOURS_SUM),
            self::m($s2, 'age_years_total', Unit::YEARS, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'age_years'], Agg::NET_BALANCE),
            self::m($s2, 'service_years_total', Unit::YEARS, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'service_years'], Agg::NET_BALANCE),
            self::ratio($s2, 'activity_rate_avg', Unit::PERCENT, Round::PERCENTAGE_1_DECIMAL, 'fte_total', 'employees_total', 100.0),
            self::ratio($s2, 'weekly_hours_avg', Unit::HOURS, Round::EXACT_2_DECIMALS, 'weekly_hours_total', 'employees_total'),
            self::ratio($s2, 'age_avg', Unit::YEARS, Round::EXACT_2_DECIMALS, 'age_years_total', 'employees_total'),
            self::ratio($s2, 'service_years_avg', Unit::YEARS, Round::EXACT_2_DECIMALS, 'service_years_total', 'employees_total'),
            self::m($s3, 'gross_salary_total', Unit::MONEY, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'gross_total'], Agg::NET_BALANCE),
            $wage('base_salary_total', ['wage_type_codes' => ['1000', '1005', '1006']]),
            $wage('allowances_total', ['wage_type_codes' => ['1010', '1020', '1030']]),
            $wage('thirteenth_pro_rata', ['wage_type_codes' => ['1200'], 'window' => 'YEAR', 'divide_by' => 12]),
            $wage('bonus_pro_rata', ['wage_type_codes' => ['1100'], 'window' => 'YEAR', 'divide_by' => 12]),
            $wage('social_ahv_iv_eo', ['wage_type_codes' => ['9000']]),
            $wage('social_alv', ['wage_type_codes' => ['9010']]),
            $wage('social_nbu', ['wage_type_codes' => ['9020']]),
            $wage('social_bvg', ['wage_type_codes' => ['9040']]),
            self::m($s3, 'standardized_gross_total', Unit::MONEY, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'standardized_gross'], Agg::NET_BALANCE),
            self::ratio($s3, 'standardized_gross_avg', Unit::MONEY, Round::EXACT_2_DECIMALS, 'standardized_gross_total', 'employees_total'),
        ];
    }

    /**
     * @return list<FieldDefinition>
     */
    private static function besta(): array
    {
        $s1 = 'BESTA_HEADCOUNT';
        $head = fn (string $field, array $extra = []): FieldDefinition => self::m($s1, $field, Unit::COUNT, Round::NEAREST_INTEGER, Dom::HR_PAYROLL, ['metric' => 'headcount_at', 'as_of' => 'END'] + $extra, Agg::HEADCOUNT);

        return [
            $head('headcount_total'),
            $head('headcount_male', ['gender' => 'M']),
            $head('headcount_female', ['gender' => 'F']),
            $head('headcount_full_time', ['band' => 'FULL_TIME']),
            $head('headcount_part_time_1', ['band' => 'PART_TIME_I']),
            $head('headcount_part_time_2', ['band' => 'PART_TIME_II']),
            self::m($s1, 'fte_total', Unit::FTE, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'headcount_at', 'as_of' => 'END'], Agg::FTE_ETP),
            self::m('BESTA_VACANCIES', 'vacancies_open', Unit::COUNT, Round::NEAREST_INTEGER, Dom::HR_ATS_VACANCIES, ['metric' => 'vacancies', 'as_of' => 'END'], Agg::NET_BALANCE),
            self::m('BESTA_OUTLOOK', 'employment_forecast', Unit::COUNT, Round::NEAREST_INTEGER, Dom::HR_ATS_VACANCIES, ['metric' => 'manual_input', 'default_value' => 0], Agg::NET_BALANCE),
            self::m('BESTA_OUTLOOK', 'recruitment_difficulty', Unit::COUNT, Round::NEAREST_INTEGER, Dom::HR_ATS_VACANCIES, ['metric' => 'manual_input', 'default_value' => 0], Agg::NET_BALANCE),
        ];
    }

    /**
     * @return list<FieldDefinition>
     */
    private static function ws(): array
    {
        $s1 = 'WS_REVENUE';
        $s2 = 'WS_COSTS';
        $s3 = 'WS_INVESTMENTS';
        $gl = fn (string $section, string $field, array $ch, array $it, int $sign = 1): FieldDefinition => self::m($section, $field, Unit::MONEY, Round::THOUSANDS_CHF, Dom::ACCOUNTING_GL, self::accounts($ch, $it), Agg::NET_BALANCE, $sign);
        $inv = fn (string $field, string $type): FieldDefinition => self::m($s3, $field, Unit::MONEY, Round::THOUSANDS_CHF, Dom::FIXED_ASSETS, ['movement' => 'ACQUISITION', 'asset_type' => $type], Agg::NET_BALANCE);

        return [
            $gl($s1, 'operating_revenue', ['30', '32', '34', '36', '37', '38'], ['40.01', '40.02', '40.03', '40.04'], -1),
            $gl($s1, 'inventory_changes', ['39', '48'], ['50.04'], -1),
            $gl($s2, 'goods_materials', ['40', '42'], ['50.01', '50.02', '50.03']),
            $gl($s2, 'external_services', ['44', '45', '46', '47', '60', '61', '62', '63', '64', '65', '66', '67'], ['51', '52']),
            $gl($s2, 'personnel_wages', ['50'], ['53.01']),
            $gl($s2, 'personnel_social', ['57'], ['53.02', '53.03']),
            $gl($s2, 'personnel_other', ['58', '59'], ['53.9']),
            $gl($s2, 'depreciation', ['68'], ['54.01', '54.02']),
            $gl($s2, 'rd_expenditure', ['6590'], ['51.10']),
            $inv('investments_tangible', 'tangible'),
            $inv('investments_intangible', 'intangible'),
            self::sum('WS_VALUE_ADDED', 'personnel_total', Unit::MONEY, Round::THOUSANDS_CHF, ['personnel_wages' => 1, 'personnel_social' => 1, 'personnel_other' => 1]),
            self::sum('WS_VALUE_ADDED', 'gross_value_added', Unit::MONEY, Round::THOUSANDS_CHF, ['operating_revenue' => 1, 'inventory_changes' => 1, 'goods_materials' => -1, 'external_services' => -1]),
        ];
    }

    /**
     * @return list<FieldDefinition>
     */
    private static function hesta(): array
    {
        $fields = [
            self::m('HESTA_CAPACITY', 'rooms_available', Unit::COUNT, Round::NEAREST_INTEGER, Dom::HOSPITALITY_FRONT_DESK, ['metric' => 'rooms'], Agg::COUNT_DISTINCT),
            self::m('HESTA_CAPACITY', 'beds_available', Unit::COUNT, Round::NEAREST_INTEGER, Dom::HOSPITALITY_FRONT_DESK, ['metric' => 'beds'], Agg::NET_BALANCE),
            self::m('HESTA_CAPACITY', 'bed_nights_available', Unit::COUNT, Round::NEAREST_INTEGER, Dom::HOSPITALITY_FRONT_DESK, ['metric' => 'bed_nights'], Agg::NET_BALANCE),
        ];
        $arrivals = [];
        $overnights = [];

        foreach (self::hestaCountries() as $country) {
            $arrivals[] = self::m('HESTA_ARRIVALS', 'arrivals_'.strtolower($country), Unit::COUNT, Round::NEAREST_INTEGER, Dom::HOSPITALITY_FRONT_DESK, ['metric' => 'arrivals', 'country' => $country], Agg::NET_BALANCE);
            $overnights[] = self::m('HESTA_OVERNIGHTS', 'overnights_'.strtolower($country), Unit::COUNT, Round::NEAREST_INTEGER, Dom::HOSPITALITY_FRONT_DESK, ['metric' => 'overnights', 'country' => $country], Agg::NET_BALANCE);
        }

        $arrivalTerms = [];
        $overnightTerms = [];

        foreach (self::hestaCountries() as $country) {
            $arrivalTerms['arrivals_'.strtolower($country)] = 1;
            $overnightTerms['overnights_'.strtolower($country)] = 1;
        }

        return [
            ...$fields,
            ...$arrivals,
            self::sum('HESTA_ARRIVALS', 'arrivals_total', Unit::COUNT, Round::NEAREST_INTEGER, $arrivalTerms),
            ...$overnights,
            self::sum('HESTA_OVERNIGHTS', 'overnights_total', Unit::COUNT, Round::NEAREST_INTEGER, $overnightTerms),
            self::ratio('HESTA_OVERNIGHTS', 'occupancy_rate', Unit::PERCENT, Round::PERCENTAGE_1_DECIMAL, 'overnights_total', 'bed_nights_available', 100.0),
        ];
    }

    /**
     * Guest countries of residence reported individually to UST/BFS; every other country (and an unknown one) goes to OTHER.
     *
     * @return list<string>
     */
    public static function hestaCountries(): array
    {
        return ['CH', 'DE', 'FR', 'IT', 'AT', 'GB', 'US', 'OTHER'];
    }

    /**
     * @return list<FieldDefinition>
     */
    private static function sciPmi(): array
    {
        $gl = fn (string $section, string $field, array $it, int $sign = 1): FieldDefinition => self::m($section, $field, Unit::MONEY, Round::THOUSANDS_EUR, Dom::ACCOUNTING_GL, self::accounts([], $it), Agg::NET_BALANCE, $sign);
        $fa = fn (string $field, string $movement, array $extra = []): FieldDefinition => self::m('SCI_E_INVESTMENTS', $field, Unit::MONEY, Round::THOUSANDS_EUR, Dom::FIXED_ASSETS, ['movement' => $movement, 'asset_type' => 'any'] + $extra, Agg::NET_BALANCE);
        $avg = fn (string $field, array $extra = []): FieldDefinition => self::m('SCI_D_PERSONNEL', $field, Unit::FTE, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'employees', 'monthly_average' => true, 'window' => 'YEAR'] + $extra, Agg::HEADCOUNT);

        return [
            $gl('SCI_A_REVENUES', 'revenues_goods', ['40.01'], -1),
            $gl('SCI_A_REVENUES', 'revenues_services', ['40.02'], -1),
            $gl('SCI_A_REVENUES', 'revenues_other', ['40.03', '40.04'], -1),
            self::sum('SCI_A_REVENUES', 'revenues_total', Unit::MONEY, Round::THOUSANDS_EUR, ['revenues_goods' => 1, 'revenues_services' => 1, 'revenues_other' => 1]),
            $gl('SCI_B_COSTS', 'cost_materials', ['50.01', '50.02', '50.03']),
            $gl('SCI_B_COSTS', 'inventory_changes', ['50.04'], -1),
            $gl('SCI_B_COSTS', 'cost_services', ['51']),
            $gl('SCI_B_COSTS', 'cost_rentals', ['52']),
            $gl('SCI_B_COSTS', 'cost_personnel', ['53']),
            $gl('SCI_B_COSTS', 'cost_depreciation', ['54']),
            $gl('SCI_B_COSTS', 'cost_other', ['55']),
            self::sum('SCI_B_COSTS', 'costs_total', Unit::MONEY, Round::THOUSANDS_EUR, ['cost_materials' => 1, 'inventory_changes' => -1, 'cost_services' => 1, 'cost_rentals' => 1, 'cost_personnel' => 1, 'cost_depreciation' => 1, 'cost_other' => 1]),
            self::sum('SCI_C_VALUE_ADDED', 'value_added', Unit::MONEY, Round::THOUSANDS_EUR, ['revenues_total' => 1, 'inventory_changes' => 1, 'cost_materials' => -1, 'cost_services' => -1, 'cost_rentals' => -1, 'cost_other' => -1]),
            $avg('avg_headcount_total'),
            $avg('avg_headcount_executives', ['qualification' => 'EXECUTIVE']),
            $avg('avg_headcount_middle_managers', ['qualification' => 'MIDDLE_MANAGER']),
            $avg('avg_headcount_white_collar', ['qualification' => 'WHITE_COLLAR']),
            $avg('avg_headcount_blue_collar', ['qualification' => 'BLUE_COLLAR']),
            $avg('avg_headcount_apprentices', ['qualification' => 'APPRENTICE']),
            self::m('SCI_D_PERSONNEL', 'gross_wages_total', Unit::MONEY, Round::THOUSANDS_EUR, Dom::HR_PAYROLL, ['metric' => 'gross_total', 'window' => 'YEAR'], Agg::NET_BALANCE),
            self::m('SCI_D_PERSONNEL', 'social_contributions_total', Unit::MONEY, Round::THOUSANDS_EUR, Dom::HR_PAYROLL, ['metric' => 'employer_contributions', 'window' => 'YEAR'], Agg::NET_BALANCE),
            $gl('SCI_D_PERSONNEL', 'tfr_accrual', ['53.03']),
            $fa('opening_net_value', 'OPENING_NET'),
            $fa('fa_acquisitions', 'ACQUISITION'),
            $fa('fa_disposals', 'DISPOSAL'),
            $fa('fa_revaluations', 'REVALUATION'),
            $fa('fa_depreciation', 'DEPRECIATION'),
            $fa('closing_net_value', 'CLOSING_NET'),
            $fa('investments_tangible', 'ACQUISITION', ['asset_type' => 'tangible']),
            $fa('investments_intangible', 'ACQUISITION', ['asset_type' => 'intangible']),
            $gl('SCI_F_RESEARCH', 'rd_expenditure', ['51.10']),
            self::m('SCI_G_LOCAL_UNITS', 'local_units_total', Unit::COUNT, Round::NEAREST_INTEGER, Dom::HR_PAYROLL, ['metric' => 'local_units'], Agg::COUNT_DISTINCT),
        ];
    }

    /**
     * @return list<FieldDefinition>
     */
    private static function vela(): array
    {
        $head = fn (string $field, array $extra, Agg $agg = Agg::HEADCOUNT): FieldDefinition => self::m('VELA_EMPLOYMENT', $field, Unit::COUNT, Round::NEAREST_INTEGER, Dom::HR_PAYROLL, $extra, $agg);
        $hours = fn (string $field, array $criteria): FieldDefinition => self::m('VELA_HOURS', $field, Unit::HOURS, Round::NEAREST_INTEGER, Dom::HR_TIME_ATTENDANCE, $criteria, Agg::HOURS_SUM);

        return [
            $head('occupied_start', ['metric' => 'headcount_at', 'as_of' => 'START']),
            $head('hires', ['metric' => 'hires']),
            $head('terminations', ['metric' => 'terminations']),
            $head('occupied_end', ['metric' => 'headcount_at', 'as_of' => 'END']),
            self::m('VELA_EMPLOYMENT', 'fte_total', Unit::FTE, Round::EXACT_2_DECIMALS, Dom::HR_PAYROLL, ['metric' => 'headcount_at', 'as_of' => 'END'], Agg::FTE_ETP),
            $hours('hours_ordinary', ['metric' => 'regular_hours']),
            $hours('hours_overtime', ['metric' => 'overtime_hours']),
            $hours('hours_vacation', ['metric' => 'leave_hours', 'leave_category' => 'vacation']),
            $hours('hours_sick', ['metric' => 'leave_hours', 'leave_category' => 'sick']),
            $hours('hours_maternity', ['metric' => 'leave_hours', 'leave_category' => 'maternity']),
            self::sum('VELA_HOURS', 'hours_paid_not_worked', Unit::HOURS, Round::NEAREST_INTEGER, ['hours_vacation' => 1, 'hours_sick' => 1, 'hours_maternity' => 1]),
            $hours('hours_cig', ['metric' => 'short_time_hours']),
            self::m('VELA_PAY', 'gross_wages_total', Unit::MONEY, Round::NEAREST_INTEGER, Dom::HR_PAYROLL, ['metric' => 'gross_total'], Agg::NET_BALANCE),
            self::m('VELA_PAY', 'social_charges_total', Unit::MONEY, Round::NEAREST_INTEGER, Dom::HR_PAYROLL, ['metric' => 'employer_contributions'], Agg::NET_BALANCE),
            self::m('VELA_VACANCIES', 'vacancies_open', Unit::COUNT, Round::NEAREST_INTEGER, Dom::HR_ATS_VACANCIES, ['metric' => 'vacancies', 'as_of' => 'END'], Agg::NET_BALANCE),
        ];
    }

    /**
     * @return list<FieldDefinition>
     */
    private static function foi(): array
    {
        $turnover = fn (string $field, string $market): FieldDefinition => self::m('FOI_TURNOVER', $field, Unit::MONEY, Round::NEAREST_INTEGER, Dom::SALES_INVOICES, ['market' => $market], Agg::NET_BALANCE);
        $orders = fn (string $field, string $market): FieldDefinition => self::m('FOI_ORDERS', $field, Unit::MONEY, Round::NEAREST_INTEGER, Dom::SALES_ORDERS, ['market' => $market], Agg::NET_BALANCE);

        return [
            $turnover('turnover_domestic', 'DOMESTIC'),
            $turnover('turnover_eurozone', 'EUROZONE'),
            $turnover('turnover_extra_eu', 'EXTRA_EU'),
            self::sum('FOI_TURNOVER', 'turnover_total', Unit::MONEY, Round::NEAREST_INTEGER, ['turnover_domestic' => 1, 'turnover_eurozone' => 1, 'turnover_extra_eu' => 1]),
            $orders('orders_domestic', 'DOMESTIC'),
            $orders('orders_eurozone', 'EUROZONE'),
            $orders('orders_extra_eu', 'EXTRA_EU'),
            self::sum('FOI_ORDERS', 'orders_total', Unit::MONEY, Round::NEAREST_INTEGER, ['orders_domestic' => 1, 'orders_eurozone' => 1, 'orders_extra_eu' => 1]),
        ];
    }

    /**
     * @return list<FieldDefinition>
     */
    private static function dett(): array
    {
        return [
            self::m('DETT_STORE', 'retail_store_food', Unit::MONEY, Round::NEAREST_INTEGER, Dom::POS_RETAIL, ['channel' => 'STORE', 'category_group' => 'FOOD'], Agg::NET_BALANCE),
            self::m('DETT_STORE', 'retail_store_nonfood', Unit::MONEY, Round::NEAREST_INTEGER, Dom::POS_RETAIL, ['channel' => 'STORE', 'category_group' => 'NON_FOOD'], Agg::NET_BALANCE),
            self::m('DETT_ECOMMERCE', 'retail_ecommerce_total', Unit::MONEY, Round::NEAREST_INTEGER, Dom::SALES_ORDERS, ['channel' => 'ECOMMERCE'], Agg::NET_BALANCE),
            self::sum('DETT_TOTAL', 'retail_total', Unit::MONEY, Round::NEAREST_INTEGER, ['retail_store_food' => 1, 'retail_store_nonfood' => 1, 'retail_ecommerce_total' => 1]),
            self::ratio('DETT_TOTAL', 'retail_food_share', Unit::PERCENT, Round::PERCENTAGE_1_DECIMAL, 'retail_store_food', 'retail_total', 100.0),
        ];
    }
}
