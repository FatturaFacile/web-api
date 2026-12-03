<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the responsibility center accounting and transfer pricing module (Mod 226 / Issue #472): the responsibility center hierarchy with the P&L,
 * ROCE and ROI scorecards and the internal transfers (`rc.*`), and the OECD intercompany agreements, cost plus run wizard, arm's length corridor monitor,
 * benchmark studies and the Country File (IT) / ESTV benefit test (CH) dossier center (`tp.*`), plus the enumeration labels and the error codes the API reports.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and tax acronyms (OECD, CUP, TNMM, IQR, ROS, ROCE, ROI, EBIT, SDI, P/IVA, ESTV, AFC, TUIR, Verrechnungssteuer) stay untranslated.
 */
final class TransferPricingFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::centerLabels(),
            self::centerScorecard(),
            self::agreementLabels(),
            self::runLabels(),
            self::monitorLabels(),
            self::dossierLabels(),
            self::actionsAndMessages(),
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
            'NAV.RC' => ['Centri di responsabilità', 'Responsibility centers', 'Verantwortungsbereiche', 'Centres de responsabilité'],
            'NAV.RC_CENTERS' => ['Gerarchia e P&L', 'Hierarchy and P&L', 'Hierarchie und Erfolgsrechnung', 'Hiérarchie et P&L'],
            'NAV.RC_TRANSFERS' => ['Trasferimenti interni', 'Internal transfers', 'Interne Verrechnungen', 'Transferts internes'],
            'NAV.TP' => ['Transfer pricing', 'Transfer pricing', 'Verrechnungspreise', 'Prix de transfert'],
            'NAV.TP_AGREEMENTS' => ['Contratti intercompany', 'Intercompany agreements', 'Konzernverträge', 'Contrats intragroupe'],
            'NAV.TP_RUNS' => ['Ribaltamenti (cost plus)', 'Allocation runs (cost plus)', 'Umlagen (Cost Plus)', 'Refacturations (cost plus)'],
            'NAV.TP_RUN_WIZARD' => ['Nuovo ribaltamento', 'New allocation run', 'Neue Umlage', 'Nouvelle refacturation'],
            'NAV.TP_RUN_DETAIL' => ['Dettaglio ribaltamento', 'Allocation run detail', 'Umlage im Detail', 'Détail de la refacturation'],
            'NAV.TP_MONITOR' => ['Monitor corridoio OECD', 'OECD corridor monitor', 'OECD-Bandbreitenmonitor', 'Moniteur du corridor OCDE'],
            'NAV.TP_BENCHMARKS' => ['Studi di benchmark', 'Benchmark studies', 'Benchmark-Studien', 'Études de benchmark'],
            'NAV.TP_DOSSIERS' => ['Country File e Benefit Test', 'Country File and benefit test', 'Country File und Benefit Test', 'Country File et benefit test'],
            'PAGE_TITLE.RC_CENTERS' => ['Centri di responsabilità: gerarchia, P&L e ROCE', 'Responsibility centers: hierarchy, P&L and ROCE', 'Verantwortungsbereiche: Hierarchie, Erfolg und ROCE', 'Centres de responsabilité : hiérarchie, P&L et ROCE'],
            'PAGE_TITLE.RC_TRANSFERS' => ['Trasferimenti interni tra centri', 'Internal transfers between centers', 'Interne Verrechnungen zwischen Bereichen', 'Transferts internes entre centres'],
            'PAGE_TITLE.TP_AGREEMENTS' => ['Contratti di servizi intercompany e benefit test', 'Intercompany service agreements and benefit test', 'Konzerndienstleistungsverträge und Benefit Test', 'Contrats de services intragroupe et benefit test'],
            'PAGE_TITLE.TP_RUNS' => ['Ribaltamenti management fee', 'Management fee allocation runs', 'Management-Fee-Umlagen', 'Refacturations de management fees'],
            'PAGE_TITLE.TP_RUN_WIZARD' => ['Procedura guidata di ribaltamento cost plus', 'Cost plus allocation wizard', 'Assistent für die Cost-Plus-Umlage', 'Assistant de refacturation cost plus'],
            'PAGE_TITLE.TP_RUN_DETAIL' => ['Dettaglio del ribaltamento', 'Allocation run detail', 'Detail der Umlage', 'Détail de la refacturation'],
            'PAGE_TITLE.TP_MONITOR' => ['Monitor del corridoio di libera concorrenza OECD (IQR)', 'OECD arm\'s length corridor monitor (IQR)', 'OECD-Fremdvergleichsbandbreite (IQR) im Monitor', 'Moniteur du corridor de pleine concurrence OCDE (IQR)'],
            'PAGE_TITLE.TP_BENCHMARKS' => ['Studi di benchmark OECD', 'OECD benchmark studies', 'OECD-Benchmark-Studien', 'Études de benchmark OCDE'],
            'PAGE_TITLE.TP_DOSSIERS' => ['Country File (IT) e dossier benefit test ESTV (CH)', 'Country File (IT) and ESTV benefit test dossier (CH)', 'Country File (IT) und ESTV-Benefit-Test-Dossier (CH)', 'Country File (IT) et dossier benefit test AFC (CH)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function centerLabels(): array
    {
        return [
            'rc.hierarchy.title' => ['Gerarchia dei centri', 'Center hierarchy', 'Hierarchie der Bereiche', 'Hiérarchie des centres'],
            'rc.hierarchy.empty' => ['Nessun centro di responsabilità: creane uno per iniziare.', 'No responsibility center yet: create one to start.', 'Noch kein Verantwortungsbereich: legen Sie einen an.', 'Aucun centre de responsabilité : créez-en un pour commencer.'],
            'rc.hierarchy.select' => ['Seleziona un centro per vedere il suo conto economico.', 'Select a center to see its P&L.', 'Wählen Sie einen Bereich, um seine Erfolgsrechnung zu sehen.', 'Sélectionnez un centre pour voir son compte de résultat.'],
            'rc.overview.title' => ['Tutti i centri: risultato e redditività', 'All centers: result and profitability', 'Alle Bereiche: Ergebnis und Rentabilität', 'Tous les centres : résultat et rentabilité'],
            'rc.period.from' => ['Dal', 'From', 'Von', 'Du'],
            'rc.period.to' => ['Al', 'To', 'Bis', 'Au'],
            'rc.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'rc.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'rc.field.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'rc.field.type' => ['Tipo di centro', 'Center type', 'Bereichstyp', 'Type de centre'],
            'rc.field.parent' => ['Centro superiore', 'Parent center', 'Übergeordneter Bereich', 'Centre parent'],
            'rc.field.noParent' => ['Nessuno (radice)', 'None (root)', 'Keiner (Wurzel)', 'Aucun (racine)'],
            'rc.field.company' => ['Società', 'Company', 'Gesellschaft', 'Société'],
            'rc.field.costCenter' => ['Centro di costo analitico collegato', 'Linked analytical cost center', 'Verknüpfte Kostenstelle', 'Centre de coûts analytique lié'],
            'rc.field.manager' => ['Responsabile', 'Manager', 'Verantwortliche Person', 'Responsable'],
            'rc.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'rc.field.investedCapital' => ['Capitale investito', 'Invested capital', 'Investiertes Kapital', 'Capital investi'],
            'rc.field.pricingRule' => ['Regola di prezzo interno', 'Internal pricing rule', 'Interne Preisregel', 'Règle de prix interne'],
            'rc.field.markupPct' => ['Ricarico interno %', 'Internal mark-up %', 'Interner Aufschlag %', 'Majoration interne %'],
            'rc.field.transferPrice' => ['Prezzo di trasferimento per unità', 'Transfer price per unit', 'Verrechnungspreis pro Einheit', 'Prix de transfert par unité'],
            'rc.field.validFrom' => ['Valido dal', 'Valid from', 'Gültig ab', 'Valable dès'],
            'rc.field.validTo' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu’au'],
            'rc.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'rc.field.date' => ['Data', 'Date', 'Datum', 'Date'],
            'rc.field.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'rc.field.unitCost' => ['Costo standard unitario', 'Standard unit cost', 'Standardkosten pro Einheit', 'Coût standard unitaire'],
            'rc.field.reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'rc.field.allCenters' => ['Tutti i centri', 'All centers', 'Alle Bereiche', 'Tous les centres'],
            'rc.transfers.empty' => ['Nessun trasferimento interno nel periodo.', 'No internal transfers in the period.', 'Keine internen Verrechnungen im Zeitraum.', 'Aucun transfert interne sur la période.'],
            'rc.transfers.from' => ['Centro fornitore', 'Supplying center', 'Liefernder Bereich', 'Centre fournisseur'],
            'rc.transfers.to' => ['Centro ricevente', 'Receiving center', 'Empfangender Bereich', 'Centre destinataire'],
            'rc.transfers.standardCost' => ['Costo standard', 'Standard cost', 'Standardkosten', 'Coût standard'],
            'rc.transfers.amount' => ['Addebito al centro', 'Charge to the center', 'Belastung des Bereichs', 'Facturation au centre'],
            'rc.transfers.ruleOfCenter' => ['Regola del centro fornitore', 'Rule of the supplying center', 'Regel des liefernden Bereichs', 'Règle du centre fournisseur'],
            'rc.transfers.preview' => ['Importo addebitato al centro ricevente', 'Amount charged to the receiving center', 'Dem empfangenden Bereich belasteter Betrag', 'Montant facturé au centre destinataire'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function centerScorecard(): array
    {
        return [
            'rc.scorecard.externalRevenue' => ['Ricavi esterni', 'External revenue', 'Externer Umsatz', 'Produits externes'],
            'rc.scorecard.internalIn' => ['Trasferimenti interni in entrata (accrediti)', 'Internal transfers in (credits)', 'Interne Verrechnungen Eingang (Gutschriften)', 'Transferts internes entrants (crédits)'],
            'rc.scorecard.internalOut' => ['Trasferimenti interni in uscita (addebiti)', 'Internal transfers out (charges)', 'Interne Verrechnungen Ausgang (Belastungen)', 'Transferts internes sortants (débits)'],
            'rc.scorecard.direct' => ['Costi diretti', 'Direct costs', 'Direkte Kosten', 'Coûts directs'],
            'rc.scorecard.indirect' => ['Costi indiretti', 'Indirect costs', 'Indirekte Kosten', 'Coûts indirects'],
            'rc.scorecard.contribution' => ['Margine di contribuzione', 'Contribution margin', 'Deckungsbeitrag', 'Marge de contribution'],
            'rc.scorecard.ebit' => ['EBIT (risultato operativo)', 'EBIT (operating profit)', 'EBIT (Betriebsergebnis)', 'EBIT (résultat d’exploitation)'],
            'rc.scorecard.capital' => ['Capitale impiegato', 'Capital employed', 'Eingesetztes Kapital', 'Capital employé'],
            'rc.scorecard.roce' => ['ROCE', 'ROCE', 'ROCE', 'ROCE'],
            'rc.scorecard.roi' => ['ROI', 'ROI', 'ROI', 'ROI'],
            'rc.scorecard.children' => ['Centri sottostanti', 'Child centers', 'Untergeordnete Bereiche', 'Centres rattachés'],
            'rc.scorecard.hint' => ['I valori includono i centri sottostanti. ROCE = EBIT / capitale impiegato; ROI = risultato operativo / capitale investito; calcolati sui centri di tipo profitto e investimento con capitale.', 'The figures include the child centers. ROCE = EBIT / capital employed; ROI = operating profit / invested capital; shown for profit and investment centers that hold capital.', 'Die Werte enthalten die untergeordneten Bereiche. ROCE = EBIT / eingesetztes Kapital; ROI = Betriebsergebnis / investiertes Kapital; für Profit- und Investment-Center mit Kapital.', 'Les montants incluent les centres rattachés. ROCE = EBIT / capital employé ; ROI = résultat d’exploitation / capital investi ; pour les centres de profit et d’investissement dotés de capital.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function agreementLabels(): array
    {
        return [
            'tp.agreements.search' => ['Cerca per codice o titolo', 'Search by code or title', 'Nach Code oder Titel suchen', 'Rechercher par code ou titre'],
            'tp.agreements.empty' => ['Nessun contratto intercompany.', 'No intercompany agreement yet.', 'Noch kein Konzernvertrag.', 'Aucun contrat intragroupe.'],
            'tp.section.parties' => ['Parti', 'Parties', 'Parteien', 'Parties'],
            'tp.section.contract' => ['Contratto e metodo OECD', 'Contract and OECD method', 'Vertrag und OECD-Methode', 'Contrat et méthode OCDE'],
            'tp.section.driver' => ['Driver di allocazione certificato', 'Certified allocation driver', 'Zertifizierter Verteilschlüssel', 'Clé de répartition certifiée'],
            'tp.section.costBase' => ['Base di costo e classificazione', 'Cost base and classification', 'Kostenbasis und Klassifizierung', 'Base de coûts et classification'],
            'tp.section.benefitTest' => ['Benefit test', 'Benefit test', 'Benefit Test', 'Benefit test'],
            'tp.field.contractCode' => ['Codice contratto', 'Contract code', 'Vertragscode', 'Code du contrat'],
            'tp.field.title' => ['Titolo', 'Title', 'Titel', 'Titre'],
            'tp.field.provider' => ['Società fornitrice', 'Provider company', 'Leistungserbringende Gesellschaft', 'Société prestataire'],
            'tp.field.recipient' => ['Società destinataria', 'Recipient company', 'Leistungsempfangende Gesellschaft', 'Société destinataire'],
            'tp.field.recipientContact' => ['Anagrafica cliente del destinatario', 'Customer record of the recipient', 'Kundenstamm der Empfängerin', 'Fiche client du destinataire'],
            'tp.field.recipientContactHint' => ['Il cliente con cui la fornitrice fattura il destinatario; il collegamento intercompany genera la fattura passiva a specchio.', 'The customer the provider invoices the recipient as; the intercompany party link creates the mirrored passive invoice.', 'Der Kunde, über den die Leistungserbringerin die Empfängerin fakturiert; die Konzernzuordnung erzeugt die gespiegelte Eingangsrechnung.', 'Le client sous lequel le prestataire facture le destinataire ; le lien intragroupe crée la facture d’achat miroir.'],
            'tp.field.serviceCategory' => ['Categoria di servizio', 'Service category', 'Leistungskategorie', 'Catégorie de service'],
            'tp.field.axis' => ['Asse transfrontaliero', 'Cross-border axis', 'Grenzüberschreitende Achse', 'Axe transfrontalier'],
            'tp.field.method' => ['Metodo OECD', 'OECD method', 'OECD-Methode', 'Méthode OCDE'],
            'tp.field.markup' => ['Ricarico contrattuale %', 'Contractual mark-up %', 'Vertraglicher Aufschlag %', 'Majoration contractuelle %'],
            'tp.field.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'tp.field.vatRate' => ['Aliquota IVA %', 'VAT rate %', 'MWST-Satz %', 'Taux de TVA %'],
            'tp.field.effectiveFrom' => ['Efficace dal', 'Effective from', 'Wirksam ab', 'En vigueur dès'],
            'tp.field.effectiveTo' => ['Efficace fino al', 'Effective until', 'Wirksam bis', 'En vigueur jusqu’au'],
            'tp.field.driver' => ['Driver di allocazione', 'Allocation driver', 'Verteilschlüssel', 'Clé de répartition'],
            'tp.field.driverValue' => ['Valore certificato del driver', 'Certified driver value', 'Zertifizierter Schlüsselwert', 'Valeur certifiée de la clé'],
            'tp.field.driverPercent' => ['Quota percentuale (chiave personalizzata)', 'Percentage share (custom key)', 'Prozentanteil (eigener Schlüssel)', 'Part en pourcentage (clé personnalisée)'],
            'tp.field.certifiedBy' => ['Certificato da', 'Certified by', 'Zertifiziert durch', 'Certifié par'],
            'tp.field.certifiedAt' => ['Data di certificazione', 'Certification date', 'Zertifizierungsdatum', 'Date de certification'],
            'tp.field.driverPeriod' => ['Periodo di riferimento del driver', 'Driver reference period', 'Bezugszeitraum des Schlüssels', 'Période de référence de la clé'],
            'tp.field.driverSource' => ['Fonte del dato (es. HR, IT)', 'Data source (e.g. HR, IT)', 'Datenquelle (z. B. HR, IT)', 'Source de la donnée (p. ex. RH, IT)'],
            'tp.field.sharedCenters' => ['Centri di servizio condivisi del fornitore', 'Provider shared service centers', 'Gemeinsame Servicebereiche der Leistungserbringerin', 'Centres de services partagés du prestataire'],
            'tp.field.classificationRules' => ['Regole di classificazione dei costi', 'Cost classification rules', 'Regeln zur Kostenklassifizierung', 'Règles de classification des coûts'],
            'tp.field.benefitDescription' => ['Descrizione del beneficio per il destinatario', 'Description of the benefit to the recipient', 'Beschreibung des Nutzens für die Empfängerin', 'Description de l’avantage pour le destinataire'],
            'tp.field.benefitTest' => ['Benefit test', 'Benefit test', 'Benefit Test', 'Benefit test'],
            'tp.field.evidenceNote' => ['Nota sulla prova', 'Evidence note', 'Nachweisvermerk', 'Note de preuve'],
            'tp.field.contractDocument' => ['Documento contrattuale (PDF o immagine)', 'Contract document (PDF or image)', 'Vertragsdokument (PDF oder Bild)', 'Document contractuel (PDF ou image)'],
            'tp.field.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'tp.field.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'tp.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'tp.driver.customKeySum' => ['Somma della chiave personalizzata (deve essere 100%)', 'Custom key total (must be 100%)', 'Summe des eigenen Schlüssels (muss 100 % sein)', 'Total de la clé personnalisée (doit être 100 %)'],
            'tp.benefit.verified' => ['Verificato', 'Verified', 'Geprüft', 'Vérifié'],
            'tp.benefit.pending' => ['Da verificare', 'To be verified', 'Zu prüfen', 'À vérifier'],
            'tp.check.service_actually_rendered' => ['Il servizio è stato effettivamente reso', 'The service was actually rendered', 'Die Leistung wurde tatsächlich erbracht', 'Le service a effectivement été rendu'],
            'tp.check.commercial_benefit_demonstrated' => ['Beneficio economico per il destinatario dimostrato', 'Commercial benefit for the recipient demonstrated', 'Wirtschaftlicher Nutzen für die Empfängerin nachgewiesen', 'Avantage économique pour le destinataire démontré'],
            'tp.check.no_duplicate_service' => ['Nessuna duplicazione di servizi già ricevuti o eseguiti in proprio', 'No duplication of services already received or performed in-house', 'Keine Doppelleistung zu bereits bezogenen oder eigenen Leistungen', 'Aucun doublon avec des services déjà reçus ou réalisés en interne'],
            'tp.check.no_shareholder_activity' => ['Nessuna attività da azionista (OECD cap. VII)', 'No shareholder activity (OECD chapter VII)', 'Keine Gesellschaftertätigkeit (OECD Kap. VII)', 'Aucune activité d’actionnaire (OCDE chap. VII)'],
            'tp.check.cost_base_documented' => ['Base di costo documentata e riconciliata', 'Cost base documented and reconciled', 'Kostenbasis dokumentiert und abgestimmt', 'Base de coûts documentée et rapprochée'],
            'tp.check.driver_certified' => ['Driver di allocazione certificato', 'Allocation driver certified', 'Verteilschlüssel zertifiziert', 'Clé de répartition certifiée'],
            'tp.check.arm_length_markup_documented' => ['Ricarico in linea con il principio di libera concorrenza documentato', 'Arm’s length mark-up documented', 'Fremdvergleichskonformer Aufschlag dokumentiert', 'Majoration conforme au principe de pleine concurrence documentée'],
            'tp.rule.cost_center_id' => ['Centro di costo', 'Cost center', 'Kostenstelle', 'Centre de coûts'],
            'tp.rule.nature_type' => ['Natura del costo', 'Cost nature', 'Kostenart', 'Nature du coût'],
            'tp.rule.source_type' => ['Origine del movimento', 'Posting source', 'Buchungsquelle', 'Origine de l’écriture'],
            'tp.rule.account_code' => ['Conto', 'Account', 'Konto', 'Compte'],
            'tp.rule.keyword' => ['Parola chiave nella descrizione', 'Keyword in the description', 'Stichwort in der Beschreibung', 'Mot-clé dans la description'],
            'tp.nature.direct_material' => ['Materiale diretto', 'Direct material', 'Direktes Material', 'Matière directe'],
            'tp.nature.direct_labor' => ['Lavoro diretto', 'Direct labor', 'Direkte Arbeit', 'Main-d’œuvre directe'],
            'tp.nature.variable_overhead' => ['Costi generali variabili', 'Variable overhead', 'Variable Gemeinkosten', 'Frais généraux variables'],
            'tp.nature.fixed_overhead' => ['Costi generali fissi', 'Fixed overhead', 'Fixe Gemeinkosten', 'Frais généraux fixes'],
            'tp.nature.opex' => ['Costi operativi', 'Operating expenses', 'Betriebsaufwand', 'Charges d’exploitation'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function runLabels(): array
    {
        return [
            'tp.runs.empty' => ['Nessun ribaltamento.', 'No allocation run yet.', 'Noch keine Umlage.', 'Aucune refacturation.'],
            'tp.field.runCode' => ['Codice', 'Code', 'Code', 'Code'],
            'tp.field.runType' => ['Tipo', 'Type', 'Typ', 'Type'],
            'tp.field.period' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'tp.field.periodKind' => ['Frequenza', 'Frequency', 'Periodizität', 'Périodicité'],
            'tp.field.periodStart' => ['Inizio periodo', 'Period start', 'Beginn des Zeitraums', 'Début de période'],
            'tp.field.periodEnd' => ['Fine periodo', 'Period end', 'Ende des Zeitraums', 'Fin de période'],
            'tp.field.exchangeRate' => ['Cambio CHF/EUR (valuta della fattura per valuta di contabilità)', 'CHF/EUR exchange rate (invoice currency per book currency)', 'Wechselkurs CHF/EUR (Rechnungswährung je Buchwährung)', 'Taux de change CHF/EUR (devise de facture par devise comptable)'],
            'tp.field.fiscalYear' => ['Esercizio', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
            'tp.field.approvedAt' => ['Approvato il', 'Approved on', 'Genehmigt am', 'Approuvé le'],
            'tp.field.reversalReason' => ['Motivo dello storno', 'Reversal reason', 'Stornogrund', 'Motif de l’annulation'],
            'tp.field.date' => ['Data', 'Date', 'Datum', 'Date'],
            'tp.field.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'tp.field.account' => ['Conto', 'Account', 'Konto', 'Compte'],
            'tp.field.amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'tp.field.classification' => ['Classificazione', 'Classification', 'Klassifizierung', 'Classification'],
            'tp.field.auditNote' => ['Nota di audit (obbligatoria)', 'Audit note (required)', 'Prüfvermerk (erforderlich)', 'Note d’audit (obligatoire)'],
            'tp.field.share' => ['Quota driver', 'Driver share', 'Schlüsselanteil', 'Part de la clé'],
            'tp.field.rawAmount' => ['Costo originario', 'Source cost', 'Ursprungskosten', 'Coût d’origine'],
            'tp.field.allocatedBase' => ['Base allocata', 'Allocated base', 'Zugeteilte Basis', 'Base allouée'],
            'tp.field.markupAmount' => ['Ricarico', 'Mark-up', 'Aufschlag', 'Majoration'],
            'tp.field.lineTotal' => ['Totale riga', 'Line total', 'Zeilensumme', 'Total de la ligne'],
            'tp.field.source' => ['Origine del costo', 'Cost source', 'Kostenquelle', 'Origine du coût'],
            'tp.wizard.step1' => ['Periodo e perimetro', 'Period and scope', 'Zeitraum und Umfang', 'Période et périmètre'],
            'tp.wizard.step2' => ['Base di costo ed esclusioni', 'Cost base and exclusions', 'Kostenbasis und Ausschlüsse', 'Base de coûts et exclusions'],
            'tp.wizard.step3' => ['Driver e simulazione ricarico', 'Drivers and mark-up simulation', 'Schlüssel und Aufschlagssimulation', 'Clés et simulation de majoration'],
            'tp.wizard.step4' => ['Approvazione e fatture a specchio', 'Approval and mirrored invoices', 'Genehmigung und gespiegelte Rechnungen', 'Approbation et factures miroir'],
            'tp.wizard.scope' => ['Società fornitrice, periodo e contratti attivi', 'Provider company, period and active agreements', 'Leistungserbringerin, Zeitraum und aktive Verträge', 'Société prestataire, période et contrats actifs'],
            'tp.wizard.agreements' => ['Contratti attivi da includere', 'Active agreements to include', 'Einzubeziehende aktive Verträge', 'Contrats actifs à inclure'],
            'tp.wizard.noActiveAgreements' => ['Nessun contratto attivo: attiva un contratto intercompany.', 'No active agreement: activate an intercompany agreement.', 'Kein aktiver Vertrag: aktivieren Sie einen Konzernvertrag.', 'Aucun contrat actif : activez un contrat intragroupe.'],
            'tp.wizard.waterfall' => ['Cascata della base di costo', 'Cost base waterfall', 'Kostenbasis-Kaskade', 'Cascade de la base de coûts'],
            'tp.wizard.costSources' => ['Costi del periodo e classificazione', 'Period costs and classification', 'Kosten des Zeitraums und Klassifizierung', 'Coûts de la période et classification'],
            'tp.wizard.reclassifyHint' => ['Puoi riclassificare un costo (es. da costo dell’azionista a eleggibile): serve una nota di audit e il calcolo si aggiorna subito.', 'You can reclassify a cost (e.g. from shareholder cost to eligible): an audit note is required and the calculation refreshes at once.', 'Sie können Kosten umklassifizieren (z. B. von Gesellschafterkosten zu berücksichtigungsfähig): ein Prüfvermerk ist erforderlich und die Berechnung wird sofort aktualisiert.', 'Vous pouvez reclasser un coût (p. ex. de coût d’actionnaire à éligible) : une note d’audit est obligatoire et le calcul est mis à jour aussitôt.'],
            'tp.wizard.noCosts' => ['Nessun costo da ribaltare nel periodo.', 'No cost to allocate in the period.', 'Keine umzulegenden Kosten im Zeitraum.', 'Aucun coût à refacturer sur la période.'],
            'tp.wizard.overridden' => ['Riclassificato', 'Reclassified', 'Umklassifiziert', 'Reclassé'],
            'tp.wizard.distribution' => ['Distribuzione per destinatario', 'Distribution per recipient', 'Verteilung je Empfängerin', 'Répartition par destinataire'],
            'tp.wizard.invoicePreview' => ['Anteprima delle fatture a specchio', 'Mirrored invoice preview', 'Vorschau der gespiegelten Rechnungen', 'Aperçu des factures miroir'],
            'tp.wizard.activeInvoice' => ['Fattura attiva', 'Active invoice', 'Ausgangsrechnung', 'Facture de vente'],
            'tp.wizard.passiveMirror' => ['La fattura passiva corrispondente viene registrata nella società destinataria.', 'The matching passive invoice is registered in the recipient company.', 'Die zugehörige Eingangsrechnung wird bei der empfangenden Gesellschaft erfasst.', 'La facture d’achat correspondante est enregistrée dans la société destinataire.'],
            'tp.wizard.approveTitle' => ['Salva la simulazione e approva', 'Save the simulation and approve', 'Simulation speichern und genehmigen', 'Enregistrer la simulation et approuver'],
            'tp.wizard.saveHint' => ['Salva la simulazione come ribaltamento: potrai ancora ricalcolarla prima dell’approvazione.', 'Save the simulation as an allocation run: you can still recalculate it before approval.', 'Speichern Sie die Simulation als Umlage: vor der Genehmigung können Sie sie noch neu berechnen.', 'Enregistrez la simulation comme refacturation : vous pourrez encore la recalculer avant l’approbation.'],
            'tp.wizard.simulationSaved' => ['Simulazione salvata. L’approvazione emette le fatture nelle due società e blocca il dossier probatorio.', 'Simulation saved. Approval issues the invoices in both companies and locks the evidentiary dossier.', 'Simulation gespeichert. Die Genehmigung stellt die Rechnungen in beiden Gesellschaften aus und sperrt das Nachweisdossier.', 'Simulation enregistrée. L’approbation émet les factures dans les deux sociétés et verrouille le dossier probatoire.'],
            'tp.wizard.invoiced' => ['Fatture emesse e dossier del benefit test bloccato.', 'Invoices issued and the benefit test dossier locked.', 'Rechnungen ausgestellt und Benefit-Test-Dossier gesperrt.', 'Factures émises et dossier du benefit test verrouillé.'],
            'tp.wizard.cannotApprove' => ['Non hai il permesso di approvare i ribaltamenti.', 'You are not allowed to approve allocation runs.', 'Sie dürfen Umlagen nicht genehmigen.', 'Vous n’avez pas le droit d’approuver les refacturations.'],
            'tp.waterfall.total_raw_costs' => ['Costi totali di contabilità', 'Total GL costs', 'Gesamtkosten Buchhaltung', 'Total des coûts comptables'],
            'tp.waterfall.excluded_shareholder_costs' => ['Costi dell’azionista esclusi', 'Excluded shareholder costs', 'Ausgeschlossene Gesellschafterkosten', 'Coûts d’actionnaire exclus'],
            'tp.waterfall.passthrough_costs' => ['Costi pass-through (ricarico 0%)', 'Pass-through costs (0% mark-up)', 'Durchlaufende Kosten (Aufschlag 0 %)', 'Coûts refacturés à l’identique (majoration 0 %)'],
            'tp.waterfall.eligible_cost_base' => ['Base di costo eleggibile', 'Eligible cost base', 'Berücksichtigungsfähige Kostenbasis', 'Base de coûts éligible'],
            'tp.waterfall.applied_markup_amount' => ['Ricarico applicato', 'Applied mark-up', 'Angewandter Aufschlag', 'Majoration appliquée'],
            'tp.waterfall.total_recharge_amount' => ['Totale da addebitare', 'Total recharge', 'Gesamte Weiterbelastung', 'Total refacturé'],
            'tp.waterfall.hint.total_raw_costs' => ['Costi dei centri di servizio condivisi', 'Costs of the shared service centers', 'Kosten der gemeinsamen Servicebereiche', 'Coûts des centres de services partagés'],
            'tp.waterfall.hint.excluded_shareholder_costs' => ['Attività dell’azionista: addebitate allo 0%', 'Shareholder activities: charged at 0%', 'Gesellschaftertätigkeiten: zu 0 % belastet', 'Activités d’actionnaire : facturées à 0 %'],
            'tp.waterfall.hint.passthrough_costs' => ['Costi di terzi per conto delle controllate', 'Third party costs on behalf of the subsidiaries', 'Fremdkosten im Auftrag der Tochtergesellschaften', 'Coûts de tiers pour le compte des filiales'],
            'tp.waterfall.hint.eligible_cost_base' => ['Base su cui si applica il ricarico', 'Base the mark-up applies to', 'Basis für den Aufschlag', 'Base sur laquelle s’applique la majoration'],
            'tp.waterfall.hint.applied_markup_amount' => ['Cost plus contrattuale sulla base eleggibile', 'Contractual cost plus on the eligible base', 'Vertragliches Cost Plus auf die berücksichtigungsfähige Basis', 'Cost plus contractuel sur la base éligible'],
            'tp.waterfall.hint.total_recharge_amount' => ['Base eleggibile + pass-through + ricarico', 'Eligible base + pass-through + mark-up', 'Berücksichtigungsfähige Basis + Durchlaufkosten + Aufschlag', 'Base éligible + refacturation à l’identique + majoration'],
            'tp.invoiceItem.eligible' => ['Servizi infragruppo: base di costo', 'Intragroup services: cost base', 'Konzerninterne Dienstleistungen: Kostenbasis', 'Services intragroupe : base de coûts'],
            'tp.invoiceItem.passthrough' => ['Costi di terzi riaddebitati senza ricarico', 'Third party costs recharged without mark-up', 'Fremdkosten ohne Aufschlag weiterbelastet', 'Coûts de tiers refacturés sans majoration'],
            'tp.invoiceItem.markup' => ['Ricarico cost plus', 'Cost plus mark-up', 'Cost-Plus-Aufschlag', 'Majoration cost plus'],
            'tp.run.invoices' => ['Fatture a specchio', 'Mirrored invoices', 'Gespiegelte Rechnungen', 'Factures miroir'],
            'tp.run.noInvoices' => ['Le fatture vengono emesse all’approvazione.', 'The invoices are issued at approval.', 'Die Rechnungen werden bei der Genehmigung ausgestellt.', 'Les factures sont émises à l’approbation.'],
            'tp.run.activeInvoice' => ['Fattura attiva (fornitore)', 'Active invoice (provider)', 'Ausgangsrechnung (Leistungserbringerin)', 'Facture de vente (prestataire)'],
            'tp.run.passiveInvoice' => ['Fattura passiva (destinatario)', 'Passive invoice (recipient)', 'Eingangsrechnung (Empfängerin)', 'Facture d’achat (destinataire)'],
            'tp.run.mirrored' => ['Registrata a specchio', 'Mirrored', 'Gespiegelt', 'Miroir enregistré'],
            'tp.run.dossier' => ['Dossier probatorio del benefit test', 'Benefit test evidentiary dossier', 'Benefit-Test-Nachweisdossier', 'Dossier probatoire du benefit test'],
            'tp.run.lines' => ['Righe di audit', 'Audit lines', 'Prüfzeilen', 'Lignes d’audit'],
            'tp.run.searchLines' => ['Cerca nella descrizione', 'Search the description', 'Beschreibung durchsuchen', 'Rechercher dans la description'],
            'tp.run.reverseWarning' => ['Lo storno di un ribaltamento fatturato emette note di credito nella fornitrice e nel destinatario.', 'Reversing an invoiced run issues credit notes in the provider and in the recipient.', 'Die Stornierung einer fakturierten Umlage stellt Gutschriften bei der Leistungserbringerin und der Empfängerin aus.', 'L’annulation d’une refacturation facturée émet des notes de crédit chez le prestataire et chez le destinataire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function monitorLabels(): array
    {
        return [
            'tp.monitor.asOf' => ['Alla data', 'As of', 'Stichtag', 'À la date du'],
            'tp.monitor.buffer' => ['Fascia di attenzione % dell’IQR', 'Warning buffer % of the IQR', 'Warnzone % der IQR', 'Zone d’alerte en % de l’IQR'],
            'tp.monitor.alertTitle' => ['Entità fuori dal corridoio interquartile [Q1, Q3]', 'Entities outside the interquartile range [Q1, Q3]', 'Gesellschaften ausserhalb der Interquartilsbandbreite [Q1, Q3]', 'Entités hors du corridor interquartile [Q1, Q3]'],
            'tp.monitor.empty' => ['Nessun contratto attivo da monitorare.', 'No active agreement to monitor.', 'Kein aktiver Vertrag zu überwachen.', 'Aucun contrat actif à surveiller.'],
            'tp.monitor.outside' => ['Fuori corridoio', 'Outside the range', 'Ausserhalb der Bandbreite', 'Hors corridor'],
            'tp.monitor.compliant' => ['Conforme', 'Compliant', 'Konform', 'Conforme'],
            'tp.monitor.months' => ['mesi trascorsi', 'months elapsed', 'Monate abgelaufen', 'mois écoulés'],
            'tp.monitor.primary' => ['Indicatore principale', 'Primary indicator', 'Hauptindikator', 'Indicateur principal'],
            'tp.monitor.ytd' => ['Da inizio anno', 'Year to date', 'Laufendes Jahr bis heute', 'Depuis le début de l’année'],
            'tp.monitor.projected' => ['Proiezione a fine anno', 'Projected full year', 'Hochrechnung Jahresende', 'Projection fin d’année'],
            'tp.monitor.profit' => ['Risultato operativo', 'Operating profit', 'Betriebsergebnis', 'Résultat d’exploitation'],
            'tp.monitor.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'tp.monitor.adjustment' => ['Rettifica di fine anno', 'Year-end adjustment', 'Jahresendanpassung', 'Ajustement de fin d’année'],
            'tp.monitor.TRUE_UP' => ['True-up (addebito aggiuntivo)', 'True-up (additional charge)', 'True-up (zusätzliche Belastung)', 'True-up (facturation complémentaire)'],
            'tp.monitor.TRUE_DOWN' => ['True-down (nota di credito)', 'True-down (credit note)', 'True-down (Gutschrift)', 'True-down (note de crédit)'],
            'tp.monitor.NONE' => ['Nessuna rettifica', 'No adjustment', 'Keine Anpassung', 'Aucun ajustement'],
            'tp.monitor.driftAlert' => ['Redditività fuori dall’intervallo interquartile', 'Profitability outside the interquartile range', 'Rentabilität ausserhalb der Interquartilsbandbreite', 'Rentabilité hors de l’intervalle interquartile'],
            'tp.monitor.driftHint' => ['Prima della chiusura dell’esercizio riporta l’entità sulla mediana con la rettifica di transfer pricing di fine anno.', 'Before the fiscal year closes, bring the entity back to the median with the year-end transfer pricing adjustment.', 'Bringen Sie die Gesellschaft vor dem Jahresabschluss mit der Verrechnungspreis-Jahresendanpassung auf den Median zurück.', 'Avant la clôture de l’exercice, ramenez l’entité à la médiane avec l’ajustement de prix de transfert de fin d’année.'],
            'tp.monitor.calculatorTitle' => ['Calcolatore della rettifica di fine anno', 'Year-end adjustment calculator', 'Rechner für die Jahresendanpassung', 'Calculateur de l’ajustement de fin d’année'],
            'tp.monitor.target' => ['Obiettivo (mediana)', 'Target (median)', 'Ziel (Median)', 'Cible (médiane)'],
            'tp.monitor.currentRevenue' => ['Ricavi fatturati', 'Invoiced revenue', 'Fakturierte Erlöse', 'Produits facturés'],
            'tp.monitor.requiredRevenue' => ['Ricavi necessari', 'Required revenue', 'Erforderliche Erlöse', 'Produits requis'],
            'tp.monitor.medianHint' => ['La rettifica porta l’indicatore sulla mediana, come prevede la prassi OECD, dell’art. 110 c. 7 TUIR e dell’ESTV quando il risultato è fuori dal corridoio.', 'The adjustment brings the indicator to the median, as OECD practice, art. 110 para. 7 TUIR and the ESTV require when the result is outside the range.', 'Die Anpassung führt den Indikator auf den Median zurück, wie es die OECD-Praxis, Art. 110 Abs. 7 TUIR und die ESTV bei einem Ergebnis ausserhalb der Bandbreite verlangen.', 'L’ajustement ramène l’indicateur à la médiane, comme l’exigent la pratique OCDE, l’art. 110 al. 7 TUIR et l’AFC lorsque le résultat est hors corridor.'],
            'tp.monitor.runCreated' => ['Ribaltamento di rettifica creato (simulato): approvalo dall’elenco dei ribaltamenti.', 'Adjustment run created (simulated): approve it from the runs list.', 'Anpassungsumlage erstellt (simuliert): genehmigen Sie sie in der Umlagenliste.', 'Refacturation d’ajustement créée (simulée) : approuvez-la depuis la liste des refacturations.'],
            'tp.corridor.min' => ['Min', 'Min', 'Min', 'Min'],
            'tp.corridor.q1' => ['Q1', 'Q1', 'Q1', 'Q1'],
            'tp.corridor.median' => ['Mediana', 'Median', 'Median', 'Médiane'],
            'tp.corridor.q3' => ['Q3', 'Q3', 'Q3', 'Q3'],
            'tp.corridor.max' => ['Max', 'Max', 'Max', 'Max'],
            'tp.field.indicator' => ['Indicatore di redditività (PLI)', 'Profit level indicator (PLI)', 'Gewinnindikator (PLI)', 'Indicateur de rentabilité (PLI)'],
            'tp.field.sampleSize' => ['Dimensione del campione', 'Sample size', 'Stichprobengrösse', 'Taille de l’échantillon'],
            'tp.field.studyReference' => ['Riferimento dello studio', 'Study reference', 'Studienreferenz', 'Référence de l’étude'],
            'tp.benchmarks.empty' => ['Nessuno studio di benchmark.', 'No benchmark study.', 'Keine Benchmark-Studie.', 'Aucune étude de benchmark.'],
            'tp.benchmarks.global' => ['Riferimento condiviso', 'Shared reference', 'Gemeinsame Referenz', 'Référence partagée'],
            'tp.benchmarks.orderInvalid' => ['I valori devono rispettare l’ordine Min ≤ Q1 ≤ Mediana ≤ Q3 ≤ Max.', 'The values must follow the order Min ≤ Q1 ≤ Median ≤ Q3 ≤ Max.', 'Die Werte müssen der Reihenfolge Min ≤ Q1 ≤ Median ≤ Q3 ≤ Max folgen.', 'Les valeurs doivent respecter l’ordre Min ≤ Q1 ≤ Médiane ≤ Q3 ≤ Max.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dossierLabels(): array
    {
        return [
            'tp.dossiers.empty' => ['Nessun dossier generato.', 'No dossier generated yet.', 'Noch kein Dossier erstellt.', 'Aucun dossier généré.'],
            'tp.dossiers.detail' => ['Dossier', 'Dossier', 'Dossier', 'Dossier'],
            'tp.dossiers.tabIt' => ['Documentazione Nazionale (IT)', 'Country File (IT)', 'Documentazione Nazionale (IT)', 'Documentazione Nazionale (IT)'],
            'tp.dossiers.tabCh' => ['Benefit test ESTV (CH)', 'ESTV benefit test (CH)', 'Benefit Test ESTV (CH)', 'Benefit test AFC (CH)'],
            'tp.dossiers.itNote' => ['Documentazione nazionale ai sensi del Provv. AdE 23/11/2020 (art. 110 c. 7 TUIR): struttura delle entità, operazioni intercompany, riconciliazione della base cost plus e posizionamento del PLI rispetto al benchmark.', 'Country file under Provv. AdE 23/11/2020 (art. 110 para. 7 TUIR): entity structure, intercompany transactions, cost plus base reconciliation and PLI positioning against the benchmark.', 'Nationale Dokumentation gemäss Provv. AdE 23.11.2020 (Art. 110 Abs. 7 TUIR): Gesellschaftsstruktur, Konzerntransaktionen, Abstimmung der Cost-Plus-Basis und Einordnung des PLI gegenüber dem Benchmark.', 'Documentation nationale selon Provv. AdE du 23.11.2020 (art. 110 al. 7 TUIR) : structure des entités, opérations intragroupe, rapprochement de la base cost plus et positionnement du PLI par rapport au benchmark.'],
            'tp.dossiers.chNote' => ['Dossier ESTV / AFC: prova della prestazione effettiva, beneficio commerciale per il destinatario, assenza di servizi duplicati e prezzo a libera concorrenza contro la riqualificazione in prestazione valutabile in denaro.', 'ESTV / AFC dossier: proof of the service actually rendered, commercial benefit for the recipient, no duplicate services and arm’s length pricing against the requalification as a hidden profit distribution.', 'ESTV-Dossier: Nachweis der tatsächlichen Leistung, wirtschaftlicher Nutzen für die Empfängerin, keine Doppelleistungen und Fremdvergleichspreis gegen die Umqualifizierung in eine geldwerte Leistung.', 'Dossier AFC : preuve de la prestation effective, avantage commercial pour le destinataire, absence de services en double et prix de pleine concurrence contre la requalification en prestation appréciable en argent.'],
            'tp.dossiers.entityStructure' => ['Struttura delle entità', 'Entity structure', 'Gesellschaftsstruktur', 'Structure des entités'],
            'tp.dossiers.role' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'tp.dossiers.role.provider' => ['Fornitrice', 'Provider', 'Leistungserbringerin', 'Prestataire'],
            'tp.dossiers.role.recipient' => ['Destinataria', 'Recipient', 'Empfängerin', 'Destinataire'],
            'tp.dossiers.transactions' => ['Operazioni intercompany', 'Intercompany transactions', 'Konzerntransaktionen', 'Opérations intragroupe'],
            'tp.dossiers.reconciliation' => ['Riconciliazione della base cost plus', 'Cost plus base reconciliation', 'Abstimmung der Cost-Plus-Basis', 'Rapprochement de la base cost plus'],
            'tp.dossiers.pli' => ['Posizionamento del PLI nel benchmark', 'PLI benchmark positioning', 'Einordnung des PLI im Benchmark', 'Positionnement du PLI dans le benchmark'],
            'tp.dossiers.benefitTest' => ['Benefit test per contratto', 'Benefit test per agreement', 'Benefit Test je Vertrag', 'Benefit test par contrat'],
            'tp.dossiers.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'tp.dossiers.no' => ['No', 'No', 'Nein', 'Non'],
            'tp.dossiers.serviceDelivery' => ['Prova della prestazione effettiva', 'Proof of actual service delivery', 'Nachweis der tatsächlichen Leistungserbringung', 'Preuve de la prestation effective'],
            'tp.dossiers.costEntries' => ['Movimenti di costo', 'Cost entries', 'Kostenbuchungen', 'Écritures de coûts'],
            'tp.dossiers.costSources' => ['Origini dei costi', 'Cost sources', 'Kostenquellen', 'Origines des coûts'],
            'tp.dossiers.duplicates' => ['Verifica di servizi duplicati', 'Duplicate services check', 'Prüfung auf Doppelleistungen', 'Contrôle des services en double'],
            'tp.dossiers.noDuplicates' => ['Nessun costo ribaltato più di una volta.', 'No cost recharged more than once.', 'Keine Kosten mehrfach weiterbelastet.', 'Aucun coût refacturé plus d’une fois.'],
            'tp.dossiers.armLength' => ['Difesa del prezzo a libera concorrenza', 'Arm’s length pricing defense', 'Verteidigung des Fremdvergleichspreises', 'Défense du prix de pleine concurrence'],
            'tp.dossiers.riskTitle' => ['Rischio di imposta preventiva del {rate}% (Verrechnungssteuer)', 'Risk of {rate}% withholding tax (Verrechnungssteuer)', 'Risiko der Verrechnungssteuer von {rate} %', 'Risque d’impôt anticipé de {rate} % (Verrechnungssteuer)'],
            'tp.dossiers.riskNone' => ['Nessun rischio di requalificazione rilevato (imposta preventiva {rate}%)', 'No requalification risk found ({rate}% withholding tax)', 'Kein Umqualifizierungsrisiko festgestellt (Verrechnungssteuer {rate} %)', 'Aucun risque de requalification relevé (impôt anticipé {rate} %)'],
            'tp.dossiers.atRisk' => ['Importo a rischio', 'Amount at risk', 'Gefährdeter Betrag', 'Montant à risque'],
            'tp.dossiers.exposure' => ['Esposizione fiscale', 'Tax exposure', 'Steuerliche Exponierung', 'Exposition fiscale'],
            'tp.dossiers.reason.benefit_test_not_verified' => ['benefit test non verificato', 'benefit test not verified', 'Benefit Test nicht geprüft', 'benefit test non vérifié'],
            'tp.dossiers.reason.out_of_range_below_q1' => ['indicatore sotto Q1', 'indicator below Q1', 'Indikator unter Q1', 'indicateur sous Q1'],
            'tp.dossiers.reason.out_of_range_above_q3' => ['indicatore sopra Q3', 'indicator above Q3', 'Indikator über Q3', 'indicateur au-dessus de Q3'],
            'tp.dossiers.reason.no_corridor' => ['nessun benchmark disponibile', 'no benchmark available', 'kein Benchmark verfügbar', 'aucun benchmark disponible'],
            'tp.dossiers.reason.duplicate_service' => ['servizio duplicato', 'duplicate service', 'Doppelleistung', 'service en double'],
            'tp.field.scope' => ['Ambito', 'Scope', 'Umfang', 'Portée'],
            'tp.field.generatedAt' => ['Generato il', 'Generated on', 'Erstellt am', 'Généré le'],
            'tp.field.checksum' => ['Impronta SHA-256', 'SHA-256 checksum', 'SHA-256-Prüfsumme', 'Empreinte SHA-256'],
            'tp.field.verifiedAt' => ['Verificato il', 'Verified on', 'Geprüft am', 'Vérifié le'],
            'tp.field.lockedAt' => ['Bloccato il', 'Locked on', 'Gesperrt am', 'Verrouillé le'],
            'tp.field.verificationNote' => ['Nota di verifica', 'Verification note', 'Prüfnotiz', 'Note de vérification'],
            'tp.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'tp.field.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'tp.field.vatNumber' => ['P/IVA / UID', 'VAT no. / UID', 'MWST-Nr. / UID', 'N° TVA / IDE'],
            'tp.export.csv' => ['CSV', 'CSV', 'CSV', 'CSV'],
            'tp.export.xlsx' => ['XLSX', 'XLSX', 'XLSX', 'XLSX'],
            'tp.export.pdf' => ['PDF', 'PDF', 'PDF', 'PDF'],
            'tp.export.json' => ['JSON', 'JSON', 'JSON', 'JSON'],
            'tp.export.schedule' => ['Prospetto fatture (CSV)', 'Invoice schedule (CSV)', 'Rechnungsaufstellung (CSV)', 'Tableau des factures (CSV)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actionsAndMessages(): array
    {
        return [
            'rc.action.newCenter' => ['Nuovo centro', 'New center', 'Neuer Bereich', 'Nouveau centre'],
            'rc.action.newChild' => ['Nuovo sottocentro', 'New child center', 'Neuer Unterbereich', 'Nouveau sous-centre'],
            'rc.action.newTransfer' => ['Registra trasferimento', 'Record transfer', 'Verrechnung erfassen', 'Enregistrer un transfert'],
            'rc.action.record' => ['Registra', 'Record', 'Erfassen', 'Enregistrer'],
            'rc.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'rc.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'rc.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'rc.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'rc.confirm.delete' => ['Eliminare il centro di responsabilità?', 'Delete the responsibility center?', 'Verantwortungsbereich löschen?', 'Supprimer le centre de responsabilité ?'],
            'rc.confirm.deleteTransfer' => ['Eliminare il trasferimento interno?', 'Delete the internal transfer?', 'Interne Verrechnung löschen?', 'Supprimer le transfert interne ?'],
            'rc.message.saved' => ['Centro salvato.', 'Center saved.', 'Bereich gespeichert.', 'Centre enregistré.'],
            'rc.message.deleted' => ['Centro eliminato.', 'Center deleted.', 'Bereich gelöscht.', 'Centre supprimé.'],
            'rc.message.transferRecorded' => ['Trasferimento registrato.', 'Transfer recorded.', 'Verrechnung erfasst.', 'Transfert enregistré.'],
            'rc.message.transferDeleted' => ['Trasferimento eliminato.', 'Transfer deleted.', 'Verrechnung gelöscht.', 'Transfert supprimé.'],
            'tp.action.newAgreement' => ['Nuovo contratto', 'New agreement', 'Neuer Vertrag', 'Nouveau contrat'],
            'tp.action.editAgreement' => ['Contratto intercompany', 'Intercompany agreement', 'Konzernvertrag', 'Contrat intragroupe'],
            'tp.action.newBenchmark' => ['Nuovo studio', 'New study', 'Neue Studie', 'Nouvelle étude'],
            'tp.action.editBenchmark' => ['Studio di benchmark', 'Benchmark study', 'Benchmark-Studie', 'Étude de benchmark'],
            'tp.action.newRun' => ['Nuovo ribaltamento', 'New allocation run', 'Neue Umlage', 'Nouvelle refacturation'],
            'tp.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'tp.action.view' => ['Apri', 'View', 'Ansehen', 'Consulter'],
            'tp.action.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'tp.action.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'tp.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'tp.action.remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'tp.action.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'tp.action.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'tp.action.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'tp.action.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'tp.action.undo' => ['Annulla riclassifica', 'Undo reclassification', 'Umklassifizierung zurücknehmen', 'Annuler le reclassement'],
            'tp.action.activate' => ['Attiva', 'Activate', 'Aktivieren', 'Activer'],
            'tp.action.suspend' => ['Sospendi', 'Suspend', 'Aussetzen', 'Suspendre'],
            'tp.action.addRule' => ['Aggiungi regola', 'Add rule', 'Regel hinzufügen', 'Ajouter une règle'],
            'tp.action.downloadContract' => ['Scarica contratto', 'Download contract', 'Vertrag herunterladen', 'Télécharger le contrat'],
            'tp.action.verifyBenefitTest' => ['Verifica benefit test', 'Verify benefit test', 'Benefit Test prüfen', 'Vérifier le benefit test'],
            'tp.action.reclassify' => ['Riclassifica', 'Reclassify', 'Umklassifizieren', 'Reclasser'],
            'tp.action.recalculate' => ['Ricalcola', 'Recalculate', 'Neu berechnen', 'Recalculer'],
            'tp.action.saveSimulation' => ['Salva simulazione', 'Save simulation', 'Simulation speichern', 'Enregistrer la simulation'],
            'tp.action.approveAndInvoice' => ['Approva e genera fatture a specchio', 'Approve and generate mirrored invoices', 'Genehmigen und gespiegelte Rechnungen erzeugen', 'Approuver et générer les factures miroir'],
            'tp.action.reverse' => ['Storna', 'Reverse', 'Stornieren', 'Annuler'],
            'tp.action.dossiers' => ['Dossier', 'Dossiers', 'Dossiers', 'Dossiers'],
            'tp.action.generateDossier' => ['Genera dossier', 'Generate dossier', 'Dossier erstellen', 'Générer le dossier'],
            'tp.action.openDossier' => ['Apri dossier', 'Open dossier', 'Dossier öffnen', 'Ouvrir le dossier'],
            'tp.action.yearEndCalculator' => ['Rettifica di fine anno', 'Year-end adjustment', 'Jahresendanpassung', 'Ajustement de fin d’année'],
            'tp.action.generateAdjustment' => ['Genera ribaltamento di rettifica', 'Generate adjustment run', 'Anpassungsumlage erstellen', 'Générer la refacturation d’ajustement'],
            'tp.action.previewFiscalYear' => ['Anteprima dossier annuale', 'Preview fiscal year dossier', 'Vorschau Jahresdossier', 'Aperçu du dossier annuel'],
            'tp.action.generateFiscalYear' => ['Genera dossier annuale', 'Generate fiscal year dossier', 'Jahresdossier erstellen', 'Générer le dossier annuel'],
            'tp.action.verifyDossier' => ['Verifica dossier', 'Verify dossier', 'Dossier prüfen', 'Vérifier le dossier'],
            'tp.confirm.approve' => ['Approvare il ribaltamento ed emettere le fatture nelle due società?', 'Approve the run and issue the invoices in both companies?', 'Umlage genehmigen und die Rechnungen in beiden Gesellschaften ausstellen?', 'Approuver la refacturation et émettre les factures dans les deux sociétés ?'],
            'tp.confirm.suspend' => ['Sospendere il contratto?', 'Suspend the agreement?', 'Vertrag aussetzen?', 'Suspendre le contrat ?'],
            'tp.confirm.deleteAgreement' => ['Eliminare il contratto in bozza?', 'Delete the draft agreement?', 'Vertragsentwurf löschen?', 'Supprimer le contrat brouillon ?'],
            'tp.confirm.deleteBenchmark' => ['Eliminare lo studio di benchmark?', 'Delete the benchmark study?', 'Benchmark-Studie löschen?', 'Supprimer l’étude de benchmark ?'],
            'tp.message.agreementSaved' => ['Contratto salvato.', 'Agreement saved.', 'Vertrag gespeichert.', 'Contrat enregistré.'],
            'tp.message.benefitVerified' => ['Benefit test verificato.', 'Benefit test verified.', 'Benefit Test geprüft.', 'Benefit test vérifié.'],
            'tp.message.benchmarkSaved' => ['Studio salvato.', 'Study saved.', 'Studie gespeichert.', 'Étude enregistrée.'],
            'tp.message.simulationSaved' => ['Simulazione salvata.', 'Simulation saved.', 'Simulation gespeichert.', 'Simulation enregistrée.'],
            'tp.message.runApproved' => ['Ribaltamento approvato e fatture emesse.', 'Run approved and invoices issued.', 'Umlage genehmigt und Rechnungen ausgestellt.', 'Refacturation approuvée et factures émises.'],
            'tp.message.runRecalculated' => ['Ribaltamento ricalcolato.', 'Run recalculated.', 'Umlage neu berechnet.', 'Refacturation recalculée.'],
            'tp.message.runReversed' => ['Ribaltamento stornato.', 'Run reversed.', 'Umlage storniert.', 'Refacturation annulée.'],
            'tp.message.reclassified' => ['Costo riclassificato.', 'Cost reclassified.', 'Kosten umklassifiziert.', 'Coût reclassé.'],
            'tp.message.dossierGenerated' => ['Dossier generato.', 'Dossier generated.', 'Dossier erstellt.', 'Dossier généré.'],
            'tp.message.dossierVerified' => ['Dossier verificato.', 'Dossier verified.', 'Dossier geprüft.', 'Dossier vérifié.'],
            'tp.message.adjustmentCreated' => ['Ribaltamento di rettifica creato.', 'Adjustment run created.', 'Anpassungsumlage erstellt.', 'Refacturation d’ajustement créée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enums(): array
    {
        $enums = [
            'rc.enum.CenterType' => [
                'COST' => ['Centro di costo', 'Cost center', 'Kostenstelle', 'Centre de coûts'],
                'REVENUE' => ['Centro di ricavo', 'Revenue center', 'Erlösbereich', 'Centre de produits'],
                'PROFIT' => ['Centro di profitto', 'Profit center', 'Profit-Center', 'Centre de profit'],
                'INVESTMENT' => ['Centro di investimento', 'Investment center', 'Investment-Center', 'Centre d’investissement'],
            ],
            'rc.enum.PricingRule' => [
                'STANDARD_COST' => ['Costo standard', 'Standard cost', 'Standardkosten', 'Coût standard'],
                'TRANSFER_PRICE' => ['Prezzo di trasferimento', 'Transfer price', 'Verrechnungspreis', 'Prix de transfert'],
                'COST_PLUS' => ['Costo più ricarico', 'Cost plus', 'Kosten plus Aufschlag', 'Coût majoré'],
            ],
            'tp.enum.ServiceCategory' => [
                'MANAGEMENT_FEES' => ['Management fee', 'Management fees', 'Management Fees', 'Management fees'],
                'IT' => ['Servizi IT', 'IT services', 'IT-Dienstleistungen', 'Services informatiques'],
                'HR' => ['Risorse umane', 'Human resources', 'Personalwesen', 'Ressources humaines'],
                'R_AND_D' => ['Ricerca e sviluppo', 'R&D', 'Forschung und Entwicklung', 'Recherche et développement'],
                'ROYALTIES' => ['Royalty', 'Royalties', 'Lizenzgebühren', 'Redevances'],
                'LOGISTICS' => ['Logistica', 'Logistics', 'Logistik', 'Logistique'],
                'COMMERCIAL' => ['Servizi commerciali', 'Commercial services', 'Handelsleistungen', 'Services commerciaux'],
            ],
            'tp.enum.TpMethod' => [
                'CUP' => ['CUP (prezzo comparabile non controllato)', 'CUP (comparable uncontrolled price)', 'CUP (Preisvergleichsmethode)', 'CUP (prix comparable sur le marché libre)'],
                'COST_PLUS' => ['Cost plus', 'Cost plus', 'Kostenaufschlagsmethode', 'Coût majoré'],
                'RESALE_MINUS' => ['Prezzo di rivendita (resale minus)', 'Resale minus', 'Wiederverkaufspreismethode', 'Prix de revente moins'],
                'TNMM' => ['TNMM (margine netto transazionale)', 'TNMM (transactional net margin method)', 'TNMM (transaktionsbezogene Nettomargenmethode)', 'TNMM (méthode transactionnelle de la marge nette)'],
                'PROFIT_SPLIT' => ['Profit split', 'Profit split', 'Gewinnaufteilungsmethode', 'Méthode du partage des bénéfices'],
            ],
            'tp.enum.AllocationDriver' => [
                'IT_USERS' => ['Utenti IT', 'IT users', 'IT-Benutzer', 'Utilisateurs IT'],
                'HEADCOUNT' => ['Organico', 'Headcount', 'Personalbestand', 'Effectif'],
                'REVENUE' => ['Ricavi', 'Revenue', 'Umsatz', 'Chiffre d’affaires'],
                'HOURS_LOGGED' => ['Ore registrate', 'Logged hours', 'Erfasste Stunden', 'Heures enregistrées'],
                'CUSTOM_KEY' => ['Chiave personalizzata %', 'Custom key %', 'Eigener Schlüssel %', 'Clé personnalisée %'],
            ],
            'tp.enum.AgreementStatus' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
                'SUSPENDED' => ['Sospeso', 'Suspended', 'Ausgesetzt', 'Suspendu'],
                'EXPIRED' => ['Scaduto', 'Expired', 'Abgelaufen', 'Expiré'],
            ],
            'tp.enum.ProfitLevelIndicator' => [
                'ROS' => ['ROS (return on sales)', 'ROS (return on sales)', 'ROS (Umsatzrendite)', 'ROS (rentabilité des ventes)'],
                'NET_COST_PLUS' => ['Net cost plus', 'Net cost plus', 'Net Cost Plus', 'Net cost plus'],
                'BERRY_RATIO' => ['Berry ratio', 'Berry ratio', 'Berry-Ratio', 'Ratio de Berry'],
                'ROCE' => ['ROCE', 'ROCE', 'ROCE', 'ROCE'],
            ],
            'tp.enum.JurisdictionAxis' => [
                'CH_IT' => ['Svizzera → Italia', 'Switzerland → Italy', 'Schweiz → Italien', 'Suisse → Italie'],
                'IT_CH' => ['Italia → Svizzera', 'Italy → Switzerland', 'Italien → Schweiz', 'Italie → Suisse'],
                'DOMESTIC' => ['Nazionale', 'Domestic', 'Inland', 'National'],
            ],
            'tp.enum.RunType' => [
                'REGULAR' => ['Ordinario', 'Regular', 'Ordentlich', 'Ordinaire'],
                'YEAR_END_ADJUSTMENT' => ['Rettifica di fine anno', 'Year-end adjustment', 'Jahresendanpassung', 'Ajustement de fin d’année'],
            ],
            'tp.enum.RunStatus' => [
                'DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
                'SIMULATED' => ['Simulato', 'Simulated', 'Simuliert', 'Simulé'],
                'APPROVED' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
                'INVOICED' => ['Fatturato', 'Invoiced', 'Fakturiert', 'Facturé'],
                'REVERSED' => ['Stornato', 'Reversed', 'Storniert', 'Annulé'],
            ],
            'tp.enum.CostClassification' => [
                'ELIGIBLE_DIRECT' => ['Eleggibile diretto', 'Eligible direct', 'Berücksichtigungsfähig direkt', 'Éligible direct'],
                'ELIGIBLE_INDIRECT' => ['Eleggibile indiretto', 'Eligible indirect', 'Berücksichtigungsfähig indirekt', 'Éligible indirect'],
                'SHAREHOLDER_COST_EXCLUDED' => ['Costo dell’azionista (escluso)', 'Shareholder cost (excluded)', 'Gesellschafterkosten (ausgeschlossen)', 'Coût d’actionnaire (exclu)'],
                'PASS_THROUGH_NO_MARKUP' => ['Pass-through senza ricarico', 'Pass-through without mark-up', 'Durchlaufposten ohne Aufschlag', 'Refacturation à l’identique sans majoration'],
            ],
            'tp.enum.CorridorStatus' => [
                'WITHIN_IQR' => ['Nel corridoio (IQR)', 'Within the IQR', 'Innerhalb der IQR', 'Dans l’IQR'],
                'WARNING_NEAR_BOUNDARY' => ['Vicino al limite', 'Near the boundary', 'Nahe an der Grenze', 'Proche de la limite'],
                'OUT_OF_RANGE_BELOW_Q1' => ['Sotto Q1', 'Below Q1', 'Unter Q1', 'Sous Q1'],
                'OUT_OF_RANGE_ABOVE_Q3' => ['Sopra Q3', 'Above Q3', 'Über Q3', 'Au-dessus de Q3'],
                'NO_BENCHMARK' => ['Nessun benchmark', 'No benchmark', 'Kein Benchmark', 'Aucun benchmark'],
                'NO_DATA' => ['Dati non disponibili', 'No data', 'Keine Daten', 'Aucune donnée'],
            ],
            'tp.enum.DossierStatus' => [
                'GENERATED' => ['Generato', 'Generated', 'Erstellt', 'Généré'],
                'VERIFIED' => ['Verificato', 'Verified', 'Geprüft', 'Vérifié'],
                'LOCKED' => ['Bloccato', 'Locked', 'Gesperrt', 'Verrouillé'],
            ],
            'tp.enum.DossierScope' => [
                'RUN' => ['Ribaltamento', 'Allocation run', 'Umlage', 'Refacturation'],
                'FISCAL_YEAR' => ['Esercizio', 'Fiscal year', 'Geschäftsjahr', 'Exercice'],
            ],
            'tp.enum.PeriodKind' => [
                'MONTHLY' => ['Mensile', 'Monthly', 'Monatlich', 'Mensuelle'],
                'QUARTERLY' => ['Trimestrale', 'Quarterly', 'Vierteljährlich', 'Trimestrielle'],
                'ANNUAL' => ['Annuale', 'Annual', 'Jährlich', 'Annuelle'],
                'YEAR_END' => ['Rettifica di fine anno', 'Year-end adjustment', 'Jahresendanpassung', 'Ajustement de fin d’année'],
            ],
            'tp.enum.InvoiceStatus' => [
                'PENDING' => ['In attesa', 'Pending', 'Ausstehend', 'En attente'],
                'ISSUED' => ['Emessa', 'Issued', 'Ausgestellt', 'Émise'],
                'FAILED' => ['Fallita', 'Failed', 'Fehlgeschlagen', 'Échouée'],
                'CREDITED' => ['Stornata con nota di credito', 'Credited', 'Gutgeschrieben', 'Créditée'],
            ],
        ];

        $definitions = [];

        foreach ($enums as $prefix => $values) {
            foreach ($values as $value => $tuple) {
                $definitions["{$prefix}.{$value}"] = $tuple;
            }
        }

        return $definitions;
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        $shared = [
            'forbidden' => ['Non hai il permesso per questa operazione.', 'You are not allowed to do this.', 'Sie dürfen diese Aktion nicht ausführen.', 'Vous n’avez pas le droit d’effectuer cette opération.'],
            'center_not_found' => ['Centro di responsabilità non trovato.', 'Responsibility center not found.', 'Verantwortungsbereich nicht gefunden.', 'Centre de responsabilité introuvable.'],
            'center_cycle' => ['Un centro non può essere figlio di sé stesso o di un suo discendente.', 'A center cannot be the child of itself or of one of its descendants.', 'Ein Bereich kann nicht Unterbereich von sich selbst oder eines seiner Nachkommen sein.', 'Un centre ne peut pas être l’enfant de lui-même ni d’un de ses descendants.'],
            'center_has_children' => ['Il centro ha sottocentri: spostali o eliminali prima.', 'The center has child centers: move or delete them first.', 'Der Bereich hat Unterbereiche: verschieben oder löschen Sie diese zuerst.', 'Le centre a des sous-centres : déplacez-les ou supprimez-les d’abord.'],
            'center_has_transfers' => ['Il centro ha trasferimenti interni registrati e non può essere eliminato.', 'The center has recorded internal transfers and cannot be deleted.', 'Der Bereich hat erfasste interne Verrechnungen und kann nicht gelöscht werden.', 'Le centre a des transferts internes enregistrés et ne peut pas être supprimé.'],
            'same_center_transfer' => ['Il centro fornitore e quello ricevente devono essere diversi.', 'The supplying and the receiving center must differ.', 'Der liefernde und der empfangende Bereich müssen verschieden sein.', 'Le centre fournisseur et le centre destinataire doivent être différents.'],
            'transfer_price_required' => ['Indica il prezzo di trasferimento per unità.', 'Enter the transfer price per unit.', 'Geben Sie den Verrechnungspreis pro Einheit an.', 'Indiquez le prix de transfert par unité.'],
            'invalid_parent' => ['Il centro superiore indicato non è valido.', 'The parent center is not valid.', 'Der übergeordnete Bereich ist ungültig.', 'Le centre parent n’est pas valide.'],
            'generic' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut.', 'L’opération a échoué. Réessayez.'],
        ];

        $transferPricing = [
            'generic' => $shared['generic'],
            'forbidden' => $shared['forbidden'],
            'agreements_required' => ['Seleziona almeno un contratto attivo.', 'Select at least one active agreement.', 'Wählen Sie mindestens einen aktiven Vertrag.', 'Sélectionnez au moins un contrat actif.'],
            'mixed_drivers' => ['I contratti selezionati usano driver di allocazione diversi: scegli contratti con lo stesso driver.', 'The selected agreements use different allocation drivers: choose agreements with the same driver.', 'Die gewählten Verträge verwenden unterschiedliche Verteilschlüssel: wählen Sie Verträge mit demselben Schlüssel.', 'Les contrats choisis utilisent des clés de répartition différentes : choisissez des contrats avec la même clé.'],
            'driver_value_missing' => ['Il valore del driver di allocazione manca o non è positivo.', 'The allocation driver value is missing or not positive.', 'Der Wert des Verteilschlüssels fehlt oder ist nicht positiv.', 'La valeur de la clé de répartition est absente ou non positive.'],
            'driver_not_certified' => ['Il driver di allocazione non è certificato (data di certificazione mancante).', 'The allocation driver is not certified (certification date missing).', 'Der Verteilschlüssel ist nicht zertifiziert (Zertifizierungsdatum fehlt).', 'La clé de répartition n’est pas certifiée (date de certification manquante).'],
            'custom_key_not_100' => ['La chiave personalizzata deve sommare 100,00%.', 'The custom key must add up to 100.00%.', 'Der eigene Schlüssel muss 100,00 % ergeben.', 'La clé personnalisée doit totaliser 100,00 %.'],
            'agreement_not_found' => ['Contratto non trovato.', 'Agreement not found.', 'Vertrag nicht gefunden.', 'Contrat introuvable.'],
            'agreement_not_active' => ['Il contratto non è attivo.', 'The agreement is not active.', 'Der Vertrag ist nicht aktiv.', 'Le contrat n’est pas actif.'],
            'agreement_period_not_covered' => ['Il periodo non è coperto dalla validità del contratto.', 'The period is not covered by the validity of the agreement.', 'Der Zeitraum liegt ausserhalb der Vertragsgültigkeit.', 'La période n’est pas couverte par la validité du contrat.'],
            'currency_mismatch' => ['I contratti hanno valute diverse.', 'The agreements have different currencies.', 'Die Verträge haben unterschiedliche Währungen.', 'Les contrats ont des devises différentes.'],
            'shared_centers_required' => ['Indica i centri di servizio condivisi da ribaltare.', 'Select the shared service centers to recharge.', 'Wählen Sie die weiterzubelastenden gemeinsamen Servicebereiche.', 'Indiquez les centres de services partagés à refacturer.'],
            'benefit_test_not_verified' => ['Il benefit test non è stato verificato.', 'The benefit test has not been verified.', 'Der Benefit Test wurde nicht geprüft.', 'Le benefit test n’a pas été vérifié.'],
            'party_link_missing' => ['Manca il collegamento intercompany tra fornitrice e destinataria: configuralo nel modulo Intercompany.', 'The intercompany party link between provider and recipient is missing: set it up in the Intercompany module.', 'Die Konzernzuordnung zwischen Leistungserbringerin und Empfängerin fehlt: richten Sie sie im Modul Intercompany ein.', 'Le lien intragroupe entre prestataire et destinataire est absent : configurez-le dans le module Intercompany.'],
            'mirror_failed' => ['La fattura a specchio non è stata registrata: il ribaltamento non è stato approvato.', 'The mirrored invoice could not be registered: the run was not approved.', 'Die gespiegelte Rechnung konnte nicht erfasst werden: die Umlage wurde nicht genehmigt.', 'La facture miroir n’a pas pu être enregistrée : la refacturation n’a pas été approuvée.'],
            'run_not_found' => ['Ribaltamento non trovato.', 'Allocation run not found.', 'Umlage nicht gefunden.', 'Refacturation introuvable.'],
            'run_empty' => ['Il ribaltamento non ha importi da addebitare.', 'The run has no amount to charge.', 'Die Umlage hat keinen zu belastenden Betrag.', 'La refacturation n’a aucun montant à facturer.'],
            'run_not_editable' => ['Il ribaltamento non è più modificabile.', 'The run can no longer be changed.', 'Die Umlage kann nicht mehr geändert werden.', 'La refacturation n’est plus modifiable.'],
            'run_not_simulated' => ['Solo un ribaltamento simulato può essere approvato.', 'Only a simulated run can be approved.', 'Nur eine simulierte Umlage kann genehmigt werden.', 'Seule une refacturation simulée peut être approuvée.'],
            'override_note_required' => ['La riclassificazione richiede una nota di audit.', 'The reclassification needs an audit note.', 'Die Umklassifizierung erfordert einen Prüfvermerk.', 'Le reclassement exige une note d’audit.'],
            'invalid_classification' => ['Classificazione non valida.', 'Invalid classification.', 'Ungültige Klassifizierung.', 'Classification invalide.'],
            'source_not_in_run' => ['Il costo non appartiene a questo ribaltamento.', 'The cost does not belong to this run.', 'Die Kosten gehören nicht zu dieser Umlage.', 'Ce coût n’appartient pas à cette refacturation.'],
            'reason_required' => ['Indica il motivo.', 'Enter the reason.', 'Geben Sie den Grund an.', 'Indiquez le motif.'],
            'no_invoice_to_credit' => ['Non c’è una fattura dell’esercizio da stornare con la nota di credito.', 'There is no invoice of the fiscal year to credit.', 'Es gibt keine Rechnung des Geschäftsjahres für die Gutschrift.', 'Il n’y a aucune facture de l’exercice à créditer.'],
            'no_corridor' => ['Nessun benchmark attivo per questa categoria, indicatore ed esercizio.', 'No active benchmark for this category, indicator and fiscal year.', 'Kein aktiver Benchmark für diese Kategorie, diesen Indikator und dieses Geschäftsjahr.', 'Aucun benchmark actif pour cette catégorie, cet indicateur et cet exercice.'],
            'no_adjustment_needed' => ['Nessuna rettifica necessaria: l’indicatore è già sulla mediana.', 'No adjustment needed: the indicator is already at the median.', 'Keine Anpassung nötig: der Indikator liegt bereits auf dem Median.', 'Aucun ajustement nécessaire : l’indicateur est déjà à la médiane.'],
            'no_ledger_data' => ['Nessun dato di contabilità analitica per il periodo.', 'No analytical ledger data for the period.', 'Keine Kostenrechnungsdaten für den Zeitraum.', 'Aucune donnée de comptabilité analytique pour la période.'],
            'global_read_only' => ['Gli studi di riferimento condivisi sono di sola lettura.', 'The shared reference studies are read-only.', 'Die gemeinsamen Referenzstudien sind schreibgeschützt.', 'Les études de référence partagées sont en lecture seule.'],
            'dossier_locked' => ['Il dossier è bloccato e non può essere rigenerato.', 'The dossier is locked and cannot be regenerated.', 'Das Dossier ist gesperrt und kann nicht neu erstellt werden.', 'Le dossier est verrouillé et ne peut pas être régénéré.'],
            'dossier_not_found' => ['Nessun dossier per questo ribaltamento.', 'No dossier for this run.', 'Kein Dossier für diese Umlage.', 'Aucun dossier pour cette refacturation.'],
            'adjustment_exists' => ['Esiste già una rettifica di fine anno per questo contratto.', 'A year-end adjustment already exists for this agreement.', 'Für diesen Vertrag besteht bereits eine Jahresendanpassung.', 'Un ajustement de fin d’année existe déjà pour ce contrat.'],
            'invalid_export' => ['Formato o sezione di esportazione non validi.', 'Invalid export format or section.', 'Ungültiges Exportformat oder ungültiger Abschnitt.', 'Format ou section d’export invalide.'],
            'agreement_in_use' => ['Il contratto è usato da ribaltamenti e non può essere eliminato.', 'The agreement is used by allocation runs and cannot be deleted.', 'Der Vertrag wird von Umlagen verwendet und kann nicht gelöscht werden.', 'Le contrat est utilisé par des refacturations et ne peut pas être supprimé.'],
        ];

        $definitions = [];

        foreach ($shared as $code => $tuple) {
            $definitions["rc.error.{$code}"] = $tuple;
        }

        foreach ($transferPricing as $code => $tuple) {
            $definitions["tp.error.{$code}"] = $tuple;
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
