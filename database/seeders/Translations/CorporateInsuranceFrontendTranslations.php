<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the corporate insurance and claims module (Mod 225): navigation, dashboard, policy register with the asset coverage matrix and the
 * competence plan, the year-end premium adjustment wizard and the claim dossiers, plus the enumeration labels and the error codes the API reports.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and regulatory acronyms (LIVA, DPR, LAINF, UVG, KTG, IGM, RCA, RCT, RCO, D&O, IBAN) stay untranslated.
 *
 * Key groups: NAV.*, PAGE_TITLE.* (menu and page titles), corporate_insurance.label|tab|step|kpi|action|message|help|enum|error.*
 */
final class CorporateInsuranceFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::dashboard(),
            self::policies(),
            self::assetsAndDeferrals(),
            self::adjustments(),
            self::claims(),
            self::common(),
            self::enums(),
            self::errors(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.CORPORATE_INSURANCE' => ['Assicurazioni & Sinistri', 'Insurance & Claims', 'Versicherungen & Schäden', 'Assurances & Sinistres'],
            'NAV.CORPORATE_INSURANCE_DASHBOARD' => ['Cruscotto assicurativo', 'Insurance dashboard', 'Versicherungs-Dashboard', 'Tableau de bord des assurances'],
            'NAV.CORPORATE_INSURANCE_POLICIES' => ['Polizze aziendali', 'Corporate policies', 'Firmenpolicen', 'Polices d’entreprise'],
            'NAV.CORPORATE_INSURANCE_PREMIUM_ADJUSTMENTS' => ['Regolazione premio', 'Premium adjustment', 'Prämienregulierung', 'Régularisation de la prime'],
            'NAV.CORPORATE_INSURANCE_CLAIMS' => ['Pratiche sinistri', 'Claim dossiers', 'Schadendossiers', 'Dossiers de sinistre'],
            'PAGE_TITLE.CORPORATE_INSURANCE_DASHBOARD' => ['Cruscotto assicurazioni aziendali', 'Corporate insurance dashboard', 'Dashboard Unternehmensversicherungen', 'Tableau de bord des assurances d’entreprise'],
            'PAGE_TITLE.CORPORATE_INSURANCE_POLICIES' => ['Registro polizze e copertura cespiti', 'Policy register and asset coverage', 'Policenregister und Deckung der Anlagen', 'Registre des polices et couverture des actifs'],
            'PAGE_TITLE.CORPORATE_INSURANCE_POLICY_DETAIL' => ['Dettaglio polizza', 'Policy detail', 'Policendetail', 'Détail de la police'],
            'PAGE_TITLE.CORPORATE_INSURANCE_PREMIUM_ADJUSTMENTS' => ['Regolazione premio di fine anno', 'Year-end premium adjustment', 'Prämienregulierung zum Jahresende', 'Régularisation de prime de fin d’année'],
            'PAGE_TITLE.CORPORATE_INSURANCE_CLAIMS' => ['Pratiche di sinistro attive e passive', 'Active and passive claim dossiers', 'Aktive und passive Schadendossiers', 'Dossiers de sinistre actifs et passifs'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'corporate_insurance.kpi.annual_premiums' => ['Premi assicurativi annui', 'Annual insured premiums', 'Jährliche Versicherungsprämien', 'Primes d’assurance annuelles'],
            'corporate_insurance.kpi.active_policies' => ['Polizze attive', 'Active policies', 'Aktive Policen', 'Polices actives'],
            'corporate_insurance.kpi.deadlines' => ['Scadenze di disdetta', 'Cancellation deadlines', 'Kündigungsfristen', 'Échéances de résiliation'],
            'corporate_insurance.kpi.deadline_90' => ['Entro 90 giorni', 'Within 90 days', 'Innerhalb von 90 Tagen', 'Sous 90 jours'],
            'corporate_insurance.kpi.deadline_60' => ['Entro 60 giorni', 'Within 60 days', 'Innerhalb von 60 Tagen', 'Sous 60 jours'],
            'corporate_insurance.kpi.deadline_30' => ['Entro 30 giorni', 'Within 30 days', 'Innerhalb von 30 Tagen', 'Sous 30 jours'],
            'corporate_insurance.kpi.deadline_lapsed' => ['Termine di disdetta scaduto', 'Notice deadline passed', 'Kündigungsfrist abgelaufen', 'Délai de résiliation dépassé'],
            'corporate_insurance.kpi.uninsured_assets' => ['Cespiti e veicoli non assicurati', 'Uninsured assets and vehicles', 'Nicht versicherte Anlagen und Fahrzeuge', 'Actifs et véhicules non assurés'],
            'corporate_insurance.kpi.open_claims' => ['Sinistri aperti', 'Open claims', 'Offene Schäden', 'Sinistres ouverts'],
            'corporate_insurance.kpi.claims_reserve' => ['Riserva sinistri aperti', 'Open claims reserve', 'Reserve offene Schäden', 'Réserve des sinistres ouverts'],
            'corporate_insurance.kpi.expected_indemnity' => ['Indennizzi attesi', 'Expected indemnities', 'Erwartete Entschädigungen', 'Indemnités attendues'],
            'corporate_insurance.label.uninsured_banner' => ['{count} cespiti o veicoli attivi senza copertura assicurativa in corso.', '{count} active assets or vehicles have no insurance cover in force.', '{count} aktive Anlagen oder Fahrzeuge ohne laufenden Versicherungsschutz.', '{count} actifs ou véhicules actifs sans couverture d’assurance en cours.'],
            'corporate_insurance.label.upcoming_deadlines' => ['Polizze in scadenza di disdetta', 'Policies near the cancellation deadline', 'Policen nahe der Kündigungsfrist', 'Polices proches de l’échéance de résiliation'],
            'corporate_insurance.label.no_alerts' => ['Nessuna scadenza di disdetta imminente.', 'No cancellation deadline is near.', 'Keine Kündigungsfrist in Sicht.', 'Aucune échéance de résiliation proche.'],
            'corporate_insurance.label.notice_deadline' => ['Termine di disdetta', 'Notice deadline', 'Kündigungsfrist bis', 'Délai de résiliation'],
            'corporate_insurance.label.days_to_deadline' => ['Giorni alla disdetta', 'Days to deadline', 'Tage bis zur Frist', 'Jours avant l’échéance'],
            'corporate_insurance.label.days_to_expiration' => ['Giorni alla scadenza', 'Days to expiration', 'Tage bis zum Ablauf', 'Jours avant l’expiration'],
            'corporate_insurance.label.lapsed' => ['Scaduto', 'Lapsed', 'Abgelaufen', 'Dépassé'],
            'corporate_insurance.label.tacit_renewal_warning' => ['Rinnovo tacito: senza disdetta la polizza si rinnova.', 'Tacit renewal: without cancellation the policy renews.', 'Stillschweigende Verlängerung: ohne Kündigung verlängert sich die Police.', 'Reconduction tacite : sans résiliation la police se renouvelle.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function policies(): array
    {
        return [
            'corporate_insurance.label.policy_number' => ['Numero polizza', 'Policy number', 'Policennummer', 'Numéro de police'],
            'corporate_insurance.label.internal_protocol' => ['Protocollo interno', 'Internal protocol', 'Interne Referenz', 'Protocole interne'],
            'corporate_insurance.label.category' => ['Ramo', 'Category', 'Sparte', 'Branche'],
            'corporate_insurance.label.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'corporate_insurance.label.insurer' => ['Compagnia assicurativa', 'Insurer', 'Versicherer', 'Compagnie d’assurance'],
            'corporate_insurance.label.insurer_partner' => ['Anagrafica fornitore', 'Supplier record', 'Lieferantenstamm', 'Fiche fournisseur'],
            'corporate_insurance.label.broker' => ['Broker', 'Broker', 'Makler', 'Courtier'],
            'corporate_insurance.label.broker_email' => ['E-mail broker', 'Broker e-mail', 'E-Mail des Maklers', 'E-mail du courtier'],
            'corporate_insurance.label.broker_phone' => ['Telefono broker', 'Broker phone', 'Telefon des Maklers', 'Téléphone du courtier'],
            'corporate_insurance.label.effective_date' => ['Data di decorrenza', 'Effective date', 'Beginn', 'Date d’effet'],
            'corporate_insurance.label.expiration_date' => ['Data di scadenza', 'Expiration date', 'Ablauf', 'Date d’échéance'],
            'corporate_insurance.label.tacit_renewal' => ['Tacito rinnovo', 'Tacit renewal', 'Stillschweigende Verlängerung', 'Reconduction tacite'],
            'corporate_insurance.label.cancellation_notice_days' => ['Preavviso di disdetta (giorni)', 'Cancellation notice (days)', 'Kündigungsfrist (Tage)', 'Préavis de résiliation (jours)'],
            'corporate_insurance.label.alert_thresholds' => ['Soglie di allerta (giorni prima della disdetta)', 'Alert thresholds (days before the notice deadline)', 'Warnschwellen (Tage vor der Kündigungsfrist)', 'Seuils d’alerte (jours avant le délai de résiliation)'],
            'corporate_insurance.label.provisional_premium' => ['Premio provvisorio annuo (netto)', 'Provisional annual premium (net)', 'Provisorische Jahresprämie (netto)', 'Prime provisoire annuelle (nette)'],
            'corporate_insurance.label.payment_frequency' => ['Frazionamento', 'Payment frequency', 'Zahlungsweise', 'Fractionnement'],
            'corporate_insurance.label.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'corporate_insurance.label.fiscal_jurisdiction' => ['Giurisdizione fiscale', 'Fiscal jurisdiction', 'Steuerliche Zuständigkeit', 'Juridiction fiscale'],
            'corporate_insurance.label.tax_rate' => ['Aliquota imposta / bollo (%)', 'Tax / stamp duty rate (%)', 'Steuer- / Stempelabgabesatz (%)', 'Taux de taxe / droit de timbre (%)'],
            'corporate_insurance.label.tax_kind' => ['Imposta applicata', 'Tax charged', 'Erhobene Abgabe', 'Taxe appliquée'],
            'corporate_insurance.label.tax_amount' => ['Importo imposta / bollo', 'Tax / stamp duty amount', 'Steuer- / Stempelabgabebetrag', 'Montant de taxe / droit de timbre'],
            'corporate_insurance.label.gross_premium' => ['Premio lordo annuo', 'Gross annual premium', 'Bruttojahresprämie', 'Prime annuelle brute'],
            'corporate_insurance.label.net_premium' => ['Premio netto', 'Net premium', 'Nettoprämie', 'Prime nette'],
            'corporate_insurance.label.vat_exemption' => ['Esenzione IVA', 'VAT exemption', 'MWST-Befreiung', 'Exonération de TVA'],
            'corporate_insurance.label.ceiling_amount' => ['Massimale', 'Ceiling', 'Höchstentschädigung', 'Plafond de garantie'],
            'corporate_insurance.label.sub_limits' => ['Sottolimiti', 'Sub-limits', 'Sublimiten', 'Sous-limites'],
            'corporate_insurance.label.sub_limit_label' => ['Garanzia', 'Cover', 'Deckung', 'Garantie'],
            'corporate_insurance.label.sub_limit_amount' => ['Importo sottolimite', 'Sub-limit amount', 'Betrag der Sublimite', 'Montant de la sous-limite'],
            'corporate_insurance.label.deductible_fixed' => ['Franchigia fissa', 'Fixed deductible', 'Fester Selbstbehalt', 'Franchise fixe'],
            'corporate_insurance.label.uncovered_percentage' => ['Scoperto (%)', 'Uncovered share (%)', 'Selbstbehalt in Prozent (%)', 'Découvert (%)'],
            'corporate_insurance.label.uncovered_min' => ['Scoperto minimo', 'Minimum uncovered', 'Minimaler Selbstbehalt', 'Découvert minimum'],
            'corporate_insurance.label.uncovered_max' => ['Scoperto massimo', 'Maximum uncovered', 'Maximaler Selbstbehalt', 'Découvert maximum'],
            'corporate_insurance.label.is_adjustable' => ['Polizza regolabile', 'Adjustable policy', 'Regulierbare Police', 'Police régularisable'],
            'corporate_insurance.label.adjustment_basis' => ['Base di regolazione', 'Adjustment basis', 'Regulierungsbasis', 'Base de régularisation'],
            'corporate_insurance.label.adjustment_rate_per_mille' => ['Tasso per mille (‰)', 'Rate per mille (‰)', 'Satz pro Mille (‰)', 'Taux pour mille (‰)'],
            'corporate_insurance.label.adjustment_rate_overrides' => ['Tassi per zona o classe (‰)', 'Rates by zone or class (‰)', 'Sätze nach Zone oder Klasse (‰)', 'Taux par zone ou classe (‰)'],
            'corporate_insurance.label.minimum_guaranteed_premium' => ['Premio minimo garantito', 'Minimum guaranteed premium', 'Garantierte Mindestprämie', 'Prime minimale garantie'],
            'corporate_insurance.label.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'corporate_insurance.label.assets_count' => ['Beni assicurati', 'Insured assets', 'Versicherte Güter', 'Biens assurés'],
            'corporate_insurance.label.renewal_countdown' => ['Conto alla rovescia disdetta', 'Cancellation countdown', 'Countdown zur Kündigung', 'Compte à rebours de résiliation'],
            'corporate_insurance.label.period' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'corporate_insurance.label.search_policies' => ['Cerca per numero, compagnia o broker', 'Search by number, insurer or broker', 'Suche nach Nummer, Versicherer oder Makler', 'Rechercher par numéro, compagnie ou courtier'],
            'corporate_insurance.label.expiring_only' => ['Solo in scadenza (90 giorni)', 'Expiring only (90 days)', 'Nur auslaufende (90 Tage)', 'Seulement arrivant à échéance (90 jours)'],
            'corporate_insurance.label.section_general' => ['Dati generali e parti', 'General data and parties', 'Allgemeine Daten und Parteien', 'Données générales et parties'],
            'corporate_insurance.label.section_term' => ['Durata e allerte', 'Term and alerts', 'Laufzeit und Warnungen', 'Durée et alertes'],
            'corporate_insurance.label.section_financial' => ['Premio e fiscalità', 'Premium and tax', 'Prämie und Steuern', 'Prime et fiscalité'],
            'corporate_insurance.label.section_cover' => ['Condizioni di copertura', 'Cover terms', 'Deckungsbedingungen', 'Conditions de couverture'],
            'corporate_insurance.label.section_adjustment' => ['Parametri di regolazione', 'Adjustment parameters', 'Regulierungsparameter', 'Paramètres de régularisation'],
            'corporate_insurance.label.tax_breakdown' => ['Ripartizione imposta e premio lordo', 'Tax and gross premium breakdown', 'Aufteilung von Steuer und Bruttoprämie', 'Détail de la taxe et de la prime brute'],
            'corporate_insurance.label.search_claims' => ['Cerca per pratica, polizza o descrizione', 'Search by dossier, policy or description', 'Suche nach Dossier, Police oder Beschreibung', 'Rechercher par dossier, police ou description'],
            'corporate_insurance.tab.general_fiscal' => ['Termini generali e fiscali', 'General & fiscal terms', 'Allgemeine und steuerliche Bedingungen', 'Conditions générales et fiscales'],
            'corporate_insurance.tab.assets' => ['Beni coperti e flotta', 'Covered assets & fleet', 'Versicherte Güter und Flotte', 'Biens couverts et flotte'],
            'corporate_insurance.tab.deferrals' => ['Risconti e ratei', 'Deferrals & accruals', 'Rechnungsabgrenzung', 'Régularisations'],
            'corporate_insurance.tab.claims' => ['Sinistri della polizza', 'Policy claims', 'Schäden der Police', 'Sinistres de la police'],
            'corporate_insurance.help.premium_taxes' => ['Il premio è esente da IVA; si applicano l’imposta sulle assicurazioni (IT) o la tassa di bollo federale (CH) sul premio netto.', 'The premium is VAT exempt; the insurance tax (IT) or the federal stamp duty (CH) applies to the net premium.', 'Die Prämie ist von der MWST befreit; auf die Nettoprämie fällt die Versicherungssteuer (IT) bzw. die eidgenössische Stempelabgabe (CH) an.', 'La prime est exonérée de TVA ; la taxe sur les assurances (IT) ou le droit de timbre fédéral (CH) s’applique à la prime nette.'],
            'corporate_insurance.help.expiration' => ['La data di scadenza è il primo giorno non coperto.', 'The expiration date is the first day not covered.', 'Das Ablaufdatum ist der erste nicht gedeckte Tag.', 'La date d’échéance est le premier jour non couvert.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function assetsAndDeferrals(): array
    {
        return [
            'corporate_insurance.label.asset_type' => ['Tipo bene', 'Asset type', 'Gutart', 'Type de bien'],
            'corporate_insurance.label.asset' => ['Bene', 'Asset', 'Gut', 'Bien'],
            'corporate_insurance.label.declared_value' => ['Valore dichiarato', 'Declared value', 'Deklarierter Wert', 'Valeur déclarée'],
            'corporate_insurance.label.sub_limit' => ['Sottolimite', 'Sub-limit', 'Sublimite', 'Sous-limite'],
            'corporate_insurance.label.coverage_start' => ['Inizio copertura', 'Cover start', 'Deckungsbeginn', 'Début de couverture'],
            'corporate_insurance.label.coverage_end' => ['Fine copertura', 'Cover end', 'Deckungsende', 'Fin de couverture'],
            'corporate_insurance.label.coverage_matrix' => ['Matrice di copertura', 'Coverage matrix', 'Deckungsmatrix', 'Matrice de couverture'],
            'corporate_insurance.label.attach_asset' => ['Collega un bene', 'Link an asset', 'Gut verknüpfen', 'Lier un bien'],
            'corporate_insurance.label.no_assets' => ['Nessun bene collegato alla polizza.', 'No asset is linked to the policy.', 'Der Police ist kein Gut zugeordnet.', 'Aucun bien n’est lié à la police.'],
            'corporate_insurance.label.gap_title' => ['Beni non assicurati', 'Uninsured assets', 'Nicht versicherte Güter', 'Biens non assurés'],
            'corporate_insurance.label.gap_empty' => ['Tutti i beni attivi hanno una copertura in corso.', 'Every active asset has a cover in force.', 'Alle aktiven Güter haben einen laufenden Versicherungsschutz.', 'Tous les biens actifs ont une couverture en cours.'],
            'corporate_insurance.label.gap_intro' => ['Cespiti e veicoli attivi senza copertura in corso di un ramo adatto. Seleziona i beni da assegnare alla polizza.', 'Active assets and vehicles without a cover in force of a fit category. Select the assets to assign to the policy.', 'Aktive Anlagen und Fahrzeuge ohne laufende Deckung einer passenden Sparte. Wählen Sie die der Police zuzuordnenden Güter.', 'Actifs et véhicules actifs sans couverture en cours d’une branche adaptée. Sélectionnez les biens à affecter à la police.'],
            'corporate_insurance.label.newly_acquired' => ['Acquisito di recente', 'Newly acquired', 'Neu erworben', 'Acquis récemment'],
            'corporate_insurance.label.acquired_on' => ['Acquisito il', 'Acquired on', 'Erworben am', 'Acquis le'],
            'corporate_insurance.label.required_categories' => ['Rami idonei', 'Fit categories', 'Passende Sparten', 'Branches adaptées'],
            'corporate_insurance.label.suggested_policies' => ['Polizze idonee', 'Suitable policies', 'Passende Policen', 'Polices adaptées'],
            'corporate_insurance.label.no_suggested_policy' => ['Nessuna polizza attiva adatta: registra prima una polizza.', 'No suitable active policy: register a policy first.', 'Keine passende aktive Police: erfassen Sie zuerst eine Police.', 'Aucune police active adaptée : enregistrez d’abord une police.'],
            'corporate_insurance.label.include_sites' => ['Includi le sedi', 'Include sites', 'Standorte einbeziehen', 'Inclure les sites'],
            'corporate_insurance.label.fixed_assets_registry' => ['Cespiti (Mod 015)', 'Fixed assets (Mod 015)', 'Anlagen (Mod 015)', 'Immobilisations (Mod 015)'],
            'corporate_insurance.label.deferral_plan' => ['Piano di competenza economica', 'Economic competence plan', 'Plan der periodengerechten Abgrenzung', 'Plan de rattachement économique'],
            'corporate_insurance.label.deferral_total_cost' => ['Costo totale da ripartire', 'Total cost to spread', 'Zu verteilende Gesamtkosten', 'Coût total à répartir'],
            'corporate_insurance.label.deferral_month' => ['Mese di competenza', 'Competence month', 'Abgrenzungsmonat', 'Mois de rattachement'],
            'corporate_insurance.label.deferral_days' => ['Giorni', 'Days', 'Tage', 'Jours'],
            'corporate_insurance.label.deferral_amount' => ['Quota di competenza', 'Competence amount', 'Abgegrenzter Betrag', 'Montant rattaché'],
            'corporate_insurance.label.deferral_status' => ['Registrazione', 'Posting', 'Buchung', 'Comptabilisation'],
            'corporate_insurance.label.journal_entry' => ['Scrittura contabile', 'Journal entry', 'Buchungssatz', 'Écriture comptable'],
            'corporate_insurance.label.posted_amount' => ['Registrato in contabilità', 'Posted to the ledger', 'Gebucht', 'Comptabilisé'],
            'corporate_insurance.label.pending_amount' => ['Da registrare', 'Pending', 'Ausstehend', 'En attente'],
            'corporate_insurance.label.total_amount' => ['Totale', 'Total', 'Total', 'Total'],
            'corporate_insurance.label.fiscal_year' => ['Esercizio', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
            'corporate_insurance.label.as_of' => ['Registra fino al', 'Post up to', 'Buchen bis', 'Comptabiliser jusqu’au'],
            'corporate_insurance.label.regenerate' => ['Ricostruisci il piano (nessun mese registrato)', 'Rebuild the plan (no month posted)', 'Plan neu erstellen (kein Monat gebucht)', 'Reconstruire le plan (aucun mois comptabilisé)'],
            'corporate_insurance.label.book_inception' => ['Registra il premio tra i risconti attivi alla decorrenza', 'Book the premium on prepaid expenses at inception', 'Prämie bei Beginn als transitorische Aktiven buchen', 'Comptabiliser la prime en charges constatées d’avance à l’effet'],
            'corporate_insurance.label.no_schedule' => ['Nessun piano di competenza: generalo dalla polizza.', 'No competence plan yet: generate it from the policy.', 'Noch kein Abgrenzungsplan: aus der Police erzeugen.', 'Aucun plan de rattachement : générez-le depuis la police.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function adjustments(): array
    {
        return [
            'corporate_insurance.step.select' => ['Polizza ed esercizio', 'Policy & year', 'Police und Jahr', 'Police et exercice'],
            'corporate_insurance.step.extract' => ['Dati certificati', 'Certified data', 'Zertifizierte Daten', 'Données certifiées'],
            'corporate_insurance.step.review' => ['Conguaglio e registrazione', 'Adjustment & posting', 'Ausgleich und Buchung', 'Régularisation et comptabilisation'],
            'corporate_insurance.label.adjustable_policy' => ['Polizza regolabile', 'Adjustable policy', 'Regulierbare Police', 'Police régularisable'],
            'corporate_insurance.label.no_adjustable_policy' => ['Nessuna polizza regolabile: attiva la regolazione nella polizza.', 'No adjustable policy: enable the adjustment on the policy.', 'Keine regulierbare Police: Regulierung in der Police aktivieren.', 'Aucune police régularisable : activez la régularisation dans la police.'],
            'corporate_insurance.label.extract_certified' => ['Estrai i dati certificati da contabilità, paghe e magazzino', 'Extract certified data from accounting, payroll & inventory', 'Zertifizierte Daten aus Buchhaltung, Lohn und Lager extrahieren', 'Extraire les données certifiées de la comptabilité, de la paie et du stock'],
            'corporate_insurance.label.revenue_by_zone' => ['Ricavi certificati per zona geografica', 'Certified revenue by geographic zone', 'Zertifizierter Umsatz nach Region', 'Chiffre d’affaires certifié par zone géographique'],
            'corporate_insurance.label.payroll_by_risk_class' => ['Monte salari lordo per classe di rischio', 'Gross payroll by risk class', 'Bruttolohnsumme nach Risikoklasse', 'Masse salariale brute par classe de risque'],
            'corporate_insurance.label.occupational_basis' => ['Base LAINF / UVG professionale', 'Occupational LAINF / UVG basis', 'Berufsunfall-Basis LAINF / UVG', 'Base LAINF / UVG professionnelle'],
            'corporate_insurance.label.non_occupational_basis' => ['Base non professionale', 'Non-occupational basis', 'Nichtberufsunfall-Basis', 'Base non professionnelle'],
            'corporate_insurance.label.average_inventory' => ['Valore medio delle giacenze', 'Average stock valuation', 'Durchschnittlicher Lagerwert', 'Valeur moyenne du stock'],
            'corporate_insurance.label.inventory_snapshots' => ['Rilevazioni di valorizzazione', 'Valuation snapshots', 'Bewertungsstichtage', 'Relevés de valorisation'],
            'corporate_insurance.label.insured_values' => ['Valori assicurati dei beni', 'Insured asset values', 'Versicherte Werte der Güter', 'Valeurs assurées des biens'],
            'corporate_insurance.label.book_value' => ['Valore contabile', 'Book value', 'Buchwert', 'Valeur comptable'],
            'corporate_insurance.label.payslips_count' => ['Cedolini', 'Payslips', 'Lohnabrechnungen', 'Fiches de paie'],
            'corporate_insurance.label.employees_count' => ['Dipendenti', 'Employees', 'Mitarbeitende', 'Employés'],
            'corporate_insurance.label.manual_overrides' => ['Rettifiche manuali', 'Manual overrides', 'Manuelle Anpassungen', 'Ajustements manuels'],
            'corporate_insurance.label.override_notes' => ['Motivazione delle rettifiche', 'Reason for the overrides', 'Begründung der Anpassungen', 'Motif des ajustements'],
            'corporate_insurance.label.component' => ['Componente', 'Component', 'Komponente', 'Composante'],
            'corporate_insurance.label.declared_base' => ['Base dichiarata', 'Declared base', 'Deklarierte Basis', 'Base déclarée'],
            'corporate_insurance.label.rate_per_mille' => ['Tasso ‰', 'Rate ‰', 'Satz ‰', 'Taux ‰'],
            'corporate_insurance.label.component_premium' => ['Premio del componente', 'Component premium', 'Prämie der Komponente', 'Prime de la composante'],
            'corporate_insurance.label.computed_premium' => ['Premio calcolato', 'Computed premium', 'Berechnete Prämie', 'Prime calculée'],
            'corporate_insurance.label.minimum_applied' => ['Applicato il premio minimo garantito', 'Minimum guaranteed premium applied', 'Garantierte Mindestprämie angewendet', 'Prime minimale garantie appliquée'],
            'corporate_insurance.label.final_premium' => ['Premio definitivo', 'Final premium', 'Definitive Prämie', 'Prime définitive'],
            'corporate_insurance.label.provisional_paid' => ['Premio provvisorio versato', 'Provisional premium paid', 'Bezahlte provisorische Prämie', 'Prime provisoire versée'],
            'corporate_insurance.label.adjustment_delta' => ['Conguaglio (netto)', 'Adjustment (net)', 'Ausgleich (netto)', 'Régularisation (nette)'],
            'corporate_insurance.label.adjustment_tax' => ['Imposta / bollo sul conguaglio', 'Tax / stamp duty on the adjustment', 'Steuer / Stempelabgabe auf dem Ausgleich', 'Taxe / droit de timbre sur la régularisation'],
            'corporate_insurance.label.gross_delta' => ['Conguaglio lordo', 'Gross adjustment', 'Ausgleich brutto', 'Régularisation brute'],
            'corporate_insurance.label.outcome' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'corporate_insurance.label.accrual_entry' => ['Registrazione di competenza', 'Accrual entry', 'Abgrenzungsbuchung', 'Écriture de régularisation'],
            'corporate_insurance.label.accrual_posting_date' => ['Data di registrazione', 'Posting date', 'Buchungsdatum', 'Date de comptabilisation'],
            'corporate_insurance.label.accrual_payable_hint' => ['Premio da pagare: fattura da ricevere.', 'Premium to pay: invoice to receive.', 'Zu zahlende Prämie: erwartete Rechnung.', 'Prime à payer : facture à recevoir.'],
            'corporate_insurance.label.accrual_credit_hint' => ['Premio da recuperare: nota di credito da ricevere.', 'Premium to get back: credit note to receive.', 'Prämie zurück: erwartete Gutschrift.', 'Prime à récupérer : avoir à recevoir.'],
            'corporate_insurance.label.settlement_reference' => ['Riferimento fattura / nota di credito', 'Invoice / credit note reference', 'Referenz der Rechnung / Gutschrift', 'Référence de la facture / de l’avoir'],
            'corporate_insurance.label.extracted_at' => ['Estratto il', 'Extracted on', 'Extrahiert am', 'Extrait le'],
            'corporate_insurance.label.certified_at' => ['Certificato il', 'Certified on', 'Zertifiziert am', 'Certifié le'],
            'corporate_insurance.label.adjustments_history' => ['Regolazioni registrate', 'Recorded adjustments', 'Erfasste Regulierungen', 'Régularisations enregistrées'],
            'corporate_insurance.label.override_unit' => ['Importo corretto', 'Corrected amount', 'Korrigierter Betrag', 'Montant corrigé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function claims(): array
    {
        return [
            'corporate_insurance.label.claim_number' => ['Numero sinistro (compagnia)', 'Claim number (insurer)', 'Schadennummer (Versicherer)', 'Numéro de sinistre (assureur)'],
            'corporate_insurance.label.dossier_code' => ['Pratica', 'Dossier', 'Dossier', 'Dossier'],
            'corporate_insurance.label.direction' => ['Tipo di sinistro', 'Claim direction', 'Schadenart', 'Type de sinistre'],
            'corporate_insurance.label.event_date' => ['Data evento', 'Event date', 'Ereignisdatum', 'Date de l’événement'],
            'corporate_insurance.label.notified_at' => ['Denuncia alla compagnia', 'Notified to insurer', 'Meldung an den Versicherer', 'Déclaré à l’assureur'],
            'corporate_insurance.label.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'corporate_insurance.label.location' => ['Luogo', 'Location', 'Ort', 'Lieu'],
            'corporate_insurance.label.authority_report' => ['Verbale dell’autorità', 'Authority report', 'Behördenprotokoll', 'Procès-verbal de l’autorité'],
            'corporate_insurance.label.authority' => ['Autorità', 'Authority', 'Behörde', 'Autorité'],
            'corporate_insurance.label.report_number' => ['Numero verbale', 'Report number', 'Protokollnummer', 'Numéro du procès-verbal'],
            'corporate_insurance.label.report_date' => ['Data verbale', 'Report date', 'Protokolldatum', 'Date du procès-verbal'],
            'corporate_insurance.label.initial_damage_estimate' => ['Stima iniziale del danno', 'Initial damage estimate', 'Erste Schadenschätzung', 'Estimation initiale du dommage'],
            'corporate_insurance.label.repair_order_reference' => ['Commessa interna di riparazione', 'Internal repair order', 'Interner Reparaturauftrag', 'Ordre de réparation interne'],
            'corporate_insurance.label.cost_center' => ['Centro di costo', 'Cost center', 'Kostenstelle', 'Centre de coûts'],
            'corporate_insurance.label.loss_adjuster' => ['Liquidatore', 'Loss adjuster', 'Schadenregulierer', 'Expert / liquidateur'],
            'corporate_insurance.label.appraisal_recognized_amount' => ['Importo riconosciuto in perizia', 'Amount recognised by the appraisal', 'Im Gutachten anerkannter Betrag', 'Montant reconnu par l’expertise'],
            'corporate_insurance.label.appraisal_date' => ['Data perizia', 'Appraisal date', 'Gutachtendatum', 'Date de l’expertise'],
            'corporate_insurance.label.deductible_applied' => ['Franchigia a carico azienda', 'Deductible borne by the company', 'Selbstbehalt zulasten des Unternehmens', 'Franchise à la charge de l’entreprise'],
            'corporate_insurance.label.uncovered_applied' => ['Scoperto a carico azienda', 'Uncovered share borne by the company', 'Selbstbehalt in Prozent zulasten des Unternehmens', 'Découvert à la charge de l’entreprise'],
            'corporate_insurance.label.retained_total' => ['Totale a carico azienda', 'Total borne by the company', 'Total zulasten des Unternehmens', 'Total à la charge de l’entreprise'],
            'corporate_insurance.label.limit_applied' => ['Applicato massimale o sottolimite', 'Ceiling or sub-limit applied', 'Höchstentschädigung oder Sublimite angewendet', 'Plafond ou sous-limite appliqué'],
            'corporate_insurance.label.net_indemnity_expected' => ['Indennizzo netto liquidato', 'Net indemnity awarded', 'Zugesprochene Nettoentschädigung', 'Indemnité nette allouée'],
            'corporate_insurance.label.indemnity_collected' => ['Indennizzo incassato', 'Indemnity collected', 'Eingegangene Entschädigung', 'Indemnité encaissée'],
            'corporate_insurance.label.indemnity_outstanding' => ['Indennizzo da incassare', 'Indemnity outstanding', 'Ausstehende Entschädigung', 'Indemnité à encaisser'],
            'corporate_insurance.label.repair_cost_total' => ['Costi di riparazione', 'Repair costs', 'Reparaturkosten', 'Coûts de réparation'],
            'corporate_insurance.label.appraisal_fee_total' => ['Spese di perizia', 'Appraisal fees', 'Gutachterkosten', 'Frais d’expertise'],
            'corporate_insurance.label.cost_ledger' => ['Registro costi del sinistro', 'Claim cost ledger', 'Kostenjournal des Schadens', 'Journal des coûts du sinistre'],
            'corporate_insurance.label.cost_type' => ['Tipo di costo', 'Cost type', 'Kostenart', 'Type de coût'],
            'corporate_insurance.label.cost_date' => ['Data', 'Date', 'Datum', 'Date'],
            'corporate_insurance.label.cost_amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'corporate_insurance.label.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'corporate_insurance.label.document_reference' => ['Riferimento documento', 'Document reference', 'Belegreferenz', 'Référence du document'],
            'corporate_insurance.label.documents' => ['Documenti, foto e perizie', 'Documents, photos & appraisals', 'Dokumente, Fotos und Gutachten', 'Documents, photos et expertises'],
            'corporate_insurance.label.attachment_kind' => ['Tipo documento', 'Document kind', 'Dokumentart', 'Type de document'],
            'corporate_insurance.label.uploaded_at' => ['Caricato il', 'Uploaded on', 'Hochgeladen am', 'Téléversé le'],
            'corporate_insurance.label.upload_hint' => ['Trascina qui un file o fai clic per caricarlo (max 20 MB).', 'Drop a file here or click to upload it (max 20 MB).', 'Datei hierher ziehen oder klicken zum Hochladen (max. 20 MB).', 'Déposez un fichier ici ou cliquez pour le téléverser (max 20 Mo).'],
            'corporate_insurance.label.no_documents' => ['Nessun documento caricato.', 'No document uploaded.', 'Keine Dokumente hochgeladen.', 'Aucun document téléversé.'],
            'corporate_insurance.label.no_costs' => ['Nessun costo registrato.', 'No cost recorded.', 'Keine Kosten erfasst.', 'Aucun coût enregistré.'],
            'corporate_insurance.label.deductible_breakdown' => ['Calcolo di franchigia e scoperto', 'Deductible and uncovered share calculation', 'Berechnung von Selbstbehalt', 'Calcul de la franchise et du découvert'],
            'corporate_insurance.label.recognized' => ['Importo riconosciuto', 'Recognised amount', 'Anerkannter Betrag', 'Montant reconnu'],
            'corporate_insurance.label.limit' => ['Massimale o sottolimite', 'Ceiling or sub-limit', 'Höchstentschädigung oder Sublimite', 'Plafond ou sous-limite'],
            'corporate_insurance.label.timeline' => ['Avanzamento della pratica', 'Dossier progress', 'Dossierverlauf', 'Avancement du dossier'],
            'corporate_insurance.label.timeline_opened' => ['Aperta', 'Opened', 'Eröffnet', 'Ouvert'],
            'corporate_insurance.label.timeline_appraisal' => ['Perizia', 'Appraisal', 'Begutachtung', 'Expertise'],
            'corporate_insurance.label.timeline_approved' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvé'],
            'corporate_insurance.label.timeline_settled' => ['Liquidata', 'Settled', 'Abgewickelt', 'Réglé'],
            'corporate_insurance.label.view_table' => ['Tabella', 'Table', 'Tabelle', 'Tableau'],
            'corporate_insurance.label.view_board' => ['Kanban', 'Board', 'Kanban', 'Kanban'],
            'corporate_insurance.label.active_claims' => ['Sinistri attivi (danni subiti)', 'Active claims (damage suffered)', 'Aktive Schäden (erlittener Schaden)', 'Sinistres actifs (dommages subis)'],
            'corporate_insurance.label.passive_claims' => ['Sinistri passivi (responsabilità verso terzi)', 'Passive claims (third party liability)', 'Passive Schäden (Haftung gegenüber Dritten)', 'Sinistres passifs (responsabilité envers des tiers)'],
            'corporate_insurance.label.all_claims' => ['Tutte le pratiche', 'All dossiers', 'Alle Dossiers', 'Tous les dossiers'],
            'corporate_insurance.label.policy' => ['Polizza', 'Policy', 'Police', 'Police'],
            'corporate_insurance.label.rejection_reason' => ['Motivo del rifiuto', 'Rejection reason', 'Ablehnungsgrund', 'Motif du refus'],
            'corporate_insurance.label.approved_on' => ['Data di approvazione', 'Approval date', 'Genehmigungsdatum', 'Date d’approbation'],
            'corporate_insurance.label.received_date' => ['Data incasso', 'Receipt date', 'Eingangsdatum', 'Date d’encaissement'],
            'corporate_insurance.label.received_amount' => ['Importo incassato', 'Amount received', 'Eingegangener Betrag', 'Montant encaissé'],
            'corporate_insurance.label.bank_account' => ['Conto bancario', 'Bank account', 'Bankkonto', 'Compte bancaire'],
            'corporate_insurance.label.settle_modal_title' => ['Registra incasso indennizzo e contabilizza', 'Record indemnity receipt & post to accounting', 'Entschädigungseingang erfassen und buchen', 'Enregistrer l’encaissement de l’indemnité et comptabiliser'],
            'corporate_insurance.label.settle_hint' => ['Chiude il credito verso la compagnia sul conto Risarcimenti assicurativi e riconcilia l’incasso in banca.', 'Closes the insurer receivable booked on the insurance reimbursements account and reconciles the bank receipt.', 'Schliesst die auf dem Konto Versicherungsentschädigungen gebuchte Forderung und gleicht den Bankeingang ab.', 'Solde la créance sur l’assureur comptabilisée au compte Indemnités d’assurance et rapproche l’encaissement bancaire.'],
            'corporate_insurance.label.appraise_modal_title' => ['Registra la perizia del liquidatore', 'Record the loss adjuster appraisal', 'Gutachten des Regulierers erfassen', 'Enregistrer l’expertise du liquidateur'],
            'corporate_insurance.label.claim_form_title' => ['Apri pratica di sinistro', 'Open a claim dossier', 'Schadendossier eröffnen', 'Ouvrir un dossier de sinistre'],
            'corporate_insurance.label.asset_optional' => ['Bene coinvolto (facoltativo)', 'Asset involved (optional)', 'Betroffenes Gut (optional)', 'Bien concerné (facultatif)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'corporate_insurance.action.create_policy' => ['Nuova polizza', 'New policy', 'Neue Police', 'Nouvelle police'],
            'corporate_insurance.action.create_claim' => ['Nuovo sinistro', 'New claim', 'Neuer Schaden', 'Nouveau sinistre'],
            'corporate_insurance.action.create_adjustment' => ['Nuova regolazione', 'New adjustment', 'Neue Regulierung', 'Nouvelle régularisation'],
            'corporate_insurance.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'corporate_insurance.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'corporate_insurance.action.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'corporate_insurance.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'corporate_insurance.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'corporate_insurance.action.confirm_delete' => ['Eliminare definitivamente?', 'Delete for good?', 'Endgültig löschen?', 'Supprimer définitivement ?'],
            'corporate_insurance.action.view' => ['Dettaglio', 'Details', 'Details', 'Détails'],
            'corporate_insurance.action.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'corporate_insurance.action.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'corporate_insurance.action.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'corporate_insurance.action.reset' => ['Azzera filtri', 'Reset filters', 'Filter zurücksetzen', 'Réinitialiser les filtres'],
            'corporate_insurance.action.add' => ['Aggiungi', 'Add', 'Hinzufügen', 'Ajouter'],
            'corporate_insurance.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'corporate_insurance.action.attach' => ['Collega alla polizza', 'Attach to the policy', 'Der Police zuordnen', 'Rattacher à la police'],
            'corporate_insurance.action.detach' => ['Scollega', 'Detach', 'Lösen', 'Détacher'],
            'corporate_insurance.action.detect_gaps' => ['Rileva e assegna beni non assicurati', 'Detect & assign uncovered assets', 'Nicht versicherte Güter erkennen und zuordnen', 'Détecter et affecter les biens non couverts'],
            'corporate_insurance.action.assign_selected' => ['Assegna i beni selezionati', 'Assign the selected assets', 'Ausgewählte Güter zuordnen', 'Affecter les biens sélectionnés'],
            'corporate_insurance.action.generate_schedule' => ['Genera piano di competenza', 'Generate competence plan', 'Abgrenzungsplan erzeugen', 'Générer le plan de rattachement'],
            'corporate_insurance.action.post_pending' => ['Registra i risconti in sospeso in contabilità', 'Post pending deferrals to the ledger', 'Ausstehende Abgrenzungen buchen', 'Comptabiliser les régularisations en attente'],
            'corporate_insurance.action.extract' => ['Estrai i dati certificati', 'Extract certified data', 'Zertifizierte Daten extrahieren', 'Extraire les données certifiées'],
            'corporate_insurance.action.save_draft' => ['Salva bozza', 'Save draft', 'Entwurf speichern', 'Enregistrer le brouillon'],
            'corporate_insurance.action.certify' => ['Certifica', 'Certify', 'Zertifizieren', 'Certifier'],
            'corporate_insurance.action.submit' => ['Segna come inviata alla compagnia', 'Mark as submitted to the insurer', 'Als beim Versicherer eingereicht markieren', 'Marquer comme transmise à l’assureur'],
            'corporate_insurance.action.settle_adjustment' => ['Segna fatturata e regolata', 'Mark as invoiced & settled', 'Als fakturiert und beglichen markieren', 'Marquer comme facturée et réglée'],
            'corporate_insurance.action.post_accrual' => ['Registra la competenza in contabilità', 'Post the accrual to the ledger', 'Abgrenzung im Hauptbuch buchen', 'Comptabiliser la régularisation'],
            'corporate_insurance.action.appraise' => ['Registra perizia', 'Record appraisal', 'Gutachten erfassen', 'Enregistrer l’expertise'],
            'corporate_insurance.action.approve' => ['Approva e contabilizza il credito', 'Approve & book the receivable', 'Genehmigen und Forderung buchen', 'Approuver et comptabiliser la créance'],
            'corporate_insurance.action.reject' => ['Rifiuta', 'Reject', 'Ablehnen', 'Refuser'],
            'corporate_insurance.action.settle_indemnity' => ['Registra incasso indennizzo e contabilizza', 'Record indemnity receipt & post to accounting', 'Entschädigungseingang erfassen und buchen', 'Enregistrer l’encaissement et comptabiliser'],
            'corporate_insurance.action.add_cost' => ['Aggiungi costo', 'Add cost', 'Kosten hinzufügen', 'Ajouter un coût'],
            'corporate_insurance.action.upload' => ['Carica documento', 'Upload document', 'Dokument hochladen', 'Téléverser un document'],
            'corporate_insurance.action.download' => ['Scarica', 'Download', 'Herunterladen', 'Télécharger'],
            'corporate_insurance.label.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'corporate_insurance.label.total' => ['Totale', 'Total', 'Total', 'Total'],
            'corporate_insurance.label.empty' => ['Nessun dato.', 'No data.', 'Keine Daten.', 'Aucune donnée.'],
            'corporate_insurance.label.loading' => ['Caricamento…', 'Loading…', 'Wird geladen…', 'Chargement…'],
            'corporate_insurance.label.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'corporate_insurance.label.no' => ['No', 'No', 'Nein', 'Non'],
            'corporate_insurance.label.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'corporate_insurance.label.days' => ['giorni', 'days', 'Tage', 'jours'],
            'corporate_insurance.label.year' => ['Anno', 'Year', 'Jahr', 'Année'],
            'corporate_insurance.label.select_placeholder' => ['Seleziona…', 'Select…', 'Auswählen…', 'Sélectionner…'],
            'corporate_insurance.message.policy_saved' => ['Polizza salvata.', 'Policy saved.', 'Police gespeichert.', 'Police enregistrée.'],
            'corporate_insurance.message.policy_deleted' => ['Polizza eliminata.', 'Policy deleted.', 'Police gelöscht.', 'Police supprimée.'],
            'corporate_insurance.message.assets_attached' => ['Beni collegati alla polizza.', 'Assets linked to the policy.', 'Güter der Police zugeordnet.', 'Biens liés à la police.'],
            'corporate_insurance.message.asset_detached' => ['Bene scollegato.', 'Asset detached.', 'Gut gelöst.', 'Bien détaché.'],
            'corporate_insurance.message.schedule_generated' => ['Piano di competenza generato.', 'Competence plan generated.', 'Abgrenzungsplan erzeugt.', 'Plan de rattachement généré.'],
            'corporate_insurance.message.deferrals_posted' => ['Risconti registrati in contabilità.', 'Deferrals posted to the ledger.', 'Abgrenzungen gebucht.', 'Régularisations comptabilisées.'],
            'corporate_insurance.message.extracted' => ['Dati certificati estratti.', 'Certified data extracted.', 'Zertifizierte Daten extrahiert.', 'Données certifiées extraites.'],
            'corporate_insurance.message.adjustment_saved' => ['Regolazione salvata.', 'Adjustment saved.', 'Regulierung gespeichert.', 'Régularisation enregistrée.'],
            'corporate_insurance.message.adjustment_deleted' => ['Regolazione eliminata.', 'Adjustment deleted.', 'Regulierung gelöscht.', 'Régularisation supprimée.'],
            'corporate_insurance.message.adjustment_certified' => ['Regolazione certificata.', 'Adjustment certified.', 'Regulierung zertifiziert.', 'Régularisation certifiée.'],
            'corporate_insurance.message.adjustment_submitted' => ['Regolazione inviata alla compagnia.', 'Adjustment submitted to the insurer.', 'Regulierung beim Versicherer eingereicht.', 'Régularisation transmise à l’assureur.'],
            'corporate_insurance.message.adjustment_settled' => ['Regolazione fatturata e regolata.', 'Adjustment invoiced and settled.', 'Regulierung fakturiert und beglichen.', 'Régularisation facturée et réglée.'],
            'corporate_insurance.message.accrual_posted' => ['Competenza registrata in contabilità.', 'Accrual posted to the ledger.', 'Abgrenzung gebucht.', 'Régularisation comptabilisée.'],
            'corporate_insurance.message.claim_saved' => ['Pratica salvata.', 'Dossier saved.', 'Dossier gespeichert.', 'Dossier enregistré.'],
            'corporate_insurance.message.claim_deleted' => ['Pratica eliminata.', 'Dossier deleted.', 'Dossier gelöscht.', 'Dossier supprimé.'],
            'corporate_insurance.message.claim_appraised' => ['Perizia registrata.', 'Appraisal recorded.', 'Gutachten erfasst.', 'Expertise enregistrée.'],
            'corporate_insurance.message.claim_approved' => ['Pratica approvata e credito contabilizzato.', 'Dossier approved and receivable booked.', 'Dossier genehmigt und Forderung gebucht.', 'Dossier approuvé et créance comptabilisée.'],
            'corporate_insurance.message.claim_rejected' => ['Pratica rifiutata.', 'Dossier rejected.', 'Dossier abgelehnt.', 'Dossier refusé.'],
            'corporate_insurance.message.indemnity_settled' => ['Incasso dell’indennizzo registrato.', 'Indemnity receipt recorded.', 'Entschädigungseingang erfasst.', 'Encaissement de l’indemnité enregistré.'],
            'corporate_insurance.message.cost_saved' => ['Costo registrato.', 'Cost recorded.', 'Kosten erfasst.', 'Coût enregistré.'],
            'corporate_insurance.message.cost_deleted' => ['Costo eliminato.', 'Cost deleted.', 'Kosten gelöscht.', 'Coût supprimé.'],
            'corporate_insurance.message.attachment_saved' => ['Documento caricato.', 'Document uploaded.', 'Dokument hochgeladen.', 'Document téléversé.'],
            'corporate_insurance.message.attachment_deleted' => ['Documento eliminato.', 'Document deleted.', 'Dokument gelöscht.', 'Document supprimé.'],
            'corporate_insurance.message.deferrals_result' => ['{posted} mesi registrati, {skipped} già registrati.', '{posted} months posted, {skipped} already posted.', '{posted} Monate gebucht, {skipped} bereits gebucht.', '{posted} mois comptabilisés, {skipped} déjà comptabilisés.'],
            'corporate_insurance.message.load_failed' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Les données n’ont pas pu être chargées.'],
            'corporate_insurance.message.validation_error' => ['Controlla i campi evidenziati.', 'Check the highlighted fields.', 'Prüfen Sie die markierten Felder.', 'Vérifiez les champs signalés.'],
            'corporate_insurance.error.generic' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut.', 'L’opération a échoué. Réessayez.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        $enums = [
            'policy_category' => [
                'RCT_RCO' => ['Responsabilità civile terzi e prestatori (RCT/RCO)', 'General and employer liability (RCT/RCO)', 'Betriebs- und Arbeitgeberhaftpflicht (RCT/RCO)', 'Responsabilité civile générale et employeur (RCT/RCO)'],
                'PRODUCT_LIABILITY' => ['Responsabilità civile prodotti', 'Product liability', 'Produktehaftpflicht', 'Responsabilité civile produits'],
                'PROPERTY_ALL_RISKS' => ['Property all risks (incendio e danni ai beni)', 'Property all risks', 'Sachversicherung (alle Risiken)', 'Dommages aux biens tous risques'],
                'ELECTRONICS' => ['Elettronica', 'Electronics', 'Elektronikversicherung', 'Bris de machines et électronique'],
                'CYBER_RISK' => ['Cyber risk', 'Cyber risk', 'Cyberrisiken', 'Cyber-risques'],
                'FLEET_RCA_KASKO' => ['Flotta (RCA e Kasko)', 'Fleet (motor liability and Kasko)', 'Flotte (Haftpflicht und Kasko)', 'Flotte (RC auto et Casco)'],
                'GOODS_IN_TRANSIT' => ['Merci trasportate', 'Goods in transit', 'Transportversicherung', 'Marchandises transportées'],
                'TRADE_CREDIT' => ['Credito commerciale', 'Trade credit', 'Kreditversicherung', 'Assurance-crédit'],
                'D_AND_O' => ['D&O (amministratori e dirigenti)', 'D&O (directors and officers)', 'D&O (Verwaltungsräte und Geschäftsleitung)', 'D&O (dirigeants et mandataires)'],
                'LAINF_UVG' => ['LAINF / UVG (infortuni sul lavoro)', 'LAINF / UVG (accident insurance)', 'UVG (Unfallversicherung)', 'LAA (assurance-accidents)'],
                'IGM_KTG' => ['IGM / KTG (indennità giornaliera di malattia)', 'IGM / KTG (daily sickness benefit)', 'KTG (Krankentaggeld)', 'IJM (indemnités journalières maladie)'],
                'OTHER' => ['Altro', 'Other', 'Andere', 'Autre'],
            ],
            'policy_status' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'], 'ACTIVE' => ['Attiva', 'Active', 'Aktiv', 'Active'],
                'EXPIRED' => ['Scaduta', 'Expired', 'Abgelaufen', 'Expirée'], 'CANCELLED' => ['Disdetta', 'Cancelled', 'Gekündigt', 'Résiliée'],
            ],
            'payment_frequency' => [
                'ANNUAL' => ['Annuale', 'Annual', 'Jährlich', 'Annuel'], 'SEMI_ANNUAL' => ['Semestrale', 'Semi-annual', 'Halbjährlich', 'Semestriel'],
                'QUARTERLY' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestriel'], 'MONTHLY' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuel'],
            ],
            'jurisdiction' => [
                'CH' => ['Svizzera (CH)', 'Switzerland (CH)', 'Schweiz (CH)', 'Suisse (CH)'], 'IT' => ['Italia (IT)', 'Italy (IT)', 'Italien (IT)', 'Italie (IT)'],
            ],
            'adjustment_basis' => [
                'REVENUE_BY_GEO' => ['Fatturato per area geografica', 'Revenue by geography', 'Umsatz nach Region', 'Chiffre d’affaires par zone géographique'],
                'PAYROLL_BY_RISK_CLASS' => ['Monte salari per classe di rischio', 'Payroll by risk class', 'Lohnsumme nach Risikoklasse', 'Masse salariale par classe de risque'],
                'AVERAGE_INVENTORY_VALUE' => ['Valore medio delle giacenze', 'Average inventory value', 'Durchschnittlicher Lagerwert', 'Valeur moyenne du stock'],
                'ASSET_VALUE' => ['Valore dei beni assicurati', 'Insured asset value', 'Wert der versicherten Güter', 'Valeur des biens assurés'],
            ],
            'adjustment_status' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'], 'CERTIFIED' => ['Certificata', 'Certified', 'Zertifiziert', 'Certifiée'],
                'SUBMITTED' => ['Inviata', 'Submitted', 'Eingereicht', 'Transmise'], 'INVOICED_SETTLED' => ['Fatturata e regolata', 'Invoiced & settled', 'Fakturiert und beglichen', 'Facturée et réglée'],
            ],
            'covered_asset_type' => [
                'fixed_asset' => ['Cespite (Mod 015)', 'Fixed asset (Mod 015)', 'Anlagegut (Mod 015)', 'Immobilisation (Mod 015)'],
                'vehicle' => ['Veicolo (targa / telaio)', 'Fleet vehicle (plate / VIN)', 'Fahrzeug (Kontrollschild / Fahrgestell)', 'Véhicule (plaque / châssis)'],
                'site' => ['Sede o magazzino', 'Site or warehouse', 'Standort oder Lager', 'Site ou entrepôt'],
            ],
            'deferral_status' => [
                'pending' => ['Da registrare', 'Pending', 'Ausstehend', 'En attente'], 'posted' => ['Registrato', 'Posted', 'Gebucht', 'Comptabilisé'],
            ],
            'claim_direction' => [
                'ACTIVE_DAMAGE_SUFFERED' => ['Attivo (danno subito)', 'Active (damage suffered)', 'Aktiv (erlittener Schaden)', 'Actif (dommage subi)'],
                'PASSIVE_THIRD_PARTY_LIABILITY' => ['Passivo (responsabilità verso terzi)', 'Passive (third party liability)', 'Passiv (Haftung gegenüber Dritten)', 'Passif (responsabilité envers des tiers)'],
            ],
            'claim_status' => [
                'OPEN' => ['Aperto', 'Open', 'Offen', 'Ouvert'], 'UNDER_APPRAISAL' => ['In perizia', 'Under appraisal', 'In Begutachtung', 'En expertise'],
                'APPROVED' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'], 'PARTIALLY_SETTLED' => ['Liquidato in parte', 'Partially settled', 'Teilweise abgewickelt', 'Partiellement réglé'],
                'CLOSED' => ['Chiuso', 'Closed', 'Abgeschlossen', 'Clos'], 'REJECTED' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],
            ],
            'claim_cost_type' => [
                'REPAIR_INTERNAL' => ['Commessa interna di riparazione', 'Internal repair order', 'Interner Reparaturauftrag', 'Ordre de réparation interne'],
                'REPAIR_SUPPLIER_INVOICE' => ['Fattura fornitore di riparazione', 'Supplier repair invoice', 'Reparaturrechnung des Lieferanten', 'Facture de réparation du fournisseur'],
                'APPRAISAL_FEE' => ['Spese di perizia', 'Appraisal fee', 'Gutachterkosten', 'Frais d’expertise'],
                'SETTLEMENT_RECEIPT' => ['Incasso indennizzo', 'Indemnity receipt', 'Entschädigungseingang', 'Encaissement d’indemnité'],
                'OTHER' => ['Altro', 'Other', 'Andere', 'Autre'],
            ],
            'geographic_zone' => [
                'CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'], 'IT' => ['Italia', 'Italy', 'Italien', 'Italie'],
                'EU' => ['Altri Paesi UE', 'Other EU countries', 'Übrige EU-Länder', 'Autres pays de l’UE'],
                'USA_CANADA' => ['USA e Canada', 'USA and Canada', 'USA und Kanada', 'États-Unis et Canada'],
                'REST_OF_WORLD' => ['Resto del mondo', 'Rest of the world', 'Übrige Welt', 'Reste du monde'],
            ],
            'risk_class' => [
                'BLUE_COLLAR' => ['Operai', 'Blue-collar', 'Arbeiter', 'Ouvriers'], 'WHITE_COLLAR' => ['Impiegati', 'White-collar', 'Angestellte', 'Employés'],
            ],
            'attachment_kind' => [
                'photo' => ['Foto', 'Photo', 'Foto', 'Photo'], 'appraisal' => ['Perizia', 'Appraisal', 'Gutachten', 'Expertise'], 'invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
                'authority_report' => ['Verbale dell’autorità', 'Authority report', 'Behördenprotokoll', 'Procès-verbal'], 'other' => ['Altro', 'Other', 'Andere', 'Autre'],
            ],
            'currency' => [
                'CHF' => ['CHF', 'CHF', 'CHF', 'CHF'], 'EUR' => ['EUR', 'EUR', 'EUR', 'EUR'],
            ],
            'tax_kind' => [
                'INSURANCE_TAX' => ['Imposta sulle assicurazioni', 'Insurance tax', 'Versicherungssteuer', 'Taxe sur les assurances'],
                'STAMP_DUTY' => ['Tassa di bollo federale', 'Federal stamp duty', 'Eidgenössische Stempelabgabe', 'Droit de timbre fédéral'],
            ],
            'vat_exemption' => [
                'ART_10_N_2_DPR_633_72' => ['Esente IVA art. 10 n. 2 DPR 633/72', 'VAT exempt, art. 10 no. 2 DPR 633/72', 'MWST-befreit nach Art. 10 Nr. 2 DPR 633/72', 'Exonéré de TVA, art. 10 n° 2 DPR 633/72'],
                'ART_21_CPV_2_N_18_LIVA' => ['Esente IVA art. 21 cpv. 2 n. 18 LIVA', 'VAT exempt, art. 21 para. 2 no. 18 LIVA', 'MWST-befreit nach Art. 21 Abs. 2 Ziff. 18 MWSTG', 'Exonéré de TVA, art. 21 al. 2 ch. 18 LTVA'],
            ],
            'direction' => [
                'payable' => ['Premio da pagare', 'Premium to pay', 'Prämie zu bezahlen', 'Prime à payer'], 'credit' => ['Premio da recuperare', 'Premium to get back', 'Prämie zurückzuerhalten', 'Prime à récupérer'],
            ],
        ];

        $definitions = [];

        foreach ($enums as $group => $values) {
            foreach ($values as $value => $tuple) {
                $definitions["corporate_insurance.enum.{$group}.{$value}"] = $tuple;
            }
        }

        return $definitions;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        $errors = [
            'policy_not_found' => ['Polizza non trovata.', 'Policy not found.', 'Police nicht gefunden.', 'Police introuvable.'],
            'policy_closed' => ['La polizza è scaduta o disdetta e non si può modificare.', 'The policy is expired or cancelled and cannot be changed.', 'Die Police ist abgelaufen oder gekündigt und kann nicht geändert werden.', 'La police est expirée ou résiliée et ne peut pas être modifiée.'],
            'policy_period_invalid' => ['La scadenza deve essere successiva alla decorrenza.', 'The expiration must be after the effective date.', 'Das Ablaufdatum muss nach dem Beginn liegen.', 'L’échéance doit être postérieure à la date d’effet.'],
            'policy_has_claims' => ['La polizza ha sinistri e non si può eliminare.', 'The policy has claims and cannot be deleted.', 'Die Police hat Schäden und kann nicht gelöscht werden.', 'La police a des sinistres et ne peut pas être supprimée.'],
            'policy_has_postings' => ['La polizza ha registrazioni contabili e non si può eliminare.', 'The policy has ledger postings and cannot be deleted.', 'Die Police hat Buchungen und kann nicht gelöscht werden.', 'La police a des écritures comptables et ne peut pas être supprimée.'],
            'asset_not_found' => ['Bene non trovato.', 'Asset not found.', 'Gut nicht gefunden.', 'Bien introuvable.'],
            'asset_already_covered' => ['Il bene {asset} è già coperto da questa polizza nello stesso periodo.', 'The asset {asset} is already covered by this policy in the same period.', 'Das Gut {asset} ist von dieser Police im selben Zeitraum bereits gedeckt.', 'Le bien {asset} est déjà couvert par cette police sur la même période.'],
            'cover_not_found' => ['Collegamento non trovato.', 'Cover link not found.', 'Verknüpfung nicht gefunden.', 'Lien de couverture introuvable.'],
            'schedule_exists' => ['Il piano di competenza esiste già: ricostruiscilo se non ci sono mesi registrati.', 'The competence plan already exists: rebuild it when no month is posted.', 'Der Abgrenzungsplan existiert bereits: neu erstellen, solange kein Monat gebucht ist.', 'Le plan de rattachement existe déjà : reconstruisez-le si aucun mois n’est comptabilisé.'],
            'deferral_already_posted' => ['Il piano ha mesi già registrati e non si può ricostruire.', 'The plan has posted months and cannot be rebuilt.', 'Der Plan hat gebuchte Monate und kann nicht neu erstellt werden.', 'Le plan a des mois comptabilisés et ne peut pas être reconstruit.'],
            'premium_missing' => ['La polizza non ha un premio da ripartire.', 'The policy has no premium to spread.', 'Die Police hat keine zu verteilende Prämie.', 'La police n’a pas de prime à répartir.'],
            'fiscal_period' => ['Nessun periodo contabile aperto per la data: {detail}', 'No open fiscal period for the date: {detail}', 'Keine offene Buchungsperiode für das Datum: {detail}', 'Aucune période comptable ouverte pour la date : {detail}'],
            'adjustment_not_found' => ['Regolazione non trovata.', 'Adjustment not found.', 'Regulierung nicht gefunden.', 'Régularisation introuvable.'],
            'adjustment_exists' => ['Esiste già una regolazione per l’esercizio {year}.', 'An adjustment already exists for the year {year}.', 'Für das Jahr {year} besteht bereits eine Regulierung.', 'Une régularisation existe déjà pour l’exercice {year}.'],
            'adjustment_not_draft' => ['La regolazione non è più in bozza.', 'The adjustment is no longer a draft.', 'Die Regulierung ist kein Entwurf mehr.', 'La régularisation n’est plus un brouillon.'],
            'adjustment_not_certified' => ['La regolazione deve essere certificata.', 'The adjustment must be certified.', 'Die Regulierung muss zertifiziert sein.', 'La régularisation doit être certifiée.'],
            'adjustment_not_submitted' => ['La regolazione deve essere inviata alla compagnia.', 'The adjustment must be submitted to the insurer.', 'Die Regulierung muss beim Versicherer eingereicht sein.', 'La régularisation doit être transmise à l’assureur.'],
            'accrual_already_posted' => ['La competenza è già stata registrata.', 'The accrual is already posted.', 'Die Abgrenzung ist bereits gebucht.', 'La régularisation est déjà comptabilisée.'],
            'adjustment_without_delta' => ['Nessun conguaglio da registrare.', 'There is no adjustment to post.', 'Es gibt keinen zu buchenden Ausgleich.', 'Aucune régularisation à comptabiliser.'],
            'policy_not_adjustable' => ['La polizza non è regolabile o mancano base e tasso.', 'The policy is not adjustable or its basis and rate are missing.', 'Die Police ist nicht regulierbar oder Basis und Satz fehlen.', 'La police n’est pas régularisable ou sa base et son taux manquent.'],
            'override_unknown_component' => ['Componente sconosciuta: {component}.', 'Unknown component: {component}.', 'Unbekannte Komponente: {component}.', 'Composante inconnue : {component}.'],
            'override_notes_required' => ['Indica il motivo delle rettifiche manuali.', 'State the reason for the manual overrides.', 'Geben Sie den Grund der manuellen Anpassungen an.', 'Indiquez le motif des ajustements manuels.'],
            'claim_not_found' => ['Pratica non trovata.', 'Dossier not found.', 'Dossier nicht gefunden.', 'Dossier introuvable.'],
            'claim_outside_cover' => ['La data dell’evento è fuori dal periodo della polizza.', 'The event date is outside the policy period.', 'Das Ereignisdatum liegt ausserhalb der Policendauer.', 'La date de l’événement est hors de la période de la police.'],
            'claim_closed' => ['La pratica è chiusa, rifiutata o già avanzata e non si può modificare.', 'The dossier is closed, rejected or too far along to be changed.', 'Das Dossier ist abgeschlossen, abgelehnt oder zu weit fortgeschritten.', 'Le dossier est clos, refusé ou trop avancé pour être modifié.'],
            'claim_not_deletable' => ['Si può eliminare solo una pratica aperta senza costi.', 'Only an open dossier without costs can be deleted.', 'Nur ein offenes Dossier ohne Kosten kann gelöscht werden.', 'Seul un dossier ouvert sans coûts peut être supprimé.'],
            'claim_not_appraised' => ['La pratica deve essere in perizia per essere approvata.', 'The dossier must be under appraisal to be approved.', 'Das Dossier muss in Begutachtung sein, um genehmigt zu werden.', 'Le dossier doit être en expertise pour être approuvé.'],
            'appraisal_missing' => ['Manca la perizia del liquidatore.', 'The loss adjuster appraisal is missing.', 'Das Gutachten des Regulierers fehlt.', 'L’expertise du liquidateur manque.'],
            'claim_not_approved' => ['La pratica deve essere approvata prima di registrare un incasso.', 'The dossier must be approved before a receipt is recorded.', 'Das Dossier muss vor dem Erfassen eines Eingangs genehmigt sein.', 'Le dossier doit être approuvé avant d’enregistrer un encaissement.'],
            'settlement_exceeds_expected' => ['L’incasso supera l’indennizzo ancora da incassare ({outstanding}).', 'The receipt exceeds the indemnity still outstanding ({outstanding}).', 'Der Eingang übersteigt die noch ausstehende Entschädigung ({outstanding}).', 'L’encaissement dépasse l’indemnité encore due ({outstanding}).'],
            'cost_not_found' => ['Costo non trovato.', 'Cost not found.', 'Kosten nicht gefunden.', 'Coût introuvable.'],
            'cost_not_removable' => ['Il costo è registrato in contabilità e non si può rimuovere.', 'The cost is posted to the ledger and cannot be removed.', 'Die Kosten sind gebucht und können nicht entfernt werden.', 'Le coût est comptabilisé et ne peut pas être retiré.'],
            'attachment_not_found' => ['Documento non trovato.', 'Document not found.', 'Dokument nicht gefunden.', 'Document introuvable.'],
        ];

        $definitions = [];

        foreach ($errors as $code => $tuple) {
            $definitions["corporate_insurance.error.{$code}"] = $tuple;
        }

        return $definitions;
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
