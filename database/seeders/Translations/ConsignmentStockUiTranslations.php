<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

/**
 * Labels of the Angular screens of the consignment stock module (Mod 186, issue 432) in it / en / de / fr: navigation (NAV.CONSIGNMENT*), page titles
 * (PAGE_TITLE.CONSIGNMENT*), interface texts (CONSIGNMENT.UI), enumeration labels (CONSIGNMENT.V) and the legal note of the valuation report
 * (CONSIGNMENT.LEGAL). Each entry is [it, en, de, fr]. Legal and technical acronyms (DDT, IVA, SDI, INTRASTAT, FIFO) stay untranslated. Placeholders are
 * written {name}. These keys are served by the frontend dictionary only.
 */
final class ConsignmentStockUiTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::screens(),
            self::columns(),
            self::messages(),
            self::values(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.CONSIGNMENT' => ['Conto deposito e visione', 'Consignment and approval stock', 'Konsignations- und Ansichtsware', 'Stock en dépôt et à l’essai'],
            'NAV.CONSIGNMENT_DASHBOARD' => ['Cruscotto', 'Dashboard', 'Übersicht', 'Tableau de bord'],
            'NAV.CONSIGNMENT_MONITOR' => ['Monitor 365 giorni', '365 day monitor', '365-Tage-Überwachung', 'Suivi des 365 jours'],
            'NAV.CONSIGNMENT_AGREEMENTS' => ['Accordi e spedizioni', 'Agreements and dispatch', 'Vereinbarungen und Versand', 'Accords et expéditions'],
            'NAV.CONSIGNMENT_PARTNER' => ['Dichiarazioni e riassortimento', 'Declarations and replenishment', 'Meldungen und Nachschub', 'Déclarations et réapprovisionnement'],
            'NAV.CONSIGNMENT_REGISTER' => ['Registro art. 50 DL 331/93', 'Register Art. 50 DL 331/93', 'Register Art. 50 DL 331/93', 'Registre art. 50 DL 331/93'],
            'NAV.CONSIGNMENT_VALUATION' => ['Valorizzazione magazzino', 'Inventory valuation', 'Lagerbewertung', 'Valorisation des stocks'],
            'PAGE_TITLE.CONSIGNMENT_DASHBOARD' => ['Conto deposito, merce in visione e call-off stock', 'Consignment, goods on approval and call-off stock', 'Konsignation, Ansichtsware und Abrufbestand', 'Dépôt, marchandises à l’essai et stock d’appel'],
            'PAGE_TITLE.CONSIGNMENT_MONITOR' => ['Monitor del termine di 365 giorni', 'Monitor of the 365 day limit', 'Überwachung der 365-Tage-Frist', 'Suivi du délai de 365 jours'],
            'PAGE_TITLE.CONSIGNMENT_AGREEMENTS' => ['Accordi di deposito e spedizioni con DDT', 'Consignment agreements and dispatch with DDT', 'Konsignationsvereinbarungen und Versand mit DDT', 'Accords de dépôt et expéditions avec DDT'],
            'PAGE_TITLE.CONSIGNMENT_PARTNER' => ['Dichiarazione di consumo del partner e riassortimento min/max', 'Partner consumption declaration and min/max replenishment', 'Verbrauchsmeldung des Partners und Min/Max-Nachschub', 'Déclaration de consommation du partenaire et réapprovisionnement min/max'],
            'PAGE_TITLE.CONSIGNMENT_REGISTER' => ['Registro delle merci presso terzi (art. 50 DL 331/93)', 'Register of goods held by third parties (Art. 50 DL 331/93)', 'Register der Waren bei Dritten (Art. 50 DL 331/93)', 'Registre des marchandises chez des tiers (art. 50 DL 331/93)'],
            'PAGE_TITLE.CONSIGNMENT_VALUATION' => ['Valorizzazione del magazzino in conto deposito', 'Valuation of the consignment stock', 'Bewertung des Konsignationslagers', 'Valorisation du stock en dépôt'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function screens(): array
    {
        return [
            'CONSIGNMENT.UI.dashboard_hint' => ['Merce nostra presso terzi (conto deposito attivo) e merce di fornitori presso di noi (conto deposito passivo).', 'Our goods at third parties (outbound consignment) and supplier goods at our premises (inbound consignment).', 'Unsere Ware bei Dritten (aktive Konsignation) und Lieferantenware bei uns (passive Konsignation).', 'Nos marchandises chez des tiers (dépôt actif) et marchandises de fournisseurs chez nous (dépôt passif).'],
            'CONSIGNMENT.UI.monitor_hint' => ['Semaforo del termine legale di un anno: verde oltre 30 giorni, ambra entro 30, rosso entro 7 giorni o scaduto.', 'Traffic light of the statutory one year limit: green above 30 days, amber within 30, red within 7 days or expired.', 'Ampel der gesetzlichen Jahresfrist: grün über 30 Tage, orange innerhalb von 30, rot innerhalb von 7 Tagen oder abgelaufen.', 'Feu tricolore du délai légal d’un an: vert au-delà de 30 jours, orange dans les 30, rouge dans les 7 jours ou échu.'],
            'CONSIGNMENT.UI.agreements_hint' => ['Accordi con clienti e fornitori; la spedizione crea il DDT e le posizioni di lotto con la scadenza di un anno.', 'Agreements with customers and suppliers; the dispatch creates the DDT and the lot positions with the one year deadline.', 'Vereinbarungen mit Kunden und Lieferanten; der Versand erzeugt das DDT und die Lospositionen mit der Jahresfrist.', 'Accords avec clients et fournisseurs; l’expédition crée le DDT et les positions de lot avec l’échéance d’un an.'],
            'CONSIGNMENT.UI.partner_hint' => ['Dichiarazione mensile dei consumi del partner e suggerimenti di riassortimento in base alle soglie minime e massime.', 'Monthly consumption declaration of the partner and replenishment suggestions from the minimum and maximum thresholds.', 'Monatliche Verbrauchsmeldung des Partners und Nachschubvorschläge aus den Mindest- und Höchstbeständen.', 'Déclaration mensuelle de consommation du partenaire et suggestions de réapprovisionnement selon les seuils minimum et maximum.'],
            'CONSIGNMENT.UI.register_hint' => ['Registro delle merci in conto deposito, filtrabile per periodo, partner e sezione INTRASTAT.', 'Register of the consignment goods, filterable by period, partner and INTRASTAT section.', 'Register der Konsignationsware, filterbar nach Zeitraum, Partner und INTRASTAT-Abschnitt.', 'Registre des marchandises en dépôt, filtrable par période, partenaire et section INTRASTAT.'],
            'CONSIGNMENT.UI.valuation_hint' => ['Valorizzazione di fine periodo: la merce nostra presso terzi resta nel nostro magazzino, quella dei fornitori presso di noi è solo valore assicurativo.', 'Period end valuation: our goods at third parties stay in our inventory, supplier goods at our premises are insurance value only.', 'Bewertung zum Periodenende: unsere Ware bei Dritten bleibt in unserem Lager, Lieferantenware bei uns ist nur Versicherungswert.', 'Valorisation de fin de période: nos marchandises chez des tiers restent dans notre stock, celles des fournisseurs chez nous ne sont qu’une valeur d’assurance.'],
            'CONSIGNMENT.UI.kpi_our_stock' => ['Nostra merce presso terzi', 'Our stock at third parties', 'Unsere Ware bei Dritten', 'Notre stock chez des tiers'],
            'CONSIGNMENT.UI.kpi_our_stock_hint' => ['Inclusa nel magazzino fiscale e nello stato patrimoniale.', 'Included in the fiscal inventory and the balance sheet.', 'Im steuerlichen Lagerbestand und in der Bilanz enthalten.', 'Incluse dans le stock fiscal et le bilan.'],
            'CONSIGNMENT.UI.kpi_supplier_stock' => ['Merce di fornitori presso di noi', 'Supplier stock at our premises', 'Lieferantenware bei uns', 'Stock de fournisseurs chez nous'],
            'CONSIGNMENT.UI.kpi_supplier_stock_hint' => ['Esclusa dall’attivo: solo valore assicurativo.', 'Excluded from assets: insurance value only.', 'Nicht aktiviert: nur Versicherungswert.', 'Exclue de l’actif: valeur d’assurance uniquement.'],
            'CONSIGNMENT.UI.kpi_expiring' => ['In scadenza entro 30 giorni', 'Expiring within 30 days', 'Ablauf innerhalb von 30 Tagen', 'Échéance dans les 30 jours'],
            'CONSIGNMENT.UI.kpi_overdue' => ['Posizioni scadute', 'Overdue positions', 'Abgelaufene Positionen', 'Positions échues'],
            'CONSIGNMENT.UI.kpi_auto_invoiced' => ['{count} fatturate automaticamente', '{count} invoiced automatically', '{count} automatisch fakturiert', '{count} facturées automatiquement'],
            'CONSIGNMENT.UI.tab_outbound' => ['Attivo: presso terzi', 'Outbound: at third parties', 'Aktiv: bei Dritten', 'Actif: chez des tiers'],
            'CONSIGNMENT.UI.tab_inbound' => ['Passivo: presso di noi', 'Inbound: at our premises', 'Passiv: bei uns', 'Passif: chez nous'],
            'CONSIGNMENT.UI.tab_all' => ['Tutte le posizioni di lotto', 'All lot positions', 'Alle Lospositionen', 'Toutes les positions de lot'],
            'CONSIGNMENT.UI.tab_declaration' => ['Dichiarazione di consumo', 'Consumption declaration', 'Verbrauchsmeldung', 'Déclaration de consommation'],
            'CONSIGNMENT.UI.tab_replenishment' => ['Riassortimento min/max', 'Min/max replenishment', 'Min/Max-Nachschub', 'Réapprovisionnement min/max'],
            'CONSIGNMENT.UI.wizard_title' => ['Accordo e spedizione', 'Agreement and dispatch', 'Vereinbarung und Versand', 'Accord et expédition'],
            'CONSIGNMENT.UI.step_agreement' => ['Accordo', 'Agreement', 'Vereinbarung', 'Accord'],
            'CONSIGNMENT.UI.step_dispatch' => ['Righe e DDT', 'Lines and DDT', 'Positionen und DDT', 'Lignes et DDT'],
            'CONSIGNMENT.UI.step_done' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'CONSIGNMENT.UI.auto_invoice_on_expiry' => ['Fattura automaticamente alla scadenza dei 365 giorni', 'Invoice automatically when the 365 days expire', 'Bei Ablauf der 365 Tage automatisch fakturieren', 'Facturer automatiquement à l’échéance des 365 jours'],
            'CONSIGNMENT.UI.min_threshold' => ['Soglia minima', 'Minimum threshold', 'Mindestbestand', 'Seuil minimum'],
            'CONSIGNMENT.UI.max_threshold' => ['Soglia massima', 'Maximum threshold', 'Höchstbestand', 'Seuil maximum'],
            'CONSIGNMENT.UI.threshold_error' => ['La soglia massima non può essere inferiore alla minima.', 'The maximum threshold cannot be below the minimum.', 'Der Höchstbestand darf nicht unter dem Mindestbestand liegen.', 'Le seuil maximum ne peut pas être inférieur au minimum.'],
            'CONSIGNMENT.UI.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'CONSIGNMENT.UI.delivery_date' => ['Data di consegna', 'Delivery date', 'Lieferdatum', 'Date de livraison'],
            'CONSIGNMENT.UI.supplier_ddt_number' => ['Numero DDT del fornitore', 'Supplier DDT number', 'DDT-Nummer des Lieferanten', 'Numéro de DDT du fournisseur'],
            'CONSIGNMENT.UI.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'CONSIGNMENT.UI.mode' => ['Modalità', 'Mode', 'Modus', 'Mode'],
            'CONSIGNMENT.UI.mode_direct_hint' => ['Indica la quantità consumata per ogni prodotto.', 'Enter the quantity consumed for each product.', 'Geben Sie die verbrauchte Menge je Produkt an.', 'Indiquez la quantité consommée pour chaque produit.'],
            'CONSIGNMENT.UI.mode_shelf_hint' => ['Indica la giacenza contata a scaffale: il consumo è la differenza con il residuo a libro.', 'Enter the shelf count: the consumption is the difference with the book balance.', 'Geben Sie den Regalbestand an: der Verbrauch ist die Differenz zum Buchbestand.', 'Indiquez le comptage en rayon: la consommation est la différence avec le solde comptable.'],
            'CONSIGNMENT.UI.period_date' => ['Data di riferimento', 'Reference date', 'Stichtag', 'Date de référence'],
            'CONSIGNMENT.UI.fifo_preview' => ['Anteprima attribuzione FIFO ai DDT', 'FIFO attribution preview to the DDT', 'Vorschau der FIFO-Zuordnung zu den DDT', 'Aperçu de l’attribution FIFO aux DDT'],
            'CONSIGNMENT.UI.ddt_ref' => ['DDT {ddt} del {date}', 'DDT {ddt} of {date}', 'DDT {ddt} vom {date}', 'DDT {ddt} du {date}'],
            'CONSIGNMENT.UI.will_generate' => ['Verrà generato', 'Will generate', 'Wird erzeugt', 'Sera généré'],
            'CONSIGNMENT.UI.below_minimum' => ['{product} è sotto la soglia minima: riassortimento suggerito {qty}.', '{product} is below the minimum threshold: suggested replenishment {qty}.', '{product} liegt unter dem Mindestbestand: empfohlener Nachschub {qty}.', '{product} est sous le seuil minimum: réapprovisionnement suggéré {qty}.'],
            'CONSIGNMENT.UI.count_above_books' => ['La giacenza contata supera il residuo a libro.', 'The counted quantity is above the book balance.', 'Die gezählte Menge liegt über dem Buchbestand.', 'La quantité comptée dépasse le solde comptable.'],
            'CONSIGNMENT.UI.no_open_stock' => ['Nessuna giacenza aperta per questo accordo.', 'No open stock for this agreement.', 'Kein offener Bestand für diese Vereinbarung.', 'Aucun stock ouvert pour cet accord.'],
            'CONSIGNMENT.UI.select_agreement' => ['Accordo', 'Agreement', 'Vereinbarung', 'Accord'],
            'CONSIGNMENT.UI.select_agreement_hint' => ['Seleziona un accordo per dichiarare i consumi del periodo.', 'Select an agreement to declare the consumption of the period.', 'Wählen Sie eine Vereinbarung, um den Verbrauch des Zeitraums zu melden.', 'Sélectionnez un accord pour déclarer la consommation de la période.'],
            'CONSIGNMENT.UI.restock_warehouse' => ['Magazzino di prelievo', 'Source warehouse', 'Entnahmelager', 'Entrepôt de prélèvement'],
            'CONSIGNMENT.UI.return_destination' => ['Magazzino di rientro', 'Return warehouse', 'Rücklieferlager', 'Entrepôt de retour'],
            'CONSIGNMENT.UI.return_destination_supplier' => ['Magazzino di prelievo per la resa al fornitore', 'Source warehouse of the return to the supplier', 'Entnahmelager für die Rücksendung an den Lieferanten', 'Entrepôt de prélèvement pour le retour au fournisseur'],
            'CONSIGNMENT.UI.balance_sheet_value' => ['Valore a bilancio', 'Balance sheet value', 'Bilanzwert', 'Valeur au bilan'],
            'CONSIGNMENT.UI.balance_sheet_hint' => ['Merce nostra presso terzi: resta di nostra proprietà fino al consumo.', 'Our goods at third parties: they remain our property until consumed.', 'Unsere Ware bei Dritten: bleibt bis zum Verbrauch unser Eigentum.', 'Nos marchandises chez des tiers: elles restent notre propriété jusqu’à la consommation.'],
            'CONSIGNMENT.UI.own_warehouses_value' => ['Magazzini propri', 'Own warehouses', 'Eigene Lager', 'Entrepôts propres'],
            'CONSIGNMENT.UI.insurance_value' => ['Solo valore assicurativo', 'Insurance value only', 'Nur Versicherungswert', 'Valeur d’assurance uniquement'],
            'CONSIGNMENT.UI.insurance_hint' => ['Merce di fornitori presso di noi: non è un’attività e non entra nel bilancio.', 'Supplier goods at our premises: not an asset and not part of the balance sheet.', 'Lieferantenware bei uns: kein Vermögenswert und nicht Teil der Bilanz.', 'Marchandises de fournisseurs chez nous: pas un actif et hors bilan.'],
            'CONSIGNMENT.UI.register_legal_note' => ['Registro tenuto ai sensi dell’art. 50 DL 331/93; le sezioni INTRASTAT 1-sexies e 2-quinquies indicano le operazioni intracomunitarie.', 'Register kept under Art. 50 DL 331/93; the INTRASTAT sections 1-sexies and 2-quinquies mark the intra-EU movements.', 'Register gemäss Art. 50 DL 331/93; die INTRASTAT-Abschnitte 1-sexies und 2-quinquies kennzeichnen innergemeinschaftliche Vorgänge.', 'Registre tenu selon l’art. 50 DL 331/93; les sections INTRASTAT 1-sexies et 2-quinquies signalent les opérations intracommunautaires.'],
            'CONSIGNMENT.LEGAL.valuation' => ['Art. 50 DL 331/93 e OIC 13: la merce in conto deposito presso terzi resta nelle rimanenze del depositante; la merce ricevuta in deposito non è iscritta all’attivo.', 'Art. 50 DL 331/93 and OIC 13: consignment goods held by third parties remain in the consignor’s inventory; goods received on consignment are not recognised as assets.', 'Art. 50 DL 331/93 und OIC 13: Konsignationsware bei Dritten bleibt im Vorratsvermögen des Konsignanten; erhaltene Konsignationsware wird nicht aktiviert.', 'Art. 50 DL 331/93 et OIC 13: les marchandises en dépôt chez des tiers restent dans les stocks du déposant; les marchandises reçues en dépôt ne sont pas inscrites à l’actif.'],
            'CONSIGNMENT.UI.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'CONSIGNMENT.UI.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'CONSIGNMENT.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'CONSIGNMENT.UI.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'CONSIGNMENT.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'CONSIGNMENT.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'CONSIGNMENT.UI.delete_confirm' => ['Eliminare questo accordo?', 'Delete this agreement?', 'Diese Vereinbarung löschen?', 'Supprimer cet accord?'],
            'CONSIGNMENT.UI.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'CONSIGNMENT.UI.no' => ['No', 'No', 'Nein', 'Non'],
            'CONSIGNMENT.UI.empty' => ['Nessun dato.', 'No data.', 'Keine Daten.', 'Aucune donnée.'],
            'CONSIGNMENT.UI.no_suggestions' => ['Nessun riassortimento necessario.', 'No replenishment needed.', 'Kein Nachschub erforderlich.', 'Aucun réapprovisionnement nécessaire.'],
            'CONSIGNMENT.UI.from' => ['Dal', 'From', 'Von', 'Du'],
            'CONSIGNMENT.UI.to' => ['Al', 'To', 'Bis', 'Au'],
            'CONSIGNMENT.UI.export_csv' => ['Esporta CSV', 'Export CSV', 'CSV exportieren', 'Exporter en CSV'],
            'CONSIGNMENT.UI.export_pdf' => ['Esporta PDF', 'Export PDF', 'PDF exportieren', 'Exporter en PDF'],
            'CONSIGNMENT.UI.open_document' => ['Apri il documento generato', 'Open the generated document', 'Erzeugtes Dokument öffnen', 'Ouvrir le document généré'],
            'CONSIGNMENT.UI.f_direction' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'CONSIGNMENT.UI.f_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'CONSIGNMENT.UI.f_traffic_light' => ['Semaforo', 'Traffic light', 'Ampel', 'Feu tricolore'],
            'CONSIGNMENT.UI.f_movement' => ['Movimento', 'Movement', 'Bewegung', 'Mouvement'],
            'CONSIGNMENT.UI.f_intrastat' => ['Sezione INTRASTAT', 'INTRASTAT section', 'INTRASTAT-Abschnitt', 'Section INTRASTAT'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'CONSIGNMENT.UI.col_actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'CONSIGNMENT.UI.col_auto_invoice' => ['Fattura automatica', 'Auto invoice', 'Automatische Rechnung', 'Facturation automatique'],
            'CONSIGNMENT.UI.col_batch' => ['Lotto / matricola', 'Batch / serial', 'Charge / Seriennummer', 'Lot / numéro de série'],
            'CONSIGNMENT.UI.col_consumed_calc' => ['Consumo calcolato', 'Calculated consumption', 'Berechneter Verbrauch', 'Consommation calculée'],
            'CONSIGNMENT.UI.col_consumed_qty' => ['Quantità consumata', 'Consumed quantity', 'Verbrauchte Menge', 'Quantité consommée'],
            'CONSIGNMENT.UI.col_counted_qty' => ['Giacenza contata a scaffale', 'Shelf count', 'Gezählter Regalbestand', 'Comptage en rayon'],
            'CONSIGNMENT.UI.col_country' => ['Paese', 'Country', 'Land', 'Pays'],
            'CONSIGNMENT.UI.col_ddt' => ['DDT', 'DDT', 'DDT', 'DDT'],
            'CONSIGNMENT.UI.col_deadline' => ['Scadenza', 'Deadline', 'Frist', 'Échéance'],
            'CONSIGNMENT.UI.col_direction' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'CONSIGNMENT.UI.col_entry_date' => ['Data', 'Date', 'Datum', 'Date'],
            'CONSIGNMENT.UI.col_entry_number' => ['N. registrazione', 'Entry no.', 'Eintrag Nr.', 'N° d’écriture'],
            'CONSIGNMENT.UI.col_estimated_net' => ['Netto stimato', 'Estimated net', 'Geschätzter Nettobetrag', 'Net estimé'],
            'CONSIGNMENT.UI.col_fiscal_note' => ['Nota fiscale', 'Fiscal note', 'Steuerlicher Hinweis', 'Note fiscale'],
            'CONSIGNMENT.UI.col_intrastat' => ['INTRASTAT', 'INTRASTAT', 'INTRASTAT', 'INTRASTAT'],
            'CONSIGNMENT.UI.col_invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'CONSIGNMENT.UI.col_jurisdiction' => ['Giurisdizione fiscale', 'Fiscal jurisdiction', 'Steuerliche Zuständigkeit', 'Juridiction fiscale'],
            'CONSIGNMENT.UI.col_loaded' => ['Caricato', 'Loaded', 'Eingelagert', 'Chargé'],
            'CONSIGNMENT.UI.col_max_days' => ['Giorni massimi', 'Maximum days', 'Maximale Tage', 'Jours maximum'],
            'CONSIGNMENT.UI.col_movement' => ['Movimento', 'Movement', 'Bewegung', 'Mouvement'],
            'CONSIGNMENT.UI.col_open_qty' => ['Quantità aperta', 'Open quantity', 'Offene Menge', 'Quantité ouverte'],
            'CONSIGNMENT.UI.col_open_value' => ['Valore aperto', 'Open value', 'Offener Wert', 'Valeur ouverte'],
            'CONSIGNMENT.UI.col_partner' => ['Partner', 'Partner', 'Partner', 'Partenaire'],
            'CONSIGNMENT.UI.col_product' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'CONSIGNMENT.UI.col_qty' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'CONSIGNMENT.UI.col_remaining' => ['Residuo', 'Remaining', 'Restbestand', 'Reste'],
            'CONSIGNMENT.UI.col_returned' => ['Reso', 'Returned', 'Zurückgegeben', 'Retourné'],
            'CONSIGNMENT.UI.col_status' => ['Stato', 'Status', 'Status', 'Statut'],
            'CONSIGNMENT.UI.col_suggested' => ['Quantità suggerita', 'Suggested quantity', 'Empfohlene Menge', 'Quantité suggérée'],
            'CONSIGNMENT.UI.col_tax_rate' => ['Aliquota IVA %', 'VAT rate %', 'MWST-Satz %', 'Taux de TVA %'],
            'CONSIGNMENT.UI.col_traffic_light' => ['Semaforo', 'Traffic light', 'Ampel', 'Feu tricolore'],
            'CONSIGNMENT.UI.col_treatment' => ['Trattamento', 'Treatment', 'Behandlung', 'Traitement'],
            'CONSIGNMENT.UI.col_type' => ['Tipo di accordo', 'Agreement type', 'Vereinbarungsart', 'Type d’accord'],
            'CONSIGNMENT.UI.col_unit_cost' => ['Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'],
            'CONSIGNMENT.UI.col_unit_price' => ['Prezzo unitario', 'Unit price', 'Stückpreis', 'Prix unitaire'],
            'CONSIGNMENT.UI.col_unloaded' => ['Scaricato', 'Unloaded', 'Ausgelagert', 'Déchargé'],
            'CONSIGNMENT.UI.col_value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'CONSIGNMENT.UI.col_vat' => ['P. IVA', 'VAT no.', 'MWST-Nr.', 'N° de TVA'],
            'CONSIGNMENT.UI.total_net' => ['Totale netto', 'Net total', 'Nettobetrag', 'Total net'],
            'CONSIGNMENT.UI.total_gross' => ['Totale con IVA', 'Total incl. VAT', 'Total inkl. MWST', 'Total TVA incluse'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'CONSIGNMENT.UI.days_left' => ['{days} giorni rimasti', '{days} days left', 'Noch {days} Tage', '{days} jours restants'],
            'CONSIGNMENT.UI.days_overdue' => ['Scaduto da {days} giorni', '{days} days overdue', '{days} Tage überfällig', 'Échu depuis {days} jours'],
            'CONSIGNMENT.UI.due_today' => ['Scade oggi', 'Due today', 'Heute fällig', 'Échéance aujourd’hui'],
            'CONSIGNMENT.UI.load_error' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'CONSIGNMENT.UI.save_error' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'CONSIGNMENT.UI.deleted' => ['Accordo eliminato.', 'Agreement deleted.', 'Vereinbarung gelöscht.', 'Accord supprimé.'],
            'CONSIGNMENT.UI.new_agreement' => ['Nuovo accordo', 'New agreement', 'Neue Vereinbarung', 'Nouvel accord'],
            'CONSIGNMENT.UI.save_and_continue' => ['Salva e continua', 'Save and continue', 'Speichern und weiter', 'Enregistrer et continuer'],
            'CONSIGNMENT.UI.dispatch' => ['Spedisci', 'Dispatch', 'Versenden', 'Expédier'],
            'CONSIGNMENT.UI.create_ddt' => ['Crea DDT', 'Create DDT', 'DDT erstellen', 'Créer le DDT'],
            'CONSIGNMENT.UI.add_line' => ['Aggiungi riga', 'Add line', 'Position hinzufügen', 'Ajouter une ligne'],
            'CONSIGNMENT.UI.remove_line' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'CONSIGNMENT.UI.dispatch_done' => ['Spedizione registrata con il DDT {ddt}.', 'Dispatch recorded with DDT {ddt}.', 'Versand mit DDT {ddt} erfasst.', 'Expédition enregistrée avec le DDT {ddt}.'],
            'CONSIGNMENT.UI.lots_created' => ['{count} posizioni di lotto create', '{count} lot positions created', '{count} Lospositionen erstellt', '{count} positions de lot créées'],
            'CONSIGNMENT.UI.declare_consumption' => ['Dichiara consumo', 'Declare consumption', 'Verbrauch melden', 'Déclarer la consommation'],
            'CONSIGNMENT.UI.preview' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'CONSIGNMENT.UI.confirm_declaration' => ['Conferma dichiarazione', 'Confirm declaration', 'Meldung bestätigen', 'Confirmer la déclaration'],
            'CONSIGNMENT.UI.declaration_posted' => ['Dichiarazione registrata.', 'Declaration posted.', 'Meldung gebucht.', 'Déclaration enregistrée.'],
            'CONSIGNMENT.UI.register_return' => ['Registra reso', 'Register return', 'Rückgabe erfassen', 'Enregistrer le retour'],
            'CONSIGNMENT.UI.return_registered' => ['Reso registrato con DDT di rientro.', 'Return recorded with a return DDT.', 'Rückgabe mit Rücklieferschein erfasst.', 'Retour enregistré avec un DDT de retour.'],
            'CONSIGNMENT.UI.force_invoice' => ['Forza fatturazione', 'Force invoice', 'Fakturierung erzwingen', 'Forcer la facturation'],
            'CONSIGNMENT.UI.force_invoice_confirm' => ['Fatturare ora la quantità aperta di questo lotto?', 'Invoice the open quantity of this lot now?', 'Die offene Menge dieses Loses jetzt fakturieren?', 'Facturer maintenant la quantité ouverte de ce lot?'],
            'CONSIGNMENT.UI.invoice_forced' => ['Fatturazione eseguita.', 'Invoice issued.', 'Fakturierung durchgeführt.', 'Facturation effectuée.'],
            'CONSIGNMENT.UI.restock' => ['Riassortisci', 'Restock', 'Nachfüllen', 'Réapprovisionner'],
            'CONSIGNMENT.UI.restock_confirm' => ['Creare il documento di riassortimento con la quantità suggerita?', 'Create the replenishment document with the suggested quantity?', 'Das Nachschubdokument mit der empfohlenen Menge erstellen?', 'Créer le document de réapprovisionnement avec la quantité suggérée?'],
            'CONSIGNMENT.UI.restocked_ddt' => ['DDT di riassortimento creato.', 'Replenishment DDT created.', 'Nachschub-DDT erstellt.', 'DDT de réapprovisionnement créé.'],
            'CONSIGNMENT.UI.restocked_po' => ['Ordine di acquisto creato.', 'Purchase order created.', 'Bestellung erstellt.', 'Commande d’achat créée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'CONSIGNMENT.V.DIRECTION.outbound_at_customer' => ['Conto deposito attivo (presso terzi)', 'Outbound consignment (at third party)', 'Aktive Konsignation (bei Dritten)', 'Dépôt actif (chez un tiers)'],
            'CONSIGNMENT.V.DIRECTION.inbound_from_supplier' => ['Conto deposito passivo (presso di noi)', 'Inbound consignment (at our premises)', 'Passive Konsignation (bei uns)', 'Dépôt passif (chez nous)'],
            'CONSIGNMENT.V.AGREEMENT_TYPE.consignment_call_off_stock' => ['Conto deposito / call-off stock', 'Consignment / call-off stock', 'Konsignation / Abrufbestand', 'Dépôt / stock d’appel'],
            'CONSIGNMENT.V.AGREEMENT_TYPE.goods_on_approval' => ['Merce in visione', 'Goods on approval', 'Ansichtsware', 'Marchandises à l’essai'],
            'CONSIGNMENT.V.AGREEMENT_TYPE.loan_for_use' => ['Comodato d’uso', 'Loan for use', 'Gebrauchsleihe', 'Prêt à usage'],
            'CONSIGNMENT.V.JURISDICTION.IT_EU' => ['Italia / UE', 'Italy / EU', 'Italien / EU', 'Italie / UE'],
            'CONSIGNMENT.V.JURISDICTION.CH' => ['Svizzera', 'Switzerland', 'Schweiz', 'Suisse'],
            'CONSIGNMENT.V.AGREEMENT_STATUS.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'CONSIGNMENT.V.AGREEMENT_STATUS.suspended' => ['Sospeso', 'Suspended', 'Ausgesetzt', 'Suspendu'],
            'CONSIGNMENT.V.AGREEMENT_STATUS.terminated' => ['Terminato', 'Terminated', 'Beendet', 'Terminé'],
            'CONSIGNMENT.V.LOT_STATUS.open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'CONSIGNMENT.V.LOT_STATUS.partially_consumed' => ['Parzialmente consumato', 'Partially consumed', 'Teilweise verbraucht', 'Partiellement consommé'],
            'CONSIGNMENT.V.LOT_STATUS.closed' => ['Chiuso', 'Closed', 'Geschlossen', 'Clôturé'],
            'CONSIGNMENT.V.LOT_STATUS.expired_invoiced' => ['Scaduto e fatturato', 'Expired and invoiced', 'Abgelaufen und fakturiert', 'Échu et facturé'],
            'CONSIGNMENT.V.TRAFFIC_LIGHT.green' => ['Verde', 'Green', 'Grün', 'Vert'],
            'CONSIGNMENT.V.TRAFFIC_LIGHT.amber' => ['Ambra', 'Amber', 'Orange', 'Orange'],
            'CONSIGNMENT.V.TRAFFIC_LIGHT.red' => ['Rosso', 'Red', 'Rot', 'Rouge'],
            'CONSIGNMENT.V.DECLARATION_TYPE.periodic_declaration' => ['Dichiarazione periodica', 'Periodic declaration', 'Periodische Meldung', 'Déclaration périodique'],
            'CONSIGNMENT.V.DECLARATION_TYPE.shelf_difference_inventory' => ['Inventario per differenza a scaffale', 'Inventory by shelf difference', 'Inventur nach Regaldifferenz', 'Inventaire par différence en rayon'],
            'CONSIGNMENT.V.DECLARATION_TYPE.expiry_auto_invoice' => ['Fatturazione automatica alla scadenza', 'Automatic invoice at expiry', 'Automatische Rechnung bei Ablauf', 'Facturation automatique à l’échéance'],
            'CONSIGNMENT.V.DECLARATION_STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'CONSIGNMENT.V.DECLARATION_STATUS.posted' => ['Registrata', 'Posted', 'Gebucht', 'Comptabilisée'],
            'CONSIGNMENT.V.MOVEMENT.dispatch' => ['Spedizione', 'Dispatch', 'Versand', 'Expédition'],
            'CONSIGNMENT.V.MOVEMENT.consumption' => ['Consumo', 'Consumption', 'Verbrauch', 'Consommation'],
            'CONSIGNMENT.V.MOVEMENT.return' => ['Reso', 'Return', 'Rückgabe', 'Retour'],
            'CONSIGNMENT.V.MOVEMENT.expiry_invoice' => ['Fattura alla scadenza', 'Invoice at expiry', 'Rechnung bei Ablauf', 'Facture à l’échéance'],
            'CONSIGNMENT.V.INTRASTAT.intra_1_sexies' => ['INTRA 1-sexies', 'INTRA 1-sexies', 'INTRA 1-sexies', 'INTRA 1-sexies'],
            'CONSIGNMENT.V.INTRASTAT.intra_2_quinquies' => ['INTRA 2-quinquies', 'INTRA 2-quinquies', 'INTRA 2-quinquies', 'INTRA 2-quinquies'],
            'CONSIGNMENT.V.MODE.direct' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'CONSIGNMENT.V.MODE.shelf_difference' => ['Inventario per differenza a scaffale', 'Inventory by shelf difference', 'Inventur nach Regaldifferenz', 'Inventaire par différence en rayon'],
            'CONSIGNMENT.V.TREATMENT.balance_sheet' => ['A bilancio', 'Balance sheet', 'Bilanziert', 'Au bilan'],
            'CONSIGNMENT.V.TREATMENT.insurance_only' => ['Solo assicurativo', 'Insurance only', 'Nur Versicherung', 'Assurance uniquement'],
            'CONSIGNMENT.V.DOCUMENT.sales_invoice' => ['Fattura di vendita', 'Sales invoice', 'Verkaufsrechnung', 'Facture de vente'],
            'CONSIGNMENT.V.DOCUMENT.purchase_order' => ['Ordine di acquisto', 'Purchase order', 'Bestellung', 'Commande d’achat'],
        ];
    }
}
