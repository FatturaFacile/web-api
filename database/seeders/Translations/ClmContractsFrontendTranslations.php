<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Quad-lingual UI dictionary for Mod 098 — Contract Lifecycle Management (CLM).
 * Each entry is [it, en, de, fr]. Legal acronyms (CLM, Art. 1341 c.c., CO/OR, CH_LIK, ISTAT FOI, PEC, eIDAS, ZertES, RRULE) stay untranslated.
 */
final class ClmContractsFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::statusesAndEnums(),
            self::radarAndRepository(),
            self::drawerAndDetail(),
            self::signatureAndNotice(),
            self::obligationsAndVersions(),
            self::linksAndClauseLibrary(),
            self::messagesAndValidation(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.CLM' => ['Gestione Contratti (CLM)', 'Contract Lifecycle (CLM)', 'Vertragslebenszyklus (CLM)', 'Cycle de vie des contrats (CLM)'],
            'NAV.CLM_REPOSITORY' => ['Repository Contratti & Radar', 'Contract Repository & Radar', 'Vertragsarchiv & Radar', 'Référentiel Contrats & Radar'],
            'NAV.CLM_DETAIL' => ['Dettaglio Contratto 360°', 'Contract 360° Detail', 'Vertragsdetail 360°', 'Détail Contrat 360°'],
            'NAV.CLM_CLAUSE_LIBRARY' => ['Libreria Clausole', 'Clause Library', 'Klauselbibliothek', 'Bibliothèque de clauses'],
            'PAGE_TITLE.CLM_REPOSITORY' => ['Gestione del Ciclo di Vita dei Contratti (CLM)', 'Contract Lifecycle Management (CLM)', 'Vertragslebenszyklus-Management (CLM)', 'Gestion du cycle de vie des contrats (CLM)'],
            'PAGE_TITLE.CLM_DETAIL' => ['Fascicolo Contratto 360°', 'Contract 360° Dossier', 'Vertragsdossier 360°', 'Dossier Contrat 360°'],
            'PAGE_TITLE.CLM_CLAUSE_LIBRARY' => ['Libreria Clausole & Art. 1341 c.c.', 'Clause Library & Art. 1341 c.c.', 'Klauselbibliothek & Art. 1341 c.c.', 'Bibliothèque de clauses & Art. 1341 c.c.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function statusesAndEnums(): array
    {
        return [
            'CLM.STATUS.Draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'CLM.STATUS.InNegotiation' => ['In Negoziazione', 'In Negotiation', 'In Verhandlung', 'En négociation'],
            'CLM.STATUS.PendingSignature' => ['In Attesa di Firma', 'Pending Signature', 'Unterschrift ausstehend', 'En attente de signature'],
            'CLM.STATUS.Active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'CLM.STATUS.NoticeGiven' => ['Disdetta Inviata', 'Notice Given', 'Kündigung eingereicht', 'Résiliation notifiée'],
            'CLM.STATUS.Expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            'CLM.STATUS.Terminated' => ['Cessato', 'Terminated', 'Beendet', 'Résilié'],

            'CLM.COUNTERPARTY_TYPE.Customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'CLM.COUNTERPARTY_TYPE.Vendor' => ['Fornitore', 'Vendor', 'Lieferant', 'Fournisseur'],
            'CLM.COUNTERPARTY_TYPE.Landlord' => ['Locatore', 'Landlord', 'Vermieter', 'Bailleur'],
            'CLM.COUNTERPARTY_TYPE.Insurer' => ['Assicuratore', 'Insurer', 'Versicherer', 'Assureur'],
            'CLM.COUNTERPARTY_TYPE.Partner' => ['Partner', 'Partner', 'Partner', 'Partenaire'],

            'CLM.CATEGORY.SalesMsa' => ['Accordo Quadro Vendita (MSA)', 'Sales MSA', 'Rahmenvertrag Verkauf (MSA)', 'Contrat-cadre vente (MSA)'],
            'CLM.CATEGORY.SaaSSubscription' => ['Abbonamento SaaS / Licenze', 'SaaS Subscription', 'SaaS-Abonnement', 'Abonnement SaaS'],
            'CLM.CATEGORY.SupplierFramework' => ['Contratto Quadro Fornitura', 'Supplier Framework', 'Lieferantenrahmenvertrag', 'Contrat-cadre fournisseur'],
            'CLM.CATEGORY.FacilityLease' => ['Locazione Immobiliare', 'Facility Lease', 'Mietvertrag Räumlichkeiten', 'Bail immobilier'],
            'CLM.CATEGORY.Insurance' => ['Polizza Assicurativa', 'Insurance Policy', 'Versicherungspolice', 'Police d’assurance'],
            'CLM.CATEGORY.Maintenance' => ['Manutenzione & SLA', 'Maintenance', 'Wartung & Service', 'Maintenance'],

            'CLM.RENEWAL_TYPE.FixedTerm' => ['Termine Fisso', 'Fixed Term', 'Befristet', 'Durée déterminée'],
            'CLM.RENEWAL_TYPE.AutoRenewEvergreen' => ['Tacito Rinnovo (Evergreen)', 'Auto-Renew (Evergreen)', 'Stillschweigende Verlängerung', 'Reconduction tacite'],
            'CLM.RENEWAL_TYPE.Perpetual' => ['Tempo Indeterminato', 'Perpetual', 'Unbefristet', 'Durée indéterminée'],

            'CLM.INDEXATION_RULE.None' => ['Nessuna Indicizzazione', 'None', 'Keine Indexierung', 'Aucune indexation'],
            'CLM.INDEXATION_RULE.CH_LIK' => ['CH LIK (Indice Prezzi al Consumo)', 'CH LIK (Swiss CPI)', 'CH LIK (Landesindex)', 'CH IPC / LIK'],
            'CLM.INDEXATION_RULE.IT_ISTAT_FOI' => ['IT ISTAT FOI', 'IT ISTAT FOI', 'IT ISTAT FOI', 'IT ISTAT FOI'],

            'CLM.GOVERNING_LAW.CH_OR' => ['Diritto Svizzero (CO / OR)', 'Swiss Law (CO / OR)', 'Schweizer Recht (OR)', 'Droit suisse (CO)'],
            'CLM.GOVERNING_LAW.IT_CC' => ['Diritto Italiano (Codice Civile)', 'Italian Law (Civil Code)', 'Italienisches Recht (ZGB)', 'Droit italien (Code civil)'],
            'CLM.GOVERNING_LAW.OTHER' => ['Altra Giurisdizione', 'Other Jurisdiction', 'Andere Rechtsordnung', 'Autre juridiction'],

            'CLM.OBLIGATION_TYPE.Deliverable' => ['Deliverable / Consegna', 'Deliverable', 'Liefergegenstand', 'Livrable'],
            'CLM.OBLIGATION_TYPE.InsuranceCertificateRenewal' => ['Rinnovo Certificato Assicurativo', 'Insurance Certificate Renewal', 'Erneuerung Versicherungsnachweis', 'Renouvellement attestation assurance'],
            'CLM.OBLIGATION_TYPE.PriceReview' => ['Revisione Prezzi', 'Price Review', 'Preisüberprüfung', 'Révision des prix'],
            'CLM.OBLIGATION_TYPE.AuditRight' => ['Diritto di Audit', 'Audit Right', 'Prüfungsrecht', 'Droit d’audit'],
            'CLM.OBLIGATION_TYPE.MinimumVolumeCommitment' => ['Impegno Volume Minimo', 'Minimum Volume Commitment', 'Mindestabnahmeverpflichtung', 'Engagement de volume minimal'],

            'CLM.OBLIGATION_STATUS.Pending' => ['In Attesa', 'Pending', 'Ausstehend', 'En attente'],
            'CLM.OBLIGATION_STATUS.InProgress' => ['In Corso', 'In Progress', 'In Bearbeitung', 'En cours'],
            'CLM.OBLIGATION_STATUS.Completed' => ['Completata', 'Completed', 'Abgeschlossen', 'Terminée'],
            'CLM.OBLIGATION_STATUS.Overdue' => ['Scaduta', 'Overdue', 'Überfällig', 'En retard'],
            'CLM.OBLIGATION_STATUS.Waived' => ['Derogata', 'Waived', 'Verzichtet', 'Levée'],

            'CLM.CLAUSE_CATEGORY.PaymentTerms' => ['Termini di Pagamento', 'Payment Terms', 'Zahlungsbedingungen', 'Conditions de paiement'],
            'CLM.CLAUSE_CATEGORY.AutoRenewal' => ['Tacito Rinnovo', 'Auto-Renewal', 'Stillschweigende Verlängerung', 'Reconduction tacite'],
            'CLM.CLAUSE_CATEGORY.LiabilityCap' => ['Limitazione di Responsabilità', 'Liability Cap', 'Haftungsbegrenzung', 'Plafond de responsabilité'],
            'CLM.CLAUSE_CATEGORY.Jurisdiction' => ['Foro Competente', 'Jurisdiction', 'Gerichtsstand', 'For juridique'],
            'CLM.CLAUSE_CATEGORY.SLA' => ['Livelli di Servizio (SLA)', 'Service Level (SLA)', 'Service Level (SLA)', 'Niveaux de service (SLA)'],
            'CLM.CLAUSE_CATEGORY.Indexation' => ['Clausola di Indicizzazione', 'Indexation', 'Indexierungsklausel', 'Clause d’indexation'],
            'CLM.CLAUSE_CATEGORY.Confidentiality' => ['Riservatezza (NDA)', 'Confidentiality', 'Vertraulichkeit', 'Confidentialité'],
            'CLM.CLAUSE_CATEGORY.Termination' => ['Recesso e Disdetta', 'Termination', 'Kündigung', 'Résiliation'],
            'CLM.CLAUSE_CATEGORY.Other' => ['Altro', 'Other', 'Sonstiges', 'Autre'],

            'CLM.LINKED_MODULE.MOD_039_SUBSCRIPTION' => ['Mod 039 — Abbonamenti Ricorrenti', 'Mod 039 — Recurring Subscriptions', 'Mod 039 — Wiederkehrende Abos', 'Mod 039 — Abonnements récurrents'],
            'CLM.LINKED_MODULE.MOD_049_BLANKET_PO' => ['Mod 049 — Ordini Aperti Acquisto', 'Mod 049 — Blanket Purchase Orders', 'Mod 049 — Rahmenbestellungen', 'Mod 049 — Commandes ouvertes'],
            'CLM.LINKED_MODULE.MOD_015_VENDOR_BILL' => ['Mod 015 — Fatture Fornitori', 'Mod 015 — Vendor Bills', 'Mod 015 — Lieferantenrechnungen', 'Mod 015 — Factures fournisseurs'],
            'CLM.LINKED_MODULE.MOD_022_ACCRUAL' => ['Mod 022 — Ratei e Risconti', 'Mod 022 — Accruals & Deferrals', 'Mod 022 — Rechnungsabgrenzungen', 'Mod 022 — Régularisations'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function radarAndRepository(): array
    {
        return [
            'CLM.RADAR.TITLE' => ['Radar Scadenze Disdetta', 'Cancellation Deadline Radar', 'Kündigungsfristen-Radar', 'Radar des échéances de résiliation'],
            'CLM.RADAR.CRITICAL_30' => ['Critico (<= 30 gg)', 'Critical (<= 30d)', 'Kritisch (<= 30 T.)', 'Critique (<= 30 j)'],
            'CLM.RADAR.WARNING_60' => ['Attenzione (31–60 gg)', 'Warning (31–60d)', 'Warnung (31–60 T.)', 'Attention (31–60 j)'],
            'CLM.RADAR.WATCH_90' => ['Monitoraggio (61–90 gg)', 'Watch (61–90d)', 'Beobachtung (61–90 T.)', 'Veille (61–90 j)'],
            'CLM.RADAR.OVERDUE_OBLIGATIONS' => ['Obbligazioni Scadute', 'Overdue Obligations', 'Überfällige Pflichten', 'Obligations en retard'],
            'CLM.RADAR.DAYS_LEFT' => ['{{days}} gg rimasti', '{{days}}d left', 'noch {{days}} T.', '{{days}} j restants'],
            'CLM.RADAR.OVERDUE_BADGE' => ['Scaduta', 'Past Due', 'Überfällig', 'Échue'],
            'CLM.RADAR.CLEAR_FILTER' => ['Mostra tutti', 'Show all', 'Alle anzeigen', 'Tout afficher'],

            'CLM.ACTION.NEW_CONTRACT' => ['Nuovo Contratto', 'New Contract', 'Neuer Vertrag', 'Nouveau contrat'],
            'CLM.ACTION.CLAUSE_LIBRARY' => ['Libreria Clausole', 'Clause Library', 'Klauselbibliothek', 'Bibliothèque de clauses'],
            'CLM.ACTION.VIEW_DETAIL' => ['Apri Fascicolo', 'Open Dossier', 'Dossier öffnen', 'Ouvrir le dossier'],
            'CLM.ACTION.RESET_FILTERS' => ['Ripristina filtri', 'Reset filters', 'Filter zurücksetzen', 'Réinitialiser'],
            'CLM.ACTION.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'CLM.ACTION.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'CLM.ACTION.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'CLM.ACTION.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],

            'CLM.FILTER.SEARCH_PLACEHOLDER' => ['Cerca numero, titolo o controparte...', 'Search number, title or counterparty...', 'Nummer, Titel oder Vertragspartner suchen...', 'Rechercher numéro, titre ou tiers...'],
            'CLM.FILTER.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'CLM.FILTER.CATEGORY' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'CLM.FILTER.COUNTERPARTY_TYPE' => ['Tipo Controparte', 'Counterparty Type', 'Partnertyp', 'Type de tiers'],
            'CLM.FILTER.INDEXATION' => ['Indicizzazione', 'Indexation', 'Indexierung', 'Indexation'],

            'CLM.TABLE.NUMBER' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'CLM.TABLE.TITLE' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'CLM.TABLE.COUNTERPARTY' => ['Controparte', 'Counterparty', 'Vertragspartner', 'Contrepartie'],
            'CLM.TABLE.CATEGORY' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'CLM.TABLE.CANCELLATION_DEADLINE' => ['Termine Disdetta', 'Last Cancellation Date', 'Kündigungsfrist', 'Date limite résiliation'],
            'CLM.TABLE.VALUE' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'CLM.TABLE.INDEXATION' => ['Indice', 'Index', 'Index', 'Indice'],
            'CLM.TABLE.DOUBLE_SIGN' => ['Art. 1341', 'Art. 1341', 'Art. 1341', 'Art. 1341'],
            'CLM.TABLE.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'CLM.TABLE.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'CLM.EMPTY.CONTRACTS' => ['Nessun contratto trovato', 'No contracts found', 'Keine Verträge gefunden', 'Aucun contrat trouvé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function drawerAndDetail(): array
    {
        return [
            'CLM.DRAWER.CREATE_TITLE' => ['Nuovo Contratto da Modello', 'Draft Contract from Template', 'Vertrag aus Vorlage entwerfen', 'Rédiger un contrat depuis un modèle'],
            'CLM.DRAWER.EDIT_TITLE' => ['Modifica Contratto', 'Edit Contract', 'Vertrag bearbeiten', 'Modifier le contrat'],
            'CLM.FIELD.CONTRACT_NUMBER' => ['Numero Contratto (opzionale, auto-generato)', 'Contract Number (optional, auto-generated)', 'Vertragsnummer (optional, automatisch)', 'Numéro de contrat (optionnel, auto)'],
            'CLM.FIELD.TITLE' => ['Titolo Contratto', 'Contract Title', 'Vertragstitel', 'Titre du contrat'],
            'CLM.FIELD.DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'CLM.FIELD.COUNTERPARTY_TYPE' => ['Tipo Controparte', 'Counterparty Type', 'Vertragspartnertyp', 'Type de contrepartie'],
            'CLM.FIELD.COUNTERPARTY_NAME' => ['Nome Controparte', 'Counterparty Name', 'Name des Vertragspartners', 'Nom de la contrepartie'],
            'CLM.FIELD.CATEGORY' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'CLM.FIELD.GOVERNING_LAW' => ['Legge Applicabile', 'Governing Law', 'Anwendbares Recht', 'Droit applicable'],
            'CLM.FIELD.EFFECTIVE_DATE' => ['Data Decorrenza', 'Effective Date', 'Inkrafttreten', 'Date d’effet'],
            'CLM.FIELD.INITIAL_END_DATE' => ['Data Scadenza Iniziale', 'Initial End Date', 'Erstes Vertragsende', 'Date de fin initiale'],
            'CLM.FIELD.RENEWAL_TYPE' => ['Tipo Rinnovo', 'Renewal Type', 'Verlängerungsart', 'Type de renouvellement'],
            'CLM.FIELD.RENEWAL_TERM_MONTHS' => ['Durata Rinnovo (mesi)', 'Renewal Term (months)', 'Verlängerungsdauer (Monate)', 'Durée de renouvellement (mois)'],
            'CLM.FIELD.TERMINATION_NOTICE_DAYS' => ['Preavviso Disdetta (giorni)', 'Termination Notice (days)', 'Kündigungsfrist (Tage)', 'Préavis de résiliation (jours)'],
            'CLM.FIELD.LAST_CANCELLATION_PREVIEW' => ['Data Limite Disdetta Calcolata', 'Computed Last Valid Cancellation Date', 'Berechnetes letztes Kündigungsdatum', 'Date limite de résiliation calculée'],
            'CLM.FIELD.TOTAL_VALUE' => ['Valore Totale Contratto', 'Total Contract Value', 'Gesamtvertragswert', 'Valeur totale du contrat'],
            'CLM.FIELD.CURRENCY' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'CLM.FIELD.INDEXATION_RULE' => ['Regola Indicizzazione', 'Indexation Rule', 'Indexierungsregel', 'Règle d’indexation'],
            'CLM.FIELD.INDEXATION_PCT' => ['Percentuale Indicizzazione (%)', 'Indexation Percentage (%)', 'Indexierungssatz (%)', 'Taux d’indexation (%)'],
            'CLM.FIELD.CLAUSE_TEMPLATES' => ['Clausole da Libreria', 'Clause Templates', 'Klauselvorlagen', 'Modèles de clauses'],
            'CLM.FIELD.REQUIRES_DOUBLE_SIGN' => ['Richiede Doppia Firma (Art. 1341 c.c.)', 'Requires Double Signature (Art. 1341 c.c.)', 'Doppelte Unterschrift erforderlich (Art. 1341 c.c.)', 'Double signature requise (Art. 1341 c.c.)'],

            'CLM.ART1341.BADGE' => ['Doppia Firma Art. 1341 c.c.', 'Art. 1341 Double Signature', 'Doppelunterschrift Art. 1341', 'Double signature Art. 1341'],
            'CLM.ART1341.ONEROUS_TAG' => ['Clausola Vessatoria (Art. 1341 c.c.)', 'Onerous Clause (Art. 1341 c.c.)', 'Belastende Klausel (Art. 1341 c.c.)', 'Clause abusive (Art. 1341 c.c.)'],
            'CLM.ART1341.AUTO_TRIGGERED_BANNER' => ['Sono presenti clausole vessatorie: la procedura di firma elettronica richiederà una seconda sottoscrizione distinta ai sensi degli artt. 1341–1342 c.c.', 'Onerous clauses selected: e-signature will enforce a distinct second signature under Italian Civil Code Art. 1341–1342.', 'Belastende Klauseln ausgewählt: Die E-Signatur erzwingt eine separate zweite Unterschrift gemäss Art. 1341–1342 c.c.', 'Clauses léonines sélectionnées : la signature électronique exigera une seconde signature distincte selon l’art. 1341–1342 c.c.'],

            'CLM.TAB.OVERVIEW' => ['Panoramica & Clausole', 'Overview & Clauses', 'Übersicht & Klauseln', 'Aperçu & Clauses'],
            'CLM.TAB.OBLIGATIONS' => ['Obbligazioni & Compliance', 'Obligations & Compliance', 'Pflichten & Compliance', 'Obligations & Conformité'],
            'CLM.TAB.VERSIONS' => ['Cronologia Versioni (Mod 007)', 'Version History (Mod 007)', 'Versionshistorie (Mod 007)', 'Historique des versions (Mod 007)'],
            'CLM.TAB.LINKED_RECORDS' => ['Finanza & Moduli Collegati', 'Linked Financials & Ops', 'Verknüpfte Finanzen & Module', 'Finances & Modules liés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function signatureAndNotice(): array
    {
        return [
            'CLM.SIGN.SECTION_TITLE' => ['Flusso Firma Elettronica (Mod 036)', 'E-Signature Workflow (Mod 036)', 'E-Signatur-Workflow (Mod 036)', 'Workflow signature électronique (Mod 036)'],
            'CLM.SIGN.SEND_BTN' => ['Invia alla Firma', 'Send for E-Signature', 'Zur Signatur senden', 'Envoyer pour signature'],
            'CLM.SIGN.PRIMARY_BTN' => ['Registra Firma Principale', 'Record Primary Signature', 'Hauptunterschrift erfassen', 'Enregistrer signature principale'],
            'CLM.SIGN.DOUBLE_BTN' => ['Esegui Doppia Firma Art. 1341 c.c.', 'Sign Art. 1341 Double Signature', 'Zweite Unterschrift Art. 1341 leisten', 'Signer double signature Art. 1341'],
            'CLM.SIGN.SIGNER_NAME' => ['Nome Firmatario', 'Signer Name', 'Name des Unterzeichners', 'Nom du signataire'],
            'CLM.SIGN.SIGNER_EMAIL' => ['Email Firmatario', 'Signer Email', 'E-Mail des Unterzeichners', 'E-mail du signataire'],
            'CLM.SIGN.JURISDICTION' => ['Giurisdizione Firma', 'Signature Jurisdiction', 'Signatur-Rechtsraum', 'Juridiction de signature'],
            'CLM.SIGN.ART1341_CONFIRM_LABEL' => ['Dichiaro di aver letto e di approvare specificamente per iscritto, ai sensi degli artt. 1341 e 1342 c.c., le clausole vessatorie sopra elencate.', 'I explicitly acknowledge and specifically approve in writing the onerous clauses listed above pursuant to Art. 1341–1342 c.c.', 'Ich bestätige ausdrücklich und genehmige schriftlich die oben aufgeführten belastenden Klauseln gemäss Art. 1341–1342 c.c.', 'Je reconnais et approuve expressément par écrit les clauses léonines énumérées ci-dessus conformément aux art. 1341–1342 c.c.'],

            'CLM.NOTICE.BTN' => ['Registra Disdetta', 'Record Termination Notice', 'Kündigung erfassen', 'Enregistrer la résiliation'],
            'CLM.NOTICE.SENT_DATE' => ['Data Invio Disdetta', 'Notice Sent Date', 'Versanddatum Kündigung', 'Date d’envoi du préavis'],
            'CLM.NOTICE.METHOD' => ['Canale di Invio', 'Notice Method', 'Versandweg', 'Canal d’envoi'],
            'CLM.NOTICE.PROTOCOL' => ['Riferimento Protocollo / Ricevuta', 'Protocol / Receipt Reference', 'Protokoll- / Empfangsreferenz', 'Référence protocole / accusé'],
            'CLM.NOTICE.LATE_WARNING' => ['Attenzione: la data di invio è successiva alla data limite di disdetta!', 'Warning: notice date is past the last valid cancellation date!', 'Warnung: Das Versanddatum liegt nach der letzten gültigen Kündigungsfrist!', 'Attention : la date d’envoi est postérieure à la date limite de résiliation !'],

            'CLM.RENEW.BTN' => ['Rinnova & Indicizza', 'Renew & Index', 'Verlängern & Indexieren', 'Renouveler & Indexer'],
            'CLM.RENEW.NEW_END_DATE' => ['Nuova Data Scadenza (opzionale se durata rinnovo impostata)', 'New End Date (optional if renewal term set)', 'Neues Enddatum (optional bei Laufzeit)', 'Nouvelle date de fin (optionnel si durée définie)'],
            'CLM.RENEW.INDEX_PCT' => ['Variazione Indice Applicata (%)', 'Applied Indexation (%)', 'Angewandte Indexierung (%)', 'Variation d’indice appliquée (%)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function obligationsAndVersions(): array
    {
        return [
            'CLM.OBL.ADD_BTN' => ['Nuova Obbligazione', 'Add Obligation', 'Pflicht hinzufügen', 'Ajouter une obligation'],
            'CLM.OBL.COMPLETE_BTN' => ['Completa', 'Complete', 'Abschliessen', 'Terminer'],
            'CLM.OBL.WAIVE_BTN' => ['Deroga', 'Waive', 'Verzichten', 'Lever'],
            'CLM.OBL.TITLE' => ['Titolo Obbligazione', 'Obligation Title', 'Titel der Pflicht', 'Titre de l’obligation'],
            'CLM.OBL.TYPE' => ['Tipologia', 'Type', 'Typ', 'Type'],
            'CLM.OBL.DUE_DATE' => ['Scadenza', 'Due Date', 'Fälligkeitsdatum', 'Échéance'],
            'CLM.OBL.RECURRENCE' => ['Ricorrenza (RRULE)', 'Recurrence (RRULE)', 'Wiederholung (RRULE)', 'Récurrence (RRULE)'],
            'CLM.OBL.EVIDENCE_ID' => ['ID Documento Evidenza (opzionale)', 'Evidence Document ID (optional)', 'Nachweisdokument-ID (optional)', 'ID document justificatif (optionnel)'],
            'CLM.OBL.NOTES' => ['Note di Completamento', 'Completion Notes', 'Abschlussnotizen', 'Notes d’exécution'],
            'CLM.OBL.COMPLIANCE_RATE' => ['Tasso di Conformità', 'Compliance Rate', 'Erfüllungsquote', 'Taux de conformité'],
            'CLM.OBL.EMPTY' => ['Nessuna obbligazione registrata', 'No obligations recorded', 'Keine Pflichten erfasst', 'Aucune obligation enregistrée'],

            'CLM.VER.ADD_BTN' => ['Nuovo Snapshot Versione', 'Snapshot Version', 'Version erfassen', 'Créer un instantané'],
            'CLM.VER.SUMMARY' => ['Riepilogo Modifiche', 'Change Summary', 'Änderungszusammenfassung', 'Résumé des modifications'],
            'CLM.VER.HASH' => ['Hash Integrità (SHA-256)', 'Integrity Hash (SHA-256)', 'Integritäts-Hash (SHA-256)', 'Empreinte (SHA-256)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function linksAndClauseLibrary(): array
    {
        return [
            'CLM.LINKS.ATTACH_BTN' => ['Collega Record ERP', 'Link ERP Record', 'ERP-Datensatz verknüpfen', 'Lier un enregistrement ERP'],
            'CLM.LINKS.DETACH_BTN' => ['Scollega', 'Detach', 'Trennen', 'Détacher'],
            'CLM.LINKS.MODULE' => ['Modulo ERP', 'ERP Module', 'ERP-Modul', 'Module ERP'],
            'CLM.LINKS.ENTITY_ID' => ['UUID Record Collegato', 'Linked Record UUID', 'UUID des verknüpften Datensatzes', 'UUID de l’enregistrement lié'],
            'CLM.LINKS.SYNC_INDEXATION' => ['Propaga Indicizzazione', 'Propagate Indexation', 'Indexierung weitergeben', 'Propager l’indexation'],
            'CLM.LINKS.BURN_DOWN' => ['Consumo Valore Contratto', 'Contract Value Burn-down', 'Vertragsverbrauch', 'Consommation du contrat'],
            'CLM.LINKS.CONSUMED' => ['Consumato', 'Consumed', 'Verbraucht', 'Consommé'],
            'CLM.LINKS.REMAINING' => ['Residuo', 'Remaining', 'Verbleibend', 'Restant'],
            'CLM.LINKS.EMPTY' => ['Nessun modulo esterno collegato', 'No external modules linked', 'Keine externen Module verknüpft', 'Aucun module externe lié'],

            'CLM.CLAUSE_LIB.CREATE_BTN' => ['Nuova Clausola', 'New Clause Template', 'Neue Klauselvorlage', 'Nouveau modèle de clause'],
            'CLM.CLAUSE_LIB.CODE' => ['Codice Clausola', 'Clause Code', 'Klauselcode', 'Code clause'],
            'CLM.CLAUSE_LIB.BODY' => ['Testo Clausola', 'Clause Body', 'Klauseltext', 'Corps de la clause'],
            'CLM.CLAUSE_LIB.GLOBAL_BADGE' => ['Sistema (Globale)', 'System (Global)', 'System (Global)', 'Système (Global)'],
            'CLM.CLAUSE_LIB.TENANT_BADGE' => ['Personalizzata', 'Custom', 'Benutzerdefiniert', 'Personnalisée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messagesAndValidation(): array
    {
        return [
            'CLM.MSG.DRAFT_CREATED' => ['Contratto creato in bozza', 'Contract drafted successfully', 'Vertragsentwurf erstellt', 'Contrat rédigé avec succès'],
            'CLM.MSG.UPDATED' => ['Contratto aggiornato e nuova versione salvata', 'Contract updated and version recorded', 'Vertrag aktualisiert und Version gespeichert', 'Contrat mis à jour et version enregistrée'],
            'CLM.MSG.SENT_FOR_SIGNATURE' => ['Contratto inviato alla firma elettronica', 'Contract sent for e-signature', 'Vertrag zur E-Signatur gesendet', 'Contrat envoyé pour signature électronique'],
            'CLM.MSG.PRIMARY_SIGNED' => ['Firma principale registrata', 'Primary signature recorded', 'Hauptunterschrift erfasst', 'Signature principale enregistrée'],
            'CLM.MSG.DOUBLE_SIGNED' => ['Doppia firma Art. 1341 c.c. completata — contratto attivo', 'Art. 1341 double signature completed — contract active', 'Doppelunterschrift Art. 1341 abgeschlossen — Vertrag aktiv', 'Double signature Art. 1341 terminée — contrat actif'],
            'CLM.MSG.NOTICE_RECORDED' => ['Disdetta registrata correttamente', 'Termination notice recorded', 'Kündigung erfolgreich erfasst', 'Résiliation enregistrée'],
            'CLM.MSG.RENEWED' => ['Rinnovo e indicizzazione eseguiti', 'Renewal and indexation executed', 'Verlängerung und Indexierung durchgeführt', 'Renouvellement et indexation effectués'],
            'CLM.MSG.OBLIGATION_SAVED' => ['Obbligazione salvata', 'Obligation saved', 'Pflicht gespeichert', 'Obligation enregistrée'],
            'CLM.MSG.OBLIGATION_COMPLETED' => ['Obbligazione completata', 'Obligation completed', 'Pflicht abgeschlossen', 'Obligation terminée'],
            'CLM.MSG.LINK_ATTACHED' => ['Record collegato al contratto', 'Record linked to contract', 'Datensatz mit Vertrag verknüpft', 'Enregistrement lié au contrat'],
            'CLM.MSG.LINK_DETACHED' => ['Collegamento rimosso', 'Link detached', 'Verknüpfung entfernt', 'Lien supprimé'],
            'CLM.MSG.CLAUSE_SAVED' => ['Clausola salvata', 'Clause template saved', 'Klauselvorlage gespeichert', 'Modèle de clause enregistré'],
            'CLM.MSG.CLAUSE_DELETED' => ['Clausola eliminata', 'Clause template deleted', 'Klauselvorlage gelöscht', 'Modèle de clause supprimé'],
            'CLM.ERR.LOAD_FAILED' => ['Impossibile caricare i dati CLM', 'Failed to load CLM data', 'CLM-Daten konnten nicht geladen werden', 'Impossible de charger les données CLM'],
            'CLM.ERR.ACTION_FAILED' => ['Operazione non riuscita', 'Operation failed', 'Vorgang fehlgeschlagen', 'Échec de l’opération'],
        ];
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
