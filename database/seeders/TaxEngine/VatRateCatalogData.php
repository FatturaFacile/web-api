<?php

declare(strict_types=1);

namespace Database\Seeders\TaxEngine;

/**
 * Reference data of the international tax engine (Mod 184): the VAT / MWST codes of Switzerland, Italy and the other 26 EU Member States with the validity
 * intervals of their rates. Each interval is [valid_from, valid_to (null = current), rate %, AFC / ESTV cipher, SDI Natura].
 *
 * The Swiss, German, Italian and the standard-rate histories are seeded back to 2011 with the dates of the statutory changes. For the other Member States
 * the standard rate is seeded with its history since 2011 and the reduced and super-reduced rates with the history the seed could establish; a rate whose
 * earlier history is not seeded fails with "no rate for date" instead of returning a wrong one. Every figure is a reference value to verify against the
 * national gazette before use in production; a company extends or corrects its own copy through the interval API.
 */
final class VatRateCatalogData
{
    /** Start of the seeded history. */
    private const string BASE = '2011-01-01';

    /**
     * Country names: [it, en, de, fr].
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function countries(): array
    {
        return [
            'CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
            'AT' => ['Austria', 'Austria', 'Österreich', 'Autriche'],
            'BE' => ['Belgio', 'Belgium', 'Belgien', 'Belgique'],
            'BG' => ['Bulgaria', 'Bulgaria', 'Bulgarien', 'Bulgarie'],
            'HR' => ['Croazia', 'Croatia', 'Kroatien', 'Croatie'],
            'CY' => ['Cipro', 'Cyprus', 'Zypern', 'Chypre'],
            'CZ' => ['Cechia', 'Czechia', 'Tschechien', 'Tchéquie'],
            'DK' => ['Danimarca', 'Denmark', 'Dänemark', 'Danemark'],
            'EE' => ['Estonia', 'Estonia', 'Estland', 'Estonie'],
            'FI' => ['Finlandia', 'Finland', 'Finnland', 'Finlande'],
            'FR' => ['Francia', 'France', 'Frankreich', 'France'],
            'DE' => ['Germania', 'Germany', 'Deutschland', 'Allemagne'],
            'GR' => ['Grecia', 'Greece', 'Griechenland', 'Grèce'],
            'HU' => ['Ungheria', 'Hungary', 'Ungarn', 'Hongrie'],
            'IE' => ['Irlanda', 'Ireland', 'Irland', 'Irlande'],
            'IT' => ['Italia', 'Italy', 'Italien', 'Italie'],
            'LV' => ['Lettonia', 'Latvia', 'Lettland', 'Lettonie'],
            'LT' => ['Lituania', 'Lithuania', 'Litauen', 'Lituanie'],
            'LU' => ['Lussemburgo', 'Luxembourg', 'Luxemburg', 'Luxembourg'],
            'MT' => ['Malta', 'Malta', 'Malta', 'Malte'],
            'NL' => ['Paesi Bassi', 'Netherlands', 'Niederlande', 'Pays-Bas'],
            'PL' => ['Polonia', 'Poland', 'Polen', 'Pologne'],
            'PT' => ['Portogallo', 'Portugal', 'Portugal', 'Portugal'],
            'RO' => ['Romania', 'Romania', 'Rumänien', 'Roumanie'],
            'SK' => ['Slovacchia', 'Slovakia', 'Slowakei', 'Slovaquie'],
            'SI' => ['Slovenia', 'Slovenia', 'Slowenien', 'Slovénie'],
            'ES' => ['Spagna', 'Spain', 'Spanien', 'Espagne'],
            'SE' => ['Svezia', 'Sweden', 'Schweden', 'Suède'],
            'GB' => ['Regno Unito', 'United Kingdom', 'Vereinigtes Königreich', 'Royaume-Uni'],
            'US' => ['Stati Uniti', 'United States', 'Vereinigte Staaten', 'États-Unis'],
            'NO' => ['Norvegia', 'Norway', 'Norwegen', 'Norvège'],
        ];
    }

    /**
     * Label of a rate category in a sentence: [it, en, de, fr].
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function categoryLabels(): array
    {
        return [
            'standard' => ['Aliquota ordinaria', 'Standard rate', 'Normalsatz', 'Taux normal'],
            'reduced' => ['Aliquota ridotta', 'Reduced rate', 'Reduzierter Satz', 'Taux réduit'],
            'reduced2' => ['Seconda aliquota ridotta', 'Second reduced rate', 'Zweiter reduzierter Satz', 'Deuxième taux réduit'],
            'super_reduced' => ['Aliquota super ridotta', 'Super-reduced rate', 'Stark reduzierter Satz', 'Taux super réduit'],
            'hotel_special' => ['Aliquota speciale per alloggio', 'Special rate for accommodation', 'Sondersatz Beherbergung', 'Taux spécial hébergement'],
        ];
    }

    /**
     * Rate histories of the Member States other than Italy: iso => [standard, reduced, reduced2, super reduced], each a list of intervals.
     *
     * @return array<string, array{std: list<array{0: string, 1: ?string, 2: string}>, red?: list<array{0: string, 1: ?string, 2: string}>, red2?: list<array{0: string, 1: ?string, 2: string}>, sup?: list<array{0: string, 1: ?string, 2: string}>}>
     */
    public static function euRates(): array
    {
        $b = self::BASE;

        return [
            'AT' => ['std' => [[$b, null, '20.000']], 'red' => [[$b, null, '10.000']], 'red2' => [[$b, null, '13.000']]],
            'BE' => ['std' => [[$b, null, '21.000']], 'red' => [[$b, null, '6.000']], 'red2' => [[$b, null, '12.000']]],
            'BG' => ['std' => [[$b, null, '20.000']], 'red' => [[$b, null, '9.000']]],
            'HR' => ['std' => [[$b, '2012-02-29', '23.000'], ['2012-03-01', null, '25.000']], 'red' => [['2014-01-01', null, '13.000']], 'red2' => [['2014-01-01', null, '5.000']]],
            'CY' => ['std' => [[$b, '2012-02-29', '15.000'], ['2012-03-01', '2013-01-13', '17.000'], ['2013-01-14', '2014-01-13', '18.000'], ['2014-01-14', null, '19.000']], 'red' => [['2014-01-14', null, '9.000']], 'red2' => [['2014-01-14', null, '5.000']]],
            'CZ' => ['std' => [[$b, '2012-12-31', '20.000'], ['2013-01-01', null, '21.000']], 'red' => [['2013-01-01', '2023-12-31', '15.000'], ['2024-01-01', null, '12.000']]],
            'DK' => ['std' => [[$b, null, '25.000']]],
            'EE' => ['std' => [[$b, '2023-12-31', '20.000'], ['2024-01-01', '2025-06-30', '22.000'], ['2025-07-01', null, '24.000']], 'red' => [[$b, null, '9.000']]],
            'FI' => ['std' => [[$b, '2012-12-31', '23.000'], ['2013-01-01', '2024-08-31', '24.000'], ['2024-09-01', null, '25.500']], 'red' => [['2013-01-01', null, '14.000']], 'red2' => [['2013-01-01', null, '10.000']]],
            'FR' => ['std' => [[$b, '2013-12-31', '19.600'], ['2014-01-01', null, '20.000']], 'red' => [[$b, null, '5.500']], 'red2' => [['2014-01-01', null, '10.000']], 'sup' => [[$b, null, '2.100']]],
            'DE' => ['std' => [[$b, '2020-06-30', '19.000'], ['2020-07-01', '2020-12-31', '16.000'], ['2021-01-01', null, '19.000']], 'red' => [[$b, '2020-06-30', '7.000'], ['2020-07-01', '2020-12-31', '5.000'], ['2021-01-01', null, '7.000']]],
            'GR' => ['std' => [[$b, '2016-05-31', '23.000'], ['2016-06-01', null, '24.000']], 'red' => [[$b, null, '13.000']], 'red2' => [['2016-06-01', null, '6.000']]],
            'HU' => ['std' => [[$b, '2011-12-31', '25.000'], ['2012-01-01', null, '27.000']], 'red' => [[$b, null, '5.000']], 'red2' => [[$b, null, '18.000']]],
            'IE' => ['std' => [[$b, '2011-12-31', '21.000'], ['2012-01-01', '2020-08-31', '23.000'], ['2020-09-01', '2021-02-28', '21.000'], ['2021-03-01', null, '23.000']], 'red' => [[$b, null, '13.500']], 'sup' => [[$b, null, '4.800']]],
            'LV' => ['std' => [[$b, '2012-06-30', '22.000'], ['2012-07-01', null, '21.000']], 'red' => [[$b, null, '12.000']]],
            'LT' => ['std' => [[$b, null, '21.000']], 'red' => [[$b, null, '9.000']], 'red2' => [[$b, null, '5.000']]],
            'LU' => ['std' => [[$b, '2014-12-31', '15.000'], ['2015-01-01', '2022-12-31', '17.000'], ['2023-01-01', '2023-12-31', '16.000'], ['2024-01-01', null, '17.000']], 'red' => [[$b, '2014-12-31', '6.000'], ['2015-01-01', null, '8.000']], 'red2' => [['2015-01-01', null, '14.000']], 'sup' => [[$b, null, '3.000']]],
            'MT' => ['std' => [[$b, null, '18.000']], 'red' => [[$b, null, '7.000']], 'red2' => [[$b, null, '5.000']]],
            'NL' => ['std' => [[$b, '2012-09-30', '19.000'], ['2012-10-01', null, '21.000']], 'red' => [[$b, '2018-12-31', '6.000'], ['2019-01-01', null, '9.000']]],
            'PL' => ['std' => [[$b, null, '23.000']], 'red' => [[$b, null, '8.000']], 'red2' => [[$b, null, '5.000']]],
            'PT' => ['std' => [[$b, null, '23.000']], 'red' => [[$b, null, '13.000']], 'red2' => [[$b, null, '6.000']]],
            'RO' => ['std' => [[$b, '2015-12-31', '24.000'], ['2016-01-01', '2016-12-31', '20.000'], ['2017-01-01', '2025-07-31', '19.000'], ['2025-08-01', null, '21.000']], 'red' => [[$b, '2025-07-31', '9.000'], ['2025-08-01', null, '11.000']], 'red2' => [[$b, '2025-07-31', '5.000'], ['2025-08-01', null, '11.000']]],
            'SK' => ['std' => [[$b, '2024-12-31', '20.000'], ['2025-01-01', null, '23.000']], 'red' => [[$b, '2024-12-31', '10.000'], ['2025-01-01', null, '19.000']], 'red2' => [['2025-01-01', null, '5.000']]],
            'SI' => ['std' => [[$b, '2013-06-30', '20.000'], ['2013-07-01', null, '22.000']], 'red' => [[$b, '2013-06-30', '8.500'], ['2013-07-01', null, '9.500']], 'red2' => [[$b, null, '5.000']]],
            'ES' => ['std' => [[$b, '2012-08-31', '18.000'], ['2012-09-01', null, '21.000']], 'red' => [[$b, '2012-08-31', '8.000'], ['2012-09-01', null, '10.000']], 'sup' => [[$b, null, '4.000']]],
            'SE' => ['std' => [[$b, null, '25.000']], 'red' => [[$b, null, '12.000']], 'red2' => [[$b, null, '6.000']]],
        ];
    }

    /**
     * Italian rated codes: code => [category, sort order, intervals].
     *
     * @return array<string, array{0: string, 1: int, 2: list<array{0: string, 1: ?string, 2: string}>}>
     */
    public static function italianRates(): array
    {
        return [
            'IT-22' => ['standard', 0, [[self::BASE, '2011-09-16', '20.000'], ['2011-09-17', '2013-09-30', '21.000'], ['2013-10-01', null, '22.000']]],
            'IT-10' => ['reduced', 0, [[self::BASE, null, '10.000']]],
            'IT-5' => ['reduced', 1, [['2016-01-01', null, '5.000']]],
            'IT-4' => ['super_reduced', 0, [[self::BASE, null, '4.000']]],
        ];
    }

    /**
     * Italian codes without VAT: the FatturaPA Natura subcodes, effective from the 2021 subcode structure.
     *
     * @return array<string, array{0: string, 1: string, 2: int}> natura => [code, category, sort order]
     */
    public static function naturaCodes(): array
    {
        $codes = [
            'N1' => ['out_of_scope', 10], 'N2.1' => ['out_of_scope', 10], 'N2.2' => ['out_of_scope', 11],
            'N3.1' => ['exempt', 10], 'N3.2' => ['exempt', 11], 'N3.3' => ['exempt', 12], 'N3.4' => ['exempt', 13], 'N3.5' => ['exempt', 14], 'N3.6' => ['exempt', 15],
            'N4' => ['exempt', 0], 'N5' => ['exempt', 20],
            'N6.1' => ['reverse_charge', 10], 'N6.2' => ['reverse_charge', 11], 'N6.3' => ['reverse_charge', 12], 'N6.4' => ['reverse_charge', 13], 'N6.5' => ['reverse_charge', 14],
            'N6.6' => ['reverse_charge', 15], 'N6.7' => ['reverse_charge', 16], 'N6.8' => ['reverse_charge', 17], 'N6.9' => ['reverse_charge', 18],
            'N7' => ['out_of_scope', 12],
        ];

        $result = [];

        foreach ($codes as $natura => [$category, $sort]) {
            // N7 is the OSS / IOSS code: the rate of the destination Member State is read from its own code.
            $result[$natura] = [$natura === 'N7' ? 'IT-N7-OSS' : 'IT-'.$natura, $category, $sort];
        }

        return $result;
    }

    /**
     * Swiss codes: code => [category, sort order, intervals].
     *
     * @return array<string, array{0: string, 1: int, 2: list<array{0: string, 1: ?string, 2: string, 3: ?string}>}>
     */
    public static function swissCodes(): array
    {
        $b = self::BASE;

        return [
            'CH-STD' => ['standard', 0, [[$b, '2017-12-31', '8.000', '301'], ['2018-01-01', '2023-12-31', '7.700', '302'], ['2024-01-01', null, '8.100', '303']]],
            'CH-RED' => ['reduced', 0, [[$b, '2017-12-31', '2.500', '311'], ['2018-01-01', '2023-12-31', '2.500', '312'], ['2024-01-01', null, '2.600', '313']]],
            'CH-HTL' => ['hotel_special', 0, [[$b, '2017-12-31', '3.800', '341'], ['2018-01-01', '2023-12-31', '3.700', '342'], ['2024-01-01', null, '3.800', '343']]],
            'CH-EXP' => ['exempt', 10, [[$b, null, '0.000', '220']]],
            'CH-FOREIGN' => ['out_of_scope', 10, [[$b, null, '0.000', '221']]],
            'CH-EXEMPT' => ['exempt', 0, [[$b, null, '0.000', '230']]],
            'CH-MO' => ['out_of_scope', 11, [['2019-01-01', null, '0.000', null]]],
            'CH-IOSS' => ['out_of_scope', 12, [['2021-07-01', null, '0.000', null]]],
        ];
    }
}
