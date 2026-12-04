<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal;

use Modules\Fleet\Fiscal\Enums\PowertrainType;
use Modules\Fleet\Fiscal\Enums\UsageClassification;

/**
 * The statutory figures of the fleet fiscal rules, in one place and keyed by year where a yearly review is expected. The
 * figures are the configured defaults for 2025 and 2026 and must be reviewed every January against the law of the year
 * (Legge di Bilancio for the Italian fringe benefit, ESTV circulars for Switzerland): nothing else in the code depends on
 * a number.
 */
final class FleetFiscalParameters
{
    /** Yearly kilometres the ACI tariff is multiplied by (Art. 51 c. 4 lett. a TUIR). */
    public const int AciReferenceKm = 15000;

    /** First day of the assignments taxed by powertrain instead of by CO2 emissions (Legge di Bilancio 2025, extended by the 2026 one). */
    public const string PowertrainRegimeFrom = '2025-01-01';

    /**
     * Taxable share of the ACI figure (%) of the assignments from 2025, by powertrain; mild hybrids are petrol or diesel.
     *
     * @var array<string, string>
     */
    public const array PowertrainPercent = [
        'bev' => '10',
        'phev' => '20',
        'ice' => '50',
    ];

    /**
     * Legacy brackets of the assignments before 2025: [highest g/km of the bracket, taxable share (%)].
     *
     * @var list<array{0: int, 1: string}>
     */
    public const array LegacyCo2Brackets = [
        [60, '25'],
        [160, '30'],
        [190, '50'],
        [PHP_INT_MAX, '60'],
    ];

    /**
     * Share of VAT and of the direct tax cost that is deductible in Italy by usage (Art. 19-bis1 DPR 633/72, Art. 164 TUIR).
     *
     * @var array<string, array{vat: string, cost: string}>
     */
    public const array ItalyDeductibility = [
        'mixed_employee_assigned' => ['vat' => '40', 'cost' => '70'],
        'unassigned_business' => ['vat' => '40', 'cost' => '20'],
        'commercial_agent' => ['vat' => '100', 'cost' => '80'],
        'exclusive_business' => ['vat' => '100', 'cost' => '100'],
    ];

    /**
     * Art. 164 TUIR ceilings by year: the purchase cost (and the cost base of a financial lease) and the yearly quota of a long
     * term rental, for the standard vehicle and for the vehicles of commercial agents. A usage without a ceiling is not listed.
     *
     * @var array<int, array<string, array{purchase: string, rental_year: string}>>
     */
    public const array Art164Caps = [
        2025 => [
            'unassigned_business' => ['purchase' => '18075.99', 'rental_year' => '3615.20'],
            'commercial_agent' => ['purchase' => '25822.84', 'rental_year' => '5164.57'],
        ],
        2026 => [
            'unassigned_business' => ['purchase' => '18075.99', 'rental_year' => '3615.20'],
            'commercial_agent' => ['purchase' => '25822.84', 'rental_year' => '5164.57'],
        ],
    ];

    /** Swiss private share of a business vehicle: percent of the purchase price excluding VAT per month (Lohnausweis box 2.2). */
    public const string SwissMonthlyRatePercent = '0.9';

    /** Statutory minimum of the Swiss monthly private share in CHF. */
    public const string SwissMonthlyMinimum = '150.00';

    /**
     * Swiss standard VAT rate (%) by year of the private share.
     *
     * @var array<int, string>
     */
    public const array SwissStandardVatRate = [
        2024 => '8.1',
    ];

    /**
     * @return array{vat: string, cost: string}
     */
    public static function italyDeductibility(UsageClassification $usage): array
    {
        return self::ItalyDeductibility[$usage->value];
    }

    /**
     * The Art. 164 ceilings of the usage for the year (the latest configured year not after it), or null when the usage has none.
     *
     * @return array{purchase: string, rental_year: string}|null
     */
    public static function art164Caps(UsageClassification $usage, int $year): ?array
    {
        $years = array_keys(self::Art164Caps);
        sort($years);
        $chosen = null;

        foreach ($years as $configured) {
            if ($configured <= $year) {
                $chosen = $configured;
            }
        }

        $chosen ??= $years[0];

        return self::Art164Caps[$chosen][$usage->value] ?? null;
    }

    public static function swissVatRate(int $year): string
    {
        $rate = self::SwissStandardVatRate[2024];

        foreach (self::SwissStandardVatRate as $configured => $value) {
            if ($configured <= $year) {
                $rate = $value;
            }
        }

        return $rate;
    }

    /**
     * Taxable share (%) of the legacy CO2 brackets for the emissions of the vehicle.
     */
    public static function legacyPercent(int $co2): string
    {
        foreach (self::LegacyCo2Brackets as [$limit, $percent]) {
            if ($co2 <= $limit) {
                return $percent;
            }
        }

        return self::LegacyCo2Brackets[array_key_last(self::LegacyCo2Brackets)][1];
    }

    public static function powertrainPercent(PowertrainType $powertrain): string
    {
        return self::PowertrainPercent[$powertrain->value];
    }
}
