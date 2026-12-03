<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the intellectual property module (Mod 384): IP portfolio (IPI, UIBM, EPO, EUIPO, WIPO), annuities and renewals,
 * employee inventor awards, licensing agreements with the royalty engine and the Patent Box CH / IT compliance cockpit, plus the
 * labels of every code the API reports (enums, error codes, timeline events) and the 45 Nice classes.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal acronyms (SDI, PEC, AVS, LPP, UID, IPI, UIBM, EPO, EUIPO, WIPO, PCT, CDI, LAID, CPI, CO, IRES, IRAP) stay untranslated.
 */
final class IntellectualPropertyFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return self::navigation() + self::actions() + self::fields() + self::screens() + self::patentBox() + self::codes() + self::errors() + self::nice();
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.INTELLECTUAL_PROPERTY' => ['Proprietà intellettuale', 'Intellectual property', 'Geistiges Eigentum', 'Propriété intellectuelle'],
            'NAV.INTELLECTUAL_PROPERTY_DASHBOARD' => ['Panoramica portafoglio', 'Portfolio overview', 'Portfolio-Übersicht', 'Vue d’ensemble du portefeuille'],
            'NAV.INTELLECTUAL_PROPERTY_FAMILIES' => ['Famiglie e depositi', 'Families and filings', 'Familien und Anmeldungen', 'Familles et dépôts'],
            'NAV.INTELLECTUAL_PROPERTY_LICENSING' => ['Licenze', 'Licensing agreements', 'Lizenzverträge', 'Contrats de licence'],
            'NAV.INTELLECTUAL_PROPERTY_ROYALTIES' => ['Royalty e rendiconti', 'Royalties and statements', 'Lizenzgebühren und Abrechnungen', 'Redevances et relevés'],
            'NAV.INTELLECTUAL_PROPERTY_PATENT_BOX' => ['Patent Box', 'Patent Box', 'Patent Box', 'Patent Box'],
            'PAGE_TITLE.INTELLECTUAL_PROPERTY_DASHBOARD' => ['Proprietà intellettuale: panoramica', 'Intellectual property: overview', 'Geistiges Eigentum: Übersicht', 'Propriété intellectuelle : vue d’ensemble'],
            'PAGE_TITLE.INTELLECTUAL_PROPERTY_FAMILIES' => ['Famiglie IP e depositi', 'IP families and filings', 'IP-Familien und Anmeldungen', 'Familles PI et dépôts'],
            'PAGE_TITLE.INTELLECTUAL_PROPERTY_LICENSING' => ['Contratti di licenza', 'Licensing agreements', 'Lizenzverträge', 'Contrats de licence'],
            'PAGE_TITLE.INTELLECTUAL_PROPERTY_ROYALTIES' => ['Simulatore e generatore di rendiconti royalty', 'Royalty statement simulator and generator', 'Simulator und Generator für Lizenzabrechnungen', 'Simulateur et générateur de relevés de redevances'],
            'PAGE_TITLE.INTELLECTUAL_PROPERTY_PATENT_BOX' => ['Cruscotto Patent Box CH / IT', 'Patent Box CH / IT cockpit', 'Patent-Box-Cockpit CH / IT', 'Tableau de bord Patent Box CH / IT'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'intellectualProperty.action.activate' => ['Attiva', 'Activate', 'Aktivieren', 'Activer'],
            'intellectualProperty.action.addTier' => ['Aggiungi scaglione', 'Add tier', 'Stufe hinzufügen', 'Ajouter un palier'],
            'intellectualProperty.action.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'intellectualProperty.action.approve' => ['Approva', 'Approve', 'Genehmigen', 'Approuver'],
            'intellectualProperty.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'intellectualProperty.action.clearOverrides' => ['Azzera valori manuali', 'Clear manual values', 'Manuelle Werte zurücksetzen', 'Effacer les valeurs manuelles'],
            'intellectualProperty.action.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'intellectualProperty.action.confirm' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'intellectualProperty.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'intellectualProperty.action.dispute' => ['Contesta', 'Dispute', 'Beanstanden', 'Contester'],
            'intellectualProperty.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'intellectualProperty.action.generateDossier' => ['Genera dossier', 'Generate dossier', 'Dossier erstellen', 'Générer le dossier'],
            'intellectualProperty.action.linkAsset' => ['Collega cespite', 'Link asset', 'Anlage verknüpfen', 'Lier l’immobilisation'],
            'intellectualProperty.action.linkProducts' => ['Salva prodotti collegati', 'Save linked products', 'Verknüpfte Produkte speichern', 'Enregistrer les produits liés'],
            'intellectualProperty.action.markPaid' => ['Segna come pagato', 'Mark as paid', 'Als bezahlt markieren', 'Marquer comme payé'],
            'intellectualProperty.action.newAgreement' => ['Nuovo contratto', 'New agreement', 'Neuer Vertrag', 'Nouveau contrat'],
            'intellectualProperty.action.newFamily' => ['Nuova famiglia', 'New family', 'Neue Familie', 'Nouvelle famille'],
            'intellectualProperty.action.newFiling' => ['Nuovo deposito', 'New filing', 'Neue Anmeldung', 'Nouveau dépôt'],
            'intellectualProperty.action.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'intellectualProperty.action.openSimulator' => ['Simulatore royalty', 'Royalty simulator', 'Lizenzsimulator', 'Simulateur de redevances'],
            'intellectualProperty.action.recordPayment' => ['Registra pagamento', 'Record payment', 'Zahlung erfassen', 'Enregistrer le paiement'],
            'intellectualProperty.action.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'intellectualProperty.action.refreshDeadlines' => ['Ricalcola scadenze', 'Recalculate deadlines', 'Fristen neu berechnen', 'Recalculer les échéances'],
            'intellectualProperty.action.regenerateSchedule' => ['Rigenera scadenzario', 'Regenerate schedule', 'Fälligkeitsplan neu erstellen', 'Régénérer l’échéancier'],
            'intellectualProperty.action.removeTier' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'intellectualProperty.action.reset' => ['Azzera filtri', 'Reset filters', 'Filter zurücksetzen', 'Réinitialiser les filtres'],
            'intellectualProperty.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'intellectualProperty.action.saveAward' => ['Salva compenso', 'Save award', 'Vergütung speichern', 'Enregistrer la rémunération'],
            'intellectualProperty.action.saveDraft' => ['Salva bozza', 'Save draft', 'Entwurf speichern', 'Enregistrer le brouillon'],
            'intellectualProperty.action.saveLedger' => ['Salva registro', 'Save ledger', 'Register speichern', 'Enregistrer le registre'],
            'intellectualProperty.action.sealDossier' => ['Apponi marca temporale e archivia', 'Time-stamp and archive', 'Zeitstempeln und archivieren', 'Horodater et archiver'],
            'intellectualProperty.action.settle' => ['Segna come liquidato', 'Mark as settled', 'Als beglichen markieren', 'Marquer comme réglé'],
            'intellectualProperty.action.showBasis' => ['Mostra base di calcolo', 'Show calculation basis', 'Berechnungsgrundlage anzeigen', 'Afficher la base de calcul'],
            'intellectualProperty.action.suspend' => ['Sospendi', 'Suspend', 'Aussetzen', 'Suspendre'],
            'intellectualProperty.action.terminate' => ['Risolvi', 'Terminate', 'Beenden', 'Résilier'],
            'intellectualProperty.action.verify' => ['Verifica integrità', 'Verify integrity', 'Integrität prüfen', 'Vérifier l’intégrité'],
            'intellectualProperty.action.waive' => ['Rinuncia', 'Waive', 'Verzichten', 'Renoncer'],
            'intellectualProperty.picker.search' => ['Cerca…', 'Search…', 'Suchen…', 'Rechercher…'],
            'intellectualProperty.picker.searchSku' => ['Cerca articoli per SKU o nome…', 'Search items by SKU or name…', 'Artikel nach SKU oder Name suchen…', 'Rechercher des articles par SKU ou nom…'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'intellectualProperty.field.abstract' => ['Abstract', 'Abstract', 'Zusammenfassung', 'Résumé'],
            'intellectualProperty.field.advanceBalance' => ['Saldo anticipo da recuperare', 'Advance balance to recoup', 'Offener Vorschuss', 'Solde d’avance à récupérer'],
            'intellectualProperty.field.agreement' => ['Contratto', 'Agreement', 'Vertrag', 'Contrat'],
            'intellectualProperty.field.annualSalary' => ['Retribuzione annua', 'Annual salary', 'Jahresgehalt', 'Salaire annuel'],
            'intellectualProperty.field.applicationNumber' => ['Numero di domanda', 'Application number', 'Anmeldenummer', 'Numéro de demande'],
            'intellectualProperty.field.awardRegime' => ['Regime giuridico', 'Legal regime', 'Rechtsgrundlage', 'Régime juridique'],
            'intellectualProperty.field.billingFrequency' => ['Frequenza di fatturazione', 'Billing frequency', 'Abrechnungsfrequenz', 'Fréquence de facturation'],
            'intellectualProperty.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'intellectualProperty.field.companyContribution' => ['Contributo dell’azienda (%)', 'Company contribution (%)', 'Beitrag des Unternehmens (%)', 'Contribution de l’entreprise (%)'],
            'intellectualProperty.field.contractCode' => ['Codice contratto', 'Contract code', 'Vertragscode', 'Code du contrat'],
            'intellectualProperty.field.contributionPercentage' => ['Contributo dell’inventore (%)', 'Inventor contribution (%)', 'Beitrag des Erfinders (%)', 'Contribution de l’inventeur (%)'],
            'intellectualProperty.field.counterparty' => ['Controparte', 'Counterparty', 'Vertragspartner', 'Contrepartie'],
            'intellectualProperty.field.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'intellectualProperty.field.coveredSkus' => ['Articoli coperti (SKU)', 'Covered items (SKU)', 'Abgedeckte Artikel (SKU)', 'Articles couverts (SKU)'],
            'intellectualProperty.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'intellectualProperty.field.deductDiscounts' => ['Deduci sconti incondizionati', 'Deduct unconditional discounts', 'Bedingungslose Rabatte abziehen', 'Déduire les remises inconditionnelles'],
            'intellectualProperty.field.deductFreight' => ['Deduci trasporto', 'Deduct freight', 'Fracht abziehen', 'Déduire le transport'],
            'intellectualProperty.field.deductReturns' => ['Deduci resi', 'Deduct returns', 'Retouren abziehen', 'Déduire les retours'],
            'intellectualProperty.field.direction' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'intellectualProperty.field.earliestPriorityDate' => ['Data di priorità', 'Priority date', 'Prioritätsdatum', 'Date de priorité'],
            'intellectualProperty.field.effectiveDate' => ['Data di efficacia', 'Effective date', 'Wirksamkeitsdatum', 'Date d’effet'],
            'intellectualProperty.field.eligibleIncome' => ['Reddito lordo agevolabile', 'Eligible gross IP income', 'Qualifizierender Brutto-IP-Ertrag', 'Revenu brut PI éligible'],
            'intellectualProperty.field.eligibleProfit' => ['Utile netto agevolabile', 'Eligible net IP profit', 'Qualifizierender Netto-IP-Gewinn', 'Bénéfice net PI éligible'],
            'intellectualProperty.field.employee' => ['Dipendente', 'Employee', 'Mitarbeiter', 'Employé'],
            'intellectualProperty.field.exclusivity' => ['Esclusività', 'Exclusivity', 'Exklusivität', 'Exclusivité'],
            'intellectualProperty.field.expenseInvoice' => ['Fattura passiva collegata', 'Linked expense invoice', 'Verknüpfte Eingangsrechnung', 'Facture fournisseur liée'],
            'intellectualProperty.field.expirationDate' => ['Scadenza', 'Expiry', 'Ablauf', 'Expiration'],
            'intellectualProperty.field.externalInventor' => ['Inventore esterno (nome)', 'External inventor (name)', 'Externer Erfinder (Name)', 'Inventeur externe (nom)'],
            'intellectualProperty.field.family' => ['Famiglia', 'Family', 'Familie', 'Famille'],
            'intellectualProperty.field.filingDate' => ['Data di deposito', 'Filing date', 'Anmeldedatum', 'Date de dépôt'],
            'intellectualProperty.field.fiscalYear' => ['Anno fiscale', 'Fiscal year', 'Steuerjahr', 'Exercice fiscal'],
            'intellectualProperty.field.fixedUnitAmount' => ['Importo fisso per unità', 'Fixed amount per unit', 'Fester Betrag pro Einheit', 'Montant fixe par unité'],
            'intellectualProperty.field.grantDate' => ['Data di concessione / registrazione', 'Grant / registration date', 'Erteilungs-/Eintragungsdatum', 'Date de délivrance / enregistrement'],
            'intellectualProperty.field.grantNumber' => ['Numero di concessione / registrazione', 'Grant / registration number', 'Erteilungs-/Eintragungsnummer', 'Numéro de délivrance / enregistrement'],
            'intellectualProperty.field.guaranteePeriod' => ['Periodo del minimo garantito', 'Minimum guarantee period', 'Periode der Mindestgarantie', 'Période de la garantie minimale'],
            'intellectualProperty.field.intangibleAsset' => ['Immobilizzazione immateriale', 'Intangible asset', 'Immaterielle Anlage', 'Immobilisation incorporelle'],
            'intellectualProperty.field.inventionCategory' => ['Categoria di invenzione', 'Invention category', 'Erfindungskategorie', 'Catégorie d’invention'],
            'intellectualProperty.field.ipFamilies' => ['Famiglie IP coperte', 'Covered IP families', 'Abgedeckte IP-Familien', 'Familles PI couvertes'],
            'intellectualProperty.field.ipType' => ['Tipo di diritto', 'Type of right', 'Art des Rechts', 'Type de droit'],
            'intellectualProperty.field.markType' => ['Tipo di marchio', 'Mark type', 'Markenart', 'Type de marque'],
            'intellectualProperty.field.minimumGuarantee' => ['Minimo garantito', 'Minimum guarantee', 'Mindestgarantie', 'Garantie minimale'],
            'intellectualProperty.field.niceClasses' => ['Classi di Nizza', 'Nice classes', 'Nizza-Klassen', 'Classes de Nice'],
            'intellectualProperty.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'intellectualProperty.field.office' => ['Ufficio', 'Office', 'Amt', 'Office'],
            'intellectualProperty.field.oppositionDeadline' => ['Termine di opposizione', 'Opposition deadline', 'Widerspruchsfrist', 'Délai d’opposition'],
            'intellectualProperty.field.oppositionStatus' => ['Stato opposizione', 'Opposition status', 'Widerspruchsstatus', 'Statut de l’opposition'],
            'intellectualProperty.field.paidDate' => ['Data di pagamento', 'Payment date', 'Zahlungsdatum', 'Date de paiement'],
            'intellectualProperty.field.patentAttorney' => ['Mandatario / studio brevetti', 'Patent attorney', 'Patentanwalt', 'Conseil en brevets'],
            'intellectualProperty.field.patentValue' => ['Valore del brevetto', 'Patent value', 'Patentwert', 'Valeur du brevet'],
            'intellectualProperty.field.period' => ['Periodo', 'Period', 'Periode', 'Période'],
            'intellectualProperty.field.priorityApplicationNumber' => ['Numero della domanda prioritaria', 'Priority application number', 'Nummer der Prioritätsanmeldung', 'Numéro de la demande prioritaire'],
            'intellectualProperty.field.priorityCountry' => ['Paese di priorità', 'Priority country', 'Prioritätsland', 'Pays de priorité'],
            'intellectualProperty.field.publicationDate' => ['Data di pubblicazione', 'Publication date', 'Veröffentlichungsdatum', 'Date de publication'],
            'intellectualProperty.field.publicationNumber' => ['Numero di pubblicazione', 'Publication number', 'Veröffentlichungsnummer', 'Numéro de publication'],
            'intellectualProperty.field.ratePercent' => ['Aliquota (%)', 'Rate (%)', 'Satz (%)', 'Taux (%)'],
            'intellectualProperty.field.rdProject' => ['Progetto R&S', 'R&D project', 'F&E-Projekt', 'Projet R&D'],
            'intellectualProperty.field.reliefPercentage' => ['Sgravio cantonale (%)', 'Cantonal relief (%)', 'Kantonale Ermässigung (%)', 'Allègement cantonal (%)'],
            'intellectualProperty.field.royaltyBasis' => ['Base della royalty', 'Royalty basis', 'Lizenzbasis', 'Base de la redevance'],
            'intellectualProperty.field.salaryInclusion' => ['Quota assorbita dalla retribuzione (%)', 'Share covered by salary (%)', 'Durch das Gehalt abgegoltener Anteil (%)', 'Part couverte par le salaire (%)'],
            'intellectualProperty.field.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'intellectualProperty.field.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'intellectualProperty.field.taxRegime' => ['Regime fiscale', 'Tax regime', 'Steuerregime', 'Régime fiscal'],
            'intellectualProperty.field.territories' => ['Territori', 'Territories', 'Gebiete', 'Territoires'],
            'intellectualProperty.field.tierMax' => ['Fino a', 'Up to', 'Bis', 'Jusqu’à'],
            'intellectualProperty.field.tierMin' => ['Da', 'From', 'Von', 'De'],
            'intellectualProperty.field.tierMode' => ['Modalità degli scaglioni', 'Tier mode', 'Stufenmodus', 'Mode des paliers'],
            'intellectualProperty.field.title' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'intellectualProperty.field.upfrontAdvance' => ['Anticipo iniziale', 'Upfront advance', 'Vorab-Vorschuss', 'Avance initiale'],
            'intellectualProperty.field.watchService' => ['Servizio di sorveglianza', 'Watch service', 'Überwachungsdienst', 'Service de surveillance'],
            'intellectualProperty.field.withholdingRate' => ['Aliquota di ritenuta (%)', 'Withholding rate (%)', 'Quellensteuersatz (%)', 'Taux de retenue (%)'],
            'intellectualProperty.field.withholdingRegime' => ['Regime di ritenuta', 'Withholding regime', 'Quellensteuerregime', 'Régime de retenue'],
            'intellectualProperty.column.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'intellectualProperty.column.application' => ['Domanda', 'Application', 'Anmeldung', 'Demande'],
            'intellectualProperty.column.assetValue' => ['Valore cespite', 'Asset value', 'Anlagewert', 'Valeur de l’immobilisation'],
            'intellectualProperty.column.award' => ['Compenso', 'Award', 'Vergütung', 'Rémunération'],
            'intellectualProperty.column.base' => ['Base', 'Base', 'Basis', 'Base'],
            'intellectualProperty.column.cycle' => ['Annualità', 'Year / cycle', 'Jahr / Zyklus', 'Annuité'],
            'intellectualProperty.column.dueDate' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'intellectualProperty.column.family' => ['Famiglia', 'Family', 'Familie', 'Famille'],
            'intellectualProperty.column.feeType' => ['Tipo di tassa', 'Fee type', 'Gebührenart', 'Type de taxe'],
            'intellectualProperty.column.filings' => ['Depositi', 'Filings', 'Anmeldungen', 'Dépôts'],
            'intellectualProperty.column.grace' => ['Periodo di grazia fino al', 'Grace period until', 'Nachfrist bis', 'Délai de grâce jusqu’au'],
            'intellectualProperty.column.inventor' => ['Inventore', 'Inventor', 'Erfinder', 'Inventeur'],
            'intellectualProperty.column.nexus' => ['Nexus OCSE', 'OECD nexus', 'OECD-Nexus', 'Nexus OCDE'],
            'intellectualProperty.column.office' => ['Ufficio', 'Office', 'Amt', 'Office'],
            'intellectualProperty.column.opposition' => ['Opposizione', 'Opposition', 'Widerspruch', 'Opposition'],
            'intellectualProperty.column.protectedRevenue' => ['Ricavi protetti', 'Protected revenue', 'Geschützter Umsatz', 'Chiffre d’affaires protégé'],
            'intellectualProperty.column.rate' => ['Aliquota / importo', 'Rate / amount', 'Satz / Betrag', 'Taux / montant'],
            'intellectualProperty.column.skus' => ['Articoli (SKU)', 'Items (SKU)', 'Artikel (SKU)', 'Articles (SKU)'],
            'intellectualProperty.column.statement' => ['Rendiconto', 'Statement', 'Abrechnung', 'Relevé'],
            'intellectualProperty.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'intellectualProperty.column.tier' => ['Scaglione', 'Tier', 'Stufe', 'Palier'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'intellectualProperty.dashboard.noDeadlines' => ['Nessuna scadenza imminente.', 'No upcoming deadlines.', 'Keine bevorstehenden Fristen.', 'Aucune échéance à venir.'],
            'intellectualProperty.dashboard.noFilings' => ['Nessun deposito per la selezione.', 'No filings for the selection.', 'Keine Anmeldungen für die Auswahl.', 'Aucun dépôt pour la sélection.'],
            'intellectualProperty.dashboard.upcomingDeadlines' => ['Prossime scadenze', 'Upcoming deadlines', 'Anstehende Fristen', 'Prochaines échéances'],
            'intellectualProperty.kpi.activeFamilies' => ['Famiglie attive', 'Active families', 'Aktive Familien', 'Familles actives'],
            'intellectualProperty.kpi.totalFamilies' => ['Totale famiglie', 'Total families', 'Familien insgesamt', 'Total des familles'],
            'intellectualProperty.kpi.alertWindow' => ['Depositi in finestra di allerta', 'Filings in the alert window', 'Anmeldungen im Warnfenster', 'Dépôts dans la fenêtre d’alerte'],
            'intellectualProperty.kpi.window.d90' => ['90 giorni', '90 days', '90 Tage', '90 jours'],
            'intellectualProperty.kpi.window.d60' => ['60 giorni', '60 days', '60 Tage', '60 jours'],
            'intellectualProperty.kpi.window.d30' => ['30 giorni', '30 days', '30 Tage', '30 jours'],
            'intellectualProperty.kpi.window.grace' => ['In grazia', 'In grace', 'In Nachfrist', 'En délai de grâce'],
            'intellectualProperty.kpi.protectedRevenue' => ['Ricavi di catalogo protetti', 'Protected catalog revenue', 'Geschützter Katalogumsatz', 'Chiffre d’affaires du catalogue protégé'],
            'intellectualProperty.kpi.trailingYear' => ['Ultimi 12 mesi', 'Trailing 12 months', 'Letzte 12 Monate', '12 derniers mois'],
            'intellectualProperty.kpi.quarterRoyalties' => ['Royalty nette del trimestre', 'Quarterly net royalties', 'Netto-Lizenzgebühren des Quartals', 'Redevances nettes du trimestre'],
            'intellectualProperty.kpi.receivable' => ['Da incassare', 'Receivable', 'Forderung', 'À recevoir'],
            'intellectualProperty.kpi.payable' => ['Da pagare', 'Payable', 'Verbindlichkeit', 'À payer'],
            'intellectualProperty.kpi.patentBoxSavings' => ['Risparmio fiscale Patent Box', 'Patent Box tax savings', 'Patent-Box-Steuerersparnis', 'Économie d’impôt Patent Box'],
            'intellectualProperty.kpi.none' => ['Nessun dato', 'No data', 'Keine Daten', 'Aucune donnée'],
            'intellectualProperty.map.title' => ['Mappa della copertura', 'Coverage map', 'Abdeckungskarte', 'Carte de couverture'],
            'intellectualProperty.map.other' => ['Altri paesi:', 'Other countries:', 'Weitere Länder:', 'Autres pays :'],
            'intellectualProperty.traceability.title' => ['Matrice di tracciabilità', 'Traceability matrix', 'Rückverfolgbarkeitsmatrix', 'Matrice de traçabilité'],
            'intellectualProperty.traceability.hint' => ['Dalla famiglia IP agli articoli di catalogo, al valore dei cespiti e ai ricavi protetti.', 'From the IP family to the catalog items, the asset value and the protected revenue.', 'Von der IP-Familie zu den Katalogartikeln, dem Anlagewert und dem geschützten Umsatz.', 'De la famille PI aux articles du catalogue, à la valeur des immobilisations et au chiffre d’affaires protégé.'],
            'intellectualProperty.traceability.noSkus' => ['Nessun articolo collegato', 'No linked items', 'Keine verknüpften Artikel', 'Aucun article lié'],
            'intellectualProperty.traceability.noNexus' => ['Non calcolato', 'Not computed', 'Nicht berechnet', 'Non calculé'],
            'intellectualProperty.families.empty' => ['Nessuna famiglia IP trovata.', 'No IP families found.', 'Keine IP-Familien gefunden.', 'Aucune famille PI trouvée.'],
            'intellectualProperty.families.deleteTitle' => ['Eliminare la famiglia {code}?', 'Delete family {code}?', 'Familie {code} löschen?', 'Supprimer la famille {code} ?'],
            'intellectualProperty.families.deleteHint' => ['Verranno eliminati anche depositi e scadenzario collegati.', 'Its filings and annuity schedule are deleted as well.', 'Zugehörige Anmeldungen und der Fälligkeitsplan werden ebenfalls gelöscht.', 'Les dépôts et l’échéancier associés seront également supprimés.'],
            'intellectualProperty.family.titleNew' => ['Nuova famiglia IP', 'New IP family', 'Neue IP-Familie', 'Nouvelle famille PI'],
            'intellectualProperty.family.titleEdit' => ['Famiglia IP', 'IP family', 'IP-Familie', 'Famille PI'],
            'intellectualProperty.family.timeline' => ['Cronologia delle priorità e delle scadenze', 'Priority and deadline timeline', 'Prioritäts- und Fristenverlauf', 'Chronologie des priorités et des échéances'],
            'intellectualProperty.family.noTimeline' => ['Nessun evento: aggiungi la data di priorità o un deposito.', 'No events yet: add the priority date or a filing.', 'Noch keine Ereignisse: Prioritätsdatum oder Anmeldung hinzufügen.', 'Aucun événement : ajoutez la date de priorité ou un dépôt.'],
            'intellectualProperty.family.protectedProducts' => ['Articoli di catalogo protetti', 'Protected catalog items', 'Geschützte Katalogartikel', 'Articles du catalogue protégés'],
            'intellectualProperty.family.protectedRevenue' => ['Ricavi generati dagli articoli protetti', 'Revenue generated by the protected items', 'Umsatz der geschützten Artikel', 'Chiffre d’affaires des articles protégés'],
            'intellectualProperty.tab.general' => ['Generale e cronologia', 'General and timeline', 'Allgemein und Verlauf', 'Général et chronologie'],
            'intellectualProperty.tab.filings' => ['Depositi nazionali e regionali', 'National and regional filings', 'Nationale und regionale Anmeldungen', 'Dépôts nationaux et régionaux'],
            'intellectualProperty.tab.annuities' => ['Annualità e rinnovi', 'Annuities and renewals', 'Jahresgebühren und Verlängerungen', 'Annuités et renouvellements'],
            'intellectualProperty.tab.awards' => ['Inventori dipendenti', 'Employee inventors', 'Angestellte Erfinder', 'Inventeurs salariés'],
            'intellectualProperty.timeline.passed' => ['Trascorso', 'Passed', 'Vergangen', 'Passé'],
            'intellectualProperty.timeline.upcoming' => ['In arrivo', 'Upcoming', 'Bevorstehend', 'À venir'],
            'intellectualProperty.filing.empty' => ['Nessun deposito per questa famiglia.', 'No filings for this family.', 'Keine Anmeldungen für diese Familie.', 'Aucun dépôt pour cette famille.'],
            'intellectualProperty.filing.formTitleNew' => ['Nuovo deposito', 'New filing', 'Neue Anmeldung', 'Nouveau dépôt'],
            'intellectualProperty.filing.formTitleEdit' => ['Modifica deposito', 'Edit filing', 'Anmeldung bearbeiten', 'Modifier le dépôt'],
            'intellectualProperty.filing.deleteTitle' => ['Eliminare il deposito {number}?', 'Delete filing {number}?', 'Anmeldung {number} löschen?', 'Supprimer le dépôt {number} ?'],
            'intellectualProperty.filing.deleteHint' => ['Anche lo scadenzario delle annualità verrà eliminato.', 'Its annuity schedule is deleted as well.', 'Der zugehörige Fälligkeitsplan wird ebenfalls gelöscht.', 'L’échéancier des annuités sera également supprimé.'],
            'intellectualProperty.filing.assetLinked' => ['Cespite collegato', 'Asset linked', 'Anlage verknüpft', 'Immobilisation liée'],
            'intellectualProperty.filing.assetTitle' => ['Collega immobilizzazione immateriale', 'Link intangible asset', 'Immaterielle Anlage verknüpfen', 'Lier une immobilisation incorporelle'],
            'intellectualProperty.filing.assetHint' => ['Lascia vuoto per scollegare il cespite dal deposito.', 'Leave empty to unlink the asset from the filing.', 'Leer lassen, um die Anlage von der Anmeldung zu lösen.', 'Laissez vide pour délier l’immobilisation du dépôt.'],
            'intellectualProperty.annuity.empty' => ['Nessuna annualità o rinnovo.', 'No annuities or renewals.', 'Keine Jahresgebühren oder Verlängerungen.', 'Aucune annuité ni renouvellement.'],
            'intellectualProperty.annuity.graceLeft' => ['{days} giorni alla fine del periodo di grazia', '{days} days left of the grace period', 'Noch {days} Tage Nachfrist', '{days} jours de délai de grâce restants'],
            'intellectualProperty.annuity.graceOver' => ['Periodo di grazia scaduto da {days} giorni', 'Grace period over for {days} days', 'Nachfrist seit {days} Tagen abgelaufen', 'Délai de grâce dépassé depuis {days} jours'],
            'intellectualProperty.annuity.surcharge' => ['Sovrattassa', 'Surcharge', 'Zuschlag', 'Surtaxe'],
            'intellectualProperty.annuity.payTitle' => ['Registra pagamento', 'Record payment', 'Zahlung erfassen', 'Enregistrer le paiement'],
            'intellectualProperty.annuity.waiveTitle' => ['Rinunciare al mantenimento del diritto?', 'Waive the maintenance of the right?', 'Auf die Aufrechterhaltung des Rechts verzichten?', 'Renoncer au maintien du droit ?'],
            'intellectualProperty.annuity.waiveHint' => ['La tassa non verrà pagata e il diritto potrebbe decadere.', 'The fee will not be paid and the right may lapse.', 'Die Gebühr wird nicht bezahlt und das Recht kann erlöschen.', 'La taxe ne sera pas payée et le droit pourra s’éteindre.'],
            'intellectualProperty.award.empty' => ['Nessun compenso registrato.', 'No awards recorded.', 'Keine Vergütungen erfasst.', 'Aucune rémunération enregistrée.'],
            'intellectualProperty.award.calculator' => ['Calcolatore del compenso equo', 'Fair award calculator', 'Rechner für die angemessene Vergütung', 'Calculateur de la rémunération équitable'],
            'intellectualProperty.award.basis' => ['Base di calcolo', 'Calculation basis', 'Berechnungsgrundlage', 'Base de calcul'],
            'intellectualProperty.award.patentValue' => ['Valore del brevetto', 'Patent value', 'Patentwert', 'Valeur du brevet'],
            'intellectualProperty.award.companyShare' => ['Quota dell’azienda', 'Company share', 'Anteil des Unternehmens', 'Part de l’entreprise'],
            'intellectualProperty.award.inventorShare' => ['Quota dell’inventore', 'Inventor share', 'Anteil des Erfinders', 'Part de l’inventeur'],
            'intellectualProperty.award.fairValue' => ['Valore equo', 'Fair value', 'Angemessener Wert', 'Valeur équitable'],
            'intellectualProperty.award.categoryFactor' => ['Fattore di categoria', 'Category factor', 'Kategoriefaktor', 'Facteur de catégorie'],
            'intellectualProperty.award.salaryOffset' => ['Quota assorbita dalla retribuzione', 'Offset by salary', 'Durch Gehalt abgegolten', 'Compensé par le salaire'],
            'intellectualProperty.award.salaryCap' => ['Tetto retributivo applicato', 'Salary cap applied', 'Gehaltsobergrenze angewendet', 'Plafond salarial appliqué'],
            'intellectualProperty.award.awardAmount' => ['Compenso calcolato', 'Calculated award', 'Berechnete Vergütung', 'Rémunération calculée'],
            'intellectualProperty.award.payTitle' => ['Registra pagamento del compenso', 'Record award payment', 'Zahlung der Vergütung erfassen', 'Enregistrer le paiement de la rémunération'],
            'intellectualProperty.award.deleteTitle' => ['Eliminare il compenso?', 'Delete the award?', 'Vergütung löschen?', 'Supprimer la rémunération ?'],
            'intellectualProperty.award.deleteHint' => ['Un compenso già pagato non può essere eliminato.', 'A paid award cannot be deleted.', 'Eine bezahlte Vergütung kann nicht gelöscht werden.', 'Une rémunération déjà payée ne peut pas être supprimée.'],
            'intellectualProperty.agreement.empty' => ['Nessun contratto di licenza.', 'No licensing agreements.', 'Keine Lizenzverträge.', 'Aucun contrat de licence.'],
            'intellectualProperty.agreement.titleNew' => ['Nuovo contratto di licenza', 'New licensing agreement', 'Neuer Lizenzvertrag', 'Nouveau contrat de licence'],
            'intellectualProperty.agreement.titleEdit' => ['Contratto di licenza', 'Licensing agreement', 'Lizenzvertrag', 'Contrat de licence'],
            'intellectualProperty.agreement.parties' => ['Parti e durata', 'Parties and term', 'Parteien und Laufzeit', 'Parties et durée'],
            'intellectualProperty.agreement.scope' => ['Ambito', 'Scope', 'Umfang', 'Périmètre'],
            'intellectualProperty.agreement.royalty' => ['Royalty e scaglioni', 'Royalty and tiers', 'Lizenzgebühr und Stufen', 'Redevance et paliers'],
            'intellectualProperty.agreement.tiersHint' => ['Il primo scaglione parte da 0, gli scaglioni sono contigui e solo l’ultimo è aperto.', 'The first tier starts at 0, tiers are contiguous and only the last one is open ended.', 'Die erste Stufe beginnt bei 0, die Stufen schliessen lückenlos an und nur die letzte ist offen.', 'Le premier palier commence à 0, les paliers sont contigus et seul le dernier est ouvert.'],
            'intellectualProperty.agreement.deductions' => ['Voci deducibili dalla base', 'Items deducted from the base', 'Vom Basiswert abziehbare Posten', 'Éléments déductibles de la base'],
            'intellectualProperty.agreement.guarantee' => ['Minimo garantito e anticipo', 'Minimum guarantee and advance', 'Mindestgarantie und Vorschuss', 'Garantie minimale et avance'],
            'intellectualProperty.agreement.withholding' => ['Ritenuta alla fonte', 'Withholding tax', 'Quellensteuer', 'Retenue à la source'],
            'intellectualProperty.agreement.terminateTitle' => ['Risolvere il contratto {code}?', 'Terminate agreement {code}?', 'Vertrag {code} beenden?', 'Résilier le contrat {code} ?'],
            'intellectualProperty.agreement.terminateHint' => ['La risoluzione non può essere annullata.', 'The termination cannot be undone.', 'Die Beendigung kann nicht rückgängig gemacht werden.', 'La résiliation ne peut pas être annulée.'],
            'intellectualProperty.agreement.deleteTitle' => ['Eliminare il contratto {code}?', 'Delete agreement {code}?', 'Vertrag {code} löschen?', 'Supprimer le contrat {code} ?'],
            'intellectualProperty.agreement.deleteHint' => ['Si possono eliminare solo le bozze senza rendiconti.', 'Only drafts without statements can be deleted.', 'Nur Entwürfe ohne Abrechnungen können gelöscht werden.', 'Seuls les brouillons sans relevés peuvent être supprimés.'],
            'intellectualProperty.royalty.simulator' => ['Simulatore di rendiconto', 'Statement simulator', 'Abrechnungssimulator', 'Simulateur de relevé'],
            'intellectualProperty.royalty.overrides' => ['Dati comunicati dalla controparte', 'Figures reported by the counterparty', 'Von der Gegenpartei gemeldete Zahlen', 'Chiffres communiqués par la contrepartie'],
            'intellectualProperty.royalty.overridesHint' => ['I valori inseriti hanno la precedenza sulle vendite dell’ERP; lascia vuoto per usare l’ERP.', 'Values typed here take precedence over the ERP sales; leave empty to use the ERP.', 'Hier eingegebene Werte haben Vorrang vor den ERP-Verkäufen; leer lassen, um das ERP zu verwenden.', 'Les valeurs saisies priment sur les ventes de l’ERP ; laissez vide pour utiliser l’ERP.'],
            'intellectualProperty.royalty.override.gross_sales_amount' => ['Vendite lorde', 'Gross sales', 'Bruttoumsatz', 'Ventes brutes'],
            'intellectualProperty.royalty.override.returns' => ['Resi', 'Returns', 'Retouren', 'Retours'],
            'intellectualProperty.royalty.override.unconditional_discounts' => ['Sconti incondizionati', 'Unconditional discounts', 'Bedingungslose Rabatte', 'Remises inconditionnelles'],
            'intellectualProperty.royalty.override.freight' => ['Trasporto', 'Freight', 'Fracht', 'Transport'],
            'intellectualProperty.royalty.override.units_sold' => ['Unità vendute', 'Units sold', 'Verkaufte Einheiten', 'Unités vendues'],
            'intellectualProperty.royalty.noResult' => ['Nessun risultato per il periodo.', 'No result for the period.', 'Kein Ergebnis für den Zeitraum.', 'Aucun résultat pour la période.'],
            'intellectualProperty.royalty.pickAgreement' => ['Scegli un contratto e un trimestre per simulare il rendiconto.', 'Pick an agreement and a quarter to simulate the statement.', 'Vertrag und Quartal wählen, um die Abrechnung zu simulieren.', 'Choisissez un contrat et un trimestre pour simuler le relevé.'],
            'intellectualProperty.royalty.gross' => ['Vendite lorde', 'Gross sales', 'Bruttoumsatz', 'Ventes brutes'],
            'intellectualProperty.royalty.deductions' => ['Deduzioni', 'Deductions', 'Abzüge', 'Déductions'],
            'intellectualProperty.royalty.netBase' => ['Base netta royalty', 'Net royalty base', 'Netto-Lizenzbasis', 'Base nette de redevance'],
            'intellectualProperty.royalty.calculated' => ['Royalty calcolata', 'Calculated royalty', 'Berechnete Lizenzgebühr', 'Redevance calculée'],
            'intellectualProperty.royalty.advanceRecouped' => ['Anticipo recuperato', 'Advance recouped', 'Verrechneter Vorschuss', 'Avance récupérée'],
            'intellectualProperty.royalty.shortfall' => ['Integrazione al minimo garantito', 'Minimum guarantee shortfall', 'Fehlbetrag zur Mindestgarantie', 'Complément à la garantie minimale'],
            'intellectualProperty.royalty.totalGross' => ['Totale lordo dovuto / da incassare', 'Gross total payable / receivable', 'Brutto-Gesamtbetrag', 'Total brut dû / à recevoir'],
            'intellectualProperty.royalty.withholding' => ['Ritenuta', 'Withholding', 'Quellensteuer', 'Retenue'],
            'intellectualProperty.royalty.netSettlement' => ['Netto da liquidare', 'Net settlement', 'Netto-Abwicklung', 'Règlement net'],
            'intellectualProperty.royalty.aggregation' => ['Aggregazione delle vendite', 'Sales aggregation', 'Umsatzaggregation', 'Agrégation des ventes'],
            'intellectualProperty.royalty.erp' => ['Vendite ERP', 'ERP sales', 'ERP-Verkäufe', 'Ventes ERP'],
            'intellectualProperty.royalty.reported' => ['Comunicato', 'Reported', 'Gemeldet', 'Communiqué'],
            'intellectualProperty.royalty.used' => ['Utilizzato', 'Used', 'Verwendet', 'Utilisé'],
            'intellectualProperty.royalty.figure.gross' => ['Vendite lorde', 'Gross sales', 'Bruttoumsatz', 'Ventes brutes'],
            'intellectualProperty.royalty.figure.returns' => ['Resi', 'Returns', 'Retouren', 'Retours'],
            'intellectualProperty.royalty.figure.discounts' => ['Sconti incondizionati', 'Unconditional discounts', 'Bedingungslose Rabatte', 'Remises inconditionnelles'],
            'intellectualProperty.royalty.figure.freight' => ['Trasporto', 'Freight', 'Fracht', 'Transport'],
            'intellectualProperty.royalty.figure.units' => ['Unità', 'Units', 'Einheiten', 'Unités'],
            'intellectualProperty.royalty.tierBreakdown' => ['Dettaglio per scaglione', 'Tier breakdown', 'Aufteilung nach Stufen', 'Détail par palier'],
            'intellectualProperty.royalty.statements' => ['Rendiconti', 'Statements', 'Abrechnungen', 'Relevés'],
            'intellectualProperty.royalty.confirmTitle' => ['Confermare il rendiconto {number}?', 'Confirm statement {number}?', 'Abrechnung {number} bestätigen?', 'Confirmer le relevé {number} ?'],
            'intellectualProperty.royalty.confirmHint' => ['La conferma genera la fattura e blocca il periodo.', 'Confirming generates the invoice and locks the period.', 'Die Bestätigung erzeugt die Rechnung und sperrt die Periode.', 'La confirmation génère la facture et verrouille la période.'],
            'intellectualProperty.royalty.deleteTitle' => ['Eliminare la bozza {number}?', 'Delete draft {number}?', 'Entwurf {number} löschen?', 'Supprimer le brouillon {number} ?'],
            'intellectualProperty.royalty.deleteHint' => ['Solo le bozze possono essere eliminate.', 'Only drafts can be deleted.', 'Nur Entwürfe können gelöscht werden.', 'Seuls les brouillons peuvent être supprimés.'],
            'intellectualProperty.message.agreementDeleted' => ['Contratto eliminato.', 'Agreement deleted.', 'Vertrag gelöscht.', 'Contrat supprimé.'],
            'intellectualProperty.message.agreementSaved' => ['Contratto salvato.', 'Agreement saved.', 'Vertrag gespeichert.', 'Contrat enregistré.'],
            'intellectualProperty.message.agreementStatusChanged' => ['Stato del contratto aggiornato.', 'Agreement status changed.', 'Vertragsstatus geändert.', 'Statut du contrat modifié.'],
            'intellectualProperty.message.annuityPaid' => ['Pagamento registrato.', 'Payment recorded.', 'Zahlung erfasst.', 'Paiement enregistré.'],
            'intellectualProperty.message.annuityWaived' => ['Rinuncia registrata.', 'Waiver recorded.', 'Verzicht erfasst.', 'Renonciation enregistrée.'],
            'intellectualProperty.message.assetLinked' => ['Collegamento al cespite aggiornato.', 'Asset link updated.', 'Anlagenverknüpfung aktualisiert.', 'Lien avec l’immobilisation mis à jour.'],
            'intellectualProperty.message.awardApproved' => ['Compenso approvato.', 'Award approved.', 'Vergütung genehmigt.', 'Rémunération approuvée.'],
            'intellectualProperty.message.awardDeleted' => ['Compenso eliminato.', 'Award deleted.', 'Vergütung gelöscht.', 'Rémunération supprimée.'],
            'intellectualProperty.message.awardPaid' => ['Compenso pagato.', 'Award paid.', 'Vergütung bezahlt.', 'Rémunération payée.'],
            'intellectualProperty.message.awardSaved' => ['Compenso salvato.', 'Award saved.', 'Vergütung gespeichert.', 'Rémunération enregistrée.'],
            'intellectualProperty.message.deadlinesRefreshed' => ['Scadenze ricalcolate.', 'Deadlines recalculated.', 'Fristen neu berechnet.', 'Échéances recalculées.'],
            'intellectualProperty.message.dossierGenerated' => ['Dossier generato.', 'Dossier generated.', 'Dossier erstellt.', 'Dossier généré.'],
            'intellectualProperty.message.dossierSealed' => ['Dossier marcato e archiviato.', 'Dossier time-stamped and archived.', 'Dossier zeitgestempelt und archiviert.', 'Dossier horodaté et archivé.'],
            'intellectualProperty.message.familyDeleted' => ['Famiglia eliminata.', 'Family deleted.', 'Familie gelöscht.', 'Famille supprimée.'],
            'intellectualProperty.message.familySaved' => ['Famiglia salvata.', 'Family saved.', 'Familie gespeichert.', 'Famille enregistrée.'],
            'intellectualProperty.message.filingDeleted' => ['Deposito eliminato.', 'Filing deleted.', 'Anmeldung gelöscht.', 'Dépôt supprimé.'],
            'intellectualProperty.message.filingSaved' => ['Deposito salvato, scadenze generate.', 'Filing saved, deadlines generated.', 'Anmeldung gespeichert, Fristen erstellt.', 'Dépôt enregistré, échéances générées.'],
            'intellectualProperty.message.ledgerSaved' => ['Registro Patent Box salvato.', 'Patent Box ledger saved.', 'Patent-Box-Register gespeichert.', 'Registre Patent Box enregistré.'],
            'intellectualProperty.message.productsLinked' => ['Articoli collegati.', 'Items linked.', 'Artikel verknüpft.', 'Articles liés.'],
            'intellectualProperty.message.scheduleRegenerated' => ['Scadenzario rigenerato.', 'Schedule regenerated.', 'Fälligkeitsplan neu erstellt.', 'Échéancier régénéré.'],
            'intellectualProperty.message.statementConfirmed' => ['Rendiconto confermato.', 'Statement confirmed.', 'Abrechnung bestätigt.', 'Relevé confirmé.'],
            'intellectualProperty.message.statementDeleted' => ['Bozza eliminata.', 'Draft deleted.', 'Entwurf gelöscht.', 'Brouillon supprimé.'],
            'intellectualProperty.message.statementDisputed' => ['Rendiconto contestato.', 'Statement disputed.', 'Abrechnung beanstandet.', 'Relevé contesté.'],
            'intellectualProperty.message.statementSaved' => ['Bozza salvata.', 'Draft saved.', 'Entwurf gespeichert.', 'Brouillon enregistré.'],
            'intellectualProperty.message.statementSettled' => ['Rendiconto liquidato.', 'Statement settled.', 'Abrechnung beglichen.', 'Relevé réglé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function patentBox(): array
    {
        return [
            'intellectualProperty.patentBox.cockpit' => ['Calcolo Patent Box', 'Patent Box computation', 'Patent-Box-Berechnung', 'Calcul Patent Box'],
            'intellectualProperty.patentBox.buckets' => ['Costi di R&S (nexus OCSE)', 'R&D costs (OECD nexus)', 'F&E-Kosten (OECD-Nexus)', 'Coûts de R&D (nexus OCDE)'],
            'intellectualProperty.patentBox.bucketsHint' => ['Il valore automatico (a: ore a consuntivo, d: cespiti) appare come suggerimento; digita un valore per sostituirlo.', 'The automatic value (a: timesheets, d: fixed assets) shows as a hint; type a value to override it.', 'Der automatische Wert (a: Zeiterfassung, d: Anlagen) erscheint als Hinweis; Wert eingeben, um ihn zu überschreiben.', 'La valeur automatique (a : feuilles de temps, d : immobilisations) apparaît en indication ; saisissez une valeur pour la remplacer.'],
            'intellectualProperty.patentBox.bucket.a' => ['a) R&S interna qualificata', 'a) Qualifying in-house R&D', 'a) Qualifizierende interne F&E', 'a) R&D interne éligible'],
            'intellectualProperty.patentBox.bucket.b' => ['b) R&S esternalizzata a terzi non correlati', 'b) R&D outsourced to unrelated parties', 'b) An Dritte ausgelagerte F&E', 'b) R&D externalisée à des tiers non liés'],
            'intellectualProperty.patentBox.bucket.c' => ['c) R&S esternalizzata a parti correlate', 'c) R&D outsourced to related parties', 'c) An nahestehende Personen ausgelagerte F&E', 'c) R&D externalisée à des parties liées'],
            'intellectualProperty.patentBox.bucket.d' => ['d) Costi di acquisto dell’IP', 'd) IP acquisition costs', 'd) Erwerbskosten des geistigen Eigentums', 'd) Coûts d’acquisition de la PI'],
            'intellectualProperty.patentBox.nexus' => ['Rapporto nexus OCSE', 'OECD nexus ratio', 'OECD-Nexus-Quote', 'Ratio nexus OCDE'],
            'intellectualProperty.patentBox.nexusFormula' => ['min(1; (a + b) × 1,30 / (a + b + c + d))', 'min(1, (a + b) × 1.30 / (a + b + c + d))', 'min(1; (a + b) × 1,30 / (a + b + c + d))', 'min(1 ; (a + b) × 1,30 / (a + b + c + d))'],
            'intellectualProperty.patentBox.taxSaving' => ['Risparmio fiscale stimato', 'Estimated tax saving', 'Geschätzte Steuerersparnis', 'Économie d’impôt estimée'],
            'intellectualProperty.patentBox.pickFamily' => ['Scegli una famiglia, l’anno e il regime per calcolare.', 'Pick a family, the year and the regime to compute.', 'Familie, Jahr und Regime wählen, um zu berechnen.', 'Choisissez une famille, l’année et le régime pour calculer.'],
            'intellectualProperty.patentBox.reliefCap' => ['Massimo {max}%', 'Maximum {max}%', 'Höchstens {max}%', 'Maximum {max}%'],
            'intellectualProperty.patentBox.swiss' => ['Sgravio svizzero (LAID art. 24a, cantonale)', 'Swiss relief (LAID Art. 24a, cantonal)', 'Schweizer Ermässigung (StHG Art. 24a, kantonal)', 'Allègement suisse (LHID art. 24a, cantonal)'],
            'intellectualProperty.patentBox.qualifyingProfit' => ['Utile qualificato (× nexus)', 'Qualifying profit (× nexus)', 'Qualifizierender Gewinn (× Nexus)', 'Bénéfice éligible (× nexus)'],
            'intellectualProperty.patentBox.reliefApplied' => ['Sgravio applicato', 'Relief applied', 'Angewendete Ermässigung', 'Allègement appliqué'],
            'intellectualProperty.patentBox.exemptIncome' => ['Reddito IP esente', 'Tax-exempt IP income', 'Steuerbefreiter IP-Ertrag', 'Revenu PI exonéré'],
            'intellectualProperty.patentBox.rdDeductionTotal' => ['Deduzione R&S al 150% (art. 25a)', 'R&D deduction at 150% (Art. 25a)', 'F&E-Abzug zu 150% (Art. 25a)', 'Déduction R&D à 150% (art. 25a)'],
            'intellectualProperty.patentBox.rdDeductionExtra' => ['Maggiorazione di deduzione R&S', 'Additional R&D deduction', 'Zusätzlicher F&E-Abzug', 'Déduction R&D supplémentaire'],
            'intellectualProperty.patentBox.italian' => ['Superdeduzione italiana 110% (DL 146/2021)', 'Italian 110% super deduction (DL 146/2021)', 'Italienischer Superabzug 110% (DL 146/2021)', 'Super-déduction italienne de 110% (DL 146/2021)'],
            'intellectualProperty.patentBox.unlockedCosts' => ['Costi sbloccati nell’anno', 'Costs unlocked in the year', 'Im Jahr freigegebene Kosten', 'Coûts débloqués dans l’année'],
            'intellectualProperty.patentBox.superDeduction' => ['Superdeduzione (110%)', 'Super deduction (110%)', 'Superabzug (110%)', 'Super-déduction (110%)'],
            'intellectualProperty.patentBox.accumulatingCosts' => ['Costi in accumulo', 'Accumulating costs', 'Anzusammelnde Kosten', 'Coûts en cumul'],
            'intellectualProperty.patentBox.expiredCosts' => ['Costi decaduti', 'Expired costs', 'Verfallene Kosten', 'Coûts échus'],
            'intellectualProperty.patentBox.recapture' => ['Monitoraggio recapture a 8 anni', '8-year recapture tracker', '8-Jahres-Recapture-Tracker', 'Suivi du recapture sur 8 ans'],
            'intellectualProperty.patentBox.qualifyingCosts' => ['Costi qualificati', 'Qualifying costs', 'Qualifizierende Kosten', 'Coûts éligibles'],
            'intellectualProperty.patentBox.unlockYear' => ['Anno di sblocco', 'Unlock year', 'Freigabejahr', 'Année de déblocage'],
            'intellectualProperty.patentBox.ledgers' => ['Registri salvati', 'Saved ledgers', 'Gespeicherte Register', 'Registres enregistrés'],
            'intellectualProperty.patentBox.noLedgers' => ['Nessun registro salvato.', 'No saved ledgers.', 'Keine gespeicherten Register.', 'Aucun registre enregistré.'],
            'intellectualProperty.patentBox.dossier' => ['Dossier di protezione dalle sanzioni', 'Penalty protection dossier', 'Dossier zum Sanktionsschutz', 'Dossier de protection contre les pénalités'],
            'intellectualProperty.patentBox.hash' => ['Impronta', 'Hash', 'Hash', 'Empreinte'],
            'intellectualProperty.patentBox.timestampAt' => ['Marca temporale del', 'Time-stamped at', 'Zeitstempel vom', 'Horodaté le'],
            'intellectualProperty.patentBox.provider' => ['Fornitore', 'Provider', 'Anbieter', 'Fournisseur'],
            'intellectualProperty.patentBox.stampKind' => ['Tipo di marca', 'Stamp type', 'Art des Zeitstempels', 'Type d’horodatage'],
            'intellectualProperty.patentBox.stampQualified' => ['Marca temporale qualificata', 'Qualified timestamp', 'Qualifizierter Zeitstempel', 'Horodatage qualifié'],
            'intellectualProperty.patentBox.stampLocal' => ['Marca con orologio locale', 'Local-clock stamp', 'Zeitstempel der lokalen Uhr', 'Horodatage par horloge locale'],
            'intellectualProperty.patentBox.stampLocalHint' => ['La marca usa l’orologio del sistema e non è una marca temporale qualificata: non ha valore legale pieno.', 'The stamp uses the system clock and is not a qualified timestamp: it has no full legal value.', 'Der Zeitstempel nutzt die Systemuhr und ist kein qualifizierter Zeitstempel: er hat keinen vollen Beweiswert.', 'L’horodatage utilise l’horloge du système et n’est pas un horodatage qualifié : il n’a pas de pleine valeur légale.'],
            'intellectualProperty.patentBox.verifyOk' => ['Integrità verificata: il dossier corrisponde all’impronta.', 'Integrity verified: the dossier matches its hash.', 'Integrität geprüft: Das Dossier entspricht dem Hash.', 'Intégrité vérifiée : le dossier correspond à son empreinte.'],
            'intellectualProperty.patentBox.verifyFailed' => ['Verifica fallita: il dossier non corrisponde più all’impronta.', 'Verification failed: the dossier no longer matches its hash.', 'Prüfung fehlgeschlagen: Das Dossier entspricht nicht mehr dem Hash.', 'Échec de la vérification : le dossier ne correspond plus à son empreinte.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function codes(): array
    {
        $labels = [
            'ipType' => [
                'PATENT' => ['Brevetto', 'Patent', 'Patent', 'Brevet'],
                'UTILITY_MODEL' => ['Modello di utilità', 'Utility model', 'Gebrauchsmuster', 'Modèle d’utilité'],
                'INDUSTRIAL_DESIGN' => ['Disegno industriale', 'Industrial design', 'Industrielles Design', 'Dessin et modèle industriel'],
                'TRADEMARK' => ['Marchio', 'Trademark', 'Marke', 'Marque'],
                'DOMAIN_NAME' => ['Nome a dominio', 'Domain name', 'Domainname', 'Nom de domaine'],
                'TRADE_SECRET_KNOWHOW' => ['Segreto commerciale / know-how', 'Trade secret / know-how', 'Geschäftsgeheimnis / Know-how', 'Secret d’affaires / savoir-faire'],
                'COPYRIGHT_SOFTWARE' => ['Diritto d’autore / software', 'Copyright / software', 'Urheberrecht / Software', 'Droit d’auteur / logiciel'],
            ],
            'status' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'FILED' => ['Depositato', 'Filed', 'Angemeldet', 'Déposé'],
                'PUBLISHED' => ['Pubblicato', 'Published', 'Veröffentlicht', 'Publié'],
                'GRANTED_REGISTERED' => ['Concesso / registrato', 'Granted / registered', 'Erteilt / eingetragen', 'Délivré / enregistré'],
                'OPPOSED' => ['In opposizione', 'Opposed', 'Angefochten', 'Opposé'],
                'LAPSED_EXPIRED' => ['Decaduto / scaduto', 'Lapsed / expired', 'Erloschen / abgelaufen', 'Déchu / expiré'],
                'ABANDONED' => ['Abbandonato', 'Abandoned', 'Aufgegeben', 'Abandonné'],
            ],
            'office' => [
                'IPI_CH' => ['IPI (Svizzera)', 'IPI (Switzerland)', 'IGE (Schweiz)', 'IPI (Suisse)'],
                'UIBM_IT' => ['UIBM (Italia)', 'UIBM (Italy)', 'UIBM (Italien)', 'UIBM (Italie)'],
                'EPO' => ['EPO (brevetto europeo)', 'EPO (European patent)', 'EPO (Europäisches Patent)', 'EPO (brevet européen)'],
                'EUIPO' => ['EUIPO (marchio UE)', 'EUIPO (EU trademark)', 'EUIPO (Unionsmarke)', 'EUIPO (marque de l’UE)'],
                'WIPO_PCT' => ['WIPO (PCT)', 'WIPO (PCT)', 'WIPO (PCT)', 'WIPO (PCT)'],
                'WIPO_MADRID' => ['WIPO (Madrid)', 'WIPO (Madrid)', 'WIPO (Madrid)', 'WIPO (Madrid)'],
                'USPTO' => ['USPTO (Stati Uniti)', 'USPTO (United States)', 'USPTO (USA)', 'USPTO (États-Unis)'],
                'CNIPA' => ['CNIPA (Cina)', 'CNIPA (China)', 'CNIPA (China)', 'CNIPA (Chine)'],
                'OTHER' => ['Altro ufficio', 'Other office', 'Anderes Amt', 'Autre office'],
            ],
            'opposition' => [
                'NONE' => ['Nessuna', 'None', 'Keiner', 'Aucune'],
                'PENDING_ACTIVE' => ['In corso (attiva)', 'Pending (active)', 'Hängig (aktiv)', 'En cours (active)'],
                'PENDING_DEFENSIVE' => ['In corso (difensiva)', 'Pending (defensive)', 'Hängig (defensiv)', 'En cours (défensive)'],
                'RESOLVED' => ['Risolta', 'Resolved', 'Erledigt', 'Résolue'],
            ],
            'markType' => [
                'WORD' => ['Denominativo', 'Word mark', 'Wortmarke', 'Marque verbale'],
                'FIGURATIVE' => ['Figurativo', 'Figurative mark', 'Bildmarke', 'Marque figurative'],
                'COMBINED' => ['Combinato', 'Combined mark', 'Kombinierte Marke', 'Marque combinée'],
                '3D' => ['Tridimensionale', '3D mark', '3D-Marke', 'Marque tridimensionnelle'],
                'SOUND' => ['Sonoro', 'Sound mark', 'Klangmarke', 'Marque sonore'],
            ],
            'feeType' => [
                'PATENT_ANNUITY' => ['Annualità brevetto', 'Patent annuity', 'Patent-Jahresgebühr', 'Annuité de brevet'],
                'TRADEMARK_RENEWAL' => ['Rinnovo marchio', 'Trademark renewal', 'Markenverlängerung', 'Renouvellement de marque'],
                'DESIGN_RENEWAL' => ['Rinnovo disegno', 'Design renewal', 'Designverlängerung', 'Renouvellement de dessin'],
                'PRIORITY_EXTENSION' => ['Estensione della priorità', 'Priority extension', 'Prioritätserstreckung', 'Extension de la priorité'],
                'PCT_NATIONAL_ENTRY' => ['Fase nazionale PCT', 'PCT national phase', 'Nationale Phase PCT', 'Phase nationale PCT'],
                'EPO_VALIDATION' => ['Convalida EPO', 'EPO validation', 'EPO-Validierung', 'Validation EPO'],
            ],
            'annuityStatus' => [
                'UPCOMING' => ['In arrivo', 'Upcoming', 'Bevorstehend', 'À venir'],
                'DUE_SOON' => ['In scadenza', 'Due soon', 'Bald fällig', 'Bientôt échu'],
                'IN_GRACE_PERIOD' => ['In periodo di grazia', 'In grace period', 'In Nachfrist', 'En délai de grâce'],
                'PAID' => ['Pagata', 'Paid', 'Bezahlt', 'Payée'],
                'WAIVED_ABANDONED' => ['Rinunciata', 'Waived / abandoned', 'Verzichtet / aufgegeben', 'Abandonnée'],
                'LAPSED' => ['Decaduta', 'Lapsed', 'Erloschen', 'Déchue'],
            ],
            'awardRegime' => [
                'IT_ART_64_CPI' => ['Italia, art. 64 CPI', 'Italy, Art. 64 CPI', 'Italien, Art. 64 CPI', 'Italie, art. 64 CPI'],
                'CH_ART_332_CO' => ['Svizzera, art. 332 CO', 'Switzerland, Art. 332 CO', 'Schweiz, Art. 332 OR', 'Suisse, art. 332 CO'],
                'CONTRACTUAL' => ['Contrattuale', 'Contractual', 'Vertraglich', 'Contractuel'],
            ],
            'category' => [
                'SERVICE_INVENTION' => ['Invenzione di servizio', 'Service invention', 'Diensterfindung', 'Invention de service'],
                'COMPANY_INVENTION' => ['Invenzione d’azienda', 'Company invention', 'Firmenerfindung', 'Invention d’entreprise'],
                'OCCASIONAL_INVENTION' => ['Invenzione occasionale', 'Occasional invention', 'Gelegenheitserfindung', 'Invention occasionnelle'],
            ],
            'awardStatus' => [
                'CALCULATED' => ['Calcolato', 'Calculated', 'Berechnet', 'Calculée'],
                'APPROVED' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvée'],
                'PAID' => ['Pagato', 'Paid', 'Bezahlt', 'Payée'],
            ],
            'direction' => [
                'LICENSING_IN' => ['Licenza in entrata (licenziatario)', 'Licensing in (licensee)', 'Einlizenzierung (Lizenznehmer)', 'Licence entrante (licencié)'],
                'LICENSING_OUT' => ['Licenza in uscita (licenziante)', 'Licensing out (licensor)', 'Auslizenzierung (Lizenzgeber)', 'Licence sortante (concédant)'],
            ],
            'exclusivity' => [
                'EXCLUSIVE' => ['Esclusiva', 'Exclusive', 'Exklusiv', 'Exclusive'],
                'NON_EXCLUSIVE' => ['Non esclusiva', 'Non-exclusive', 'Nicht exklusiv', 'Non exclusive'],
                'SOLE' => ['Unica', 'Sole', 'Alleinlizenz', 'Unique'],
            ],
            'basis' => [
                'NET_SALES_PERCENTAGE' => ['Percentuale sulle vendite nette', 'Percentage of net sales', 'Prozentsatz des Nettoumsatzes', 'Pourcentage des ventes nettes'],
                'TIERED_VOLUME_REVENUE' => ['Scaglioni per volume / ricavi', 'Tiered by volume / revenue', 'Gestaffelt nach Menge / Umsatz', 'Paliers par volume / chiffre d’affaires'],
                'FIXED_PER_UNIT' => ['Importo fisso per unità', 'Fixed amount per unit', 'Fester Betrag pro Einheit', 'Montant fixe par unité'],
            ],
            'tierMode' => [
                'PROGRESSIVE' => ['Progressivo (per fascia)', 'Progressive (per band)', 'Progressiv (pro Band)', 'Progressif (par tranche)'],
                'WHOLE_VOLUME' => ['Sull’intero volume', 'Whole volume', 'Gesamtvolumen', 'Sur le volume total'],
            ],
            'frequency' => [
                'MONTHLY' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
                'QUARTERLY' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
                'SEMI_ANNUAL' => ['Semestrale', 'Semi-annual', 'Halbjährlich', 'Semestrielle'],
                'ANNUAL' => ['Annuale', 'Annual', 'Jährlich', 'Annuelle'],
            ],
            'guaranteePeriod' => [
                'QUARTERLY' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
                'ANNUAL' => ['Annuale', 'Annual', 'Jährlich', 'Annuelle'],
            ],
            'withholding' => [
                'NONE' => ['Nessuna ritenuta', 'No withholding', 'Keine Quellensteuer', 'Aucune retenue'],
                'CDI_CH_IT_5_PERCENT' => ['CDI Svizzera-Italia (5%)', 'CH-IT double tax treaty (5%)', 'DBA Schweiz-Italien (5%)', 'CDI Suisse-Italie (5%)'],
                'EU_INTEREST_ROYALTIES_DIRECTIVE' => ['Direttiva UE interessi e canoni', 'EU Interest and Royalties Directive', 'EU-Zins- und Lizenzgebührenrichtlinie', 'Directive UE intérêts et redevances'],
                'CUSTOM' => ['Aliquota personalizzata', 'Custom rate', 'Individueller Satz', 'Taux personnalisé'],
            ],
            'agreementStatus' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
                'SUSPENDED' => ['Sospeso', 'Suspended', 'Ausgesetzt', 'Suspendu'],
                'EXPIRED' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
                'TERMINATED' => ['Risolto', 'Terminated', 'Beendet', 'Résilié'],
            ],
            'statementStatus' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'CONFIRMED' => ['Confermato', 'Confirmed', 'Bestätigt', 'Confirmé'],
                'INVOICED' => ['Fatturato', 'Invoiced', 'Fakturiert', 'Facturé'],
                'SETTLED' => ['Liquidato', 'Settled', 'Beglichen', 'Réglé'],
                'DISPUTED' => ['Contestato', 'Disputed', 'Beanstandet', 'Contesté'],
            ],
            'taxRegime' => [
                'CH_LAID_ART_24A_CANTONAL' => ['Svizzera: LAID art. 24a (cantonale)', 'Switzerland: LAID Art. 24a (cantonal)', 'Schweiz: StHG Art. 24a (kantonal)', 'Suisse : LHID art. 24a (cantonal)'],
                'IT_DL_146_2021_SUPER_DEDUCTION_110' => ['Italia: DL 146/2021, superdeduzione 110%', 'Italy: DL 146/2021, 110% super deduction', 'Italien: DL 146/2021, Superabzug 110%', 'Italie : DL 146/2021, super-déduction de 110%'],
            ],
            'dossierStatus' => [
                'NOT_STARTED' => ['Non avviato', 'Not started', 'Nicht begonnen', 'Non démarré'],
                'IN_PROGRESS' => ['In corso', 'In progress', 'In Bearbeitung', 'En cours'],
                'READY_FOR_TIMESTAMP' => ['Pronto per la marca temporale', 'Ready for timestamp', 'Bereit für den Zeitstempel', 'Prêt pour l’horodatage'],
                'TIMESTAMPED_ARCHIVED' => ['Marcato e archiviato', 'Time-stamped and archived', 'Zeitgestempelt und archiviert', 'Horodaté et archivé'],
            ],
            'coverage' => [
                'GRANTED' => ['Concesso', 'Granted', 'Erteilt', 'Délivré'],
                'PENDING' => ['In corso', 'Pending', 'Hängig', 'En cours'],
                'EXPIRING' => ['In scadenza', 'Expiring', 'Läuft ab', 'Expire bientôt'],
                'NONE' => ['Nessuna copertura', 'No coverage', 'Keine Abdeckung', 'Aucune couverture'],
            ],
            'timeline' => [
                'PRIORITY_DATE' => ['Data di priorità', 'Priority date', 'Prioritätsdatum', 'Date de priorité'],
                'FILING' => ['Deposito', 'Filing', 'Anmeldung', 'Dépôt'],
                'PRIORITY_DEADLINE' => ['Termine di priorità (Parigi)', 'Priority deadline (Paris)', 'Prioritätsfrist (Paris)', 'Délai de priorité (Paris)'],
                'PCT_NATIONAL_PHASE' => ['Ingresso in fase nazionale PCT', 'PCT national phase entry', 'Eintritt in die nationale PCT-Phase', 'Entrée en phase nationale PCT'],
                'PUBLICATION' => ['Pubblicazione', 'Publication', 'Veröffentlichung', 'Publication'],
                'GRANT' => ['Concessione / registrazione', 'Grant / registration', 'Erteilung / Eintragung', 'Délivrance / enregistrement'],
                'OPPOSITION_DEADLINE' => ['Termine di opposizione', 'Opposition deadline', 'Widerspruchsfrist', 'Délai d’opposition'],
                'EXPIRATION' => ['Scadenza del diritto', 'Expiry of the right', 'Ablauf des Rechts', 'Expiration du droit'],
            ],
            'recapture' => [
                'ACCUMULATING' => ['In accumulo', 'Accumulating', 'Wird angesammelt', 'En cumul'],
                'UNLOCKED' => ['Sbloccato', 'Unlocked', 'Freigegeben', 'Débloqué'],
                'EXPIRED' => ['Decaduto', 'Expired', 'Verfallen', 'Échu'],
            ],
            'region' => [
                'CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
                'IT' => ['Italia', 'Italy', 'Italien', 'Italie'],
                'EP' => ['EPO (brevetto europeo)', 'EPO (European patent)', 'EPO (Europäisches Patent)', 'EPO (brevet européen)'],
                'EM' => ['EUIPO (marchio UE)', 'EUIPO (EU trademark)', 'EUIPO (Unionsmarke)', 'EUIPO (marque de l’UE)'],
                'WO' => ['WIPO (internazionale)', 'WIPO (international)', 'WIPO (international)', 'WIPO (international)'],
                'US' => ['Stati Uniti', 'United States', 'USA', 'États-Unis'],
                'CN' => ['Cina', 'China', 'China', 'Chine'],
                'DE' => ['Germania', 'Germany', 'Deutschland', 'Allemagne'],
                'FR' => ['Francia', 'France', 'Frankreich', 'France'],
                'GB' => ['Regno Unito', 'United Kingdom', 'Vereinigtes Königreich', 'Royaume-Uni'],
                'JP' => ['Giappone', 'Japan', 'Japan', 'Japon'],
            ],
        ];

        $definitions = [];

        foreach ($labels as $group => $values) {
            foreach ($values as $value => $tuple) {
                $definitions["intellectualProperty.{$group}.{$value}"] = $tuple;
            }
        }

        return $definitions;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'intellectualProperty.error.generic' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Réessayez.'],
            'intellectualProperty.error.family_not_found' => ['Famiglia IP non trovata.', 'IP family not found.', 'IP-Familie nicht gefunden.', 'Famille PI introuvable.'],
            'intellectualProperty.error.filing_not_found' => ['Deposito non trovato.', 'Filing not found.', 'Anmeldung nicht gefunden.', 'Dépôt introuvable.'],
            'intellectualProperty.error.annuity_not_found' => ['Annualità non trovata.', 'Annuity not found.', 'Jahresgebühr nicht gefunden.', 'Annuité introuvable.'],
            'intellectualProperty.error.award_not_found' => ['Compenso non trovato.', 'Inventor award not found.', 'Erfindervergütung nicht gefunden.', 'Rémunération d’inventeur introuvable.'],
            'intellectualProperty.error.agreement_not_found' => ['Contratto di licenza non trovato.', 'Licensing agreement not found.', 'Lizenzvertrag nicht gefunden.', 'Contrat de licence introuvable.'],
            'intellectualProperty.error.statement_not_found' => ['Rendiconto non trovato.', 'Royalty statement not found.', 'Lizenzabrechnung nicht gefunden.', 'Relevé de redevances introuvable.'],
            'intellectualProperty.error.ledger_not_found' => ['Registro Patent Box non trovato.', 'Patent Box ledger not found.', 'Patent-Box-Register nicht gefunden.', 'Registre Patent Box introuvable.'],
            'intellectualProperty.error.unknown_sku' => ['Alcuni articoli di catalogo non esistono.', 'Some catalog items do not exist.', 'Einige Katalogartikel existieren nicht.', 'Certains articles du catalogue n’existent pas.'],
            'intellectualProperty.error.unknown_family' => ['Una o più famiglie IP non esistono.', 'One or more IP families do not exist.', 'Eine oder mehrere IP-Familien existieren nicht.', 'Une ou plusieurs familles PI n’existent pas.'],
            'intellectualProperty.error.nice_class_requires_trademark' => ['Le classi si possono indicare solo per marchi e disegni industriali.', 'Classes can only be set on trademarks and industrial designs.', 'Klassen können nur bei Marken und industriellen Designs angegeben werden.', 'Les classes ne peuvent être indiquées que pour les marques et les dessins industriels.'],
            'intellectualProperty.error.attorney_not_found' => ['Mandatario non trovato.', 'Patent attorney contact not found.', 'Patentanwalt nicht gefunden.', 'Conseil en brevets introuvable.'],
            'intellectualProperty.error.asset_not_found' => ['Cespite non trovato.', 'Fixed asset not found.', 'Anlage nicht gefunden.', 'Immobilisation introuvable.'],
            'intellectualProperty.error.counterparty_not_found' => ['Controparte non trovata.', 'Counterparty not found.', 'Vertragspartner nicht gefunden.', 'Contrepartie introuvable.'],
            'intellectualProperty.error.employee_not_found' => ['Dipendente non trovato.', 'Employee not found.', 'Mitarbeiter nicht gefunden.', 'Employé introuvable.'],
            'intellectualProperty.error.expense_invoice_not_found' => ['Fattura passiva non trovata.', 'Expense invoice not found.', 'Eingangsrechnung nicht gefunden.', 'Facture fournisseur introuvable.'],
            'intellectualProperty.error.annuity_closed' => ['L’annualità è già pagata o rinunciata.', 'The annuity is already paid or waived.', 'Die Jahresgebühr ist bereits bezahlt oder aufgegeben.', 'L’annuité est déjà payée ou abandonnée.'],
            'intellectualProperty.error.inventor_required' => ['Seleziona un dipendente o indica il nome di un inventore esterno.', 'Select an employee or enter the name of an external inventor.', 'Mitarbeiter wählen oder Namen eines externen Erfinders eingeben.', 'Sélectionnez un employé ou saisissez le nom d’un inventeur externe.'],
            'intellectualProperty.error.contribution_exceeds_total' => ['I contributi degli inventori superano il 100%.', 'The contributions of the inventors exceed 100%.', 'Die Beiträge der Erfinder übersteigen 100%.', 'Les contributions des inventeurs dépassent 100%.'],
            'intellectualProperty.error.award_paid' => ['Un compenso pagato non può essere modificato.', 'A paid award cannot be changed.', 'Eine bezahlte Vergütung kann nicht geändert werden.', 'Une rémunération payée ne peut pas être modifiée.'],
            'intellectualProperty.error.award_invalid_transition' => ['Il compenso non è in uno stato che consente questo passaggio.', 'The award is not in a state that allows this step.', 'Die Vergütung befindet sich nicht in einem Status, der diesen Schritt erlaubt.', 'La rémunération n’est pas dans un état permettant cette étape.'],
            'intellectualProperty.error.invalid_tiers' => ['Gli scaglioni non sono validi: partono da zero, sono contigui e solo l’ultimo è aperto.', 'The rate tiers are not valid: they start at zero, are contiguous and only the last one is open ended.', 'Die Stufen sind ungültig: Sie beginnen bei null, schliessen lückenlos an und nur die letzte ist offen.', 'Les paliers ne sont pas valides : ils commencent à zéro, sont contigus et seul le dernier est ouvert.'],
            'intellectualProperty.error.agreement_locked' => ['Si può modificare solo un contratto in bozza o sospeso.', 'Only a draft or suspended agreement can be changed.', 'Nur ein Vertrag im Entwurf oder ausgesetzt kann geändert werden.', 'Seul un contrat en brouillon ou suspendu peut être modifié.'],
            'intellectualProperty.error.agreement_has_statements' => ['Un contratto con rendiconti non può essere eliminato.', 'An agreement with royalty statements cannot be deleted.', 'Ein Vertrag mit Lizenzabrechnungen kann nicht gelöscht werden.', 'Un contrat avec des relevés de redevances ne peut pas être supprimé.'],
            'intellectualProperty.error.agreement_invalid_transition' => ['Il contratto non può passare a questo stato.', 'The agreement cannot move to this status.', 'Der Vertrag kann nicht in diesen Status wechseln.', 'Le contrat ne peut pas passer à ce statut.'],
            'intellectualProperty.error.agreement_needs_tiers' => ['Definisci gli scaglioni di royalty prima di attivare il contratto.', 'Define the royalty rate tiers before activating the agreement.', 'Die Lizenzstufen vor der Aktivierung des Vertrags festlegen.', 'Définissez les paliers de redevance avant d’activer le contrat.'],
            'intellectualProperty.error.agreement_not_active' => ['I rendiconti si possono generare solo per un contratto attivo, sospeso o scaduto.', 'Statements can only be generated for an active, suspended or expired agreement.', 'Abrechnungen können nur für einen aktiven, ausgesetzten oder abgelaufenen Vertrag erstellt werden.', 'Les relevés ne peuvent être générés que pour un contrat actif, suspendu ou expiré.'],
            'intellectualProperty.error.invalid_period' => ['La fine del periodo precede l’inizio.', 'The end of the period is before its start.', 'Das Periodenende liegt vor dem Beginn.', 'La fin de la période précède son début.'],
            'intellectualProperty.error.period_outside_agreement' => ['Il periodo è fuori dalla durata del contratto.', 'The period is outside the term of the agreement.', 'Die Periode liegt ausserhalb der Vertragslaufzeit.', 'La période est en dehors de la durée du contrat.'],
            'intellectualProperty.error.period_overlaps_statement' => ['Il periodo si sovrappone a un rendiconto già confermato.', 'The period overlaps a statement that is already confirmed.', 'Die Periode überschneidet sich mit einer bereits bestätigten Abrechnung.', 'La période chevauche un relevé déjà confirmé.'],
            'intellectualProperty.error.statement_not_draft' => ['Si può confermare o eliminare solo una bozza.', 'Only a draft statement can be confirmed or deleted.', 'Nur ein Entwurf kann bestätigt oder gelöscht werden.', 'Seul un brouillon peut être confirmé ou supprimé.'],
            'intellectualProperty.error.statement_invalid_transition' => ['Il rendiconto non è in uno stato che consente questo passaggio.', 'The statement is not in a state that allows this step.', 'Die Abrechnung befindet sich nicht in einem Status, der diesen Schritt erlaubt.', 'Le relevé n’est pas dans un état permettant cette étape.'],
            'intellectualProperty.error.dossier_sealed' => ['Il dossier è sigillato e non può essere modificato.', 'The dossier is sealed and cannot be changed.', 'Das Dossier ist versiegelt und kann nicht geändert werden.', 'Le dossier est scellé et ne peut pas être modifié.'],
            'intellectualProperty.error.dossier_not_ready' => ['Genera il dossier prima di apporre la marca temporale.', 'Generate the dossier before sealing it.', 'Das Dossier vor dem Versiegeln erstellen.', 'Générez le dossier avant de l’horodater.'],
            'intellectualProperty.error.dossier_tampered' => ['Il dossier archiviato non corrisponde più alla sua impronta.', 'The stored dossier no longer matches its hash.', 'Das gespeicherte Dossier entspricht nicht mehr seinem Hash.', 'Le dossier archivé ne correspond plus à son empreinte.'],
        ];
    }

    /**
     * Descriptions of the 45 classes of the Nice classification (goods 1-34, services 35-45).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function nice(): array
    {
        $classes = [
            1 => ['Prodotti chimici per l’industria, la scienza e la fotografia', 'Chemicals for industry, science and photography', 'Chemische Erzeugnisse für Industrie, Wissenschaft und Fotografie', 'Produits chimiques destinés à l’industrie, aux sciences et à la photographie'],
            2 => ['Colori, vernici, lacche e protettivi contro la ruggine', 'Paints, varnishes, lacquers and rust preservatives', 'Farben, Firnisse, Lacke und Rostschutzmittel', 'Peintures, vernis, laques et produits antirouille'],
            3 => ['Cosmetici e prodotti per la pulizia, saponi e profumeria', 'Cosmetics and cleaning preparations, soaps and perfumery', 'Kosmetika und Reinigungsmittel, Seifen und Parfümerie', 'Cosmétiques et produits de nettoyage, savons et parfumerie'],
            4 => ['Oli e grassi industriali, combustibili e illuminanti', 'Industrial oils and greases, fuels and illuminants', 'Technische Öle und Fette, Brennstoffe und Leuchtstoffe', 'Huiles et graisses industrielles, combustibles et éclairage'],
            5 => ['Prodotti farmaceutici, veterinari e igienici, integratori dietetici', 'Pharmaceuticals, veterinary and sanitary products, dietary supplements', 'Pharmazeutische und veterinärmedizinische Erzeugnisse, Nahrungsergänzungsmittel', 'Produits pharmaceutiques, vétérinaires et hygiéniques, compléments alimentaires'],
            6 => ['Metalli comuni e loro leghe, materiali da costruzione metallici', 'Common metals and their alloys, metal building materials', 'Unedle Metalle und ihre Legierungen, Baumaterialien aus Metall', 'Métaux communs et leurs alliages, matériaux de construction métalliques'],
            7 => ['Macchine e macchine utensili, motori', 'Machines and machine tools, motors and engines', 'Maschinen und Werkzeugmaschinen, Motoren', 'Machines et machines-outils, moteurs'],
            8 => ['Utensili e strumenti a mano, posate, armi bianche', 'Hand tools and implements, cutlery, side arms', 'Handwerkzeuge und -geräte, Essbesteck, blanke Waffen', 'Outils et instruments à main, couverts, armes blanches'],
            9 => ['Apparecchi scientifici, elettrici ed elettronici, software', 'Scientific, electric and electronic apparatus, software', 'Wissenschaftliche, elektrische und elektronische Apparate, Software', 'Appareils scientifiques, électriques et électroniques, logiciels'],
            10 => ['Apparecchi e strumenti medici, chirurgici e dentistici', 'Medical, surgical and dental apparatus and instruments', 'Medizinische, chirurgische und zahnärztliche Apparate und Instrumente', 'Appareils et instruments médicaux, chirurgicaux et dentaires'],
            11 => ['Apparecchi di illuminazione, riscaldamento, refrigerazione e sanitari', 'Apparatus for lighting, heating, cooling and sanitary purposes', 'Beleuchtungs-, Heizungs-, Kühl- und Sanitäranlagen', 'Appareils d’éclairage, de chauffage, de réfrigération et sanitaires'],
            12 => ['Veicoli e apparecchi di locomozione', 'Vehicles and apparatus for locomotion', 'Fahrzeuge und Beförderungsmittel', 'Véhicules et appareils de locomotion'],
            13 => ['Armi da fuoco, munizioni ed esplosivi, fuochi d’artificio', 'Firearms, ammunition and explosives, fireworks', 'Schusswaffen, Munition und Sprengstoffe, Feuerwerkskörper', 'Armes à feu, munitions et explosifs, artifices'],
            14 => ['Metalli preziosi, gioielleria, orologeria', 'Precious metals, jewellery, horological instruments', 'Edelmetalle, Schmuckwaren, Uhren', 'Métaux précieux, bijouterie, horlogerie'],
            15 => ['Strumenti musicali', 'Musical instruments', 'Musikinstrumente', 'Instruments de musique'],
            16 => ['Carta, cartone, stampati e articoli di cancelleria', 'Paper, cardboard, printed matter and stationery', 'Papier, Pappe, Druckereierzeugnisse und Schreibwaren', 'Papier, carton, imprimés et articles de papeterie'],
            17 => ['Gomma, materie plastiche semilavorate, materiali isolanti', 'Rubber, semi-finished plastics, insulating materials', 'Kautschuk, Kunststoffhalbfabrikate, Isoliermaterialien', 'Caoutchouc, matières plastiques mi-ouvrées, matériaux isolants'],
            18 => ['Pelle e imitazioni, borse, ombrelli, articoli da viaggio', 'Leather and imitations, bags, umbrellas, travel goods', 'Leder und Lederimitationen, Taschen, Schirme, Reisegepäck', 'Cuir et imitations, sacs, parapluies, articles de voyage'],
            19 => ['Materiali da costruzione non metallici', 'Non-metallic building materials', 'Baumaterialien (nicht aus Metall)', 'Matériaux de construction non métalliques'],
            20 => ['Mobili, specchi, cornici, articoli non metallici di imballaggio', 'Furniture, mirrors, picture frames, non-metallic containers', 'Möbel, Spiegel, Bilderrahmen, Behälter (nicht aus Metall)', 'Meubles, miroirs, cadres, contenants non métalliques'],
            21 => ['Utensili e recipienti per la casa e la cucina, vetro e porcellana', 'Household or kitchen utensils and containers, glassware and porcelain', 'Haushalts- und Küchengeräte und -behälter, Glas und Porzellan', 'Ustensiles et récipients pour le ménage et la cuisine, verre et porcelaine'],
            22 => ['Corde, reti, tende, tele cerate, sacchi, materiali d’imbottitura', 'Ropes, nets, tents, tarpaulins, sacks, padding materials', 'Seile, Netze, Zelte, Planen, Säcke, Polstermaterial', 'Cordes, filets, tentes, bâches, sacs, matières de rembourrage'],
            23 => ['Filati e fili per uso tessile', 'Yarns and threads for textile use', 'Garne und Fäden für textile Zwecke', 'Fils à usage textile'],
            24 => ['Tessuti e prodotti tessili, biancheria da letto e da tavola', 'Textiles and textile goods, bed and table covers', 'Webstoffe und Textilwaren, Bett- und Tischwäsche', 'Tissus et produits textiles, linge de lit et de table'],
            25 => ['Abbigliamento, calzature, cappelleria', 'Clothing, footwear, headwear', 'Bekleidungsstücke, Schuhwaren, Kopfbedeckungen', 'Vêtements, chaussures, chapellerie'],
            26 => ['Merletti e ricami, nastri, bottoni, spille, fiori artificiali', 'Lace and embroidery, ribbons, buttons, pins, artificial flowers', 'Spitzen und Stickereien, Bänder, Knöpfe, Nadeln, künstliche Blumen', 'Dentelles et broderies, rubans, boutons, épingles, fleurs artificielles'],
            27 => ['Tappeti, stuoie, linoleum, rivestimenti murali non tessili', 'Carpets, rugs, mats, linoleum, non-textile wall hangings', 'Teppiche, Fussmatten, Linoleum, Wandbehänge (nicht aus Textilstoff)', 'Tapis, nattes, linoléum, tentures murales non textiles'],
            28 => ['Giochi, giocattoli, articoli sportivi e ginnici', 'Games, toys, gymnastic and sporting articles', 'Spiele, Spielzeug, Turn- und Sportartikel', 'Jeux, jouets, articles de gymnastique et de sport'],
            29 => ['Carne, pesce, frutta e ortaggi conservati, uova, latte e latticini, oli e grassi alimentari', 'Meat, fish, preserved fruit and vegetables, eggs, milk and dairy, edible oils and fats', 'Fleisch, Fisch, konserviertes Obst und Gemüse, Eier, Milch und Milchprodukte, Speiseöle und -fette', 'Viande, poisson, fruits et légumes conservés, œufs, lait et produits laitiers, huiles et graisses comestibles'],
            30 => ['Caffè, tè, cacao, farine, pane, pasticceria, zucchero, spezie', 'Coffee, tea, cocoa, flour, bread, pastry, sugar, spices', 'Kaffee, Tee, Kakao, Mehl, Brot, Backwaren, Zucker, Gewürze', 'Café, thé, cacao, farines, pain, pâtisserie, sucre, épices'],
            31 => ['Prodotti agricoli, orticoli e forestali grezzi, animali vivi, mangimi', 'Raw agricultural, horticultural and forestry products, live animals, animal feed', 'Rohe land-, garten- und forstwirtschaftliche Erzeugnisse, lebende Tiere, Futtermittel', 'Produits agricoles, horticoles et forestiers bruts, animaux vivants, aliments pour animaux'],
            32 => ['Birre, bevande analcoliche, acque minerali, succhi di frutta', 'Beers, non-alcoholic beverages, mineral waters, fruit juices', 'Biere, alkoholfreie Getränke, Mineralwasser, Fruchtsäfte', 'Bières, boissons non alcoolisées, eaux minérales, jus de fruits'],
            33 => ['Bevande alcoliche, esclusa la birra', 'Alcoholic beverages, except beers', 'Alkoholische Getränke (ausgenommen Biere)', 'Boissons alcoolisées, à l’exception des bières'],
            34 => ['Tabacco, articoli per fumatori, sigarette elettroniche', 'Tobacco, smokers’ articles, electronic cigarettes', 'Tabak, Raucherartikel, elektronische Zigaretten', 'Tabac, articles pour fumeurs, cigarettes électroniques'],
            35 => ['Pubblicità, gestione di affari commerciali, amministrazione commerciale', 'Advertising, business management, business administration', 'Werbung, Geschäftsführung, Unternehmensverwaltung', 'Publicité, gestion des affaires commerciales, administration commerciale'],
            36 => ['Servizi finanziari, assicurativi, monetari e immobiliari', 'Financial, insurance, monetary and real estate services', 'Finanz-, Versicherungs-, Geld- und Immobilienwesen', 'Services financiers, d’assurance, monétaires et immobiliers'],
            37 => ['Costruzioni, riparazioni, servizi di installazione', 'Construction, repair, installation services', 'Bauwesen, Reparaturwesen, Installationsdienstleistungen', 'Construction, réparation, services d’installation'],
            38 => ['Telecomunicazioni', 'Telecommunications', 'Telekommunikation', 'Télécommunications'],
            39 => ['Trasporto, imballaggio e deposito di merci, organizzazione di viaggi', 'Transport, packaging and storage of goods, travel arrangement', 'Transportwesen, Verpackung und Lagerung von Waren, Veranstaltung von Reisen', 'Transport, emballage et entreposage de marchandises, organisation de voyages'],
            40 => ['Trattamento di materiali, produzione di energia', 'Treatment of materials, energy production', 'Materialbearbeitung, Energieerzeugung', 'Traitement de matériaux, production d’énergie'],
            41 => ['Educazione, formazione, intrattenimento, attività sportive e culturali', 'Education, training, entertainment, sporting and cultural activities', 'Erziehung, Ausbildung, Unterhaltung, sportliche und kulturelle Aktivitäten', 'Éducation, formation, divertissement, activités sportives et culturelles'],
            42 => ['Servizi scientifici e tecnologici, ricerca e progettazione, programmazione', 'Scientific and technological services, research and design, programming', 'Wissenschaftliche und technologische Dienstleistungen, Forschung und Design, Programmierung', 'Services scientifiques et technologiques, recherche et conception, programmation'],
            43 => ['Servizi di ristorazione e di alloggio temporaneo', 'Services for providing food and drink, temporary accommodation', 'Dienstleistungen zur Verpflegung und Beherbergung von Gästen', 'Services de restauration et d’hébergement temporaire'],
            44 => ['Servizi medici, veterinari, di igiene e di bellezza, agricoltura e silvicoltura', 'Medical, veterinary, hygienic and beauty care, agriculture and forestry services', 'Medizinische und veterinärmedizinische Dienstleistungen, Schönheitspflege, Land- und Forstwirtschaft', 'Services médicaux, vétérinaires, de soins d’hygiène et de beauté, agriculture et sylviculture'],
            45 => ['Servizi giuridici, di sicurezza, servizi personali e sociali', 'Legal services, security services, personal and social services', 'Juristische Dienstleistungen, Sicherheitsdienste, persönliche und soziale Dienstleistungen', 'Services juridiques, de sécurité, services personnels et sociaux'],
        ];

        $definitions = [];

        foreach ($classes as $number => $tuple) {
            $definitions["intellectualProperty.nice.{$number}"] = $tuple;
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
