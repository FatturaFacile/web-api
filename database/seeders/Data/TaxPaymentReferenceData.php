<?php

declare(strict_types=1);

namespace Database\Seeders\Data;

/**
 * Reference data of the tax payment compliance module (Mod 165): codici tributo of the Modello F24 with their compilation rules, the Italian statutory legal
 * interest rates, the reduced sanction bands of the ravvedimento operoso (Art. 13 D.Lgs. 472/1997 before and D.Lgs. 87/2024 after 1 September 2024) and the
 * Swiss authority rules (IFD, cantonal and municipal tax, ESTV VAT, Verrechnungssteuer). The descriptions are [it, en, de, fr]; they are written to the
 * translation store (TAXPAY.CODE.<code>), never into the frontend files. The Swiss rates and the cantonal profit tax rates are reference values that the tenant
 * can override; they must be checked against the current publications of the authorities.
 */
final class TaxPaymentReferenceData
{
    /**
     * Flags: R rateazione/regione, M mese/periodo, A anno, E codice ente / sede, X matricola / riferimento; D debit allowed, C credit allowed.
     *
     * @return list<array{code: string, section: string, group: string, flags: string, penalty: string|null, interest: string|null, ravvedimento: bool, description: array{0: string, 1: string, 2: string, 3: string}}>
     */
    public static function taxCodes(): array
    {
        $rows = [];
        $add = static function (string $code, string $section, string $group, string $flags, ?string $penalty, ?string $interest, array $description, bool $ravvedimento = false) use (&$rows): void {
            $rows[] = compact('code', 'section', 'group', 'flags', 'penalty', 'interest', 'ravvedimento', 'description');
        };

        $withholdings = [
            ['1001', ['Ritenute su redditi di lavoro dipendente e assimilati', 'Withholding on employment and similar income', 'Quellensteuer auf Einkünfte aus unselbständiger Tätigkeit', 'Retenues sur revenus de travail salarié et assimilés']],
            ['1002', ['Ritenute su emolumenti arretrati di lavoro dipendente', 'Withholding on arrears of employment income', 'Quellensteuer auf rückständigen Lohnbezügen', 'Retenues sur arriérés de rémunération salariale']],
            ['1038', ['Ritenute su provvigioni di agenti, mediatori e rappresentanti', 'Withholding on commissions of agents, brokers and representatives', 'Quellensteuer auf Provisionen von Agenten, Vermittlern und Vertretern', 'Retenues sur commissions d’agents, courtiers et représentants']],
            ['1039', ['Ritenute su compensi di lavoro autonomo occasionale', 'Withholding on occasional self-employment fees', 'Quellensteuer auf Honoraren aus gelegentlicher selbständiger Tätigkeit', 'Retenues sur honoraires de travail indépendant occasionnel']],
            ['1040', ['Ritenute su redditi di lavoro autonomo e professionisti', 'Withholding on self-employment and professional income', 'Quellensteuer auf Einkünften aus selbständiger Tätigkeit', 'Retenues sur revenus de travail indépendant et professions libérales']],
        ];

        foreach ($withholdings as [$code, $description]) {
            $add($code, 'erario', 'ritenute', 'MAD', '8906', null, $description);
        }

        $vat = [
            ['6001', 'gennaio', 'January', 'Januar', 'janvier'], ['6002', 'febbraio', 'February', 'Februar', 'février'], ['6003', 'marzo', 'March', 'März', 'mars'],
            ['6004', 'aprile', 'April', 'April', 'avril'], ['6005', 'maggio', 'May', 'Mai', 'mai'], ['6006', 'giugno', 'June', 'Juni', 'juin'],
            ['6007', 'luglio', 'July', 'Juli', 'juillet'], ['6008', 'agosto', 'August', 'August', 'août'], ['6009', 'settembre', 'September', 'September', 'septembre'],
            ['6010', 'ottobre', 'October', 'Oktober', 'octobre'], ['6011', 'novembre', 'November', 'November', 'novembre'], ['6012', 'dicembre', 'December', 'Dezember', 'décembre'],
        ];

        foreach ($vat as [$code, $it, $en, $de, $fr]) {
            $add($code, 'erario', 'iva', 'MAD', '8904', '1991', ["Versamento IVA mensile — $it", "Monthly VAT payment — $en", "Monatliche MWST-Zahlung — $de", "Paiement mensuel de la TVA — $fr"]);
        }

        $add('6013', 'erario', 'iva', 'AD', '8904', '1991', ['Versamento acconto IVA', 'VAT advance payment', 'MWST-Akontozahlung', 'Acompte de TVA']);
        $add('6031', 'erario', 'iva', 'AD', '8904', '1991', ['Versamento IVA trimestrale — 1° trimestre', 'Quarterly VAT payment — 1st quarter', 'Quartalsweise MWST-Zahlung — 1. Quartal', 'Paiement trimestriel de la TVA — 1er trimestre']);
        $add('6032', 'erario', 'iva', 'AD', '8904', '1991', ['Versamento IVA trimestrale — 2° trimestre', 'Quarterly VAT payment — 2nd quarter', 'Quartalsweise MWST-Zahlung — 2. Quartal', 'Paiement trimestriel de la TVA — 2e trimestre']);
        $add('6033', 'erario', 'iva', 'AD', '8904', '1991', ['Versamento IVA trimestrale — 3° trimestre', 'Quarterly VAT payment — 3rd quarter', 'Quartalsweise MWST-Zahlung — 3. Quartal', 'Paiement trimestriel de la TVA — 3e trimestre']);
        $add('6034', 'erario', 'iva', 'AD', '8904', '1991', ['Versamento IVA trimestrale — 4° trimestre', 'Quarterly VAT payment — 4th quarter', 'Quartalsweise MWST-Zahlung — 4. Quartal', 'Paiement trimestriel de la TVA — 4e trimestre']);
        $add('6099', 'erario', 'iva', 'ADC', '8904', '1991', ['Saldo IVA annuale / credito IVA annuale', 'Annual VAT balance / annual VAT credit', 'Jährlicher MWST-Saldo / jährliches MWST-Guthaben', 'Solde annuel de TVA / crédit annuel de TVA']);
        $add('6036', 'erario', 'iva', 'MAC', null, null, ['Credito IVA infrannuale (modello TR)', 'Infra-annual VAT credit (form TR)', 'Unterjähriges MWST-Guthaben (Formular TR)', 'Crédit de TVA infra-annuel (formulaire TR)']);

        $add('4001', 'erario', 'irpef', 'ADC', '8901', '1989', ['Saldo IRPEF', 'IRPEF balance', 'IRPEF-Saldo', 'Solde IRPEF']);
        $add('4033', 'erario', 'irpef', 'ADC', '8901', '1989', ['Primo acconto IRPEF', 'First IRPEF advance', 'Erste IRPEF-Akontozahlung', 'Premier acompte IRPEF']);
        $add('4034', 'erario', 'irpef', 'ADC', '8901', '1989', ['Secondo o unico acconto IRPEF', 'Second or single IRPEF advance', 'Zweite oder einzige IRPEF-Akontozahlung', 'Deuxième ou unique acompte IRPEF']);
        $add('2001', 'erario', 'ires', 'ADC', '8918', '1990', ['Saldo IRES', 'IRES balance', 'IRES-Saldo', 'Solde IRES']);
        $add('2002', 'erario', 'ires', 'ADC', '8918', '1990', ['Primo acconto IRES', 'First IRES advance', 'Erste IRES-Akontozahlung', 'Premier acompte IRES']);
        $add('2003', 'erario', 'ires', 'ADC', '8918', '1990', ['Secondo o unico acconto IRES', 'Second or single IRES advance', 'Zweite oder einzige IRES-Akontozahlung', 'Deuxième ou unique acompte IRES']);
        $add('3800', 'erario', 'irap', 'ADC', '8907', '1993', ['Saldo IRAP', 'IRAP balance', 'IRAP-Saldo', 'Solde IRAP']);
        $add('3812', 'erario', 'irap', 'ADC', '8907', '1993', ['Primo acconto IRAP', 'First IRAP advance', 'Erste IRAP-Akontozahlung', 'Premier acompte IRAP']);
        $add('3813', 'erario', 'irap', 'ADC', '8907', '1993', ['Secondo o unico acconto IRAP', 'Second or single IRAP advance', 'Zweite oder einzige IRAP-Akontozahlung', 'Deuxième ou unique acompte IRAP']);
        $add('6857', 'erario', 'credit', 'AC', null, null, ['Credito d’imposta per ricerca e sviluppo', 'Research and development tax credit', 'Steuergutschrift für Forschung und Entwicklung', 'Crédit d’impôt recherche et développement']);

        $add('3801', 'regioni', 'add_reg', 'RAED', '8902', '1994', ['Addizionale regionale IRPEF — saldo', 'Regional IRPEF surtax — balance', 'Regionaler IRPEF-Zuschlag — Saldo', 'Surtaxe régionale IRPEF — solde']);
        $add('3802', 'regioni', 'add_reg', 'RAED', '8902', '1994', ['Addizionale regionale IRPEF trattenuta dal sostituto d’imposta', 'Regional IRPEF surtax withheld by the employer', 'Vom Arbeitgeber einbehaltener regionaler IRPEF-Zuschlag', 'Surtaxe régionale IRPEF retenue par l’employeur']);
        $add('3843', 'imu_local', 'add_com', 'RAED', '8926', '1998', ['Addizionale comunale IRPEF — acconto', 'Municipal IRPEF surtax — advance', 'Kommunaler IRPEF-Zuschlag — Akonto', 'Surtaxe municipale IRPEF — acompte']);
        $add('3848', 'imu_local', 'add_com', 'RAED', '8926', '1998', ['Addizionale comunale IRPEF trattenuta dal sostituto d’imposta', 'Municipal IRPEF surtax withheld by the employer', 'Vom Arbeitgeber einbehaltener kommunaler IRPEF-Zuschlag', 'Surtaxe municipale IRPEF retenue par l’employeur']);
        $add('3844', 'imu_local', 'add_com', 'RAED', '8926', '1998', ['Addizionale comunale IRPEF — saldo', 'Municipal IRPEF surtax — balance', 'Kommunaler IRPEF-Zuschlag — Saldo', 'Surtaxe municipale IRPEF — solde']);

        $imu = [
            ['3912', ['IMU — abitazione principale e pertinenze', 'IMU — main residence and appurtenances', 'IMU — Hauptwohnsitz und Zubehör', 'IMU — résidence principale et dépendances']],
            ['3914', ['IMU — terreni', 'IMU — land', 'IMU — Grundstücke', 'IMU — terrains']],
            ['3916', ['IMU — aree fabbricabili', 'IMU — building land', 'IMU — Bauland', 'IMU — terrains à bâtir']],
            ['3918', ['IMU — altri fabbricati', 'IMU — other buildings', 'IMU — übrige Gebäude', 'IMU — autres bâtiments']],
            ['3925', ['IMU — immobili ad uso produttivo (quota comune)', 'IMU — industrial buildings (municipal share)', 'IMU — Industriegebäude (Gemeindeanteil)', 'IMU — bâtiments industriels (part communale)']],
            ['3930', ['IMU — immobili ad uso produttivo (quota Stato)', 'IMU — industrial buildings (State share)', 'IMU — Industriegebäude (Staatsanteil)', 'IMU — bâtiments industriels (part de l’État)']],
        ];

        foreach ($imu as [$code, $description]) {
            $add($code, 'imu_local', 'local', 'RAED', $code, $code, $description);
        }

        $add('DM10', 'inps', 'inps', 'MAEXD', null, null, ['Contributi previdenziali dipendenti (DM10)', 'Social security contributions of employees (DM10)', 'Sozialversicherungsbeiträge der Arbeitnehmer (DM10)', 'Cotisations de sécurité sociale des salariés (DM10)']);
        $add('C10', 'inps', 'inps', 'MAEXD', null, null, ['Contributi gestione separata INPS — committenti', 'INPS separate management contributions — principals', 'Beiträge der getrennten INPS-Verwaltung — Auftraggeber', 'Cotisations de la gestion séparée INPS — commettants']);
        $add('PXX', 'inps', 'inps', 'MAEXD', null, null, ['Contributi gestione separata INPS', 'INPS separate management contributions', 'Beiträge der getrennten INPS-Verwaltung', 'Cotisations de la gestion séparée INPS']);
        $add('P', 'inail', 'inail', 'AEXD', null, null, ['Premio assicurativo INAIL', 'INAIL insurance premium', 'INAIL-Versicherungsprämie', 'Prime d’assurance INAIL']);

        $penalties = [
            ['8901', 'erario', ['Sanzione pecuniaria IRPEF', 'IRPEF administrative penalty', 'Verwaltungsstrafe IRPEF', 'Sanction pécuniaire IRPEF']],
            ['8902', 'regioni', ['Sanzione pecuniaria addizionale regionale IRPEF', 'Regional IRPEF surtax penalty', 'Verwaltungsstrafe regionaler IRPEF-Zuschlag', 'Sanction pécuniaire surtaxe régionale IRPEF']],
            ['8904', 'erario', ['Sanzione pecuniaria IVA', 'VAT administrative penalty', 'Verwaltungsstrafe MWST', 'Sanction pécuniaire TVA']],
            ['8906', 'erario', ['Sanzione pecuniaria sostituti d’imposta (ritenute)', 'Withholding agents penalty (withholdings)', 'Verwaltungsstrafe Quellensteuerabzug', 'Sanction pécuniaire agents de retenue']],
            ['8907', 'erario', ['Sanzione pecuniaria IRAP', 'IRAP administrative penalty', 'Verwaltungsstrafe IRAP', 'Sanction pécuniaire IRAP']],
            ['8911', 'erario', ['Sanzione pecuniaria — altre violazioni', 'Administrative penalty — other violations', 'Verwaltungsstrafe — übrige Verstösse', 'Sanction pécuniaire — autres violations']],
            ['8918', 'erario', ['Sanzione pecuniaria IRES', 'IRES administrative penalty', 'Verwaltungsstrafe IRES', 'Sanction pécuniaire IRES']],
            ['8926', 'imu_local', ['Sanzione pecuniaria addizionale comunale IRPEF', 'Municipal IRPEF surtax penalty', 'Verwaltungsstrafe kommunaler IRPEF-Zuschlag', 'Sanction pécuniaire surtaxe municipale IRPEF']],
        ];

        foreach ($penalties as [$code, $section, $description]) {
            $add($code, $section, 'ravvedimento', 'D', null, null, $description, true);
        }

        $interests = [
            ['1989', 'erario', ['Interessi ravvedimento IRPEF', 'IRPEF late payment interest', 'Verzugszinsen IRPEF', 'Intérêts de régularisation IRPEF']],
            ['1990', 'erario', ['Interessi ravvedimento IRES', 'IRES late payment interest', 'Verzugszinsen IRES', 'Intérêts de régularisation IRES']],
            ['1991', 'erario', ['Interessi ravvedimento IVA', 'VAT late payment interest', 'Verzugszinsen MWST', 'Intérêts de régularisation TVA']],
            ['1992', 'erario', ['Interessi ravvedimento imposte sostitutive e cedolare secca', 'Substitute tax late payment interest', 'Verzugszinsen Ersatzsteuern', 'Intérêts de régularisation impôts substitutifs']],
            ['1993', 'erario', ['Interessi ravvedimento IRAP', 'IRAP late payment interest', 'Verzugszinsen IRAP', 'Intérêts de régularisation IRAP']],
            ['1994', 'regioni', ['Interessi ravvedimento addizionale regionale IRPEF', 'Regional IRPEF surtax late payment interest', 'Verzugszinsen regionaler IRPEF-Zuschlag', 'Intérêts de régularisation surtaxe régionale IRPEF']],
            ['1998', 'imu_local', ['Interessi ravvedimento addizionale comunale IRPEF', 'Municipal IRPEF surtax late payment interest', 'Verzugszinsen kommunaler IRPEF-Zuschlag', 'Intérêts de régularisation surtaxe municipale IRPEF']],
        ];

        foreach ($interests as [$code, $section, $description]) {
            $add($code, $section, 'ravvedimento', 'D', null, null, $description, true);
        }

        return $rows;
    }

    /**
     * Annual statutory legal interest rate (tasso di interesse legale), Art. 1284 c.c., by decree of the Ministry of Economy and Finance.
     *
     * @return list<array{from: string, to: string|null, percent: float, reference: string}>
     */
    public static function legalInterestRates(): array
    {
        $rates = [2015 => 0.5, 2016 => 0.2, 2017 => 0.1, 2018 => 0.3, 2019 => 0.8, 2020 => 0.05, 2021 => 0.01, 2022 => 1.25, 2023 => 5.0, 2024 => 2.5, 2025 => 2.0, 2026 => 1.6];
        $references = [
            2015 => 'DM 11/12/2014', 2016 => 'DM 11/12/2015', 2017 => 'DM 07/12/2016', 2018 => 'DM 13/12/2017', 2019 => 'DM 12/12/2018', 2020 => 'DM 12/12/2019',
            2021 => 'DM 11/12/2020', 2022 => 'DM 13/12/2021', 2023 => 'DM 13/12/2022', 2024 => 'DM 29/11/2023', 2025 => 'DM 10/12/2024', 2026 => 'DM 2025',
        ];
        $result = [];

        foreach ($rates as $year => $percent) {
            $result[] = ['from' => $year.'-01-01', 'to' => $year < 2026 ? $year.'-12-31' : null, 'percent' => $percent, 'reference' => 'Art. 1284 c.c. — '.$references[$year]];
        }

        return $result;
    }

    /**
     * Reduced sanction bands. A band is [code, tier, min days, max days, percent per day, fixed percent].
     *
     * @return list<array{regime: string, code: string, tier: string, from: string|null, to: string|null, min: int, max: int|null, per_day: float|null, fixed: float|null, base: float, reference: string}>
     */
    public static function ravvedimentoTiers(): array
    {
        $regimes = [
            ['regime' => 'legacy_472_1997', 'from' => null, 'to' => '2024-08-31', 'base' => 30.0, 'reference' => 'Art. 13 D.Lgs. 472/1997 (violations until 31/08/2024)',
                'bands' => [['sprint', 'sprint_within_14_days', 1, 14, 0.1, null], ['breve', 'breve_15_30_days', 15, 30, null, 1.5], ['intermedio', 'intermedio_31_90_days', 31, 90, null, 1.6667],
                    ['lungo', 'lungo_within_1_year', 91, 365, null, 3.75], ['lunghissimo_2y', 'lunghissimo_over_1_year', 366, 730, null, 4.2857], ['lunghissimo_over_2y', 'lunghissimo_over_1_year', 731, null, null, 5.0]]],
            ['regime' => 'dlgs_87_2024', 'from' => '2024-09-01', 'to' => null, 'base' => 25.0, 'reference' => 'Art. 13 D.Lgs. 472/1997 as amended by D.Lgs. 87/2024 (violations from 01/09/2024)',
                'bands' => [['sprint', 'sprint_within_14_days', 1, 14, 0.0833, null], ['breve', 'breve_15_30_days', 15, 30, null, 1.25], ['intermedio', 'intermedio_31_90_days', 31, 90, null, 1.3889],
                    ['lungo', 'lungo_within_1_year', 91, 365, null, 3.125], ['lunghissimo_2y', 'lunghissimo_over_1_year', 366, 730, null, 3.5714], ['lunghissimo_over_2y', 'lunghissimo_over_1_year', 731, null, null, 4.1667]]],
        ];
        $rows = [];

        foreach ($regimes as $regime) {
            foreach ($regime['bands'] as [$code, $tier, $min, $max, $perDay, $fixed]) {
                $rows[] = ['regime' => $regime['regime'], 'code' => $code, 'tier' => $tier, 'from' => $regime['from'], 'to' => $regime['to'], 'min' => $min, 'max' => $max, 'per_day' => $perDay, 'fixed' => $fixed, 'base' => $regime['base'], 'reference' => $regime['reference']];
            }
        }

        return $rows;
    }

    /**
     * @return list<array{authority: string, canton: string|null, vat_method: string|null, year_from: int, installments: int, due_dates: list<string>, remunerative: float, default: float, grace: int, basis: int, profit: float, capital: float, key: string}>
     */
    public static function swissRules(): array
    {
        $rules = [
            ['authority' => 'federal_direct_tax_ifd', 'canton' => null, 'vat_method' => null, 'year_from' => 2020, 'installments' => 1, 'due_dates' => ['+1:03-31'], 'remunerative' => 0.25, 'default' => 3.0, 'grace' => 0, 'basis' => 360, 'profit' => 8.5, 'capital' => 0.0, 'key' => 'TAXPAY.CH.AUTHORITY.IFD'],
            ['authority' => 'withholding_tax_verrechnungssteuer_35', 'canton' => null, 'vat_method' => null, 'year_from' => 2020, 'installments' => 1, 'due_dates' => ['+1:01-30'], 'remunerative' => 0.0, 'default' => 5.0, 'grace' => 0, 'basis' => 365, 'profit' => 0.0, 'capital' => 0.0, 'key' => 'TAXPAY.CH.AUTHORITY.VST'],
            ['authority' => 'estv_mwst', 'canton' => null, 'vat_method' => 'effective_quarterly', 'year_from' => 2020, 'installments' => 4, 'due_dates' => ['+0:05-31', '+0:08-31', '+0:11-30', '+1:02-28'], 'remunerative' => 0.25, 'default' => 4.0, 'grace' => 0, 'basis' => 365, 'profit' => 0.0, 'capital' => 0.0, 'key' => 'TAXPAY.CH.AUTHORITY.MWST_Q'],
            ['authority' => 'estv_mwst', 'canton' => null, 'vat_method' => 'saldo_net_tax_rate_semi_annual', 'year_from' => 2020, 'installments' => 2, 'due_dates' => ['+0:08-31', '+1:02-28'], 'remunerative' => 0.25, 'default' => 4.0, 'grace' => 0, 'basis' => 365, 'profit' => 0.0, 'capital' => 0.0, 'key' => 'TAXPAY.CH.AUTHORITY.MWST_S'],
        ];
        // Cantonal and municipal profit tax: [canton, effective combined profit tax rate %, capital tax permille, default interest %, remunerative interest %]
        $cantons = [['TI', 9.0, 1.5, 3.0, 0.5], ['ZH', 8.0, 0.75, 3.0, 0.5], ['GE', 10.0, 1.0, 3.0, 0.25], ['VD', 9.5, 1.0, 3.5, 0.25], ['ZG', 3.0, 0.5, 3.0, 0.25], ['BS', 6.5, 0.5, 3.0, 0.25], ['BE', 10.0, 1.2, 3.0, 0.25], ['LU', 3.5, 0.75, 3.0, 0.25], ['SG', 6.0, 0.75, 3.0, 0.25], ['AG', 6.5, 0.8, 3.0, 0.25]];

        foreach ($cantons as [$canton, $profit, $capital, $default, $remunerative]) {
            $rules[] = ['authority' => 'cantonal_and_municipal_tax', 'canton' => $canton, 'vat_method' => null, 'year_from' => 2020, 'installments' => 2, 'due_dates' => ['+0:06-30', '+0:12-31'], 'remunerative' => $remunerative, 'default' => $default, 'grace' => 0, 'basis' => 365, 'profit' => $profit, 'capital' => $capital, 'key' => 'TAXPAY.CH.AUTHORITY.CANTONAL'];
        }

        return $rules;
    }
}
