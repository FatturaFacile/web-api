<?php

declare(strict_types=1);

namespace Modules\Sustainability\Support;

use Modules\Sustainability\Models\EsgReportingPeriod;

/**
 * The structure of the three disclosure packages the cockpit generates, and the machine-readable concept each metric is
 * tagged with in the XBRL export:
 *  - EFRAG VSME (voluntary standard for SMEs): the Basic Module B3, B8-B11 and the Comprehensive Module C2, C3, C5, C9
 *    disclosures the ERP holds data for;
 *  - EU CSRD / ESRS: E1 climate change, S1 own workforce, G1 business conduct;
 *  - Swiss Art. 964a-964c CO and the Climate Ordinance (TCFD-aligned): governance, strategy, risk management, metrics and targets.
 * The titles are keys of the seeded dictionary (`esgApi.*`), never literal text.
 */
final class DisclosureCatalog
{
    /** Unit of every metric: tco2e, pure ratio, percent, number, hours, currency (of the period), or text. */
    public const array MetricUnits = [
        'scope1_tco2e' => 'tco2e',
        'scope2_location_tco2e' => 'tco2e',
        'scope2_market_tco2e' => 'tco2e',
        'scope3_tco2e' => 'tco2e',
        'total_tco2e' => 'tco2e',
        'intensity_per_million_revenue' => 'tco2e_per_million',
        'intensity_per_fte' => 'tco2e_per_fte',
        'verified_share_percent' => 'percent',
        'estimated_share_percent' => 'percent',
        'reduction_targets' => 'text',
        'headcount' => 'number',
        'fte' => 'number',
        'female_share_percent' => 'percent',
        'male_share_percent' => 'percent',
        'gender_pay_gap_unadjusted' => 'percent',
        'gender_pay_gap_adjusted' => 'percent',
        'turnover_rate' => 'percent',
        'training_hours_per_employee' => 'hours',
        'ltifr' => 'rate',
        'severity_rate' => 'rate',
        'recordable_injuries' => 'number',
        'model_231_score' => 'percent',
        'whistleblowing_status' => 'text',
        'board_female_percent' => 'percent',
    ];

    /**
     * Concept (prefix, element, unit id, decimals) of the numeric metrics. Text metrics are tagged as string facts.
     *
     * @var array<string, array{0: string, 1: string, 2: string|null, 3: int|null}>
     */
    public const array Concepts = [
        'scope1_tco2e' => ['esrs', 'GrossScope1GreenhouseGasEmissions', 'tCO2e', 3],
        'scope2_location_tco2e' => ['esrs', 'GrossLocationBasedScope2GreenhouseGasEmissions', 'tCO2e', 3],
        'scope2_market_tco2e' => ['esrs', 'GrossMarketBasedScope2GreenhouseGasEmissions', 'tCO2e', 3],
        'scope3_tco2e' => ['esrs', 'GrossScope3GreenhouseGasEmissions', 'tCO2e', 3],
        'total_tco2e' => ['esrs', 'GrossGreenhouseGasEmissionsTotal', 'tCO2e', 3],
        'intensity_per_million_revenue' => ['esrs', 'GreenhouseGasEmissionsIntensityPerNetRevenue', 'tCO2ePerMillion', 3],
        'intensity_per_fte' => ['esrs', 'GreenhouseGasEmissionsPerEmployee', 'tCO2ePerFte', 3],
        'verified_share_percent' => ['esrs', 'ShareOfAssuredGreenhouseGasEmissionsData', 'pure', 2],
        'estimated_share_percent' => ['esrs', 'ShareOfEstimatedGreenhouseGasEmissionsData', 'pure', 2],
        'reduction_targets' => ['esrs', 'GreenhouseGasEmissionReductionTargetsDescription', null, null],
        'headcount' => ['esrs', 'NumberOfEmployeesHeadCount', 'pure', 0],
        'fte' => ['esrs', 'NumberOfEmployeesFullTimeEquivalent', 'pure', 2],
        'female_share_percent' => ['esrs', 'PercentageOfFemaleEmployees', 'pure', 2],
        'male_share_percent' => ['esrs', 'PercentageOfMaleEmployees', 'pure', 2],
        'gender_pay_gap_unadjusted' => ['esrs', 'GenderPayGap', 'pure', 2],
        'gender_pay_gap_adjusted' => ['esrs', 'AdjustedGenderPayGap', 'pure', 2],
        'turnover_rate' => ['esrs', 'EmployeeTurnoverRate', 'pure', 2],
        'training_hours_per_employee' => ['esrs', 'AverageNumberOfTrainingHoursPerEmployee', 'pure', 2],
        'ltifr' => ['esrs', 'RateOfRecordableWorkRelatedAccidents', 'pure', 3],
        'severity_rate' => ['esrs', 'WorkRelatedInjurySeverityRate', 'pure', 3],
        'recordable_injuries' => ['esrs', 'NumberOfRecordableWorkRelatedAccidents', 'pure', 0],
        'model_231_score' => ['esrs', 'ComplianceControlSystemCoverageScore', 'pure', 2],
        'whistleblowing_status' => ['esrs', 'WhistleblowingChannelAuditStatus', null, null],
        'board_female_percent' => ['esrs', 'GenderDiversityInGovernanceBody', 'pure', 2],
    ];

    /**
     * @return list<array{code: string, title: string, metrics: list<string>}>
     */
    public static function sections(string $standard): array
    {
        return match ($standard) {
            EsgReportingPeriod::StandardEfragVsme => [
                self::section('B3', 'esgApi.dp.vsme.B3', ['scope1_tco2e', 'scope2_location_tco2e', 'scope2_market_tco2e', 'scope3_tco2e', 'total_tco2e', 'intensity_per_million_revenue']),
                self::section('B8', 'esgApi.dp.vsme.B8', ['headcount', 'fte', 'female_share_percent', 'male_share_percent', 'turnover_rate']),
                self::section('B9', 'esgApi.dp.vsme.B9', ['recordable_injuries', 'ltifr', 'severity_rate']),
                self::section('B10', 'esgApi.dp.vsme.B10', ['gender_pay_gap_unadjusted', 'training_hours_per_employee']),
                self::section('B11', 'esgApi.dp.vsme.B11', ['model_231_score', 'whistleblowing_status']),
                self::section('C2', 'esgApi.dp.vsme.C2', ['reduction_targets']),
                self::section('C3', 'esgApi.dp.vsme.C3', ['intensity_per_fte', 'verified_share_percent', 'estimated_share_percent']),
                self::section('C5', 'esgApi.dp.vsme.C5', ['gender_pay_gap_adjusted']),
                self::section('C9', 'esgApi.dp.vsme.C9', ['board_female_percent']),
            ],
            EsgReportingPeriod::StandardCsrdEsrs => [
                self::section('E1-4', 'esgApi.dp.esrs.E1-4', ['reduction_targets']),
                self::section('E1-6', 'esgApi.dp.esrs.E1-6', ['scope1_tco2e', 'scope2_location_tco2e', 'scope2_market_tco2e', 'scope3_tco2e', 'total_tco2e', 'intensity_per_million_revenue', 'intensity_per_fte']),
                self::section('S1-6', 'esgApi.dp.esrs.S1-6', ['headcount', 'fte', 'turnover_rate']),
                self::section('S1-9', 'esgApi.dp.esrs.S1-9', ['female_share_percent', 'male_share_percent', 'board_female_percent']),
                self::section('S1-13', 'esgApi.dp.esrs.S1-13', ['training_hours_per_employee']),
                self::section('S1-14', 'esgApi.dp.esrs.S1-14', ['recordable_injuries', 'ltifr', 'severity_rate']),
                self::section('S1-16', 'esgApi.dp.esrs.S1-16', ['gender_pay_gap_unadjusted', 'gender_pay_gap_adjusted']),
                self::section('G1-1', 'esgApi.dp.esrs.G1-1', ['model_231_score']),
                self::section('G1-3', 'esgApi.dp.esrs.G1-3', ['whistleblowing_status']),
            ],
            default => [
                self::section('GOV', 'esgApi.dp.ch.GOV', ['model_231_score', 'whistleblowing_status', 'board_female_percent']),
                self::section('STR', 'esgApi.dp.ch.STR', ['reduction_targets']),
                self::section('RSK', 'esgApi.dp.ch.RSK', ['verified_share_percent', 'estimated_share_percent']),
                self::section('MET', 'esgApi.dp.ch.MET', ['scope1_tco2e', 'scope2_location_tco2e', 'scope2_market_tco2e', 'scope3_tco2e', 'total_tco2e', 'intensity_per_million_revenue', 'intensity_per_fte']),
            ],
        };
    }

    /**
     * Namespace, prefix and taxonomy entry point of the XBRL export of a standard.
     *
     * @return array{prefix: string, namespace: string, entry_point: string}
     */
    public static function taxonomy(string $standard): array
    {
        return match ($standard) {
            EsgReportingPeriod::StandardEfragVsme => ['prefix' => 'vsme', 'namespace' => 'https://xbrl.efrag.org/taxonomy/vsme/2024-12-01', 'entry_point' => 'https://xbrl.efrag.org/taxonomy/vsme/2024-12-01/vsme-all.xsd'],
            EsgReportingPeriod::StandardCsrdEsrs => ['prefix' => 'esrs', 'namespace' => 'https://xbrl.efrag.org/taxonomy/esrs/2023-12-22', 'entry_point' => 'https://xbrl.efrag.org/taxonomy/esrs/2023-12-22/esrs_all.xsd'],
            default => ['prefix' => 'ch964a', 'namespace' => 'https://www.fedlex.admin.ch/taxonomy/co-964a/2024', 'entry_point' => 'https://www.fedlex.admin.ch/taxonomy/co-964a/2024/co-964a.xsd'],
        };
    }

    /**
     * @param  list<string>  $metrics
     * @return array{code: string, title: string, metrics: list<string>}
     */
    private static function section(string $code, string $title, array $metrics): array
    {
        return ['code' => $code, 'title' => $title, 'metrics' => $metrics];
    }
}
