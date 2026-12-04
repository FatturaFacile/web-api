<?php

declare(strict_types=1);

namespace Database\Seeders;

use Database\Seeders\TaxEngine\DecisionMatrixData;
use Database\Seeders\TaxEngine\LegalWordingData;
use Database\Seeders\TaxEngine\VatRateCatalogData;
use Database\Seeders\Translations\TaxEngineUiFrontendTranslations;
use Illuminate\Support\Facades\Cache;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

/**
 * Global reference data of the international tax engine (Mod 184): the VAT / MWST codes of Switzerland, Italy and the EU-27 with their time-versioned
 * rate intervals (AFC / ESTV ciphers, SDI Natura), the names and mandatory invoice wordings in it / en / de / fr, the prioritised decision matrix with its
 * explanation templates, and every text of the TAXENG group (UI labels, enumeration labels, tooltips, warnings) served by the dictionary endpoint.
 * Idempotent: the global rows are updated in place (ids are stable, rules point at codes), their intervals and translations are replaced; the rows of a
 * company are never touched.
 */
final class TaxEngineReferenceDataSeeder extends GlobalDataSeeder
{
    private const array LOCALES = ['it', 'en', 'de', 'fr'];

    private const int CHUNK = 50;

    protected function seedGlobalData(): void
    {
        DB::transaction(function (): void {
            $codes = $this->seedCodes();
            $this->seedRules($codes);
            $this->seedDictionary();
        });

        foreach (self::LOCALES as $locale) {
            Cache::forget("translations_global_{$locale}");
        }
    }

    /**
     * @return array<string, string> code => id
     */
    private function seedCodes(): array
    {
        $now = now();
        $wanted = $this->wantedCodes();
        $existing = DB::table('tax_engine_vat_codes')->whereNull('tenant_id')->pluck('id', 'code')->all();
        $ids = [];

        foreach ($wanted as $code => $definition) {
            $attributes = [
                'country_jurisdiction' => $definition['country'],
                'tax_category' => $definition['category'],
                'sort_order' => $definition['sort'],
                'is_active' => true,
                'updated_at' => $now,
            ];

            if (isset($existing[$code])) {
                DB::table('tax_engine_vat_codes')->where('id', $existing[$code])->update($attributes + ['deleted_at' => null]);
                $ids[$code] = (string) $existing[$code];

                continue;
            }

            $ids[$code] = (string) Str::uuid7();
            DB::table('tax_engine_vat_codes')->insert($attributes + ['id' => $ids[$code], 'tenant_id' => null, 'code' => $code, 'created_at' => $now]);
        }

        foreach (array_chunk(array_values($ids), 200) as $chunk) {
            DB::table('tax_engine_vat_rate_intervals')->whereNull('tenant_id')->whereIn('vat_code_id', $chunk)->delete();
            DB::table('tax_engine_vat_code_translations')->whereNull('tenant_id')->whereIn('vat_code_id', $chunk)->delete();
        }

        $intervals = [];
        $translations = [];

        foreach ($wanted as $code => $definition) {
            foreach ($definition['intervals'] as [$from, $to, $rate, $estv, $natura]) {
                $intervals[] = [
                    'id' => (string) Str::uuid7(), 'tenant_id' => null, 'vat_code_id' => $ids[$code], 'valid_from_date' => $from, 'valid_to_date' => $to,
                    'percentage_rate' => $rate, 'estv_form_code_ch' => $estv, 'sdi_natura_code_it' => $natura, 'created_at' => $now, 'updated_at' => $now,
                ];
            }

            foreach (self::LOCALES as $index => $locale) {
                $translations[] = [
                    'id' => (string) Str::uuid7(), 'tenant_id' => null, 'vat_code_id' => $ids[$code], 'locale' => $locale, 'name' => $definition['names'][$index],
                    'description' => $definition['descriptions'][$index] ?? null, 'mandatory_invoice_legal_wording' => $definition['wordings'][$index] ?? null,
                    'created_at' => $now, 'updated_at' => $now,
                ];
            }
        }

        $this->insert('tax_engine_vat_rate_intervals', $intervals);
        $this->insert('tax_engine_vat_code_translations', $translations);

        return $ids;
    }

    /**
     * @return array<string, array{country: string, category: string, sort: int, intervals: list<array{0: string, 1: ?string, 2: string, 3: ?string, 4: ?string}>, names: array<int, string>, descriptions: array<int, string>, wordings: array<int, string>}>
     */
    private function wantedCodes(): array
    {
        $countries = VatRateCatalogData::countries();
        $categories = VatRateCatalogData::categoryLabels();
        $wanted = [];
        $natura = LegalWordingData::naturaNames();
        $naturaWordings = LegalWordingData::naturaWordings();
        $naturaFrom = '2021-01-01';

        // Switzerland
        foreach (VatRateCatalogData::swissCodes() as $code => [$category, $sort, $intervals]) {
            $names = LegalWordingData::swissNames()[$code][0] ?? LegalWordingData::ratedName($countries['CH'], $categories[$category]);
            $wordings = LegalWordingData::swissNames()[$code][1] ?? [];

            $wanted[$code] = [
                'country' => 'CH', 'category' => $category, 'sort' => $sort, 'names' => $names, 'descriptions' => [], 'wordings' => $wordings,
                'intervals' => array_map(static fn (array $interval): array => [$interval[0], $interval[1], $interval[2], $interval[3], null], $intervals),
            ];
        }

        // Italy: rated codes
        foreach (VatRateCatalogData::italianRates() as $code => [$category, $sort, $intervals]) {
            $label = $categories[$category === 'reduced' ? ($sort > 0 ? 'reduced2' : 'reduced') : $category];
            $wanted[$code] = [
                'country' => 'IT', 'category' => $category, 'sort' => $sort, 'names' => LegalWordingData::ratedName($countries['IT'], $label), 'descriptions' => [], 'wordings' => [],
                'intervals' => array_map(static fn (array $interval): array => [$interval[0], $interval[1], $interval[2], null, null], $intervals),
            ];
        }

        // Italy: the Natura codes
        foreach (VatRateCatalogData::naturaCodes() as $naturaCode => [$code, $category, $sort]) {
            $wanted[$code] = [
                'country' => 'IT', 'category' => $category, 'sort' => $sort,
                'names' => array_map(static fn (string $name): string => 'Natura '.$naturaCode.' - '.$name, $natura[$naturaCode]),
                'descriptions' => $natura[$naturaCode],
                'wordings' => $naturaWordings[$naturaCode] ?? [],
                'intervals' => [[$naturaFrom, null, '0.000', null, $naturaCode]],
            ];
        }

        // The other EU Member States
        foreach (VatRateCatalogData::euRates() as $country => $rates) {
            foreach (['std' => ['STD', 'standard', 'standard', 0], 'red' => ['RED', 'reduced', 'reduced', 0], 'red2' => ['RED2', 'reduced', 'reduced2', 1], 'sup' => ['SUP', 'super_reduced', 'super_reduced', 0]] as $key => [$suffix, $category, $label, $sort]) {
                if (! isset($rates[$key])) {
                    continue;
                }

                $wanted[$country.'-'.$suffix] = [
                    'country' => $country, 'category' => $category, 'sort' => $sort, 'names' => LegalWordingData::ratedName($countries[$country], $categories[$label]), 'descriptions' => [], 'wordings' => [],
                    'intervals' => array_map(static fn (array $interval): array => [$interval[0], $interval[1], $interval[2], null, null], $rates[$key]),
                ];
            }
        }

        return $wanted;
    }

    /**
     * @param  array<string, string>  $codes  code => id
     */
    private function seedRules(array $codes): void
    {
        $now = now();
        $families = DecisionMatrixData::families();
        $existing = DB::table('tax_engine_determination_rules')->whereNull('tenant_id')->pluck('id', 'rule_key')->all();
        $ids = [];
        $translations = [];

        foreach (DecisionMatrixData::rules() as $rule) {
            $attributes = [
                'priority_order' => $rule['priority'],
                'seller_fiscal_country' => $rule['seller'],
                'ship_from_country' => $rule['from'],
                'ship_to_country' => $rule['to'],
                'buyer_type' => $rule['buyer'],
                'product_tax_group' => $rule['group'],
                'requires_oss_threshold_exceeded' => $rule['oss'],
                'requires_ch_mail_order_threshold_exceeded' => $rule['ch'],
                'requires_valid_vies' => $rule['vies'],
                'max_consignment_value_eur' => $rule['max'],
                'resolved_vat_code_id' => $rule['code'] === null ? null : ($codes[$rule['code']] ?? null),
                'rate_resolution' => $rule['resolution'],
                'regime' => $rule['regime'],
                'handling_flags' => json_encode($rule['flags']),
                'is_active' => true,
                'updated_at' => $now,
            ];

            if ($rule['code'] !== null && ! isset($codes[$rule['code']])) {
                throw new \LogicException('Decision matrix rule '.$rule['key'].' points at the unknown VAT code '.$rule['code'].'.');
            }

            if (isset($existing[$rule['key']])) {
                DB::table('tax_engine_determination_rules')->where('id', $existing[$rule['key']])->update($attributes + ['deleted_at' => null]);
                $id = (string) $existing[$rule['key']];
            } else {
                $id = (string) Str::uuid7();
                DB::table('tax_engine_determination_rules')->insert($attributes + ['id' => $id, 'tenant_id' => null, 'rule_key' => $rule['key'], 'created_at' => $now]);
            }

            $ids[] = $id;
            [$names, $explanations] = $families[$rule['family']];

            foreach (self::LOCALES as $index => $locale) {
                $translations[] = [
                    'id' => (string) Str::uuid7(), 'tenant_id' => null, 'rule_id' => $id, 'locale' => $locale, 'rule_name' => $names[$index],
                    'explanation_template' => $explanations[$index], 'created_at' => $now, 'updated_at' => $now,
                ];
            }
        }

        // A rule that left the matrix stays in the table but stops being evaluated.
        DB::table('tax_engine_determination_rules')->whereNull('tenant_id')->whereNotIn('id', $ids)->update(['is_active' => false]);

        foreach (array_chunk($ids, 200) as $chunk) {
            DB::table('tax_engine_rule_translations')->whereNull('tenant_id')->whereIn('rule_id', $chunk)->delete();
        }

        $this->insert('tax_engine_rule_translations', $translations);
    }

    /**
     * Every text of the TAXENG group (replaced as a whole).
     */
    private function seedDictionary(): void
    {
        $now = now();

        foreach (self::LOCALES as $locale) {
            $texts = array_filter(
                TaxEngineUiFrontendTranslations::all($locale),
                static fn (string $key): bool => str_starts_with($key, 'TAXENG.'),
                ARRAY_FILTER_USE_KEY,
            );

            DB::table('translations')->whereNull('tenant_id')->where('locale', $locale)->where('group', 'TAXENG')->delete();

            $rows = [];

            foreach ($texts as $key => $value) {
                $rows[] = ['tenant_id' => null, 'locale' => $locale, 'group' => 'TAXENG', 'key' => $key, 'value' => $value, 'is_locked' => false, 'created_at' => $now, 'updated_at' => $now];
            }

            $this->insert('translations', $rows);
        }
    }

    /**
     * @param  list<array<string, mixed>>  $rows
     */
    private function insert(string $table, array $rows): void
    {
        foreach (array_chunk($rows, self::CHUNK) as $chunk) {
            DB::table($table)->insert($chunk);
        }
    }
}
