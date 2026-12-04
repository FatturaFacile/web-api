<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalog texts of the official statistical surveys UST/BFS and ISTAT (Mod 360): the labels of the enumerations (STATSURVEY.V.*), of the questionnaire
 * sections (STATSURVEY.SECTION.*) and fields (STATSURVEY.FIELD.*), the drill-down columns (STATSURVEY.COL.*) and formulas (STATSURVEY.FORMULA.*), the
 * plausibility check messages with their resolution hints (STATSURVEY.PLAUS.*) and the API messages and errors (STATSURVEY.MSG.* and STATSURVEY.ERR.*, taken from
 * lang/{locale}/statistical_surveys.php). Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text
 * fr-CH. Legal and regulatory acronyms (UST, BFS, OFS, ISTAT, LSE, RSS, BESTA, WS, HESTA, SCI, PMI, VELA, FOI, DETT, LStat, PSN, AHV, ALV, NBU, BVG, TFR, CIG,
 * SDI) stay untranslated. Placeholders are written {name}. The UI texts (STATSURVEY.UI.*) are in StatisticalSurveysUiFrontendTranslations.
 */
final class StatisticalSurveysCatalogTranslations
{
    private const array COUNTRIES = [
        'ch' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
        'de' => ['Germania', 'Germany', 'Deutschland', 'Allemagne'],
        'fr' => ['Francia', 'France', 'Frankreich', 'France'],
        'it' => ['Italia', 'Italy', 'Italien', 'Italie'],
        'at' => ['Austria', 'Austria', 'Österreich', 'Autriche'],
        'gb' => ['Regno Unito', 'United Kingdom', 'Vereinigtes Königreich', 'Royaume-Uni'],
        'us' => ['Stati Uniti', 'United States', 'Vereinigte Staaten', 'États-Unis'],
        'other' => ['Altri paesi e sconosciuto', 'Other and unknown countries', 'Übrige und unbekannte Länder', 'Autres pays et inconnu'],
    ];

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::enumerations(),
            self::sections(),
            self::fields(),
            self::countryFields(),
            self::columns(),
            self::formulas(),
            self::plausibility(),
        );
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = self::index($locale);
        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        $lang = require lang_path($locale.'/statistical_surveys.php');

        foreach (['messages' => 'STATSURVEY.MSG.', 'errors' => 'STATSURVEY.ERR.'] as $group => $prefix) {
            foreach ($lang[$group] as $code => $text) {
                $resolved[$prefix.$code] = (string) $text;
            }
        }

        return $resolved;
    }

    private static function index(string $locale): int
    {
        return match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };
    }

    /**
     * @param  array<string, array{0: string, 1: string, 2: string, 3: string}>  $items
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function prefixed(string $prefix, array $items): array
    {
        $result = [];

        foreach ($items as $key => $tuple) {
            $result[$prefix.$key] = $tuple;
        }

        return $result;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        $same = static fn (string $text): array => [$text, $text, $text, $text];

        return array_merge(
            self::prefixed('STATSURVEY.V.AUTHORITY.', [
                'UST_BFS_CH' => ['UST – Ufficio federale di statistica (CH)', 'UST / BFS – Swiss Federal Statistical Office', 'BFS – Bundesamt für Statistik (CH)', 'OFS – Office fédéral de la statistique (CH)'],
                'ISTAT_IT' => ['ISTAT – Istituto nazionale di statistica (IT)', 'ISTAT – Italian National Institute of Statistics', 'ISTAT – Italienisches Nationalinstitut für Statistik', 'ISTAT – Institut national italien de statistique'],
            ]),
            self::prefixed('STATSURVEY.V.SURVEY.', [
                'LSE_RSS' => ['RSS / LSE – Rilevazione svizzera della struttura dei salari', 'RSS / LSE – Swiss wage structure survey', 'LSE – Schweizerische Lohnstrukturerhebung', 'RSS / LSE – Enquête suisse sur la structure des salaires'],
                'BESTA' => ['BESTA – Statistica dell’impiego', 'BESTA – Employment statistics', 'BESTA – Beschäftigungsstatistik', 'BESTA – Statistique de l’emploi'],
                'WS' => ['WS – Statistica del valore aggiunto', 'WS – Value added statistics', 'WS – Wertschöpfungsstatistik', 'WS – Statistique de la valeur ajoutée'],
                'HESTA' => ['HESTA – Statistica della ricettività turistica', 'HESTA – Tourist accommodation statistics', 'HESTA – Beherbergungsstatistik', 'HESTA – Statistique de l’hébergement touristique'],
                'ISTAT_SCI_PMI' => ['SCI / PMI – Sistema dei conti delle imprese e indagine sulle PMI', 'SCI / PMI – Business accounts system and SME survey', 'SCI / PMI – Unternehmensrechnungssystem und KMU-Erhebung', 'SCI / PMI – Système des comptes des entreprises et enquête PME'],
                'ISTAT_VELA' => ['VELA – Occupazione, orari, retribuzioni e posti vacanti', 'VELA – Employment, hours, wages and job vacancies', 'VELA – Beschäftigung, Arbeitszeit, Löhne und offene Stellen', 'VELA – Emploi, durée du travail, salaires et postes vacants'],
                'ISTAT_FOI' => ['FOI – Fatturato e ordinativi dell’industria', 'FOI – Industrial turnover and orders', 'FOI – Umsatz und Auftragseingang der Industrie', 'FOI – Chiffre d’affaires et commandes de l’industrie'],
                'ISTAT_DETT' => ['DETT – Commercio al dettaglio', 'DETT – Retail trade', 'DETT – Detailhandel', 'DETT – Commerce de détail'],
            ]),
            self::prefixed('STATSURVEY.V.PERIODICITY.', [
                'MONTHLY' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
                'QUARTERLY' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
                'ANNUAL' => ['Annuale', 'Annual', 'Jährlich', 'Annuelle'],
                'BIENNIAL_EVEN_YEARS' => ['Biennale (anni pari)', 'Biennial (even years)', 'Zweijährlich (gerade Jahre)', 'Biennale (années paires)'],
            ]),
            self::prefixed('STATSURVEY.V.STATUS.', [
                'PENDING' => ['Da compilare', 'To compile', 'Zu erstellen', 'À compiler'],
                'DRAFT_COMPILED' => ['Bozza compilata', 'Draft compiled', 'Entwurf erstellt', 'Brouillon compilé'],
                'PLAUSIBILITY_WARNING' => ['Avvisi di plausibilità', 'Plausibility warnings', 'Plausibilitätswarnungen', 'Avertissements de plausibilité'],
                'VALIDATED' => ['Validata', 'Validated', 'Validiert', 'Validée'],
                'SUBMITTED' => ['Inviata', 'Submitted', 'Übermittelt', 'Transmise'],
                'ACKNOWLEDGED' => ['Ricevuta confermata', 'Acknowledged', 'Bestätigt', 'Accusé de réception'],
            ]),
            self::prefixed('STATSURVEY.V.EXPORT_FORMAT.', [
                'SWISSDEC_ELM_XML' => ['Swissdec ELM XML (statistica dei salari)', 'Swissdec ELM XML (wage statistics)', 'Swissdec ELM XML (Lohnstatistik)', 'Swissdec ELM XML (statistique des salaires)'],
                'UST_ESURVEY_XML' => $same('UST/BFS eSurvey XML'),
                'UST_CSV' => $same('UST/BFS eSurvey CSV'),
                'ISTAT_INDATA_XML' => $same('ISTAT Indata XML'),
                'ISTAT_CSV' => $same('ISTAT CSV'),
                'ISTAT_XLSX' => $same('ISTAT XLSX'),
            ]),
            self::prefixed('STATSURVEY.V.PLAUSIBILITY_STATUS.', [
                'PASSED' => ['Superata', 'Passed', 'Bestanden', 'Réussie'],
                'WARNINGS' => ['Con avvisi', 'With warnings', 'Mit Warnungen', 'Avec avertissements'],
                'FAILED' => ['Non superata', 'Failed', 'Nicht bestanden', 'Échouée'],
            ]),
            self::prefixed('STATSURVEY.V.SEVERITY.', [
                'ERROR' => ['Errore bloccante', 'Blocking error', 'Blockierender Fehler', 'Erreur bloquante'],
                'WARNING' => ['Avviso', 'Warning', 'Warnung', 'Avertissement'],
                'OK' => ['Superato', 'Passed', 'Bestanden', 'Réussi'],
            ]),
            self::prefixed('STATSURVEY.V.SOURCE_DOMAIN.', [
                'ACCOUNTING_GL' => ['Contabilità generale', 'General ledger', 'Hauptbuch', 'Comptabilité générale'],
                'FIXED_ASSETS' => ['Immobilizzazioni', 'Fixed assets', 'Anlagevermögen', 'Immobilisations'],
                'HR_PAYROLL' => ['Paghe e personale', 'Payroll and HR', 'Lohn und Personal', 'Paie et personnel'],
                'HR_TIME_ATTENDANCE' => ['Presenze e assenze', 'Time and attendance', 'Zeit und Absenzen', 'Présences et absences'],
                'HR_ATS_VACANCIES' => ['Posti vacanti (selezione)', 'Job vacancies (recruiting)', 'Offene Stellen (Rekrutierung)', 'Postes vacants (recrutement)'],
                'SALES_INVOICES' => ['Fatture di vendita', 'Sales invoices', 'Verkaufsrechnungen', 'Factures de vente'],
                'SALES_ORDERS' => ['Ordini di vendita', 'Sales orders', 'Verkaufsaufträge', 'Commandes de vente'],
                'POS_RETAIL' => ['Punto vendita (POS)', 'Point of sale (POS)', 'Verkaufsstelle (POS)', 'Point de vente (POS)'],
                'HOSPITALITY_FRONT_DESK' => ['Reception alberghiera', 'Hotel front desk', 'Hotelrezeption', 'Réception hôtelière'],
            ]),
            self::prefixed('STATSURVEY.V.AGGREGATION.', [
                'SUM_DEBIT' => ['Somma dare', 'Sum of debits', 'Summe Soll', 'Somme des débits'],
                'SUM_CREDIT' => ['Somma avere', 'Sum of credits', 'Summe Haben', 'Somme des crédits'],
                'NET_BALANCE' => ['Saldo netto', 'Net balance', 'Nettosaldo', 'Solde net'],
                'HEADCOUNT' => ['Numero di persone', 'Headcount', 'Personenbestand', 'Effectif'],
                'FTE_ETP' => ['Equivalenti a tempo pieno (ETP)', 'Full-time equivalents (FTE)', 'Vollzeitäquivalente (VZÄ)', 'Équivalents plein temps (EPT)'],
                'HOURS_SUM' => ['Somma delle ore', 'Sum of hours', 'Summe der Stunden', 'Somme des heures'],
                'COUNT_DISTINCT' => ['Conteggio distinto', 'Distinct count', 'Anzahl verschiedene', 'Comptage distinct'],
            ]),
            self::prefixed('STATSURVEY.V.ROUNDING.', [
                'EXACT_2_DECIMALS' => ['Esatto, 2 decimali', 'Exact, 2 decimals', 'Exakt, 2 Dezimalstellen', 'Exact, 2 décimales'],
                'NEAREST_INTEGER' => ['Intero più vicino', 'Nearest integer', 'Nächste ganze Zahl', 'Entier le plus proche'],
                'THOUSANDS_CHF' => ['Migliaia di CHF', 'Thousands of CHF', 'Tausend CHF', 'Milliers de CHF'],
                'THOUSANDS_EUR' => ['Migliaia di EUR', 'Thousands of EUR', 'Tausend EUR', 'Milliers d’EUR'],
                'PERCENTAGE_1_DECIMAL' => ['Percentuale, 1 decimale', 'Percentage, 1 decimal', 'Prozent, 1 Dezimalstelle', 'Pourcentage, 1 décimale'],
            ]),
            self::prefixed('STATSURVEY.V.LINEAGE_KIND.', [
                'GL_LINES' => ['Movimenti contabili', 'Journal lines', 'Buchungszeilen', 'Lignes d’écriture'],
                'PAYSLIPS' => ['Cedolini', 'Payslips', 'Lohnabrechnungen', 'Fiches de paie'],
                'EMPLOYEES' => ['Dipendenti', 'Employees', 'Mitarbeitende', 'Employés'],
                'ASSETS' => ['Cespiti', 'Fixed assets', 'Anlagen', 'Immobilisations'],
                'INVOICES' => ['Fatture', 'Invoices', 'Rechnungen', 'Factures'],
                'ORDERS' => ['Ordini', 'Orders', 'Aufträge', 'Commandes'],
                'VACANCIES' => ['Posti vacanti', 'Job vacancies', 'Offene Stellen', 'Postes vacants'],
                'STAYS' => ['Soggiorni', 'Stays', 'Aufenthalte', 'Séjours'],
                'POS_SALES' => ['Scontrini', 'Receipts', 'Kassenbelege', 'Tickets de caisse'],
                'TIME' => ['Registrazioni di tempo', 'Time records', 'Zeiterfassungen', 'Relevés de temps'],
                'SITES' => ['Unità locali', 'Local units', 'Betriebsstätten', 'Unités locales'],
                'NONE' => ['Nessuna origine', 'No source', 'Keine Quelle', 'Aucune source'],
            ]),
            self::prefixed('STATSURVEY.V.UNIT.', [
                'MONEY' => ['Importo', 'Amount', 'Betrag', 'Montant'],
                'COUNT' => ['Numero', 'Number', 'Anzahl', 'Nombre'],
                'PERCENT' => ['Percentuale', 'Percent', 'Prozent', 'Pourcentage'],
                'HOURS' => ['Ore', 'Hours', 'Stunden', 'Heures'],
                'FTE' => ['ETP', 'FTE', 'VZÄ', 'EPT'],
                'YEARS' => ['Anni', 'Years', 'Jahre', 'Années'],
            ]),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sections(): array
    {
        return self::prefixed('STATSURVEY.SECTION.', [
            'LSE_WORKFORCE' => ['Personale e permessi', 'Workforce and permits', 'Personal und Bewilligungen', 'Personnel et permis'],
            'LSE_WORKING_TIME' => ['Tempo di lavoro, età e anzianità', 'Working time, age and seniority', 'Arbeitszeit, Alter und Dienstjahre', 'Temps de travail, âge et ancienneté'],
            'LSE_WAGES' => ['Componenti salariali e deduzioni sociali', 'Wage components and social deductions', 'Lohnbestandteile und Sozialabzüge', 'Éléments du salaire et déductions sociales'],
            'BESTA_HEADCOUNT' => ['Occupati a fine trimestre', 'Employed persons at quarter end', 'Beschäftigte am Quartalsende', 'Personnes occupées en fin de trimestre'],
            'BESTA_VACANCIES' => ['Posti vacanti', 'Job vacancies', 'Offene Stellen', 'Postes vacants'],
            'BESTA_OUTLOOK' => ['Prospettive occupazionali', 'Employment outlook', 'Beschäftigungsaussichten', 'Perspectives de l’emploi'],
            'WS_REVENUE' => ['Ricavi d’esercizio', 'Operating revenue', 'Betriebsertrag', 'Produits d’exploitation'],
            'WS_COSTS' => ['Costi d’esercizio', 'Operating costs', 'Betriebsaufwand', 'Charges d’exploitation'],
            'WS_INVESTMENTS' => ['Investimenti', 'Investments', 'Investitionen', 'Investissements'],
            'WS_VALUE_ADDED' => ['Valore aggiunto lordo', 'Gross value added', 'Bruttowertschöpfung', 'Valeur ajoutée brute'],
            'HESTA_CAPACITY' => ['Capacità ricettiva', 'Accommodation capacity', 'Beherbergungskapazität', 'Capacité d’hébergement'],
            'HESTA_ARRIVALS' => ['Arrivi per paese di residenza', 'Arrivals by country of residence', 'Ankünfte nach Herkunftsland', 'Arrivées par pays de résidence'],
            'HESTA_OVERNIGHTS' => ['Pernottamenti per paese di residenza', 'Overnight stays by country of residence', 'Logiernächte nach Herkunftsland', 'Nuitées par pays de résidence'],
            'SCI_A_REVENUES' => ['Quadro A – Ricavi', 'Table A – Revenues', 'Tabelle A – Erträge', 'Tableau A – Produits'],
            'SCI_B_COSTS' => ['Quadro B – Costi per natura', 'Table B – Costs by nature', 'Tabelle B – Aufwand nach Art', 'Tableau B – Charges par nature'],
            'SCI_C_VALUE_ADDED' => ['Quadro C – Valore aggiunto', 'Table C – Value added', 'Tabelle C – Wertschöpfung', 'Tableau C – Valeur ajoutée'],
            'SCI_D_PERSONNEL' => ['Quadro D – Personale', 'Table D – Personnel', 'Tabelle D – Personal', 'Tableau D – Personnel'],
            'SCI_E_INVESTMENTS' => ['Quadro E – Investimenti e immobilizzazioni', 'Table E – Investments and fixed assets', 'Tabelle E – Investitionen und Anlagevermögen', 'Tableau E – Investissements et immobilisations'],
            'SCI_F_RESEARCH' => ['Quadro F – Ricerca e sviluppo', 'Table F – Research and development', 'Tabelle F – Forschung und Entwicklung', 'Tableau F – Recherche et développement'],
            'SCI_G_LOCAL_UNITS' => ['Quadro G – Unità locali', 'Table G – Local units', 'Tabelle G – Lokale Einheiten', 'Tableau G – Unités locales'],
            'VELA_EMPLOYMENT' => ['Posizioni occupate e movimenti', 'Occupied positions and movements', 'Besetzte Stellen und Bewegungen', 'Postes occupés et mouvements'],
            'VELA_HOURS' => ['Ore lavorate e non lavorate', 'Hours worked and not worked', 'Geleistete und nicht geleistete Stunden', 'Heures travaillées et non travaillées'],
            'VELA_PAY' => ['Retribuzioni e oneri sociali', 'Wages and social charges', 'Löhne und Sozialabgaben', 'Salaires et charges sociales'],
            'VELA_VACANCIES' => ['Posti vacanti', 'Job vacancies', 'Offene Stellen', 'Postes vacants'],
            'FOI_TURNOVER' => ['Fatturato per mercato', 'Turnover by market', 'Umsatz nach Markt', 'Chiffre d’affaires par marché'],
            'FOI_ORDERS' => ['Ordinativi per mercato', 'Orders by market', 'Auftragseingang nach Markt', 'Commandes par marché'],
            'DETT_STORE' => ['Vendite nel punto vendita', 'In-store sales', 'Verkäufe im Laden', 'Ventes en magasin'],
            'DETT_ECOMMERCE' => ['Vendite e-commerce', 'E-commerce sales', 'E-Commerce-Verkäufe', 'Ventes e-commerce'],
            'DETT_TOTAL' => ['Totale vendite al dettaglio', 'Total retail sales', 'Detailhandelsumsatz total', 'Total des ventes au détail'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return self::prefixed('STATSURVEY.FIELD.', array_merge(self::hrFields(), self::accountingFields(), self::salesFields()));
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function hrFields(): array
    {
        return [
            'employees_total' => ['Dipendenti totali', 'Total employees', 'Mitarbeitende total', 'Total des employés'],
            'employees_male' => ['Uomini', 'Men', 'Männer', 'Hommes'],
            'employees_female' => ['Donne', 'Women', 'Frauen', 'Femmes'],
            'permit_ch' => ['Cittadinanza svizzera', 'Swiss nationals', 'Schweizer Staatsangehörige', 'Nationalité suisse'],
            'permit_b' => ['Permesso B (dimora)', 'Permit B (residence)', 'Bewilligung B (Aufenthalt)', 'Permis B (séjour)'],
            'permit_c' => ['Permesso C (domicilio)', 'Permit C (settlement)', 'Bewilligung C (Niederlassung)', 'Permis C (établissement)'],
            'permit_g' => ['Permesso G (frontalieri)', 'Permit G (cross-border commuters)', 'Bewilligung G (Grenzgänger)', 'Permis G (frontaliers)'],
            'permit_l' => ['Permesso L (breve durata)', 'Permit L (short stay)', 'Bewilligung L (Kurzaufenthalt)', 'Permis L (courte durée)'],
            'fte_total' => ['Equivalenti a tempo pieno (ETP)', 'Full-time equivalents (FTE)', 'Vollzeitäquivalente (VZÄ)', 'Équivalents plein temps (EPT)'],
            'weekly_hours_total' => ['Ore settimanali contrattuali (somma)', 'Contractual weekly hours (sum)', 'Vertragliche Wochenstunden (Summe)', 'Heures hebdomadaires contractuelles (somme)'],
            'paid_hours_month' => ['Ore pagate nel mese di riferimento', 'Paid hours in the reference month', 'Bezahlte Stunden im Referenzmonat', 'Heures payées du mois de référence'],
            'age_years_total' => ['Età (somma degli anni)', 'Age (sum of years)', 'Alter (Summe der Jahre)', 'Âge (somme des années)'],
            'service_years_total' => ['Anzianità di servizio (somma degli anni)', 'Years of service (sum)', 'Dienstjahre (Summe)', 'Années de service (somme)'],
            'activity_rate_avg' => ['Grado di occupazione medio', 'Average activity rate', 'Durchschnittlicher Beschäftigungsgrad', 'Taux d’occupation moyen'],
            'weekly_hours_avg' => ['Ore settimanali medie', 'Average weekly hours', 'Durchschnittliche Wochenstunden', 'Heures hebdomadaires moyennes'],
            'age_avg' => ['Età media', 'Average age', 'Durchschnittsalter', 'Âge moyen'],
            'service_years_avg' => ['Anzianità media', 'Average years of service', 'Durchschnittliche Dienstjahre', 'Ancienneté moyenne'],
            'gross_salary_total' => ['Salario lordo del mese', 'Gross salary of the month', 'Bruttolohn des Monats', 'Salaire brut du mois'],
            'base_salary_total' => ['Salario di base', 'Base salary', 'Grundlohn', 'Salaire de base'],
            'allowances_total' => ['Supplementi (turni, domenica/notte, provvigioni, straordinari)', 'Supplements (shifts, Sunday/night, commissions, overtime)', 'Zulagen (Schicht, Sonntag/Nacht, Provisionen, Überstunden)', 'Suppléments (équipes, dimanche/nuit, commissions, heures supplémentaires)'],
            'thirteenth_pro_rata' => ['13a mensilità (1/12)', '13th-month salary (1/12)', '13. Monatslohn (1/12)', '13e salaire (1/12)'],
            'bonus_pro_rata' => ['Gratifiche e bonus irregolari (1/12)', 'Irregular bonuses (1/12)', 'Unregelmässige Boni (1/12)', 'Gratifications irrégulières (1/12)'],
            'social_ahv_iv_eo' => ['Contributi AVS/AI/IPG', 'AHV/IV/EO contributions', 'AHV/IV/EO-Beiträge', 'Cotisations AVS/AI/APG'],
            'social_alv' => ['Contributi AD (ALV)', 'ALV unemployment insurance', 'ALV-Beiträge', 'Cotisations AC (ALV)'],
            'social_nbu' => ['Assicurazione infortuni non professionali (NBU)', 'Non-occupational accident insurance (NBU)', 'Nichtberufsunfallversicherung (NBU)', 'Assurance accidents non professionnels (NBU)'],
            'social_bvg' => ['Previdenza professionale (BVG/LPP)', 'Occupational pension (BVG/LPP)', 'Berufliche Vorsorge (BVG)', 'Prévoyance professionnelle (LPP)'],
            'standardized_gross_total' => ['Salario lordo standardizzato (somma, a tempo pieno)', 'Standardised gross wage (sum, full time)', 'Standardisierter Bruttolohn (Summe, Vollzeit)', 'Salaire brut standardisé (somme, plein temps)'],
            'standardized_gross_avg' => ['Salario lordo mensile standardizzato medio', 'Average standardised monthly gross wage', 'Durchschnittlicher standardisierter Monatsbruttolohn', 'Salaire brut mensuel standardisé moyen'],
            'headcount_total' => ['Occupati totali', 'Total employed persons', 'Beschäftigte total', 'Total des personnes occupées'],
            'headcount_male' => ['Occupati uomini', 'Employed men', 'Beschäftigte Männer', 'Hommes occupés'],
            'headcount_female' => ['Occupate donne', 'Employed women', 'Beschäftigte Frauen', 'Femmes occupées'],
            'headcount_full_time' => ['Tempo pieno (≥ 90 %)', 'Full time (≥ 90 %)', 'Vollzeit (≥ 90 %)', 'Plein temps (≥ 90 %)'],
            'headcount_part_time_1' => ['Tempo parziale I (50–89 %)', 'Part time I (50–89 %)', 'Teilzeit I (50–89 %)', 'Temps partiel I (50–89 %)'],
            'headcount_part_time_2' => ['Tempo parziale II (< 50 %)', 'Part time II (< 50 %)', 'Teilzeit II (< 50 %)', 'Temps partiel II (< 50 %)'],
            'vacancies_open' => ['Posti vacanti a fine periodo', 'Open vacancies at period end', 'Offene Stellen am Periodenende', 'Postes vacants en fin de période'],
            'employment_forecast' => ['Previsione occupazionale prossimo trimestre (−1 calo, 0 stabile, 1 crescita)', 'Employment forecast next quarter (−1 decrease, 0 stable, 1 increase)', 'Beschäftigungsprognose nächstes Quartal (−1 Rückgang, 0 stabil, 1 Anstieg)', 'Prévision de l’emploi du trimestre suivant (−1 baisse, 0 stable, 1 hausse)'],
            'recruitment_difficulty' => ['Difficoltà di reclutamento (0 nessuna, 1 alcune, 2 gravi)', 'Recruitment difficulties (0 none, 1 some, 2 severe)', 'Rekrutierungsschwierigkeiten (0 keine, 1 einige, 2 gravierende)', 'Difficultés de recrutement (0 aucune, 1 quelques-unes, 2 graves)'],
            'avg_headcount_total' => ['Occupati medi totali', 'Average total headcount', 'Durchschnittlicher Personalbestand total', 'Effectif moyen total'],
            'avg_headcount_executives' => ['Dirigenti (media)', 'Executives (average)', 'Führungskräfte (Durchschnitt)', 'Dirigeants (moyenne)'],
            'avg_headcount_middle_managers' => ['Quadri (media)', 'Middle managers (average)', 'Mittleres Kader (Durchschnitt)', 'Cadres (moyenne)'],
            'avg_headcount_white_collar' => ['Impiegati (media)', 'White-collar staff (average)', 'Angestellte (Durchschnitt)', 'Employés (moyenne)'],
            'avg_headcount_blue_collar' => ['Operai (media)', 'Blue-collar staff (average)', 'Arbeiter (Durchschnitt)', 'Ouvriers (moyenne)'],
            'avg_headcount_apprentices' => ['Apprendisti (media)', 'Apprentices (average)', 'Lernende (Durchschnitt)', 'Apprentis (moyenne)'],
            'gross_wages_total' => ['Retribuzioni lorde', 'Gross wages', 'Bruttolöhne', 'Salaires bruts'],
            'social_contributions_total' => ['Contributi sociali a carico del datore di lavoro', 'Employer social contributions', 'Sozialabgaben der Arbeitgeberin', 'Cotisations sociales patronales'],
            'social_charges_total' => ['Oneri sociali a carico del datore di lavoro', 'Employer social charges', 'Sozialabgaben der Arbeitgeberin (Total)', 'Charges sociales patronales'],
            'tfr_accrual' => ['Accantonamento TFR', 'TFR accrual', 'TFR-Rückstellung', 'Provision TFR'],
            'local_units_total' => ['Unità locali attive', 'Active local units', 'Aktive Betriebsstätten', 'Unités locales actives'],
            'occupied_start' => ['Posizioni occupate a inizio trimestre', 'Occupied positions at quarter start', 'Besetzte Stellen zu Quartalsbeginn', 'Postes occupés en début de trimestre'],
            'hires' => ['Assunzioni nel trimestre', 'Hires in the quarter', 'Einstellungen im Quartal', 'Embauches du trimestre'],
            'terminations' => ['Cessazioni nel trimestre', 'Terminations in the quarter', 'Austritte im Quartal', 'Départs du trimestre'],
            'occupied_end' => ['Posizioni occupate a fine trimestre', 'Occupied positions at quarter end', 'Besetzte Stellen am Quartalsende', 'Postes occupés en fin de trimestre'],
            'hours_ordinary' => ['Ore ordinarie lavorate', 'Ordinary hours worked', 'Geleistete ordentliche Stunden', 'Heures ordinaires travaillées'],
            'hours_overtime' => ['Ore di straordinario', 'Overtime hours', 'Überstunden', 'Heures supplémentaires'],
            'hours_vacation' => ['Ore retribuite non lavorate: ferie', 'Paid hours not worked: vacation', 'Bezahlte Absenzen: Ferien', 'Heures payées non travaillées : vacances'],
            'hours_sick' => ['Ore retribuite non lavorate: malattia', 'Paid hours not worked: sickness', 'Bezahlte Absenzen: Krankheit', 'Heures payées non travaillées : maladie'],
            'hours_maternity' => ['Ore retribuite non lavorate: maternità', 'Paid hours not worked: maternity', 'Bezahlte Absenzen: Mutterschaft', 'Heures payées non travaillées : maternité'],
            'hours_paid_not_worked' => ['Ore retribuite non lavorate (totale)', 'Paid hours not worked (total)', 'Bezahlte Absenzen (total)', 'Heures payées non travaillées (total)'],
            'hours_cig' => ['Ore di cassa integrazione guadagni (CIG)', 'Short-time work hours (CIG)', 'Stunden Kurzarbeit (CIG)', 'Heures de chômage partiel (CIG)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function accountingFields(): array
    {
        return [
            'operating_revenue' => ['Ricavi d’esercizio (fatturato)', 'Operating revenue (turnover)', 'Betriebsertrag (Umsatz)', 'Produits d’exploitation (chiffre d’affaires)'],
            'inventory_changes' => ['Variazione delle rimanenze', 'Change in inventory', 'Bestandesänderungen', 'Variation des stocks'],
            'goods_materials' => ['Acquisti di merci e materiali', 'Goods and materials purchased', 'Waren- und Materialaufwand', 'Achats de marchandises et de matières'],
            'external_services' => ['Servizi esterni e subappalti', 'External services and subcontracting', 'Fremdleistungen und Unteraufträge', 'Services externes et sous-traitance'],
            'personnel_wages' => ['Personale: salari e stipendi', 'Personnel: wages and salaries', 'Personal: Löhne und Gehälter', 'Personnel : salaires et traitements'],
            'personnel_social' => ['Personale: oneri sociali', 'Personnel: social security', 'Personal: Sozialversicherungen', 'Personnel : charges sociales'],
            'personnel_other' => ['Personale: altri costi', 'Personnel: other costs', 'Personal: übriger Aufwand', 'Personnel : autres charges'],
            'personnel_total' => ['Costi del personale totali', 'Total personnel expenses', 'Personalaufwand total', 'Total des charges de personnel'],
            'depreciation' => ['Ammortamenti', 'Depreciation and amortisation', 'Abschreibungen', 'Amortissements'],
            'rd_expenditure' => ['Spese di ricerca e sviluppo', 'Research and development expenditure', 'Ausgaben für Forschung und Entwicklung', 'Dépenses de recherche et développement'],
            'investments_tangible' => ['Investimenti in immobilizzazioni materiali', 'Investments in tangible fixed assets', 'Investitionen in Sachanlagen', 'Investissements en immobilisations corporelles'],
            'investments_intangible' => ['Investimenti in immobilizzazioni immateriali', 'Investments in intangible fixed assets', 'Investitionen in immaterielle Anlagen', 'Investissements en immobilisations incorporelles'],
            'gross_value_added' => ['Valore aggiunto lordo', 'Gross value added', 'Bruttowertschöpfung', 'Valeur ajoutée brute'],
            'revenues_goods' => ['Ricavi da vendita di merci e prodotti', 'Revenues from goods and products', 'Erträge aus Waren und Produkten', 'Produits de la vente de marchandises et produits'],
            'revenues_services' => ['Ricavi da prestazioni di servizi', 'Revenues from services', 'Erträge aus Dienstleistungen', 'Produits des prestations de services'],
            'revenues_other' => ['Altri ricavi e proventi (al netto di resi e sconti)', 'Other revenues (net of returns and discounts)', 'Übrige Erträge (nach Retouren und Rabatten)', 'Autres produits (nets de retours et remises)'],
            'revenues_total' => ['Ricavi totali', 'Total revenues', 'Erträge total', 'Total des produits'],
            'cost_materials' => ['Costi per materie prime e merci', 'Cost of raw materials and goods', 'Aufwand für Rohmaterial und Waren', 'Coût des matières premières et marchandises'],
            'cost_services' => ['Costi per servizi', 'Cost of services', 'Aufwand für Dienstleistungen', 'Coût des services'],
            'cost_rentals' => ['Costi per godimento di beni di terzi', 'Cost of leased and rented assets', 'Miet- und Leasingaufwand', 'Coût de la jouissance de biens de tiers'],
            'cost_personnel' => ['Costi per il personale', 'Personnel costs', 'Personalkosten', 'Coûts de personnel'],
            'cost_depreciation' => ['Ammortamenti e svalutazioni', 'Depreciation and write-downs', 'Abschreibungen und Wertberichtigungen', 'Amortissements et dépréciations'],
            'cost_other' => ['Oneri diversi di gestione', 'Other operating charges', 'Übriger Betriebsaufwand', 'Autres charges d’exploitation'],
            'costs_total' => ['Costi totali', 'Total costs', 'Aufwand total', 'Total des charges'],
            'value_added' => ['Valore aggiunto', 'Value added', 'Wertschöpfung', 'Valeur ajoutée'],
            'opening_net_value' => ['Valore netto iniziale delle immobilizzazioni', 'Opening net value of fixed assets', 'Netto-Anfangsbestand des Anlagevermögens', 'Valeur nette d’ouverture des immobilisations'],
            'fa_acquisitions' => ['Acquisizioni dell’esercizio', 'Acquisitions of the year', 'Zugänge des Jahres', 'Acquisitions de l’exercice'],
            'fa_disposals' => ['Dismissioni (valore netto contabile)', 'Disposals (net book value)', 'Abgänge (Buchwert)', 'Cessions (valeur comptable nette)'],
            'fa_revaluations' => ['Rivalutazioni e svalutazioni nette', 'Net revaluations and impairments', 'Netto-Aufwertungen und Wertminderungen', 'Réévaluations et dépréciations nettes'],
            'fa_depreciation' => ['Ammortamento dell’esercizio', 'Depreciation of the year', 'Abschreibung des Jahres', 'Amortissement de l’exercice'],
            'closing_net_value' => ['Valore netto finale delle immobilizzazioni', 'Closing net value of fixed assets', 'Netto-Endbestand des Anlagevermögens', 'Valeur nette de clôture des immobilisations'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function salesFields(): array
    {
        return [
            'rooms_available' => ['Camere disponibili', 'Rooms available', 'Verfügbare Zimmer', 'Chambres disponibles'],
            'beds_available' => ['Letti disponibili', 'Beds available', 'Verfügbare Betten', 'Lits disponibles'],
            'bed_nights_available' => ['Notti letto disponibili', 'Bed nights available', 'Verfügbare Bettennächte', 'Nuits-lits disponibles'],
            'arrivals_total' => ['Arrivi totali', 'Total arrivals', 'Ankünfte total', 'Total des arrivées'],
            'overnights_total' => ['Pernottamenti totali', 'Total overnight stays', 'Logiernächte total', 'Total des nuitées'],
            'occupancy_rate' => ['Tasso di occupazione dei letti', 'Bed occupancy rate', 'Bettenauslastung', 'Taux d’occupation des lits'],
            'turnover_domestic' => ['Fatturato mercato interno (Italia)', 'Turnover domestic market (Italy)', 'Umsatz Inlandmarkt (Italien)', 'Chiffre d’affaires marché intérieur (Italie)'],
            'turnover_eurozone' => ['Fatturato area euro', 'Turnover euro area', 'Umsatz Euroraum', 'Chiffre d’affaires zone euro'],
            'turnover_extra_eu' => ['Fatturato area non euro / extra UE', 'Turnover non-euro area / extra-EU', 'Umsatz ausserhalb Euroraum / Nicht-EU', 'Chiffre d’affaires hors zone euro / hors UE'],
            'turnover_total' => ['Fatturato totale', 'Total turnover', 'Umsatz total', 'Chiffre d’affaires total'],
            'orders_domestic' => ['Ordinativi mercato interno (Italia)', 'Orders domestic market (Italy)', 'Auftragseingang Inlandmarkt (Italien)', 'Commandes marché intérieur (Italie)'],
            'orders_eurozone' => ['Ordinativi area euro', 'Orders euro area', 'Auftragseingang Euroraum', 'Commandes zone euro'],
            'orders_extra_eu' => ['Ordinativi area non euro / extra UE', 'Orders non-euro area / extra-EU', 'Auftragseingang ausserhalb Euroraum / Nicht-EU', 'Commandes hors zone euro / hors UE'],
            'orders_total' => ['Ordinativi totali', 'Total orders', 'Auftragseingang total', 'Total des commandes'],
            'retail_store_food' => ['Vendite punto vendita: alimentari', 'In-store sales: food', 'Ladenverkäufe: Lebensmittel', 'Ventes en magasin : alimentaire'],
            'retail_store_nonfood' => ['Vendite punto vendita: non alimentari', 'In-store sales: non-food', 'Ladenverkäufe: Non-Food', 'Ventes en magasin : non alimentaire'],
            'retail_ecommerce_total' => ['Vendite e-commerce', 'E-commerce sales', 'E-Commerce-Verkäufe', 'Ventes e-commerce'],
            'retail_total' => ['Vendite al dettaglio totali', 'Total retail sales', 'Detailhandelsumsatz total', 'Total des ventes au détail'],
            'retail_food_share' => ['Quota alimentare sul totale', 'Food share of the total', 'Lebensmittelanteil am Total', 'Part de l’alimentaire dans le total'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function countryFields(): array
    {
        $fields = [];

        foreach (self::COUNTRIES as $code => [$it, $en, $de, $fr]) {
            $fields['STATSURVEY.FIELD.arrivals_'.$code] = ["Arrivi – {$it}", "Arrivals – {$en}", "Ankünfte – {$de}", "Arrivées – {$fr}"];
            $fields['STATSURVEY.FIELD.overnights_'.$code] = ["Pernottamenti – {$it}", "Overnight stays – {$en}", "Logiernächte – {$de}", "Nuitées – {$fr}"];
        }

        return $fields;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return self::prefixed('STATSURVEY.COL.', [
            'posting_date' => ['Data registrazione', 'Posting date', 'Buchungsdatum', 'Date de comptabilisation'],
            'voucher' => ['Documento', 'Voucher', 'Beleg', 'Pièce'],
            'account_code' => ['Conto', 'Account', 'Konto', 'Compte'],
            'account_name' => ['Descrizione conto', 'Account name', 'Kontobezeichnung', 'Libellé du compte'],
            'description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'debit' => ['Dare', 'Debit', 'Soll', 'Débit'],
            'credit' => ['Avere', 'Credit', 'Haben', 'Crédit'],
            'amount' => ['Contributo al valore', 'Contribution to the value', 'Beitrag zum Wert', 'Contribution à la valeur'],
            'asset_number' => ['N. cespite', 'Asset no.', 'Anlagen-Nr.', 'N° d’immobilisation'],
            'asset_name' => ['Cespite', 'Asset', 'Anlage', 'Immobilisation'],
            'category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'asset_type' => ['Natura', 'Type', 'Art', 'Nature'],
            'event_date' => ['Data', 'Date', 'Datum', 'Date'],
            'employee_number' => ['Matricola', 'Employee no.', 'Personalnummer', 'N° d’employé'],
            'employee' => ['Dipendente', 'Employee', 'Mitarbeitende', 'Employé'],
            'period' => ['Periodo (AAAAMM)', 'Period (YYYYMM)', 'Periode (JJJJMM)', 'Période (AAAAMM)'],
            'gross_salary' => ['Salario lordo', 'Gross salary', 'Bruttolohn', 'Salaire brut'],
            'fte' => ['ETP', 'FTE', 'VZÄ', 'EPT'],
            'hire_date' => ['Data di assunzione', 'Hire date', 'Eintrittsdatum', 'Date d’embauche'],
            'termination_date' => ['Data di cessazione', 'Termination date', 'Austrittsdatum', 'Date de départ'],
            'wage_type' => ['Voce salariale', 'Wage type', 'Lohnart', 'Type de salaire'],
            'reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'country' => ['Paese', 'Country', 'Land', 'Pays'],
            'invoice_number' => ['N. fattura', 'Invoice no.', 'Rechnungsnummer', 'N° de facture'],
            'order_number' => ['N. ordine', 'Order no.', 'Auftragsnummer', 'N° de commande'],
            'customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'receipt_number' => ['N. scontrino', 'Receipt no.', 'Belegnummer', 'N° de ticket'],
            'product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'guest' => ['Ospite', 'Guest', 'Gast', 'Client hôtel'],
            'check_in' => ['Arrivo', 'Check-in', 'Anreise', 'Arrivée'],
            'check_out' => ['Partenza', 'Check-out', 'Abreise', 'Départ'],
            'persons' => ['Persone', 'Persons', 'Personen', 'Personnes'],
            'room' => ['Camera', 'Room', 'Zimmer', 'Chambre'],
            'openings' => ['Posizioni aperte', 'Openings', 'Offene Positionen', 'Postes ouverts'],
            'hires' => ['Assunzioni', 'Hires', 'Einstellungen', 'Embauches'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function formulas(): array
    {
        return self::prefixed('STATSURVEY.FORMULA.', [
            'ACCOUNTING_GL' => ['Somma dei movimenti contabili registrati nel periodo sui conti indicati dalla regola di mappatura (dare − avere, moltiplicato per il segno).', 'Sum of the posted ledger lines of the period on the accounts of the mapping rule (debit − credit, multiplied by the sign).', 'Summe der im Zeitraum gebuchten Hauptbuchzeilen auf den Konten der Zuordnungsregel (Soll − Haben, mit dem Vorzeichen multipliziert).', 'Somme des lignes d’écriture comptabilisées sur la période, sur les comptes de la règle de correspondance (débit − crédit, multiplié par le signe).'],
            'FIXED_ASSETS' => ['Movimenti del registro cespiti nel periodo (acquisizioni, dismissioni, rivalutazioni, ammortamento, valori netti iniziale e finale).', 'Fixed asset register movements of the period (acquisitions, disposals, revaluations, depreciation, opening and closing net values).', 'Bewegungen des Anlagenregisters im Zeitraum (Zugänge, Abgänge, Neubewertungen, Abschreibung, Netto-Anfangs- und Endbestand).', 'Mouvements du registre des immobilisations de la période (acquisitions, cessions, réévaluations, amortissement, valeurs nettes d’ouverture et de clôture).'],
            'HR_PAYROLL' => ['Cedolini delle paghe approvate del periodo e anagrafica dei dipendenti, secondo le regole della mappatura (sesso, permesso, grado di occupazione, qualifica).', 'Payslips of the approved payroll runs of the period and the employee master data, as set by the mapping rule (gender, permit, activity rate, qualification).', 'Lohnabrechnungen der freigegebenen Lohnläufe des Zeitraums und Mitarbeiterstamm gemäss Zuordnungsregel (Geschlecht, Bewilligung, Beschäftigungsgrad, Qualifikation).', 'Fiches de paie des paies approuvées de la période et données des employés, selon la règle de correspondance (sexe, permis, taux d’occupation, qualification).'],
            'HR_TIME_ATTENDANCE' => ['Ore ordinarie e di straordinario registrate, assenze retribuite approvate e ore perse per cassa integrazione (CIG) del periodo.', 'Recorded regular and overtime hours, approved paid absences and hours lost to short-time work (CIG) of the period.', 'Erfasste ordentliche Stunden und Überstunden, genehmigte bezahlte Absenzen und Kurzarbeitsstunden (CIG) des Zeitraums.', 'Heures ordinaires et supplémentaires enregistrées, absences payées approuvées et heures perdues en chômage partiel (CIG) de la période.'],
            'HR_ATS_VACANCIES' => ['Posizioni aperte (posti previsti meno assunzioni) delle offerte di lavoro pubblicate e non ancora chiuse alla fine del periodo.', 'Open positions (planned positions less hires) of the job openings published and not yet closed at the end of the period.', 'Offene Stellen (geplante Stellen abzüglich Anstellungen) der veröffentlichten und am Periodenende noch nicht geschlossenen Ausschreibungen.', 'Postes ouverts (postes prévus moins embauches) des offres publiées et non encore clôturées à la fin de la période.'],
            'SALES_INVOICES' => ['Fatturato netto delle fatture emesse nel periodo (note di credito in detrazione) per paese del cliente: mercato interno, area euro, extra UE.', 'Net turnover of the invoices issued in the period (credit notes deducted) by customer country: domestic, euro area, extra-EU.', 'Nettoumsatz der im Zeitraum ausgestellten Rechnungen (Gutschriften abgezogen) nach Kundenland: Inland, Euroraum, Nicht-EU.', 'Chiffre d’affaires net des factures émises sur la période (avoirs déduits) par pays du client : intérieur, zone euro, hors UE.'],
            'SALES_ORDERS' => ['Valore netto degli ordini ricevuti nel periodo, non annullati, per paese del cliente o canale.', 'Net value of the orders received in the period, not cancelled, by customer country or channel.', 'Nettowert der im Zeitraum eingegangenen, nicht stornierten Aufträge nach Kundenland oder Kanal.', 'Valeur nette des commandes reçues sur la période, non annulées, par pays du client ou canal.'],
            'POS_RETAIL' => ['Vendite nette degli scontrini completati del periodo per gruppo merceologico (alimentare e non alimentare).', 'Net sales of the completed receipts of the period by product group (food and non-food).', 'Nettoverkäufe der abgeschlossenen Kassenbelege des Zeitraums nach Produktgruppe (Lebensmittel und Non-Food).', 'Ventes nettes des tickets de caisse terminés de la période par groupe de produits (alimentaire et non alimentaire).'],
            'HOSPITALITY_FRONT_DESK' => ['Arrivi, pernottamenti e capacità dei soggiorni registrati alla reception nel periodo, per paese di residenza dell’ospite.', 'Arrivals, overnight stays and capacity of the stays recorded at the front desk in the period, by guest country of residence.', 'Ankünfte, Logiernächte und Kapazität der an der Rezeption erfassten Aufenthalte im Zeitraum nach Wohnland des Gastes.', 'Arrivées, nuitées et capacité des séjours enregistrés à la réception sur la période, par pays de résidence du client.'],
            'DERIVED' => ['Totale calcolato dagli altri campi del questionario (somma con segno o rapporto), ricalcolato a ogni rettifica.', 'Total computed from other fields of the questionnaire (signed sum or ratio), recalculated at every override.', 'Aus anderen Feldern des Fragebogens berechnetes Total (Summe mit Vorzeichen oder Verhältnis), bei jeder Korrektur neu berechnet.', 'Total calculé à partir d’autres champs du questionnaire (somme avec signe ou rapport), recalculé à chaque correction.'],
        ]);
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function plausibility(): array
    {
        return self::prefixed('STATSURVEY.PLAUS.', [
            'FTE_HOURS.OK' => ['Le ore settimanali per ETP ({actual}) sono plausibili.', 'The weekly hours per FTE ({actual}) are plausible.', 'Die Wochenstunden pro VZÄ ({actual}) sind plausibel.', 'Les heures hebdomadaires par EPT ({actual}) sont plausibles.'],
            'FTE_HOURS.FAIL' => ['Le ore settimanali per ETP ({actual}) sono fuori dall’intervallo plausibile (atteso vicino a {expected}).', 'The weekly hours per FTE ({actual}) are outside the plausible range (expected near {expected}).', 'Die Wochenstunden pro VZÄ ({actual}) liegen ausserhalb des plausiblen Bereichs (erwartet nahe {expected}).', 'Les heures hebdomadaires par EPT ({actual}) sont hors de la plage plausible (attendu près de {expected}).'],
            'FTE_HOURS.HINT' => ['Verifica le ore contrattuali, i gradi di occupazione e il numero di ETP.', 'Check the contractual hours, the activity rates and the FTE count.', 'Prüfe die vertraglichen Stunden, die Beschäftigungsgrade und die Anzahl VZÄ.', 'Vérifiez les heures contractuelles, les taux d’occupation et le nombre d’EPT.'],
            'LABOR_COST_PER_FTE.OK' => ['Il costo medio del lavoro per persona o ETP ({actual}) è plausibile.', 'The average labour cost per head or FTE ({actual}) is plausible.', 'Die durchschnittlichen Personalkosten pro Kopf oder VZÄ ({actual}) sind plausibel.', 'Le coût moyen du travail par personne ou EPT ({actual}) est plausible.'],
            'LABOR_COST_PER_FTE.FAIL' => ['Il costo medio del lavoro per persona o ETP ({actual}) è nullo, negativo o fuori dai limiti plausibili ({expected}).', 'The average labour cost per head or FTE ({actual}) is zero, negative or outside the plausible bounds ({expected}).', 'Die durchschnittlichen Personalkosten pro Kopf oder VZÄ ({actual}) sind null, negativ oder ausserhalb der plausiblen Grenzen ({expected}).', 'Le coût moyen du travail par personne ou EPT ({actual}) est nul, négatif ou hors des limites plausibles ({expected}).'],
            'LABOR_COST_PER_FTE.HINT' => ['Controlla che i cedolini del periodo siano approvati e che il personale retribuito abbia un salario.', 'Check that the payslips of the period are approved and that paid staff has a salary.', 'Prüfe, ob die Lohnabrechnungen des Zeitraums freigegeben sind und ob bezahltes Personal einen Lohn hat.', 'Vérifiez que les fiches de paie de la période sont approuvées et que le personnel rémunéré a un salaire.'],
            'GENDER_SPLIT.OK' => ['Uomini e donne corrispondono al totale ({expected}).', 'Men and women add up to the total ({expected}).', 'Männer und Frauen ergeben das Total ({expected}).', 'Hommes et femmes correspondent au total ({expected}).'],
            'GENDER_SPLIT.FAIL' => ['Uomini e donne ({actual}) non corrispondono al totale ({expected}).', 'Men and women ({actual}) do not add up to the total ({expected}).', 'Männer und Frauen ({actual}) ergeben nicht das Total ({expected}).', 'Hommes et femmes ({actual}) ne correspondent pas au total ({expected}).'],
            'GENDER_SPLIT.HINT' => ['Completa il sesso nell’anagrafica dei dipendenti senza genere indicato.', 'Complete the gender in the master data of employees without one.', 'Ergänze das Geschlecht im Stamm der Mitarbeitenden ohne Angabe.', 'Complétez le sexe dans les données des employés qui n’en ont pas.'],
            'PERMIT_SPLIT.OK' => ['Cittadinanza e permessi corrispondono al totale ({expected}).', 'Nationality and permits add up to the total ({expected}).', 'Nationalität und Bewilligungen ergeben das Total ({expected}).', 'Nationalité et permis correspondent au total ({expected}).'],
            'PERMIT_SPLIT.FAIL' => ['Cittadinanza e permessi ({actual}) non corrispondono al totale ({expected}).', 'Nationality and permits ({actual}) do not add up to the total ({expected}).', 'Nationalität und Bewilligungen ({actual}) ergeben nicht das Total ({expected}).', 'Nationalité et permis ({actual}) ne correspondent pas au total ({expected}).'],
            'PERMIT_SPLIT.HINT' => ['Completa nazionalità e categoria di permesso nell’anagrafica paghe dei dipendenti.', 'Complete the nationality and the permit category in the payroll profile of the employees.', 'Ergänze Nationalität und Bewilligungskategorie im Lohnprofil der Mitarbeitenden.', 'Complétez la nationalité et la catégorie de permis dans le profil de paie des employés.'],
            'WORKTIME_BANDS.OK' => ['Tempo pieno e tempo parziale corrispondono al totale ({expected}).', 'Full time and part time add up to the total ({expected}).', 'Vollzeit und Teilzeit ergeben das Total ({expected}).', 'Plein temps et temps partiel correspondent au total ({expected}).'],
            'WORKTIME_BANDS.FAIL' => ['Tempo pieno e tempo parziale ({actual}) non corrispondono al totale ({expected}).', 'Full time and part time ({actual}) do not add up to the total ({expected}).', 'Vollzeit und Teilzeit ({actual}) ergeben nicht das Total ({expected}).', 'Plein temps et temps partiel ({actual}) ne correspondent pas au total ({expected}).'],
            'WORKTIME_BANDS.HINT' => ['Verifica il grado di occupazione (ETP) di ogni dipendente.', 'Check the activity rate (FTE) of every employee.', 'Prüfe den Beschäftigungsgrad (VZÄ) jeder Mitarbeitenden.', 'Vérifiez le taux d’occupation (EPT) de chaque employé.'],
            'VACANCY_NEGATIVE.OK' => ['I posti vacanti non sono negativi.', 'The job vacancies are not negative.', 'Die offenen Stellen sind nicht negativ.', 'Les postes vacants ne sont pas négatifs.'],
            'VACANCY_NEGATIVE.FAIL' => ['I posti vacanti ({actual}) sono negativi.', 'The job vacancies ({actual}) are negative.', 'Die offenen Stellen ({actual}) sind negativ.', 'Les postes vacants ({actual}) sont négatifs.'],
            'VACANCY_NEGATIVE.HINT' => ['Correggi il valore: i posti vacanti non possono essere negativi.', 'Correct the value: job vacancies cannot be negative.', 'Korrigiere den Wert: offene Stellen können nicht negativ sein.', 'Corrigez la valeur : les postes vacants ne peuvent pas être négatifs.'],
            'VACANCY_RATE.OK' => ['I posti vacanti non superano il 50 % degli occupati.', 'The vacancies do not exceed 50 % of the active headcount.', 'Die offenen Stellen übersteigen 50 % des Personalbestands nicht.', 'Les postes vacants ne dépassent pas 50 % de l’effectif.'],
            'VACANCY_RATE.FAIL' => ['I posti vacanti ({actual}) superano il 50 % degli occupati (soglia {expected}).', 'The vacancies ({actual}) exceed 50 % of the active headcount (threshold {expected}).', 'Die offenen Stellen ({actual}) übersteigen 50 % des Personalbestands (Schwelle {expected}).', 'Les postes vacants ({actual}) dépassent 50 % de l’effectif (seuil {expected}).'],
            'VACANCY_RATE.HINT' => ['Chiudi le offerte di lavoro già coperte o verifica il numero di occupati.', 'Close the job openings that are already filled or check the headcount.', 'Schliesse bereits besetzte Ausschreibungen oder prüfe den Personalbestand.', 'Clôturez les offres déjà pourvues ou vérifiez l’effectif.'],
            'VALUE_ADDED.OK' => ['Ricavi meno costi intermedi corrispondono al valore aggiunto ({expected}).', 'Revenues less intermediate costs equal the value added ({expected}).', 'Erträge abzüglich Vorleistungen entsprechen der Wertschöpfung ({expected}).', 'Les produits moins les consommations intermédiaires correspondent à la valeur ajoutée ({expected}).'],
            'VALUE_ADDED.FAIL' => ['Il valore aggiunto dichiarato ({actual}) non corrisponde a ricavi meno costi intermedi ({expected}).', 'The declared value added ({actual}) does not equal revenues less intermediate costs ({expected}).', 'Die gemeldete Wertschöpfung ({actual}) entspricht nicht den Erträgen abzüglich Vorleistungen ({expected}).', 'La valeur ajoutée déclarée ({actual}) ne correspond pas aux produits moins les consommations intermédiaires ({expected}).'],
            'VALUE_ADDED.HINT' => ['Annulla la rettifica manuale del valore aggiunto o allinea le sue componenti.', 'Remove the manual override of the value added or align its components.', 'Entferne die manuelle Korrektur der Wertschöpfung oder gleiche ihre Komponenten an.', 'Supprimez la correction manuelle de la valeur ajoutée ou alignez ses composantes.'],
            'FIXED_ASSETS_ROLLFORWARD.OK' => ['Il valore finale delle immobilizzazioni corrisponde a iniziale + acquisizioni − dismissioni − ammortamento ({expected}).', 'The closing fixed asset value equals opening + acquisitions − disposals − depreciation ({expected}).', 'Der Endbestand des Anlagevermögens entspricht Anfangsbestand + Zugänge − Abgänge − Abschreibung ({expected}).', 'La valeur de clôture des immobilisations correspond à ouverture + acquisitions − cessions − amortissement ({expected}).'],
            'FIXED_ASSETS_ROLLFORWARD.FAIL' => ['Il valore finale ({actual}) non corrisponde a iniziale + acquisizioni − dismissioni − ammortamento ({expected}).', 'The closing value ({actual}) does not equal opening + acquisitions − disposals − depreciation ({expected}).', 'Der Endbestand ({actual}) entspricht nicht Anfangsbestand + Zugänge − Abgänge − Abschreibung ({expected}).', 'La valeur de clôture ({actual}) ne correspond pas à ouverture + acquisitions − cessions − amortissement ({expected}).'],
            'FIXED_ASSETS_ROLLFORWARD.HINT' => ['Esegui e registra le quote di ammortamento del periodo oppure rettifica il valore con motivazione.', 'Run and post the depreciation of the period or override the value with a reason.', 'Führe die Abschreibungen des Zeitraums aus und buche sie oder korrigiere den Wert mit Begründung.', 'Exécutez et comptabilisez les amortissements de la période ou corrigez la valeur avec un motif.'],
            'QUALIFICATION_SPLIT.OK' => ['Le qualifiche corrispondono agli occupati medi ({expected}).', 'The qualifications add up to the average headcount ({expected}).', 'Die Qualifikationen ergeben den durchschnittlichen Personalbestand ({expected}).', 'Les qualifications correspondent à l’effectif moyen ({expected}).'],
            'QUALIFICATION_SPLIT.FAIL' => ['Le qualifiche ({actual}) non corrispondono agli occupati medi ({expected}).', 'The qualifications ({actual}) do not add up to the average headcount ({expected}).', 'Die Qualifikationen ({actual}) ergeben nicht den durchschnittlichen Personalbestand ({expected}).', 'Les qualifications ({actual}) ne correspondent pas à l’effectif moyen ({expected}).'],
            'QUALIFICATION_SPLIT.HINT' => ['Assegna un grado professionale a ogni dipendente oppure adatta la mappatura delle qualifiche.', 'Assign a job grade to every employee or adjust the qualification mapping.', 'Weise jeder Mitarbeitenden eine Funktionsstufe zu oder passe die Qualifikationszuordnung an.', 'Attribuez un grade à chaque employé ou adaptez la correspondance des qualifications.'],
            'WORKFORCE_FLOW.OK' => ['Le posizioni a fine trimestre corrispondono a inizio + assunzioni − cessazioni ({expected}).', 'The positions at quarter end equal start + hires − terminations ({expected}).', 'Die Stellen am Quartalsende entsprechen Beginn + Einstellungen − Austritte ({expected}).', 'Les postes en fin de trimestre correspondent à début + embauches − départs ({expected}).'],
            'WORKFORCE_FLOW.FAIL' => ['Le posizioni a fine trimestre ({expected}) non corrispondono a inizio + assunzioni − cessazioni ({actual}).', 'The positions at quarter end ({expected}) do not equal start + hires − terminations ({actual}).', 'Die Stellen am Quartalsende ({expected}) entsprechen nicht Beginn + Einstellungen − Austritte ({actual}).', 'Les postes en fin de trimestre ({expected}) ne correspondent pas à début + embauches − départs ({actual}).'],
            'WORKFORCE_FLOW.HINT' => ['Verifica le date di assunzione e di cessazione nell’anagrafica dei dipendenti.', 'Check the hire and termination dates in the employee master data.', 'Prüfe die Eintritts- und Austrittsdaten im Mitarbeiterstamm.', 'Vérifiez les dates d’embauche et de départ dans les données des employés.'],
            'GEO_SPLIT_TURNOVER.OK' => ['Mercato interno + area euro + extra UE corrispondono al fatturato totale ({expected}).', 'Domestic + euro area + extra-EU add up to the total turnover ({expected}).', 'Inland + Euroraum + Nicht-EU ergeben den Gesamtumsatz ({expected}).', 'Intérieur + zone euro + hors UE correspondent au chiffre d’affaires total ({expected}).'],
            'GEO_SPLIT_TURNOVER.FAIL' => ['La somma dei mercati ({actual}) non corrisponde al fatturato totale ({expected}).', 'The sum of the markets ({actual}) does not equal the total turnover ({expected}).', 'Die Summe der Märkte ({actual}) entspricht nicht dem Gesamtumsatz ({expected}).', 'La somme des marchés ({actual}) ne correspond pas au chiffre d’affaires total ({expected}).'],
            'GEO_SPLIT_TURNOVER.HINT' => ['Annulla la rettifica manuale del totale o allinea i singoli mercati.', 'Remove the manual override of the total or align the single markets.', 'Entferne die manuelle Korrektur des Totals oder gleiche die einzelnen Märkte an.', 'Supprimez la correction manuelle du total ou alignez les marchés.'],
            'GEO_SPLIT_ORDERS.OK' => ['Mercato interno + area euro + extra UE corrispondono agli ordinativi totali ({expected}).', 'Domestic + euro area + extra-EU add up to the total orders ({expected}).', 'Inland + Euroraum + Nicht-EU ergeben den Gesamtauftragseingang ({expected}).', 'Intérieur + zone euro + hors UE correspondent au total des commandes ({expected}).'],
            'GEO_SPLIT_ORDERS.FAIL' => ['La somma dei mercati ({actual}) non corrisponde agli ordinativi totali ({expected}).', 'The sum of the markets ({actual}) does not equal the total orders ({expected}).', 'Die Summe der Märkte ({actual}) entspricht nicht dem Gesamtauftragseingang ({expected}).', 'La somme des marchés ({actual}) ne correspond pas au total des commandes ({expected}).'],
            'GEO_SPLIT_ORDERS.HINT' => ['Annulla la rettifica manuale del totale o allinea i singoli mercati.', 'Remove the manual override of the total or align the single markets.', 'Entferne die manuelle Korrektur des Totals oder gleiche die einzelnen Märkte an.', 'Supprimez la correction manuelle du total ou alignez les marchés.'],
            'RETAIL_TOTAL.OK' => ['Alimentari, non alimentari ed e-commerce corrispondono al totale ({expected}).', 'Food, non-food and e-commerce add up to the total ({expected}).', 'Lebensmittel, Non-Food und E-Commerce ergeben das Total ({expected}).', 'Alimentaire, non alimentaire et e-commerce correspondent au total ({expected}).'],
            'RETAIL_TOTAL.FAIL' => ['La somma dei canali ({actual}) non corrisponde al totale ({expected}).', 'The sum of the channels ({actual}) does not equal the total ({expected}).', 'Die Summe der Kanäle ({actual}) entspricht nicht dem Total ({expected}).', 'La somme des canaux ({actual}) ne correspond pas au total ({expected}).'],
            'RETAIL_TOTAL.HINT' => ['Annulla la rettifica manuale del totale o allinea i singoli canali.', 'Remove the manual override of the total or align the single channels.', 'Entferne die manuelle Korrektur des Totals oder gleiche die einzelnen Kanäle an.', 'Supprimez la correction manuelle du total ou alignez les canaux.'],
            'OCCUPANCY_RATE.OK' => ['Il tasso di occupazione dei letti ({actual} %) è tra 0 e 100 %.', 'The bed occupancy rate ({actual} %) is between 0 and 100 %.', 'Die Bettenauslastung ({actual} %) liegt zwischen 0 und 100 %.', 'Le taux d’occupation des lits ({actual} %) est compris entre 0 et 100 %.'],
            'OCCUPANCY_RATE.FAIL' => ['Il tasso di occupazione dei letti ({actual} %) è fuori dall’intervallo 0–100 %.', 'The bed occupancy rate ({actual} %) is outside the 0–100 % range.', 'Die Bettenauslastung ({actual} %) liegt ausserhalb von 0–100 %.', 'Le taux d’occupation des lits ({actual} %) est hors de la plage 0–100 %.'],
            'OCCUPANCY_RATE.HINT' => ['Verifica le camere, i letti e le persone dei soggiorni nel periodo.', 'Check the rooms, beds and persons of the stays in the period.', 'Prüfe Zimmer, Betten und Personen der Aufenthalte im Zeitraum.', 'Vérifiez les chambres, les lits et les personnes des séjours de la période.'],
            'ARRIVALS_VS_OVERNIGHTS.OK' => ['I pernottamenti ({actual}) non sono inferiori agli arrivi ({expected}).', 'The overnight stays ({actual}) are not fewer than the arrivals ({expected}).', 'Die Logiernächte ({actual}) sind nicht tiefer als die Ankünfte ({expected}).', 'Les nuitées ({actual}) ne sont pas inférieures aux arrivées ({expected}).'],
            'ARRIVALS_VS_OVERNIGHTS.FAIL' => ['I pernottamenti ({actual}) sono inferiori agli arrivi ({expected}).', 'The overnight stays ({actual}) are fewer than the arrivals ({expected}).', 'Die Logiernächte ({actual}) sind tiefer als die Ankünfte ({expected}).', 'Les nuitées ({actual}) sont inférieures aux arrivées ({expected}).'],
            'ARRIVALS_VS_OVERNIGHTS.HINT' => ['Controlla le date di arrivo e partenza e lo stato dei soggiorni.', 'Check the arrival and departure dates and the status of the stays.', 'Prüfe An- und Abreisedaten und den Status der Aufenthalte.', 'Vérifiez les dates d’arrivée et de départ et le statut des séjours.'],
            'NEGATIVE_VALUES.OK' => ['Nessun valore negativo non ammesso.', 'No disallowed negative values.', 'Keine unzulässigen negativen Werte.', 'Aucune valeur négative non admise.'],
            'NEGATIVE_VALUES.FAIL' => ['{actual} campi hanno un valore negativo non ammesso.', '{actual} fields hold a disallowed negative value.', '{actual} Felder enthalten einen unzulässigen negativen Wert.', '{actual} champs contiennent une valeur négative non admise.'],
            'NEGATIVE_VALUES.HINT' => ['Controlla i segni delle regole di mappatura e le registrazioni di storno.', 'Check the signs of the mapping rules and the reversal entries.', 'Prüfe die Vorzeichen der Zuordnungsregeln und die Stornobuchungen.', 'Vérifiez les signes des règles de correspondance et les écritures d’extourne.'],
        ]);
    }
}
