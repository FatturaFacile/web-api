<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\TransferPricing\Models\BenchmarkCorridor;

/**
 * Shared reference corridors of the transfer pricing module (Mod 226): indicative OECD interquartile ranges of the profit level indicators of low value
 * adding intra-group services and of routine distribution / logistics, on the CH-IT and IT-CH axes. They are starting values for the corridor monitor
 * and MUST be replaced by the group's own benchmark study (database search) before they are used as documentation: the notes say so. The rows have no
 * tenant (read-only for the companies) and are replaced by their natural key, so the seeder is idempotent.
 */
final class TransferPricingReferenceDataSeeder extends GlobalDataSeeder
{
    private const array YEARS = [2025, 2026, 2027];

    private const array AXES = ['CH_IT', 'IT_CH'];

    /**
     * category, method, indicator => sample size, min, Q1, median, Q3, max (percent; Berry ratio as ratio).
     *
     * @var list<array{0: string, 1: string, 2: string, 3: int, 4: float, 5: float, 6: float, 7: float, 8: float}>
     */
    private const array STUDIES = [
        ['MANAGEMENT_FEES', 'COST_PLUS', 'NET_COST_PLUS', 38, 1.50, 4.00, 5.00, 7.00, 11.00],
        ['MANAGEMENT_FEES', 'TNMM', 'ROS', 38, 1.40, 3.80, 4.80, 6.50, 9.90],
        ['MANAGEMENT_FEES', 'TNMM', 'BERRY_RATIO', 38, 1.02, 1.04, 1.05, 1.07, 1.11],
        ['IT', 'COST_PLUS', 'NET_COST_PLUS', 42, 2.00, 5.00, 6.50, 8.50, 13.00],
        ['IT', 'TNMM', 'ROS', 42, 1.90, 4.70, 6.10, 7.80, 11.50],
        ['IT', 'TNMM', 'BERRY_RATIO', 42, 1.02, 1.05, 1.07, 1.09, 1.14],
        ['HR', 'COST_PLUS', 'NET_COST_PLUS', 31, 1.50, 4.50, 5.50, 7.50, 10.50],
        ['HR', 'TNMM', 'ROS', 31, 1.40, 4.30, 5.20, 7.00, 9.50],
        ['R_AND_D', 'COST_PLUS', 'NET_COST_PLUS', 27, 4.00, 7.00, 9.00, 12.00, 18.00],
        ['R_AND_D', 'TNMM', 'ROS', 27, 3.80, 6.50, 8.30, 10.70, 15.30],
        ['LOGISTICS', 'COST_PLUS', 'NET_COST_PLUS', 24, 2.50, 5.00, 7.00, 9.50, 14.00],
        ['LOGISTICS', 'TNMM', 'ROS', 24, 2.40, 4.70, 6.50, 8.60, 12.30],
        ['COMMERCIAL', 'RESALE_MINUS', 'ROS', 36, 0.80, 2.00, 3.50, 5.50, 9.00],
        ['COMMERCIAL', 'TNMM', 'ROCE', 36, 3.00, 7.00, 11.00, 16.00, 25.00],
        ['ROYALTIES', 'CUP', 'ROS', 18, 1.00, 3.00, 5.00, 8.00, 12.00],
    ];

    protected function seedGlobalData(): void
    {
        foreach (self::YEARS as $year) {
            foreach (self::AXES as $axis) {
                foreach (self::STUDIES as [$category, $method, $indicator, $sample, $min, $q1, $median, $q3, $max]) {
                    BenchmarkCorridor::query()->updateOrCreate(
                        [
                            'tenant_id' => null,
                            'service_category' => $category,
                            'tp_method' => $method,
                            'profit_level_indicator' => $indicator,
                            'fiscal_year' => $year,
                            'jurisdiction_axis' => $axis,
                        ],
                        [
                            'study_reference' => 'Indicative reference corridor '.$year.' ('.$axis.', '.$category.')',
                            'sample_size' => $sample,
                            'min_value' => $min,
                            'q1_value' => $q1,
                            'median_value' => $median,
                            'q3_value' => $q3,
                            'max_value' => $max,
                            'notes' => 'Indicative value: replace with the benchmark study of the group (comparables search) before using it as documentation.',
                            'is_active' => true,
                        ],
                    );
                }
            }
        }
    }
}
