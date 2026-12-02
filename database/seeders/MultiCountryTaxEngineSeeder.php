<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\MultiCountryTaxEngine\Models\TaxJurisdiction;
use Modules\MultiCountryTaxEngine\Models\TaxRateVersion;
use Modules\MultiCountryTaxEngine\Models\TaxRuleMatrix;

final class MultiCountryTaxEngineSeeder extends Seeder
{
    public function run(): void
    {
        // The catalogue is shared by every tenant: its rows are global (tenant_id null).
        app(TenantContext::class)->runAsGlobal(function (): void {
            $jurisdictions = $this->seedJurisdictions();
            $this->seedRateVersions($jurisdictions);
            $this->seedRuleMatrices();
        });
    }

    /**
     * @return array<string, TaxJurisdiction>
     */
    private function seedJurisdictions(): array
    {
        $euCountries = [
            ['AT', 'EUR', '0211'], ['BE', 'EUR', '0208'], ['BG', 'BGN', '9926'],
            ['HR', 'EUR', '9934'], ['CY', 'EUR', '9928'], ['CZ', 'CZK', '9929'],
            ['DK', 'DKK', '0184'], ['EE', 'EUR', '9931'], ['FI', 'EUR', '0216'],
            ['FR', 'EUR', '0009'], ['DE', 'EUR', '0204'], ['GR', 'EUR', '9933'],
            ['HU', 'HUF', '9910'], ['IE', 'EUR', '9936'], ['IT', 'EUR', '0211'],
            ['LV', 'EUR', '9939'], ['LT', 'EUR', '9937'], ['LU', 'EUR', '9938'],
            ['MT', 'EUR', '9940'], ['NL', 'EUR', '0106'], ['PL', 'PLN', '9945'],
            ['PT', 'EUR', '9946'], ['RO', 'RON', '9947'], ['SK', 'EUR', '9948'],
            ['SI', 'EUR', '9949'], ['ES', 'EUR', '9920'], ['SE', 'SEK', '0007'],
        ];

        $map = [];

        foreach ($euCountries as [$code, $currency, $peppolScheme]) {
            $map[$code] = TaxJurisdiction::updateOrCreate(
                ['country_code' => $code],
                [
                    'name_key' => "TAX_ENGINE.JURISDICTION.{$code}",
                    'currency_code' => $currency,
                    'is_eu_member' => true,
                    'is_eea_member' => true,
                    'oss_supported' => true,
                    'ioss_supported' => true,
                    'distance_selling_threshold_eur' => 10000.00,
                    'mail_order_threshold_local' => null,
                    'peppol_scheme_id' => $peppolScheme,
                    'is_active' => true,
                ]
            );
        }

        // Switzerland
        $map['CH'] = TaxJurisdiction::updateOrCreate(
            ['country_code' => 'CH'],
            [
                'name_key' => 'TAX_ENGINE.JURISDICTION.CH',
                'currency_code' => 'CHF',
                'is_eu_member' => false,
                'is_eea_member' => false,
                'oss_supported' => false,
                'ioss_supported' => false,
                'distance_selling_threshold_eur' => null,
                'mail_order_threshold_local' => 100000.00,
                'peppol_scheme_id' => '0183',
                'is_active' => true,
            ]
        );

        // Extra-EU examples
        foreach ([['GB', 'GBP', '9932'], ['US', 'USD', null]] as [$code, $currency, $peppolScheme]) {
            $map[$code] = TaxJurisdiction::updateOrCreate(
                ['country_code' => $code],
                [
                    'name_key' => "TAX_ENGINE.JURISDICTION.{$code}",
                    'currency_code' => $currency,
                    'is_eu_member' => false,
                    'is_eea_member' => false,
                    'oss_supported' => false,
                    'ioss_supported' => false,
                    'distance_selling_threshold_eur' => null,
                    'mail_order_threshold_local' => null,
                    'peppol_scheme_id' => $peppolScheme,
                    'is_active' => true,
                ]
            );
        }

        return $map;
    }

    /**
     * @param  array<string, TaxJurisdiction>  $jurisdictions
     */
    private function seedRateVersions(array $jurisdictions): void
    {
        $rates = [
            // Italy
            ['IT', 'standard', 22.000, 'S', null, null, '2013-10-01', null, 'TAX_ENGINE.RATE.IT_STANDARD_22', 'DPR 633/72 Art. 16'],
            ['IT', 'reduced', 10.000, 'S', null, null, '2000-01-01', null, 'TAX_ENGINE.RATE.IT_REDUCED_10', 'DPR 633/72 Tab. A Parte III'],
            ['IT', 'super_reduced', 4.000, 'S', null, null, '2000-01-01', null, 'TAX_ENGINE.RATE.IT_SUPER_REDUCED_4', 'DPR 633/72 Tab. A Parte II'],
            ['IT', 'exempt', 0.000, 'E', 'N4', 'VATEX-EU-O', '2000-01-01', null, 'TAX_ENGINE.RATE.IT_EXEMPT', 'DPR 633/72 Art. 10'],

            // Switzerland (Historized: pre-2024 vs 2024+)
            ['CH', 'standard', 7.700, 'S', null, null, '2018-01-01', '2023-12-31', 'TAX_ENGINE.RATE.CH_STANDARD_7_7', 'LIVA Art. 25 (2018-2023)'],
            ['CH', 'reduced', 2.500, 'S', null, null, '2018-01-01', '2023-12-31', 'TAX_ENGINE.RATE.CH_REDUCED_2_5', 'LIVA Art. 25 (2018-2023)'],
            ['CH', 'special_accommodation', 3.700, 'S', null, null, '2018-01-01', '2023-12-31', 'TAX_ENGINE.RATE.CH_ACCOM_3_7', 'LIVA Art. 25 (2018-2023)'],
            ['CH', 'standard', 8.100, 'S', null, null, '2024-01-01', null, 'TAX_ENGINE.RATE.CH_STANDARD_8_1', 'LIVA Art. 25 (2024+)'],
            ['CH', 'reduced', 2.600, 'S', null, null, '2024-01-01', null, 'TAX_ENGINE.RATE.CH_REDUCED_2_6', 'LIVA Art. 25 (2024+)'],
            ['CH', 'special_accommodation', 3.800, 'S', null, null, '2024-01-01', null, 'TAX_ENGINE.RATE.CH_ACCOM_3_8', 'LIVA Art. 25 (2024+)'],
            ['CH', 'exempt', 0.000, 'E', null, 'VATEX-CH-EXP', '2018-01-01', null, 'TAX_ENGINE.RATE.CH_EXEMPT', 'LIVA Art. 21/23'],

            // Germany
            ['DE', 'standard', 19.000, 'S', null, null, '2021-01-01', null, 'TAX_ENGINE.RATE.DE_STANDARD_19', 'UStG § 12 Abs. 1'],
            ['DE', 'reduced', 7.000, 'S', null, null, '2021-01-01', null, 'TAX_ENGINE.RATE.DE_REDUCED_7', 'UStG § 12 Abs. 2'],

            // France
            ['FR', 'standard', 20.000, 'S', null, null, '2014-01-01', null, 'TAX_ENGINE.RATE.FR_STANDARD_20', 'CGI Art. 278'],
            ['FR', 'reduced', 10.000, 'S', null, null, '2014-01-01', null, 'TAX_ENGINE.RATE.FR_REDUCED_10', 'CGI Art. 278 bis'],
            ['FR', 'super_reduced', 5.500, 'S', null, null, '2014-01-01', null, 'TAX_ENGINE.RATE.FR_SUPER_REDUCED_5_5', 'CGI Art. 278-0 bis'],

            // Austria, Spain, Netherlands
            ['AT', 'standard', 20.000, 'S', null, null, '2000-01-01', null, 'TAX_ENGINE.RATE.AT_STANDARD_20', 'UStG § 10 Abs. 1'],
            ['AT', 'reduced', 10.000, 'S', null, null, '2000-01-01', null, 'TAX_ENGINE.RATE.AT_REDUCED_10', 'UStG § 10 Abs. 2'],
            ['ES', 'standard', 21.000, 'S', null, null, '2012-09-01', null, 'TAX_ENGINE.RATE.ES_STANDARD_21', 'Ley 37/1992 Art. 90'],
            ['ES', 'reduced', 10.000, 'S', null, null, '2012-09-01', null, 'TAX_ENGINE.RATE.ES_REDUCED_10', 'Ley 37/1992 Art. 91'],
            ['NL', 'standard', 21.000, 'S', null, null, '2012-10-01', null, 'TAX_ENGINE.RATE.NL_STANDARD_21', 'Wet OB 1968 Art. 9'],
            ['NL', 'reduced', 9.000, 'S', null, null, '2019-01-01', null, 'TAX_ENGINE.RATE.NL_REDUCED_9', 'Wet OB 1968 Art. 9'],
        ];

        // Remaining EU-27 standard rates
        $otherEuStandard = [
            ['BE', 21.000], ['BG', 20.000], ['HR', 25.000], ['CY', 19.000],
            ['CZ', 21.000], ['DK', 25.000], ['EE', 22.000], ['FI', 25.500],
            ['GR', 24.000], ['HU', 27.000], ['IE', 23.000], ['LV', 21.000],
            ['LT', 21.000], ['LU', 17.000], ['MT', 18.000], ['PL', 23.000],
            ['PT', 23.000], ['RO', 19.000], ['SK', 23.000], ['SI', 22.000],
            ['SE', 25.000],
        ];

        foreach ($otherEuStandard as [$code, $pct]) {
            $rates[] = [$code, 'standard', $pct, 'S', null, null, '2020-01-01', null, "TAX_ENGINE.RATE.{$code}_STANDARD", 'EU VAT Directive 2006/112/EC'];
        }

        foreach ($rates as [$code, $type, $pct, $uncl, $natura, $vatex, $from, $to, $descKey, $legalRef]) {
            if (! isset($jurisdictions[$code])) {
                continue;
            }
            TaxRateVersion::updateOrCreate(
                [
                    'tenant_id' => null,
                    'jurisdiction_id' => $jurisdictions[$code]->id,
                    'rate_type' => $type,
                    'valid_from' => $from,
                ],
                [
                    'rate_percentage' => $pct,
                    'uncl5305_category_code' => $uncl,
                    'natura_iva_code' => $natura,
                    'vatex_code' => $vatex,
                    'valid_to' => $to,
                    'description_key' => $descKey,
                    'legal_reference' => $legalRef,
                    'is_active' => true,
                ]
            );
        }
    }

    private function seedRuleMatrices(): void
    {
        $rules = [
            // IT Domestic Split Payment PA
            [
                'rule_code' => 'IT_DOMESTIC_PA_SPLIT_PAYMENT',
                'seller_country' => 'IT',
                'buyer_country' => 'IT',
                'buyer_country_group' => 'DOMESTIC',
                'buyer_type' => 'PA',
                'vat_validation_status' => 'ANY',
                'product_category' => 'ANY',
                'regime' => 'SPLIT_PAYMENT',
                'rate_type' => 'standard',
                'uncl5305_category_code' => 'S',
                'natura_iva_code' => null,
                'vatex_code' => null,
                'exemption_reason_key' => 'TAX_ENGINE.EXEMPTION.IT_SPLIT_PAYMENT',
                'legal_notice_key' => 'TAX_ENGINE.NOTICE.IT_SPLIT_PAYMENT_ART17TER',
                'threshold_amount' => null,
                'threshold_currency' => null,
                'priority' => 10,
                'valid_from' => '2015-01-01',
            ],
            // IT Domestic Standard
            [
                'rule_code' => 'IT_DOMESTIC_STANDARD',
                'seller_country' => 'IT',
                'buyer_country' => 'IT',
                'buyer_country_group' => 'DOMESTIC',
                'buyer_type' => 'ANY',
                'vat_validation_status' => 'ANY',
                'product_category' => 'ANY',
                'regime' => 'DOMESTIC',
                'rate_type' => 'standard',
                'uncl5305_category_code' => 'S',
                'natura_iva_code' => null,
                'vatex_code' => null,
                'exemption_reason_key' => null,
                'legal_notice_key' => null,
                'threshold_amount' => null,
                'threshold_currency' => null,
                'priority' => 50,
                'valid_from' => '2000-01-01',
            ],
            // CH Domestic Standard
            [
                'rule_code' => 'CH_DOMESTIC_STANDARD',
                'seller_country' => 'CH',
                'buyer_country' => 'CH',
                'buyer_country_group' => 'DOMESTIC',
                'buyer_type' => 'ANY',
                'vat_validation_status' => 'ANY',
                'product_category' => 'ANY',
                'regime' => 'DOMESTIC',
                'rate_type' => 'standard',
                'uncl5305_category_code' => 'S',
                'natura_iva_code' => null,
                'vatex_code' => null,
                'exemption_reason_key' => null,
                'legal_notice_key' => null,
                'threshold_amount' => null,
                'threshold_currency' => null,
                'priority' => 50,
                'valid_from' => '2018-01-01',
            ],
            // Intra-EU B2B Reverse Charge
            [
                'rule_code' => 'EU_INTRA_B2B_REVERSE_CHARGE',
                'seller_country' => 'IT',
                'buyer_country' => null,
                'buyer_country_group' => 'EU',
                'buyer_type' => 'B2B',
                'vat_validation_status' => 'VALID',
                'product_category' => 'ANY',
                'regime' => 'INTRA_EU_B2B_RC',
                'rate_type' => 'zero_rated',
                'uncl5305_category_code' => 'AE',
                'natura_iva_code' => 'N3.2',
                'vatex_code' => 'VATEX-EU-AE',
                'exemption_reason_key' => 'TAX_ENGINE.EXEMPTION.INTRA_EU_RC',
                'legal_notice_key' => 'TAX_ENGINE.NOTICE.INTRA_EU_RC_ART138',
                'threshold_amount' => null,
                'threshold_currency' => null,
                'priority' => 20,
                'valid_from' => '2010-01-01',
            ],
            // Intra-EU B2C OSS (Destination VAT)
            [
                'rule_code' => 'EU_INTRA_B2C_OSS',
                'seller_country' => 'IT',
                'buyer_country' => null,
                'buyer_country_group' => 'EU',
                'buyer_type' => 'B2C',
                'vat_validation_status' => 'ANY',
                'product_category' => 'ANY',
                'regime' => 'OSS',
                'rate_type' => 'standard',
                'uncl5305_category_code' => 'S',
                'natura_iva_code' => null,
                'vatex_code' => null,
                'exemption_reason_key' => null,
                'legal_notice_key' => 'TAX_ENGINE.NOTICE.OSS_DESTINATION_VAT',
                'threshold_amount' => 10000.00,
                'threshold_currency' => 'EUR',
                'priority' => 30,
                'valid_from' => '2021-07-01',
            ],
            // Extra-EU Export Exempt (IT -> Extra-EU)
            [
                'rule_code' => 'IT_EXTRA_EU_EXPORT',
                'seller_country' => 'IT',
                'buyer_country' => null,
                'buyer_country_group' => 'EXTRA_EU',
                'buyer_type' => 'ANY',
                'vat_validation_status' => 'ANY',
                'product_category' => 'GOODS',
                'regime' => 'EXPORT_EXEMPT',
                'rate_type' => 'exempt',
                'uncl5305_category_code' => 'G',
                'natura_iva_code' => 'N3.1',
                'vatex_code' => 'VATEX-EU-G',
                'exemption_reason_key' => 'TAX_ENGINE.EXEMPTION.EXPORT_ART8',
                'legal_notice_key' => 'TAX_ENGINE.NOTICE.EXPORT_ART8_DPR633',
                'threshold_amount' => null,
                'threshold_currency' => null,
                'priority' => 25,
                'valid_from' => '2000-01-01',
            ],
            // CH Mail Order Regulation (IT/EU -> CH B2C > CHF 100k)
            [
                'rule_code' => 'CH_MAIL_ORDER_REGULATION',
                'seller_country' => 'IT',
                'buyer_country' => 'CH',
                'buyer_country_group' => 'CH',
                'buyer_type' => 'B2C',
                'vat_validation_status' => 'ANY',
                'product_category' => 'GOODS',
                'regime' => 'CH_MAIL_ORDER',
                'rate_type' => 'standard',
                'uncl5305_category_code' => 'S',
                'natura_iva_code' => null,
                'vatex_code' => null,
                'exemption_reason_key' => null,
                'legal_notice_key' => 'TAX_ENGINE.NOTICE.CH_MAIL_ORDER_100K',
                'threshold_amount' => 100000.00,
                'threshold_currency' => 'CHF',
                'priority' => 15,
                'valid_from' => '2019-01-01',
            ],
        ];

        foreach ($rules as $rule) {
            TaxRuleMatrix::updateOrCreate(
                ['tenant_id' => null, 'rule_code' => $rule['rule_code']],
                array_merge($rule, ['is_active' => true, 'valid_to' => null])
            );
        }
    }
}
