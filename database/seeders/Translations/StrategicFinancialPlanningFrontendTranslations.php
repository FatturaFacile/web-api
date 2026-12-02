<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI and report strings of the strategic financial planning module (Mod 228): multi-year three statement plans, scenarios and CFO
 * drivers, liquidity stress tests, DSCR / PFN covenants and the statutory early warnings (Art. 2086 c.c., D.Lgs. 14/2019, Art. 716a,
 * 725, 725a, 725b CO). The web client reads them as dictionary keys; the API reads the same keys for the Excel and PDF exports (see
 * StrategicPlanningTexts), so every text is written once in the four locales.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and regulatory acronyms (SDI, PEC, AVS, LPP, QR-IBAN, P/IVA, CF, UID/IDI, DSCR, PFN, EBITDA, TFR, OIC, FER, CCII, CO) stay untranslated.
 */
final class StrategicFinancialPlanningFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(), self::plan(), self::drivers(), self::scenarios(), self::statements(), self::kpis(), self::charts(), self::actions(), self::messages(),
            StrategicFinancialPlanningAssessmentTranslations::definitions(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.STRATEGIC_FINANCIAL_PLANNING' => ['Pianificazione finanziaria', 'Financial planning', 'Finanzplanung', 'Planification financière'],
            'PAGE_TITLE.STRATEGIC_FINANCIAL_PLANNING' => ['Pianificazione finanziaria pluriennale e stress test di liquidità', 'Multi-year financial planning and liquidity stress test', 'Mehrjährige Finanzplanung und Liquiditäts-Stresstest', 'Planification financière pluriannuelle et test de résistance de la liquidité'],
            'sfp.title' => ['Pianificazione finanziaria strategica', 'Strategic financial planning', 'Strategische Finanzplanung', 'Planification financière stratégique'],
            'sfp.subtitle' => ['Conto economico, stato patrimoniale e rendiconto finanziario integrati, scenari CFO e monitoraggio DSCR.', 'Integrated income statement, balance sheet and cash flow, CFO scenarios and DSCR monitoring.', 'Integrierte Erfolgsrechnung, Bilanz und Geldflussrechnung, CFO-Szenarien und DSCR-Überwachung.', 'Compte de résultat, bilan et tableau de flux intégrés, scénarios CFO et suivi du DSCR.'],
            'sfp.tab.workbench' => ['Scenari e driver', 'Scenarios and drivers', 'Szenarien und Treiber', 'Scénarios et drivers'],
            'sfp.tab.statements' => ['Prospetti', 'Statements', 'Abschlüsse', 'États financiers'],
            'sfp.tab.governance' => ['Governance e covenant', 'Governance and covenants', 'Governance und Covenants', 'Gouvernance et covenants'],
            'sfp.tab.charts' => ['Grafici', 'Charts', 'Grafiken', 'Graphiques'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function plan(): array
    {
        $opening = [
            'cash' => ['Cassa e banche', 'Cash and bank balances', 'Flüssige Mittel', 'Liquidités'],
            'receivables' => ['Crediti commerciali e altri crediti', 'Trade and other receivables', 'Forderungen aus Lieferungen und Leistungen und übrige Forderungen', 'Créances clients et autres créances'],
            'inventory' => ['Rimanenze', 'Inventory', 'Vorräte', 'Stocks'],
            'vat_credit' => ['Credito IVA / MWST', 'VAT / MWST credit', 'MWST-Guthaben', 'Crédit de TVA'],
            'fixed_assets_net' => ['Immobilizzazioni nette', 'Net fixed assets', 'Netto-Anlagevermögen', 'Immobilisations nettes'],
            'overdraft' => ['Scoperto e linee revolving', 'Overdraft and revolving lines', 'Kontokorrent und Revolving-Kredite', 'Découvert et lignes revolving'],
            'payables' => ['Debiti commerciali e altri debiti', 'Trade and other payables', 'Verbindlichkeiten aus Lieferungen und Leistungen und übrige', 'Dettes fournisseurs et autres dettes'],
            'vat_payable' => ['Debito IVA / MWST', 'VAT / MWST payable', 'MWST-Schuld', 'Dette de TVA'],
            'tax_payable' => ['Debiti tributari', 'Tax liabilities', 'Steuerverbindlichkeiten', 'Dettes fiscales'],
            'provision' => ['Fondo TFR / previdenza', 'TFR / pension provision', 'TFR- / Vorsorgerückstellung', 'Provision TFR / prévoyance'],
            'term_debt' => ['Debiti finanziari a medio-lungo termine', 'Long-term financial debt', 'Langfristige Finanzverbindlichkeiten', 'Dettes financières à long terme'],
            'share_capital' => ['Capitale sociale', 'Share capital', 'Aktien- bzw. Stammkapital', 'Capital social'],
            'legal_reserves' => ['Riserve legali', 'Legal reserves', 'Gesetzliche Reserven', 'Réserves légales'],
            'retained_earnings' => ['Utili portati a nuovo e altre riserve', 'Retained earnings and other reserves', 'Gewinnvortrag und übrige Reserven', 'Bénéfices reportés et autres réserves'],
            'current_result' => ['Risultato dell’esercizio in corso', 'Result of the current year', 'Ergebnis des laufenden Geschäftsjahres', 'Résultat de l’exercice en cours'],
            'ltm_revenue' => ['Ricavi ultimi 12 mesi', 'Revenue, last 12 months', 'Umsatz der letzten 12 Monate', 'Chiffre d’affaires des 12 derniers mois'],
            'ltm_cogs' => ['Costo del venduto ultimi 12 mesi', 'Cost of sales, last 12 months', 'Warenaufwand der letzten 12 Monate', 'Coût des ventes des 12 derniers mois'],
            'ltm_personnel' => ['Costo del personale ultimi 12 mesi', 'Personnel cost, last 12 months', 'Personalaufwand der letzten 12 Monate', 'Charges de personnel des 12 derniers mois'],
            'ltm_opex' => ['Altri costi operativi ultimi 12 mesi', 'Other operating costs, last 12 months', 'Übriger Betriebsaufwand der letzten 12 Monate', 'Autres charges d’exploitation des 12 derniers mois'],
            'overdue_fiscal_social_debt' => ['Debiti fiscali e previdenziali scaduti', 'Overdue tax and social security debt', 'Überfällige Steuer- und Sozialversicherungsschulden', 'Dettes fiscales et sociales échues'],
            'credit_line_limit' => ['Fido bancario concesso', 'Granted bank credit line', 'Gewährte Kreditlimite', 'Limite de crédit accordée'],
            'legal_minimum_capital' => ['Capitale minimo legale', 'Legal minimum capital', 'Gesetzliches Mindestkapital', 'Capital minimum légal'],
            'nol_opening' => ['Perdite fiscali pregresse', 'Tax loss carry-forward', 'Steuerlicher Verlustvortrag', 'Pertes fiscales reportées'],
        ];

        $out = [
            'sfp.plan.title' => ['Piani finanziari', 'Financial plans', 'Finanzpläne', 'Plans financiers'],
            'sfp.plan.new' => ['Nuovo piano', 'New plan', 'Neuer Plan', 'Nouveau plan'],
            'sfp.plan.select' => ['Seleziona un piano', 'Select a plan', 'Plan auswählen', 'Sélectionner un plan'],
            'sfp.plan.empty' => ['Nessun piano: creane uno per iniziare.', 'No plan yet: create one to get started.', 'Noch kein Plan: erstellen Sie einen, um zu beginnen.', 'Aucun plan : créez-en un pour commencer.'],
            'sfp.plan.name' => ['Nome del piano', 'Plan name', 'Planname', 'Nom du plan'],
            'sfp.plan.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'sfp.plan.jurisdiction' => ['Regime contabile e normativo', 'Accounting and statutory regime', 'Rechnungslegung und Rechtsordnung', 'Référentiel comptable et légal'],
            'sfp.plan.jurisdiction_auto' => ['Rilevato dal profilo fiscale della società', 'Detected from the company fiscal profile', 'Aus dem Steuerprofil der Gesellschaft erkannt', 'Détecté à partir du profil fiscal de la société'],
            'sfp.plan.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'sfp.plan.fx_rate' => ['Cambio base CHF/EUR', 'Base CHF/EUR rate', 'Basiskurs CHF/EUR', 'Taux de base CHF/EUR'],
            'sfp.plan.horizon' => ['Orizzonte (mesi)', 'Horizon (months)', 'Horizont (Monate)', 'Horizon (mois)'],
            'sfp.plan.horizon_36' => ['36 mesi', '36 months', '36 Monate', '36 mois'],
            'sfp.plan.horizon_60' => ['60 mesi', '60 months', '60 Monate', '60 mois'],
            'sfp.plan.start_month' => ['Primo mese di piano', 'First plan month', 'Erster Planmonat', 'Premier mois du plan'],
            'sfp.plan.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'sfp.plan.opening' => ['Situazione patrimoniale di partenza', 'Opening balance sheet', 'Eröffnungsbilanz', 'Bilan d’ouverture'],
            'sfp.plan.opening_source' => ['Origine dei saldi', 'Source of the balances', 'Herkunft der Salden', 'Origine des soldes'],
            'sfp.plan.opening_as_of' => ['Saldi alla data', 'Balances as of', 'Salden per', 'Soldes au'],
            'sfp.plan.opening_hint' => ['Il patrimonio netto viene riallineato in modo che lo stato patrimoniale di partenza quadri al centesimo.', 'Equity is rebalanced so that the opening balance sheet balances to the cent.', 'Das Eigenkapital wird so angepasst, dass die Eröffnungsbilanz auf den Rappen bzw. Cent aufgeht.', 'Les fonds propres sont réajustés pour que le bilan d’ouverture soit équilibré au centime.'],
            'sfp.plan.wizard_step_basics' => ['Dati del piano', 'Plan details', 'Plandaten', 'Données du plan'],
            'sfp.plan.wizard_step_opening' => ['Saldi di partenza', 'Opening balances', 'Eröffnungssalden', 'Soldes d’ouverture'],
            'sfp.plan.wizard_step_review' => ['Conferma', 'Review', 'Überprüfung', 'Confirmation'],
            'sfp.opening_source.ledger' => ['Importa dalla contabilità (consuntivo)', 'Import from the accounting ledger (actuals)', 'Aus der Buchhaltung importieren (Ist-Werte)', 'Importer de la comptabilité (réalisé)'],
            'sfp.opening_source.manual' => ['Inserimento guidato manuale', 'Guided manual entry', 'Geführte manuelle Eingabe', 'Saisie manuelle guidée'],
            'sfp.jurisdiction.IT_OIC' => ['Italia — OIC 10 / Art. 2086 c.c.', 'Italy — OIC 10 / Art. 2086 c.c.', 'Italien — OIC 10 / Art. 2086 c.c.', 'Italie — OIC 10 / Art. 2086 c.c.'],
            'sfp.jurisdiction.CH_FER' => ['Svizzera — Swiss GAAP FER 4 / Art. 716a e 725 CO', 'Switzerland — Swiss GAAP FER 4 / Art. 716a and 725 CO', 'Schweiz — Swiss GAAP FER 4 / Art. 716a und 725 OR', 'Suisse — Swiss GAAP RPC 4 / Art. 716a et 725 CO'],
            'sfp.status.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'sfp.status.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'sfp.status.archived' => ['Archiviato', 'Archived', 'Archiviert', 'Archivé'],
        ];

        foreach ($opening as $key => $tuple) {
            $out["sfp.opening_field.{$key}"] = $tuple;
        }

        return $out;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function drivers(): array
    {
        $groups = [
            'revenue' => ['Ricavi', 'Revenue', 'Umsatz', 'Chiffre d’affaires'],
            'costs' => ['Costi di produzione e operativi', 'COGS and operating costs', 'Herstellungs- und Betriebskosten', 'Coûts de production et d’exploitation'],
            'hr' => ['Personale', 'Headcount and payroll', 'Personal', 'Personnel'],
            'working_capital' => ['Capitale circolante e IVA / MWST', 'Working capital and VAT / MWST', 'Nettoumlaufvermögen und MWST', 'Fonds de roulement et TVA'],
            'tax' => ['Imposte dirette', 'Direct taxes', 'Direkte Steuern', 'Impôts directs'],
            'macro' => ['Tassi e cambi', 'Rates and FX', 'Zinsen und Wechselkurse', 'Taux et change'],
            'liquidity' => ['Liquidità e fidi', 'Liquidity and credit lines', 'Liquidität und Kreditlimiten', 'Liquidité et lignes de crédit'],
            'capital' => ['Capitale e immobilizzazioni esistenti', 'Capital and existing assets', 'Kapital und bestehendes Anlagevermögen', 'Capital et immobilisations existantes'],
        ];

        $drivers = [
            'base_monthly_revenue' => ['Ricavi mensili di partenza', 'Starting monthly revenue', 'Monatlicher Ausgangsumsatz', 'Chiffre d’affaires mensuel de départ'],
            'volume_growth_pct' => ['Crescita dei volumi (% annua)', 'Volume growth (% p.a.)', 'Mengenwachstum (% p.a.)', 'Croissance des volumes (% par an)'],
            'price_index_pct' => ['Indicizzazione dei prezzi (% annua)', 'Price indexation (% p.a.)', 'Preisindexierung (% p.a.)', 'Indexation des prix (% par an)'],
            'gross_margin_pct' => ['Margine lordo di partenza (%)', 'Starting gross margin (%)', 'Ausgangs-Bruttomarge (%)', 'Marge brute de départ (%)'],
            'cogs_inflation_pct' => ['Inflazione materie prime ed energia (% annua)', 'Raw material and energy inflation (% p.a.)', 'Inflation Rohstoffe und Energie (% p.a.)', 'Inflation matières premières et énergie (% par an)'],
            'opex_monthly' => ['Costi operativi fissi mensili', 'Fixed monthly operating expenses', 'Fixe monatliche Betriebskosten', 'Charges d’exploitation fixes mensuelles'],
            'opex_inflation_pct' => ['Inflazione dei costi fissi (% annua)', 'Fixed cost inflation (% p.a.)', 'Inflation der Fixkosten (% p.a.)', 'Inflation des charges fixes (% par an)'],
            'base_monthly_personnel_cost' => ['Costo mensile del personale attuale', 'Current monthly personnel cost', 'Aktuelle monatliche Personalkosten', 'Coût mensuel du personnel actuel'],
            'salary_inflation_pct' => ['Adeguamento retributivo (% annuo)', 'Salary indexation (% p.a.)', 'Lohnanpassung (% p.a.)', 'Indexation des salaires (% par an)'],
            'employer_social_pct' => ['Oneri sociali del datore (% del lordo)', 'Employer social charges (% of gross)', 'Arbeitgeber-Sozialabgaben (% vom Brutto)', 'Charges sociales employeur (% du brut)'],
            'pension_lpp_pct' => ['Previdenza LPP / BVG del datore (% del lordo)', 'Employer LPP / BVG pension (% of gross)', 'Arbeitgeberbeitrag BVG (% vom Brutto)', 'Cotisation LPP employeur (% du brut)'],
            'tfr_rate_pct' => ['Accantonamento TFR (% del lordo)', 'TFR accrual (% of gross)', 'TFR-Zuweisung (% vom Brutto)', 'Dotation TFR (% du brut)'],
            'tfr_revaluation_pct' => ['Rivalutazione del TFR (% annua)', 'TFR revaluation (% p.a.)', 'TFR-Aufwertung (% p.a.)', 'Réévaluation du TFR (% par an)'],
            'dso' => ['Giorni medi di incasso (DSO)', 'Days sales outstanding (DSO)', 'Debitorenlaufzeit (DSO)', 'Délai moyen d’encaissement (DSO)'],
            'dpo' => ['Giorni medi di pagamento (DPO)', 'Days payable outstanding (DPO)', 'Kreditorenlaufzeit (DPO)', 'Délai moyen de paiement (DPO)'],
            'dio' => ['Giorni di giacenza (DIO)', 'Days inventory outstanding (DIO)', 'Lagerdauer (DIO)', 'Durée de stockage (DIO)'],
            'vat_rate_pct' => ['Aliquota media IVA / MWST (%)', 'Average VAT / MWST rate (%)', 'Durchschnittlicher MWST-Satz (%)', 'Taux moyen de TVA (%)'],
            'vat_deductible_pct' => ['Quota di IVA / MWST detraibile sugli acquisti (%)', 'Deductible share of input VAT (%)', 'Abziehbarer Anteil der Vorsteuer (%)', 'Part de TVA déductible sur les achats (%)'],
            'vat_quarterly' => ['Liquidazione IVA / MWST trimestrale (1 = sì)', 'Quarterly VAT / MWST settlement (1 = yes)', 'Vierteljährliche MWST-Abrechnung (1 = ja)', 'Décompte TVA trimestriel (1 = oui)'],
            'ires_pct' => ['Aliquota IRES (%)', 'IRES rate (%)', 'IRES-Satz (%)', 'Taux IRES (%)'],
            'irap_pct' => ['Aliquota IRAP (%)', 'IRAP rate (%)', 'IRAP-Satz (%)', 'Taux IRAP (%)'],
            'ch_tax_pct' => ['Aliquota effettiva imposte dirette CH (federale + cantonale/comunale, %)', 'Effective Swiss direct tax rate (federal + cantonal/communal, %)', 'Effektiver Steuersatz CH (Bund + Kanton/Gemeinde, %)', 'Taux d’imposition effectif CH (Confédération + canton/commune, %)'],
            'nol_limit_pct' => ['Limite di utilizzo delle perdite pregresse (% dell’utile)', 'Loss carry-forward usage limit (% of profit)', 'Nutzungsgrenze des Verlustvortrags (% des Gewinns)', 'Limite d’utilisation des pertes reportées (% du bénéfice)'],
            'euribor_pct' => ['Euribor (%)', 'Euribor (%)', 'Euribor (%)', 'Euribor (%)'],
            'saron_pct' => ['SARON (%)', 'SARON (%)', 'SARON (%)', 'SARON (%)'],
            'interest_shock_bps' => ['Shock sui tassi SARON / Euribor (bps)', 'SARON / Euribor rate shock (bps)', 'Zinsschock SARON / Euribor (Bp.)', 'Choc de taux SARON / Euribor (pb)'],
            'overdraft_spread_bps' => ['Spread su scoperto e revolving (bps)', 'Overdraft and revolver spread (bps)', 'Marge auf Kontokorrent und Revolver (Bp.)', 'Marge sur découvert et revolving (pb)'],
            'deposit_rate_pct' => ['Tasso sui depositi (%)', 'Deposit rate (%)', 'Guthabenzins (%)', 'Taux de dépôt (%)'],
            'fx_delta_pct' => ['Variazione del cambio CHF/EUR (%)', 'CHF/EUR exchange rate change (%)', 'Veränderung des Wechselkurses CHF/EUR (%)', 'Variation du taux de change CHF/EUR (%)'],
            'foreign_revenue_share_pct' => ['Quota dei ricavi in valuta estera (%)', 'Foreign currency share of revenue (%)', 'Fremdwährungsanteil am Umsatz (%)', 'Part du chiffre d’affaires en devise étrangère (%)'],
            'foreign_cost_share_pct' => ['Quota dei costi in valuta estera (%)', 'Foreign currency share of costs (%)', 'Fremdwährungsanteil an den Kosten (%)', 'Part des charges en devise étrangère (%)'],
            'overdraft_limit' => ['Fido bancario disponibile', 'Available bank credit line', 'Verfügbare Kreditlimite', 'Limite de crédit bancaire disponible'],
            'min_cash_buffer' => ['Cassa minima di sicurezza', 'Minimum cash buffer', 'Minimale Liquiditätsreserve', 'Réserve de trésorerie minimale'],
            'dividend_payout_pct' => ['Distribuzione di dividendi (% dell’utile)', 'Dividend payout (% of profit)', 'Dividendenausschüttung (% des Gewinns)', 'Distribution de dividendes (% du bénéfice)'],
            'existing_debt_remaining_months' => ['Durata residua del debito esistente (mesi)', 'Remaining term of the existing debt (months)', 'Restlaufzeit der bestehenden Schulden (Monate)', 'Durée résiduelle de la dette existante (mois)'],
            'existing_debt_rate_pct' => ['Tasso del debito esistente (%)', 'Rate of the existing debt (%)', 'Zinssatz der bestehenden Schulden (%)', 'Taux de la dette existante (%)'],
            'existing_ppe_remaining_months' => ['Vita residua delle immobilizzazioni esistenti (mesi)', 'Remaining life of existing fixed assets (months)', 'Restnutzungsdauer des bestehenden Anlagevermögens (Monate)', 'Durée de vie résiduelle des immobilisations existantes (mois)'],
        ];

        $hints = [
            'volume_growth_pct' => ['Variazione annua dei volumi venduti; si compone mese per mese.', 'Yearly change of the volumes sold, compounded month by month.', 'Jährliche Veränderung der verkauften Mengen, monatlich aufgezinst.', 'Variation annuelle des volumes vendus, composée mois par mois.'],
            'price_index_pct' => ['Adeguamento annuo dei prezzi di listino.', 'Yearly adjustment of list prices.', 'Jährliche Anpassung der Listenpreise.', 'Ajustement annuel des prix catalogue.'],
            'cogs_inflation_pct' => ['Aumento del costo unitario di materie prime ed energia non trasferito sui prezzi.', 'Increase of the unit cost of raw materials and energy not passed on to prices.', 'Anstieg der Stückkosten für Rohstoffe und Energie, der nicht auf die Preise überwälzt wird.', 'Hausse du coût unitaire des matières premières et de l’énergie non répercutée sur les prix.'],
            'dso' => ['Giorni che passano dalla fattura (IVA inclusa) all’incasso.', 'Days from the invoice (VAT included) to the cash receipt.', 'Tage von der Rechnung (inkl. MWST) bis zum Zahlungseingang.', 'Jours entre la facture (TVA incluse) et l’encaissement.'],
            'dpo' => ['Giorni che passano dalla fattura del fornitore al pagamento.', 'Days from the supplier invoice to the payment.', 'Tage von der Lieferantenrechnung bis zur Zahlung.', 'Jours entre la facture du fournisseur et le paiement.'],
            'dio' => ['Giorni di costo del venduto coperti dalle rimanenze.', 'Days of cost of sales covered by the inventory.', 'Tage des Warenaufwands, die der Lagerbestand deckt.', 'Jours de coût des ventes couverts par les stocks.'],
            'interest_shock_bps' => ['Spostamento parallelo del tasso di riferimento su scoperto e finanziamenti variabili.', 'Parallel shift of the benchmark rate on the overdraft and the floating rate facilities.', 'Parallelverschiebung des Referenzzinssatzes auf Kontokorrent und variable Kredite.', 'Déplacement parallèle du taux de référence sur le découvert et les financements variables.'],
            'fx_delta_pct' => ['Variazione della valuta estera rispetto a quella funzionale, introdotta in 12 mesi.', 'Change of the foreign currency against the functional currency, phased in over 12 months.', 'Veränderung der Fremdwährung gegenüber der Funktionalwährung, über 12 Monate eingeführt.', 'Variation de la devise étrangère par rapport à la devise fonctionnelle, étalée sur 12 mois.'],
            'tfr_rate_pct' => ['Quota di retribuzione lorda accantonata ogni mese (circa 6,91%).', 'Share of gross pay set aside every month (about 6.91%).', 'Jeden Monat zurückgestellter Anteil des Bruttolohns (ca. 6,91 %).', 'Part du salaire brut provisionnée chaque mois (environ 6,91 %).'],
            'pension_lpp_pct' => ['Contributo del datore di lavoro alla cassa pensione (LPP / BVG), pagato per cassa.', 'Employer contribution to the pension fund (LPP / BVG), paid in cash.', 'Arbeitgeberbeitrag an die Pensionskasse (BVG), bar bezahlt.', 'Cotisation de l’employeur à la caisse de pension (LPP), payée en espèces.'],
            'min_cash_buffer' => ['Soglia sotto la quale la liquidità disponibile diventa un’allerta.', 'Level under which the available liquidity becomes a warning.', 'Schwelle, unter der die verfügbare Liquidität zur Warnung wird.', 'Seuil sous lequel la liquidité disponible devient une alerte.'],
        ];

        $units = [
            'amount' => ['importo', 'amount', 'Betrag', 'montant'],
            'pct' => ['%', '%', '%', '%'],
            'days' => ['giorni', 'days', 'Tage', 'jours'],
            'months' => ['mesi', 'months', 'Monate', 'mois'],
            'bps' => ['bps', 'bps', 'Bp.', 'pb'],
            'flag' => ['sì/no', 'yes/no', 'ja/nein', 'oui/non'],
        ];

        $out = [
            'sfp.drivers.title' => ['Driver del CFO', 'CFO drivers', 'CFO-Treiber', 'Drivers du CFO'],
            'sfp.drivers.with_sensitivity' => ['Calcola la sensitività dei driver', 'Compute driver sensitivity', 'Treiber-Sensitivität berechnen', 'Calculer la sensibilité des drivers'],
            'sfp.drivers.override' => ['Variazione per periodo', 'Period override', 'Abweichung je Periode', 'Surcharge par période'],
            'sfp.drivers.override_from' => ['Dal mese', 'From month', 'Ab Monat', 'À partir du mois'],
            'sfp.drivers.override_to' => ['Al mese', 'To month', 'Bis Monat', 'Jusqu’au mois'],
            'sfp.drivers.revenue_mix' => ['Mix di ricavi per categoria', 'Revenue mix by category', 'Umsatzmix je Kategorie', 'Mix de chiffre d’affaires par catégorie'],
            'sfp.drivers.mix_category' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'sfp.drivers.mix_share' => ['Quota (%)', 'Share (%)', 'Anteil (%)', 'Part (%)'],
            'sfp.drivers.mix_volume_delta' => ['Scostamento volumi (pp)', 'Volume growth gap (pp)', 'Abweichung Mengenwachstum (PP)', 'Écart de croissance des volumes (pp)'],
            'sfp.drivers.mix_price_delta' => ['Scostamento prezzi (pp)', 'Price index gap (pp)', 'Abweichung Preisindex (PP)', 'Écart d’indexation des prix (pp)'],
            'sfp.hr.title' => ['Piano del personale', 'Headcount plan', 'Personalplan', 'Plan des effectifs'],
            'sfp.hr.role' => ['Ruolo', 'Role', 'Funktion', 'Fonction'],
            'sfp.hr.headcount' => ['Teste (negative = uscite)', 'Heads (negative = exits)', 'Köpfe (negativ = Austritte)', 'Effectif (négatif = sorties)'],
            'sfp.hr.gross_salary' => ['RAL lorda annua per testa', 'Gross annual salary per head', 'Jahresbruttolohn pro Kopf', 'Salaire brut annuel par tête'],
            'sfp.hr.start_month' => ['Mese di inizio', 'Start month', 'Startmonat', 'Mois de début'],
            'sfp.hr.end_month' => ['Mese di fine', 'End month', 'Endmonat', 'Mois de fin'],
            'sfp.capex.title' => ['Piano investimenti e ammortamenti', 'Capex and depreciation plan', 'Investitions- und Abschreibungsplan', 'Plan d’investissements et d’amortissements'],
            'sfp.capex.category' => ['Categoria del cespite', 'Asset category', 'Anlagekategorie', 'Catégorie d’immobilisation'],
            'sfp.capex.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'sfp.capex.month' => ['Mese di acquisto', 'Purchase month', 'Anschaffungsmonat', 'Mois d’acquisition'],
            'sfp.capex.life' => ['Vita utile (mesi)', 'Useful life (months)', 'Nutzungsdauer (Monate)', 'Durée d’utilité (mois)'],
            'sfp.capex.dep_start' => ['Inizio ammortamento (mese)', 'Depreciation start (month)', 'Abschreibungsbeginn (Monat)', 'Début de l’amortissement (mois)'],
            'sfp.debt.title' => ['Piano finanziamenti e leasing', 'Debt and leasing schedule', 'Finanzierungs- und Leasingplan', 'Plan de financement et de leasing'],
            'sfp.debt.name' => ['Finanziamento', 'Facility', 'Finanzierung', 'Financement'],
            'sfp.debt.principal' => ['Capitale', 'Principal', 'Kapital', 'Capital'],
            'sfp.debt.start_month' => ['Mese di erogazione', 'Drawdown month', 'Auszahlungsmonat', 'Mois de versement'],
            'sfp.debt.duration' => ['Durata (mesi)', 'Duration (months)', 'Laufzeit (Monate)', 'Durée (mois)'],
            'sfp.debt.amortization' => ['Ammortamento', 'Amortization', 'Amortisation', 'Amortissement'],
            'sfp.debt.benchmark' => ['Parametro', 'Benchmark', 'Referenzzinssatz', 'Taux de référence'],
            'sfp.debt.fixed_rate' => ['Tasso fisso (%)', 'Fixed rate (%)', 'Fester Zinssatz (%)', 'Taux fixe (%)'],
            'sfp.debt.spread' => ['Spread (bps)', 'Spread (bps)', 'Marge (Bp.)', 'Marge (pb)'],
            'sfp.amortization.french' => ['Francese (rata costante)', 'French (constant instalment)', 'Französisch (konstante Rate)', 'Français (mensualité constante)'],
            'sfp.amortization.italian' => ['Italiano (quota capitale costante)', 'Italian (constant principal)', 'Italienisch (konstante Tilgung)', 'Italien (amortissement constant)'],
            'sfp.amortization.bullet' => ['Bullet (a scadenza)', 'Bullet (at maturity)', 'Bullet (am Ende der Laufzeit)', 'In fine (à l’échéance)'],
            'sfp.benchmark.fixed' => ['Tasso fisso', 'Fixed rate', 'Fester Zinssatz', 'Taux fixe'],
            'sfp.benchmark.euribor' => ['Euribor + spread', 'Euribor + spread', 'Euribor + Marge', 'Euribor + marge'],
            'sfp.benchmark.saron' => ['SARON + spread', 'SARON + spread', 'SARON + Marge', 'SARON + marge'],
            'sfp.covenant.title' => ['Covenant bancari', 'Bank covenants', 'Bank-Covenants', 'Covenants bancaires'],
            'sfp.covenant.comparator' => ['Verso', 'Direction', 'Richtung', 'Sens'],
            'sfp.covenant.threshold' => ['Soglia', 'Threshold', 'Schwellenwert', 'Seuil'],
            'sfp.covenant.margin' => ['Margine di preallarme', 'Early warning margin', 'Vorwarnmarge', 'Marge de préalerte'],
            'sfp.covenant.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'sfp.comparator.min' => ['Minimo (non scendere sotto)', 'Minimum (stay above)', 'Minimum (nicht unterschreiten)', 'Minimum (ne pas descendre sous)'],
            'sfp.comparator.max' => ['Massimo (non superare)', 'Maximum (stay below)', 'Maximum (nicht überschreiten)', 'Maximum (ne pas dépasser)'],
        ];

        foreach ($groups as $key => $tuple) {
            $out["sfp.driver_group.{$key}"] = $tuple;
        }

        foreach ($drivers as $key => $tuple) {
            $out["sfp.driver.{$key}"] = $tuple;
        }

        foreach ($hints as $key => $tuple) {
            $out["sfp.driver_hint.{$key}"] = $tuple;
        }

        foreach ($units as $key => $tuple) {
            $out["sfp.driver_unit.{$key}"] = $tuple;
        }

        return $out;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function scenarios(): array
    {
        return [
            'sfp.scenario.base' => ['Scenario base', 'Base case', 'Basisszenario', 'Scénario de base'],
            'sfp.scenario.optimistic' => ['Scenario ottimistico', 'Optimistic', 'Optimistisches Szenario', 'Scénario optimiste'],
            'sfp.scenario.stress' => ['Worst case / stress test', 'Worst case / stress test', 'Worst Case / Stresstest', 'Pire scénario / test de résistance'],
            'sfp.scenario.custom' => ['Scenario personalizzato', 'Custom scenario', 'Benutzerdefiniertes Szenario', 'Scénario personnalisé'],
            'sfp.scenario.new' => ['Nuovo scenario', 'New scenario', 'Neues Szenario', 'Nouveau scénario'],
            'sfp.scenario.name' => ['Nome dello scenario', 'Scenario name', 'Szenarioname', 'Nom du scénario'],
            'sfp.scenario.clone_from' => ['Parti da', 'Start from', 'Ausgehen von', 'Partir de'],
            'sfp.scenario.compare_all' => ['Confronta tutti', 'Compare all', 'Alle vergleichen', 'Tout comparer'],
            'sfp.scenario.desc.base' => ['Prosecuzione del run rate degli ultimi 12 mesi con le ipotesi del piano.', 'Continuation of the last 12 months run rate with the plan assumptions.', 'Fortführung des Run-Rates der letzten 12 Monate mit den Planannahmen.', 'Poursuite du rythme des 12 derniers mois avec les hypothèses du plan.'],
            'sfp.scenario.desc.optimistic' => ['Più volumi e prezzi, incassi più rapidi e tassi più bassi.', 'More volume and price, faster collections and lower rates.', 'Mehr Menge und Preis, schnellere Zahlungseingänge und tiefere Zinsen.', 'Plus de volumes et de prix, encaissements plus rapides et taux plus bas.'],
            'sfp.scenario.desc.stress' => ['Calo dei volumi, costi in rialzo, incassi lenti, tassi e cambi sfavorevoli.', 'Volume drop, rising costs, slow collections, adverse rates and FX.', 'Mengenrückgang, steigende Kosten, langsame Zahlungseingänge, ungünstige Zinsen und Wechselkurse.', 'Baisse des volumes, coûts en hausse, encaissements lents, taux et change défavorables.'],
            'sfp.scenario.balanced' => ['Stato patrimoniale in pareggio', 'Balance sheet balanced', 'Bilanz ausgeglichen', 'Bilan équilibré'],
            'sfp.scenario.unbalanced' => ['Stato patrimoniale non quadra', 'Balance sheet does not balance', 'Bilanz geht nicht auf', 'Bilan non équilibré'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function statements(): array
    {
        $income = [
            'revenue' => ['Ricavi', 'Revenue', 'Umsatz', 'Chiffre d’affaires'],
            'cogs' => ['Costo del venduto', 'Cost of goods sold', 'Warenaufwand', 'Coût des marchandises vendues'],
            'gross_margin' => ['Margine lordo', 'Gross margin', 'Bruttomarge', 'Marge brute'],
            'personnel' => ['Costi del personale', 'Personnel costs', 'Personalaufwand', 'Charges de personnel'],
            'personnel_gross' => ['Retribuzioni lorde', 'Gross salaries', 'Bruttolöhne', 'Salaires bruts'],
            'personnel_charges' => ['Oneri sociali (INPS / AVS-AI-IPG-AD)', 'Employer social charges (INPS / AHV-IV-EO-ALV)', 'Sozialabgaben (INPS / AHV-IV-EO-ALV)', 'Charges sociales (INPS / AVS-AI-APG-AC)'],
            'personnel_pension' => ['Previdenza LPP / BVG', 'LPP / BVG pension', 'Berufliche Vorsorge BVG', 'Prévoyance professionnelle LPP'],
            'personnel_tfr' => ['Accantonamento e rivalutazione TFR', 'TFR accrual and revaluation', 'TFR-Zuweisung und Aufwertung', 'Dotation et réévaluation TFR'],
            'opex' => ['Altri costi operativi', 'Other operating expenses', 'Übriger Betriebsaufwand', 'Autres charges d’exploitation'],
            'ebitda' => ['EBITDA', 'EBITDA', 'EBITDA', 'EBITDA'],
            'depreciation' => ['Ammortamenti', 'Depreciation and amortization', 'Abschreibungen', 'Amortissements'],
            'ebit' => ['EBIT', 'EBIT', 'EBIT', 'EBIT'],
            'interest_expense' => ['Oneri finanziari', 'Interest expense', 'Finanzaufwand', 'Charges financières'],
            'interest_income' => ['Proventi finanziari', 'Interest income', 'Finanzertrag', 'Produits financiers'],
            'fx_result' => ['Utili e perdite su cambi', 'FX gains and losses', 'Fremdwährungsgewinne und -verluste', 'Gains et pertes de change'],
            'ebt' => ['Risultato ante imposte', 'Earnings before tax', 'Ergebnis vor Steuern', 'Résultat avant impôts'],
            'taxes' => ['Imposte dirette (IRES + IRAP / imposte CH)', 'Direct taxes (IRES + IRAP / Swiss taxes)', 'Direkte Steuern (IRES + IRAP / CH-Steuern)', 'Impôts directs (IRES + IRAP / impôts CH)'],
            'net_income' => ['Utile (perdita) del periodo', 'Net income', 'Periodenergebnis', 'Résultat net'],
        ];

        $balance = [
            'cash' => ['Cassa e banche', 'Cash and bank balances', 'Flüssige Mittel', 'Liquidités'],
            'receivables' => ['Crediti commerciali', 'Trade receivables', 'Forderungen aus Lieferungen und Leistungen', 'Créances clients'],
            'inventory' => ['Rimanenze', 'Inventory', 'Vorräte', 'Stocks'],
            'vat_credit' => ['Credito IVA / MWST', 'VAT / MWST credit', 'MWST-Guthaben', 'Crédit de TVA'],
            'fixed_assets_net' => ['Immobilizzazioni nette', 'Net fixed assets', 'Netto-Anlagevermögen', 'Immobilisations nettes'],
            'total_assets' => ['Totale attivo', 'Total assets', 'Total Aktiven', 'Total de l’actif'],
            'overdraft' => ['Scoperto e linee revolving', 'Overdraft and revolving lines', 'Kontokorrent und Revolving-Kredite', 'Découvert et lignes revolving'],
            'payables' => ['Debiti commerciali', 'Trade payables', 'Verbindlichkeiten aus Lieferungen und Leistungen', 'Dettes fournisseurs'],
            'vat_payable' => ['Debito IVA / MWST', 'VAT / MWST payable', 'MWST-Schuld', 'Dette de TVA'],
            'tax_payable' => ['Debiti tributari', 'Tax liabilities', 'Steuerverbindlichkeiten', 'Dettes fiscales'],
            'provision' => ['Fondo TFR / previdenza', 'TFR / pension provision', 'TFR- / Vorsorgerückstellung', 'Provision TFR / prévoyance'],
            'term_debt' => ['Debiti finanziari a lungo termine', 'Long-term financial debt', 'Langfristige Finanzverbindlichkeiten', 'Dettes financières à long terme'],
            'total_liabilities' => ['Totale passività', 'Total liabilities', 'Total Fremdkapital', 'Total des dettes'],
            'share_capital' => ['Capitale sociale', 'Share capital', 'Aktien- bzw. Stammkapital', 'Capital social'],
            'legal_reserves' => ['Riserve legali', 'Legal reserves', 'Gesetzliche Reserven', 'Réserves légales'],
            'retained_earnings' => ['Utili portati a nuovo', 'Retained earnings', 'Gewinnvortrag', 'Bénéfices reportés'],
            'current_net_income' => ['Utile dell’esercizio in corso', 'Current period net income', 'Ergebnis des laufenden Geschäftsjahres', 'Résultat de l’exercice en cours'],
            'total_equity' => ['Patrimonio netto', 'Equity', 'Eigenkapital', 'Fonds propres'],
            'total_liabilities_equity' => ['Totale passivo e patrimonio netto', 'Total liabilities and equity', 'Total Passiven', 'Total du passif'],
            'check' => ['Quadratura (attivo − passivo − patrimonio netto)', 'Balance check (assets − liabilities − equity)', 'Bilanzkontrolle (Aktiven − Fremdkapital − Eigenkapital)', 'Contrôle d’équilibre (actif − dettes − fonds propres)'],
        ];

        $cashflow = [
            'net_income' => ['Utile del periodo', 'Net income', 'Periodenergebnis', 'Résultat net'],
            'depreciation' => ['Ammortamenti', 'Depreciation and amortization', 'Abschreibungen', 'Amortissements'],
            'provision_change' => ['Variazione fondo TFR / previdenza', 'Change in TFR / pension provision', 'Veränderung der TFR- / Vorsorgerückstellung', 'Variation de la provision TFR / prévoyance'],
            'interest_addback' => ['Oneri finanziari netti (riclassificati)', 'Net interest expense (reclassified)', 'Nettozinsaufwand (umgegliedert)', 'Charges financières nettes (reclassées)'],
            'before_working_capital' => ['Flusso operativo ante capitale circolante', 'Operating cash flow before working capital', 'Operativer Geldfluss vor Nettoumlaufvermögen', 'Flux d’exploitation avant fonds de roulement'],
            'delta_receivables' => ['Variazione crediti commerciali', 'Change in receivables', 'Veränderung der Forderungen', 'Variation des créances clients'],
            'delta_inventory' => ['Variazione rimanenze', 'Change in inventory', 'Veränderung der Vorräte', 'Variation des stocks'],
            'delta_payables' => ['Variazione debiti commerciali', 'Change in payables', 'Veränderung der Verbindlichkeiten', 'Variation des dettes fournisseurs'],
            'delta_vat' => ['Variazione IVA / MWST', 'Change in VAT / MWST', 'Veränderung der MWST', 'Variation de la TVA'],
            'delta_taxes' => ['Variazione debiti tributari (imposte pagate)', 'Change in tax payable (taxes paid)', 'Veränderung der Steuerverbindlichkeiten (bezahlte Steuern)', 'Variation des dettes fiscales (impôts payés)'],
            'operating' => ['Flusso di cassa operativo (OCF)', 'Operating cash flow (OCF)', 'Operativer Geldfluss (OCF)', 'Flux de trésorerie d’exploitation (OCF)'],
            'capex' => ['Investimenti (capex)', 'Capital expenditure (capex)', 'Investitionen (Capex)', 'Investissements (capex)'],
            'investing' => ['Flusso di cassa da investimenti', 'Investing cash flow', 'Geldfluss aus Investitionstätigkeit', 'Flux de trésorerie d’investissement'],
            'drawdowns' => ['Erogazioni di finanziamenti', 'Debt drawdowns', 'Kreditauszahlungen', 'Versements de financements'],
            'principal_repayments' => ['Rimborsi in conto capitale', 'Principal repayments', 'Kapitalrückzahlungen', 'Remboursements de capital'],
            'interest_paid' => ['Interessi pagati', 'Interest paid', 'Bezahlte Zinsen', 'Intérêts payés'],
            'dividends' => ['Dividendi', 'Dividends', 'Dividenden', 'Dividendes'],
            'financing' => ['Flusso di cassa da finanziamenti', 'Financing cash flow', 'Geldfluss aus Finanzierungstätigkeit', 'Flux de trésorerie de financement'],
            'net_cash_flow' => ['Flusso di cassa netto', 'Net cash flow', 'Netto-Geldfluss', 'Flux de trésorerie net'],
            'opening_cash' => ['Liquidità netta iniziale (cassa − scoperto)', 'Opening net cash (cash − overdraft)', 'Anfangsliquidität netto (Kasse − Kontokorrent)', 'Trésorerie nette d’ouverture (caisse − découvert)'],
            'closing_cash' => ['Liquidità netta finale (cassa − scoperto)', 'Closing net cash (cash − overdraft)', 'Endliquidität netto (Kasse − Kontokorrent)', 'Trésorerie nette de clôture (caisse − découvert)'],
            'taxes_paid' => ['Memo: imposte pagate', 'Memo: taxes paid', 'Memo: bezahlte Steuern', 'Mémo : impôts payés'],
        ];

        $debt = [
            'principal' => ['Quota capitale', 'Principal', 'Kapitalanteil', 'Part de capital'],
            'interest' => ['Interessi', 'Interest', 'Zinsen', 'Intérêts'],
            'revolver_interest' => ['di cui interessi su scoperto', 'of which overdraft interest', 'davon Zinsen auf Kontokorrent', 'dont intérêts sur découvert'],
            'debt_service' => ['Servizio del debito', 'Debt service', 'Schuldendienst', 'Service de la dette'],
            'net_financial_position' => ['Posizione finanziaria netta (PFN)', 'Net financial position (PFN)', 'Nettofinanzposition (PFN)', 'Position financière nette (PFN)'],
            'liquidity' => ['Liquidità disponibile (cassa + fido residuo)', 'Available liquidity (cash + undrawn credit)', 'Verfügbare Liquidität (Kasse + freie Limite)', 'Liquidité disponible (caisse + crédit non utilisé)'],
            'credit_limit' => ['Fido concesso', 'Credit limit', 'Kreditlimite', 'Limite de crédit'],
            'min_cash_buffer' => ['Cassa minima di sicurezza', 'Minimum cash buffer', 'Minimale Liquiditätsreserve', 'Réserve de trésorerie minimale'],
        ];

        $out = [
            'sfp.stmt.income' => ['Conto economico', 'Income statement', 'Erfolgsrechnung', 'Compte de résultat'],
            'sfp.stmt.balance' => ['Stato patrimoniale', 'Balance sheet', 'Bilanz', 'Bilan'],
            'sfp.stmt.cashflow' => ['Rendiconto finanziario (metodo indiretto, OIC 10 / Swiss GAAP FER 4)', 'Cash flow statement (indirect method, OIC 10 / Swiss GAAP FER 4)', 'Geldflussrechnung (indirekte Methode, OIC 10 / Swiss GAAP FER 4)', 'Tableau de flux de trésorerie (méthode indirecte, OIC 10 / Swiss GAAP RPC 4)'],
            'sfp.stmt.debt' => ['Debito, capex e DSCR', 'Debt, capex and DSCR', 'Schulden, Capex und DSCR', 'Dette, capex et DSCR'],
            'sfp.stmt.section.assets' => ['Attivo', 'Assets', 'Aktiven', 'Actif'],
            'sfp.stmt.section.liabilities' => ['Passività', 'Liabilities', 'Fremdkapital', 'Dettes'],
            'sfp.stmt.section.equity' => ['Patrimonio netto', 'Equity', 'Eigenkapital', 'Fonds propres'],
            'sfp.stmt.section.operating' => ['Attività operativa', 'Operating activities', 'Betriebstätigkeit', 'Activités d’exploitation'],
            'sfp.stmt.section.investing' => ['Attività di investimento', 'Investing activities', 'Investitionstätigkeit', 'Activités d’investissement'],
            'sfp.stmt.section.financing' => ['Attività di finanziamento', 'Financing activities', 'Finanzierungstätigkeit', 'Activités de financement'],
            'sfp.view.monthly' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuel'],
            'sfp.view.annual' => ['Annuale', 'Annual', 'Jährlich', 'Annuel'],
            'sfp.view.variance' => ['Confronto tra scenari', 'Scenario variance', 'Szenarienvergleich', 'Écart entre scénarios'],
            'sfp.view.variance_abs' => ['Scostamento assoluto', 'Absolute variance', 'Absolute Abweichung', 'Écart absolu'],
            'sfp.view.variance_pct' => ['Scostamento %', 'Variance %', 'Abweichung %', 'Écart %'],
            'sfp.view.compare_with' => ['Confronta con', 'Compare with', 'Vergleichen mit', 'Comparer avec'],
            'sfp.view.line' => ['Voce', 'Line item', 'Position', 'Poste'],
            'sfp.view.period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'sfp.view.all_years' => ['Intero orizzonte', 'Whole horizon', 'Gesamter Horizont', 'Horizon complet'],
            'sfp.view.year' => ['Anno di piano', 'Plan year', 'Planjahr', 'Année du plan'],
        ];

        foreach ($income as $key => $tuple) {
            $out["sfp.line.income.{$key}"] = $tuple;
        }

        foreach ($balance as $key => $tuple) {
            $out["sfp.line.balance.{$key}"] = $tuple;
        }

        foreach ($cashflow as $key => $tuple) {
            $out["sfp.line.cashflow.{$key}"] = $tuple;
        }

        foreach ($debt as $key => $tuple) {
            $out["sfp.line.debt.{$key}"] = $tuple;
        }

        return $out;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function kpis(): array
    {
        $kpis = [
            'ending_cash' => ['Liquidità netta finale', 'Ending net cash', 'Endliquidität netto', 'Trésorerie nette finale'],
            'min_cash' => ['Liquidità netta minima', 'Minimum net cash', 'Minimale Nettoliquidität', 'Trésorerie nette minimale'],
            'min_liquidity' => ['Liquidità disponibile minima', 'Minimum available liquidity', 'Minimale verfügbare Liquidität', 'Liquidité disponible minimale'],
            'peak_overdraft' => ['Picco di scoperto', 'Peak overdraft', 'Höchster Kontokorrentstand', 'Pic de découvert'],
            'months_in_overdraft' => ['Mesi in scoperto', 'Months in overdraft', 'Monate im Kontokorrent', 'Mois en découvert'],
            'first_negative_cash_month' => ['Primo mese di cassa negativa', 'First negative cash month', 'Erster Monat mit negativer Liquidität', 'Premier mois de trésorerie négative'],
            'total_revenue' => ['Ricavi cumulati', 'Cumulative revenue', 'Kumulierter Umsatz', 'Chiffre d’affaires cumulé'],
            'total_ebitda' => ['EBITDA cumulato', 'Cumulative EBITDA', 'Kumulierter EBITDA', 'EBITDA cumulé'],
            'ebitda_margin_pct' => ['Margine EBITDA (%)', 'EBITDA margin (%)', 'EBITDA-Marge (%)', 'Marge d’EBITDA (%)'],
            'total_net_income' => ['Utile netto cumulato', 'Cumulative net income', 'Kumuliertes Periodenergebnis', 'Résultat net cumulé'],
            'total_capex' => ['Investimenti cumulati', 'Cumulative capex', 'Kumulierte Investitionen', 'Investissements cumulés'],
            'total_debt_service' => ['Servizio del debito cumulato', 'Cumulative debt service', 'Kumulierter Schuldendienst', 'Service de la dette cumulé'],
            'ending_equity' => ['Patrimonio netto finale', 'Ending equity', 'Eigenkapital am Ende', 'Fonds propres finaux'],
            'ending_net_financial_position' => ['PFN finale', 'Ending PFN', 'PFN am Ende', 'PFN finale'],
            'min_dscr_6m' => ['DSCR a 6 mesi minimo', 'Minimum 6 month DSCR', 'Minimaler DSCR 6 Monate', 'DSCR 6 mois minimal'],
            'min_dscr_12m' => ['DSCR a 12 mesi minimo', 'Minimum 12 month DSCR', 'Minimaler DSCR 12 Monate', 'DSCR 12 mois minimal'],
            'max_pfn_ebitda' => ['PFN / EBITDA massimo', 'Maximum PFN / EBITDA', 'Maximale PFN / EBITDA', 'PFN / EBITDA maximal'],
        ];

        $out = [
            'sfp.kpi.title' => ['Indicatori chiave', 'Key indicators', 'Kennzahlen', 'Indicateurs clés'],
            'sfp.kpi.solver' => ['Convergenza del solver (iterazioni massime per mese)', 'Solver convergence (maximum iterations per month)', 'Konvergenz des Solvers (maximale Iterationen pro Monat)', 'Convergence du solveur (itérations maximales par mois)'],
        ];

        foreach ($kpis as $key => $tuple) {
            $out["sfp.kpi.{$key}"] = $tuple;
        }

        return $out;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function charts(): array
    {
        return [
            'sfp.chart.waterfall' => ['Ponte del flusso di cassa', 'Cash flow bridge', 'Geldfluss-Brücke', 'Pont des flux de trésorerie'],
            'sfp.chart.waterfall.opening' => ['Liquidità iniziale', 'Opening cash', 'Anfangsliquidität', 'Trésorerie d’ouverture'],
            'sfp.chart.waterfall.operating' => ['Flusso operativo ante capitale circolante', 'Operating cash flow', 'Operativer Geldfluss', 'Flux d’exploitation'],
            'sfp.chart.waterfall.working_capital' => ['Capitale circolante, IVA e imposte', 'Working capital, VAT and taxes', 'Nettoumlaufvermögen, MWST und Steuern', 'Fonds de roulement, TVA et impôts'],
            'sfp.chart.waterfall.capex' => ['Investimenti', 'Capex', 'Investitionen', 'Investissements'],
            'sfp.chart.waterfall.debt_service' => ['Servizio del debito e dividendi', 'Debt service and dividends', 'Schuldendienst und Dividenden', 'Service de la dette et dividendes'],
            'sfp.chart.waterfall.ending' => ['Liquidità finale', 'Ending cash', 'Endliquidität', 'Trésorerie finale'],
            'sfp.chart.tornado' => ['Sensitività dei driver (tornado)', 'Driver sensitivity (tornado)', 'Treiber-Sensitivität (Tornado)', 'Sensibilité des drivers (tornado)'],
            'sfp.chart.tornado.metric' => ['Misura', 'Metric', 'Messgrösse', 'Mesure'],
            'sfp.chart.tornado.low' => ['Shock negativo', 'Downward shock', 'Negativer Schock', 'Choc à la baisse'],
            'sfp.chart.tornado.high' => ['Shock positivo', 'Upward shock', 'Positiver Schock', 'Choc à la hausse'],
            'sfp.chart.tornado.ending_cash' => ['Liquidità finale', 'Ending cash', 'Endliquidität', 'Trésorerie finale'],
            'sfp.chart.tornado.min_dscr_12m' => ['DSCR a 12 mesi minimo', 'Minimum 12 month DSCR', 'Minimaler DSCR 12 Monate', 'DSCR 12 mois minimal'],
            'sfp.chart.tornado.total_ebitda' => ['EBITDA cumulato', 'Cumulative EBITDA', 'Kumulierter EBITDA', 'EBITDA cumulé'],
            'sfp.chart.trajectory' => ['Traiettoria degli scenari', 'Scenario trajectory', 'Szenario-Verlauf', 'Trajectoire des scénarios'],
            'sfp.chart.trajectory.cash' => ['Liquidità netta', 'Net cash', 'Netto-Liquidität', 'Trésorerie nette'],
            'sfp.chart.trajectory.dscr' => ['DSCR a 12 mesi', '12 month DSCR', 'DSCR 12 Monate', 'DSCR 12 mois'],
            'sfp.chart.trajectory.threshold' => ['Soglia', 'Threshold', 'Schwellenwert', 'Seuil'],
            'sfp.chart.montecarlo' => ['Simulazione Monte Carlo (P10 – P90)', 'Monte Carlo simulation (P10 – P90)', 'Monte-Carlo-Simulation (P10 – P90)', 'Simulation Monte Carlo (P10 – P90)'],
            'sfp.chart.montecarlo.band' => ['Fascia P10 – P90', 'P10 – P90 band', 'P10-P90-Band', 'Bande P10 – P90'],
            'sfp.chart.montecarlo.median' => ['Mediana (P50)', 'Median (P50)', 'Median (P50)', 'Médiane (P50)'],
            'sfp.chart.montecarlo.iterations' => ['Iterazioni', 'Iterations', 'Iterationen', 'Itérations'],
            'sfp.chart.montecarlo.seed' => ['Seme casuale', 'Random seed', 'Zufalls-Seed', 'Graine aléatoire'],
            'sfp.chart.montecarlo.p_liquidity' => ['Probabilità di carenza di liquidità', 'Probability of a liquidity shortfall', 'Wahrscheinlichkeit eines Liquiditätsengpasses', 'Probabilité d’une insuffisance de liquidité'],
            'sfp.chart.montecarlo.p_dscr' => ['Probabilità di DSCR inferiore a 1', 'Probability of a DSCR below 1', 'Wahrscheinlichkeit eines DSCR unter 1', 'Probabilité d’un DSCR inférieur à 1'],
            'sfp.chart.month' => ['Mese', 'Month', 'Monat', 'Mois'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'sfp.action.create' => ['Crea', 'Create', 'Erstellen', 'Créer'],
            'sfp.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'sfp.action.save_scenario' => ['Salva scenario e risultati', 'Save scenario and results', 'Szenario und Ergebnisse speichern', 'Enregistrer le scénario et les résultats'],
            'sfp.action.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'sfp.action.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'sfp.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'sfp.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'sfp.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'sfp.action.add_row' => ['Aggiungi riga', 'Add row', 'Zeile hinzufügen', 'Ajouter une ligne'],
            'sfp.action.reset' => ['Ripristina', 'Reset', 'Zurücksetzen', 'Réinitialiser'],
            'sfp.action.simulate' => ['Ricalcola', 'Recalculate', 'Neu berechnen', 'Recalculer'],
            'sfp.action.run_monte_carlo' => ['Esegui Monte Carlo', 'Run Monte Carlo', 'Monte Carlo ausführen', 'Lancer Monte Carlo'],
            'sfp.action.reimport_ledger' => ['Reimporta i saldi dalla contabilità', 'Re-import balances from the ledger', 'Salden erneut aus der Buchhaltung importieren', 'Réimporter les soldes de la comptabilité'],
            'sfp.action.export_pdf' => ['Esporta Board Pack (PDF)', 'Export Board Pack (PDF)', 'Board Pack exportieren (PDF)', 'Exporter le Board Pack (PDF)'],
            'sfp.action.export_excel' => ['Esporta modello per la banca (Excel)', 'Export bank model (Excel)', 'Bankmodell exportieren (Excel)', 'Exporter le modèle bancaire (Excel)'],
            'sfp.action.drawer_headcount' => ['Piano del personale', 'Headcount plan', 'Personalplan', 'Plan des effectifs'],
            'sfp.action.drawer_capex' => ['Investimenti e ammortamenti', 'Capex and depreciation', 'Investitionen und Abschreibungen', 'Investissements et amortissements'],
            'sfp.action.drawer_debt' => ['Finanziamenti e leasing', 'Debt and leasing', 'Finanzierungen und Leasing', 'Financements et leasing'],
            'sfp.action.drawer_covenants' => ['Covenant', 'Covenants', 'Covenants', 'Covenants'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        $texts = [
            'loading' => ['Calcolo in corso…', 'Calculating…', 'Berechnung läuft…', 'Calcul en cours…'],
            'saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'deleted' => ['Eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
            'plan_created' => ['Piano creato con i tre scenari preimpostati.', 'Plan created with the three preset scenarios.', 'Plan mit den drei voreingestellten Szenarien erstellt.', 'Plan créé avec les trois scénarios prédéfinis.'],
            'opening_updated' => ['Saldi di partenza aggiornati.', 'Opening balances updated.', 'Eröffnungssalden aktualisiert.', 'Soldes d’ouverture mis à jour.'],
            'results_saved' => ['Scenario e risultati salvati.', 'Scenario and results saved.', 'Szenario und Ergebnisse gespeichert.', 'Scénario et résultats enregistrés.'],
            'confirm_delete' => ['Confermi l’eliminazione?', 'Do you confirm the deletion?', 'Löschen bestätigen?', 'Confirmer la suppression ?'],
            'no_breach' => ['Nessuna violazione nell’orizzonte di piano.', 'No breach within the plan horizon.', 'Keine Verletzung im Planhorizont.', 'Aucune violation sur l’horizon du plan.'],
            'breach_from' => ['Violazione dal mese {period}', 'Breach from {period}', 'Verletzung ab {period}', 'Violation à partir de {period}'],
            'warning_from' => ['Preallarme dal mese {period}', 'Warning from {period}', 'Vorwarnung ab {period}', 'Préalerte à partir de {period}'],
            'worst_value' => ['Valore peggiore', 'Worst value', 'Schlechtester Wert', 'Pire valeur'],
            'unbounded' => ['non definito (denominatore non positivo)', 'undefined (non-positive denominator)', 'nicht definiert (nicht positiver Nenner)', 'non défini (dénominateur non positif)'],
            'no_debt_service' => ['Nessun servizio del debito nel periodo', 'No debt service in the period', 'Kein Schuldendienst in der Periode', 'Aucun service de la dette sur la période'],
            'status.green' => ['Regolare', 'On track', 'In Ordnung', 'Conforme'],
            'status.amber' => ['Attenzione', 'Warning', 'Achtung', 'Attention'],
            'status.red' => ['Violazione', 'Breach', 'Verletzung', 'Violation'],
            'overall' => ['Esito complessivo', 'Overall result', 'Gesamtergebnis', 'Résultat global'],
            'governance.it_art_2086' => ['Adeguati assetti — Art. 2086 c.c. e CCII (D.Lgs. 14/2019)', 'Adequate organisational structures — Art. 2086 c.c. and CCII (D.Lgs. 14/2019)', 'Angemessene Organisation — Art. 2086 c.c. und CCII (D.Lgs. 14/2019)', 'Structures organisationnelles adéquates — Art. 2086 c.c. et CCII (D.Lgs. 14/2019)'],
            'governance.ch_art_716a_725' => ['Sorveglianza del consiglio di amministrazione — Art. 716a e 725 / 725a / 725b CO', 'Board duty of vigilance — Art. 716a and 725 / 725a / 725b CO', 'Überwachungspflicht des Verwaltungsrats — Art. 716a und 725 / 725a / 725b OR', 'Devoir de surveillance du conseil d’administration — Art. 716a et 725 / 725a / 725b CO'],
            'covenants' => ['Covenant bancari', 'Bank covenants', 'Bank-Covenants', 'Covenants bancaires'],
            'governance' => ['Allerta statutaria', 'Statutory early warning', 'Gesetzliche Frühwarnung', 'Alerte légale'],
            'remediation' => ['Azioni raccomandate', 'Recommended actions', 'Empfohlene Massnahmen', 'Actions recommandées'],
            'legal_basis' => ['Base normativa', 'Legal basis', 'Rechtsgrundlage', 'Base légale'],
            'disclaimer' => ['Le proiezioni sono stime basate sulle ipotesi indicate e non costituiscono consulenza legale o finanziaria; le soglie legali vanno verificate con il collegio sindacale / l’ufficio di revisione e il consulente legale.', 'Projections are estimates based on the stated assumptions and are not legal or financial advice; statutory thresholds must be confirmed with the board of auditors / the auditors and legal counsel.', 'Die Projektionen sind Schätzungen auf Basis der genannten Annahmen und keine Rechts- oder Finanzberatung; die gesetzlichen Schwellen sind mit der Revisionsstelle bzw. dem Collegio Sindacale und der Rechtsberatung abzustimmen.', 'Les projections sont des estimations fondées sur les hypothèses indiquées et ne constituent pas un conseil juridique ou financier ; les seuils légaux doivent être confirmés avec l’organe de révision / le collège syndical et le conseil juridique.'],
        ];

        $out = [];

        foreach ($texts as $key => $tuple) {
            $out["sfp.msg.{$key}"] = $tuple;
        }

        $out['sfp.error.generic'] = ['Operazione non riuscita. Riprova.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Veuillez réessayer.'];
        $out['sfp.error.no_ledger_history'] = ['Nessuna registrazione contabile: usa l’inserimento manuale dei saldi.', 'No posted accounting entries: use the manual entry of the balances.', 'Keine gebuchten Buchungen: verwenden Sie die manuelle Eingabe der Salden.', 'Aucune écriture comptable : utilisez la saisie manuelle des soldes.'];
        $out['sfp.error.opening_required'] = ['Inserisci i saldi di partenza.', 'Enter the opening balances.', 'Geben Sie die Eröffnungssalden ein.', 'Saisissez les soldes d’ouverture.'];
        $out['sfp.error.preset_not_deletable'] = ['Gli scenari preimpostati non si possono eliminare.', 'Preset scenarios cannot be deleted.', 'Voreingestellte Szenarien können nicht gelöscht werden.', 'Les scénarios prédéfinis ne peuvent pas être supprimés.'];

        return $out;
    }

    /**
     * @return array<string, string>
     */
    public static function all(string $locale): array
    {
        $index = match ($locale) {
            'it' => 0,
            'en' => 1,
            'de' => 2,
            'fr' => 3,
            default => throw new InvalidArgumentException("Unsupported locale [{$locale}]."),
        };

        $resolved = [];

        foreach (self::definitions() as $key => $tuple) {
            $resolved[$key] = $tuple[$index];
        }

        return $resolved;
    }
}
