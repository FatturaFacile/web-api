<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Every text of the consignment stock module (Mod 186, issue 432) in it / en / de / fr: API errors (CONSIGNMENT.ERR) and messages (CONSIGNMENT.MSG), the lines and
 * notes of the generated documents (CONSIGNMENT.DOC), the name of the virtual warehouse (CONSIGNMENT.WAREHOUSE), the deadline notifications (CONSIGNMENT.NOTIFY),
 * the legal annotations of the register and of the valuation (CONSIGNMENT.LEGAL), the printed register (CONSIGNMENT.REGISTER) and, merged from
 * ConsignmentStockUiTranslations, the labels of the Angular screens. Each entry is [it, en, de, fr]. Legal and technical acronyms (DDT, IVA, INTRASTAT, FIFO,
 * MWST, OIC, CO) stay untranslated. Placeholders are written {name}.
 */
final class ConsignmentStockTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            ConsignmentStockUiTranslations::definitions(),
            self::errors(),
            self::messages(),
            self::documents(),
            self::notifications(),
            self::legal(),
            self::register(),
        );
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

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'CONSIGNMENT.ERR.QUANTITY_POSITIVE' => ['La quantità deve essere maggiore di zero.', 'The quantity must be greater than zero.', 'Die Menge muss grösser als null sein.', 'La quantité doit être supérieure à zéro.'],
            'CONSIGNMENT.ERR.INSUFFICIENT_OPEN_QUANTITY' => ['Quantità aperta insufficiente presso il partner: richiesti {requested}, disponibili {available}.', 'Not enough open quantity at the partner: {requested} requested, {available} available.', 'Zu wenig offene Menge beim Partner: {requested} angefordert, {available} verfügbar.', 'Quantité ouverte insuffisante chez le partenaire : {requested} demandés, {available} disponibles.'],
            'CONSIGNMENT.ERR.COUNT_NEGATIVE' => ['La quantità contata non può essere negativa.', 'The counted quantity cannot be negative.', 'Die gezählte Menge darf nicht negativ sein.', 'La quantité comptée ne peut pas être négative.'],
            'CONSIGNMENT.ERR.COUNT_EXCEEDS_OPEN_QUANTITY' => ['La quantità contata ({counted}) supera la quantità aperta a libro ({open}).', 'The counted quantity ({counted}) exceeds the open book quantity ({open}).', 'Die gezählte Menge ({counted}) übersteigt die offene Buchmenge ({open}).', 'La quantité comptée ({counted}) dépasse la quantité ouverte comptable ({open}).'],
            'CONSIGNMENT.ERR.COUNT_REQUIRED' => ['Indicare la quantità rimasta sullo scaffale per ogni prodotto.', 'Enter the quantity left on the shelf for every product.', 'Die im Regal verbliebene Menge je Produkt angeben.', 'Indiquer la quantité restant sur l’étagère pour chaque produit.'],
            'CONSIGNMENT.ERR.AGREEMENT_NOT_ACTIVE' => ['L’accordo non è attivo.', 'The agreement is not active.', 'Die Vereinbarung ist nicht aktiv.', 'L’accord n’est pas actif.'],
            'CONSIGNMENT.ERR.NO_LINES' => ['Indicare almeno una riga.', 'Enter at least one line.', 'Mindestens eine Zeile angeben.', 'Indiquer au moins une ligne.'],
            'CONSIGNMENT.ERR.ORIGIN_WAREHOUSE_REQUIRED' => ['Indicare il magazzino di partenza.', 'Select the warehouse of origin.', 'Das Ausgangslager angeben.', 'Indiquer l’entrepôt d’origine.'],
            'CONSIGNMENT.ERR.DESTINATION_WAREHOUSE_REQUIRED' => ['Indicare il magazzino di destinazione del reso.', 'Select the warehouse that receives the return.', 'Das Ziellager der Rückgabe angeben.', 'Indiquer l’entrepôt destinataire du retour.'],
            'CONSIGNMENT.ERR.SUPPLIER_DDT_REQUIRED' => ['Indicare il DDT del fornitore: sarà citato nei documenti di prelievo.', 'Enter the delivery note of the supplier: it is quoted on the withdrawal documents.', 'Den Lieferschein des Lieferanten angeben: er wird auf den Entnahmebelegen zitiert.', 'Indiquer le bon de livraison du fournisseur : il est cité sur les documents de prélèvement.'],
            'CONSIGNMENT.ERR.PRODUCT_NOT_FOUND' => ['Prodotto non trovato.', 'Product not found.', 'Produkt nicht gefunden.', 'Produit introuvable.'],
            'CONSIGNMENT.ERR.DISPATCH_REFUSED' => ['Spedizione rifiutata: {reason}', 'Dispatch refused: {reason}', 'Versand abgelehnt: {reason}', 'Expédition refusée : {reason}'],
            'CONSIGNMENT.ERR.RETURN_REFUSED' => ['Reso rifiutato: {reason}', 'Return refused: {reason}', 'Rückgabe abgelehnt: {reason}', 'Retour refusé : {reason}'],
            'CONSIGNMENT.ERR.STOCK_MOVEMENT_REFUSED' => ['Movimento di magazzino rifiutato: {reason}', 'Stock movement refused: {reason}', 'Lagerbewegung abgelehnt: {reason}', 'Mouvement de stock refusé : {reason}'],
            'CONSIGNMENT.ERR.NOTHING_CONSUMED' => ['Nessun consumo da fatturare.', 'There is no consumption to invoice.', 'Es gibt keinen Verbrauch zu fakturieren.', 'Aucune consommation à facturer.'],
            'CONSIGNMENT.ERR.LOT_NOT_OPEN' => ['La partita non è aperta presso il partner.', 'The lot position is not open at the partner.', 'Die Partie ist beim Partner nicht offen.', 'Le lot n’est pas ouvert chez le partenaire.'],
            'CONSIGNMENT.ERR.LINE_NEEDS_PRODUCT_OR_LOT' => ['Ogni riga indica un prodotto o una partita.', 'Every line names a product or a lot position.', 'Jede Zeile nennt ein Produkt oder eine Partie.', 'Chaque ligne indique un produit ou un lot.'],
            'CONSIGNMENT.ERR.NO_SUPPLIER_FOR_PARTNER' => ['Il partner non è un fornitore: impossibile predisporre l’ordine di acquisto.', 'The partner is not a supplier: the purchase order cannot be prepared.', 'Der Partner ist kein Lieferant: die Bestellung kann nicht erstellt werden.', 'Le partenaire n’est pas un fournisseur : impossible de préparer la commande.'],
            'CONSIGNMENT.ERR.AGREEMENT_HAS_LOTS' => ['L’accordo ha già partite: non si può cambiare partner, direzione o tipo né eliminarlo.', 'The agreement already has lot positions: partner, direction and type cannot change and it cannot be deleted.', 'Die Vereinbarung hat bereits Partien: Partner, Richtung und Art sind nicht änderbar und sie kann nicht gelöscht werden.', 'L’accord a déjà des lots : partenaire, sens et type ne peuvent changer et il ne peut être supprimé.'],
            'CONSIGNMENT.ERR.AGREEMENT_HAS_OPEN_LOTS' => ['Non si può chiudere un accordo con merce ancora aperta presso il partner.', 'An agreement with goods still open at the partner cannot be terminated.', 'Eine Vereinbarung mit noch offener Ware beim Partner kann nicht beendet werden.', 'Un accord avec des marchandises encore ouvertes chez le partenaire ne peut être clôturé.'],
            'CONSIGNMENT.ERR.MAX_BELOW_MIN' => ['La scorta massima non può essere inferiore alla minima.', 'The maximum stock cannot be below the minimum.', 'Der Höchstbestand darf nicht unter dem Mindestbestand liegen.', 'Le stock maximum ne peut être inférieur au minimum.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'CONSIGNMENT.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'CONSIGNMENT.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'CONSIGNMENT.MSG.agreement_saved' => ['Accordo salvato.', 'Agreement saved.', 'Vereinbarung gespeichert.', 'Accord enregistré.'],
            'CONSIGNMENT.MSG.agreement_deleted' => ['Accordo eliminato.', 'Agreement deleted.', 'Vereinbarung gelöscht.', 'Accord supprimé.'],
            'CONSIGNMENT.MSG.dispatched' => ['Merce inviata: partite registrate.', 'Goods dispatched: lot positions recorded.', 'Ware versandt: Partien erfasst.', 'Marchandises expédiées : lots enregistrés.'],
            'CONSIGNMENT.MSG.returned' => ['Reso registrato.', 'Return recorded.', 'Rückgabe erfasst.', 'Retour enregistré.'],
            'CONSIGNMENT.MSG.replenished' => ['Riassortimento avviato.', 'Replenishment started.', 'Nachschub ausgelöst.', 'Réapprovisionnement lancé.'],
            'CONSIGNMENT.MSG.previewed' => ['Anteprima FIFO calcolata.', 'FIFO preview calculated.', 'FIFO-Vorschau berechnet.', 'Aperçu FIFO calculé.'],
            'CONSIGNMENT.MSG.consumption_posted' => ['Consumo registrato e documento generato.', 'Consumption recorded and document generated.', 'Verbrauch erfasst und Beleg erstellt.', 'Consommation enregistrée et document généré.'],
            'CONSIGNMENT.MSG.invoiced' => ['Partita fatturata.', 'Lot position invoiced.', 'Partie fakturiert.', 'Lot facturé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function documents(): array
    {
        return [
            'CONSIGNMENT.WAREHOUSE.AT_CUSTOMER' => ['Deposito presso {partner}', 'Warehouse at {partner}', 'Lager bei {partner}', 'Dépôt chez {partner}'],
            'CONSIGNMENT.WAREHOUSE.OF_SUPPLIER' => ['Conto deposito di {partner}', 'Consignment stock of {partner}', 'Konsignationslager von {partner}', 'Stock en dépôt de {partner}'],
            'CONSIGNMENT.DOC.LINE_DDT' => ['{product} - rif. DDT n. {ddt} del {date}', '{product} - ref. DDT no. {ddt} of {date}', '{product} - Bezug DDT Nr. {ddt} vom {date}', '{product} - réf. DDT n° {ddt} du {date}'],
            'CONSIGNMENT.DOC.LINE_DDT_LOT' => ['{product} - rif. DDT n. {ddt} del {date} (lotto/matricola {lot})', '{product} - ref. DDT no. {ddt} of {date} (lot/serial {lot})', '{product} - Bezug DDT Nr. {ddt} vom {date} (Charge/Serie {lot})', '{product} - réf. DDT n° {ddt} du {date} (lot/série {lot})'],
            'CONSIGNMENT.DOC.INVOICE_NOTE' => ['Fattura del consumato in conto deposito. DDT di riferimento: {ddt}.', 'Invoice for the goods consumed from consignment stock. Reference DDT: {ddt}.', 'Rechnung für den Verbrauch aus dem Konsignationslager. Bezugs-DDT: {ddt}.', 'Facture des marchandises consommées en dépôt. DDT de référence : {ddt}.'],
            'CONSIGNMENT.DOC.INVOICE_NOTE_EXPIRY' => ['Fattura per scadenza del termine annuale del conto deposito (art. 6 co. 2 lett. d DPR 633/72, art. 41-bis DL 331/93). DDT di riferimento: {ddt}.', 'Invoice at the expiry of the one year term of the consignment stock (Art. 6 para. 2 lett. d DPR 633/72, Art. 41-bis DL 331/93). Reference DDT: {ddt}.', 'Rechnung bei Ablauf der Jahresfrist des Konsignationslagers (Art. 6 Abs. 2 lit. d DPR 633/72, Art. 41-bis DL 331/93). Bezugs-DDT: {ddt}.', 'Facture à l’expiration du délai d’un an du dépôt (art. 6 al. 2 lett. d DPR 633/72, art. 41-bis DL 331/93). DDT de référence : {ddt}.'],
            'CONSIGNMENT.DOC.PO_NOTE' => ['Ordine generato dal prelievo da conto deposito del fornitore. DDT del fornitore: {ddt}.', 'Order generated by the withdrawal from the consignment stock of the supplier. Supplier DDT: {ddt}.', 'Bestellung aus der Entnahme vom Konsignationslager des Lieferanten. DDT des Lieferanten: {ddt}.', 'Commande générée par le prélèvement sur le dépôt du fournisseur. DDT du fournisseur : {ddt}.'],
            'CONSIGNMENT.DOC.PO_NOTE_EXPIRY' => ['Ordine generato alla scadenza del termine annuale del conto deposito del fornitore. DDT del fornitore: {ddt}.', 'Order generated at the expiry of the one year term of the supplier consignment stock. Supplier DDT: {ddt}.', 'Bestellung bei Ablauf der Jahresfrist des Konsignationslagers des Lieferanten. DDT des Lieferanten: {ddt}.', 'Commande générée à l’expiration du délai d’un an du dépôt du fournisseur. DDT du fournisseur : {ddt}.'],
            'CONSIGNMENT.DOC.PO_NOTE_REPLENISH' => ['Riassortimento del conto deposito {agreement}.', 'Replenishment of the consignment stock {agreement}.', 'Nachschub des Konsignationslagers {agreement}.', 'Réapprovisionnement du dépôt {agreement}.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function notifications(): array
    {
        return [
            'CONSIGNMENT.NOTIFY.TITLE_DAYS_30' => ['Conto deposito: scadenza tra 30 giorni', 'Consignment stock: deadline in 30 days', 'Konsignationslager: Frist in 30 Tagen', 'Dépôt : échéance dans 30 jours'],
            'CONSIGNMENT.NOTIFY.BODY_DAYS_30' => ['La partita del DDT {ddt_number} presso {partner_name} scade il {deadline_date}: ritirare il reso o fatturare.', 'The lot of DDT {ddt_number} at {partner_name} expires on {deadline_date}: collect the return or invoice it.', 'Die Partie des DDT {ddt_number} bei {partner_name} läuft am {deadline_date} ab: Rückgabe abholen oder fakturieren.', 'Le lot du DDT {ddt_number} chez {partner_name} expire le {deadline_date} : récupérer le retour ou facturer.'],
            'CONSIGNMENT.NOTIFY.TITLE_DAYS_7' => ['Conto deposito: scadenza tra 7 giorni', 'Consignment stock: deadline in 7 days', 'Konsignationslager: Frist in 7 Tagen', 'Dépôt : échéance dans 7 jours'],
            'CONSIGNMENT.NOTIFY.BODY_DAYS_7' => ['La partita del DDT {ddt_number} presso {partner_name} scade il {deadline_date}: restano pochi giorni.', 'The lot of DDT {ddt_number} at {partner_name} expires on {deadline_date}: only a few days are left.', 'Die Partie des DDT {ddt_number} bei {partner_name} läuft am {deadline_date} ab: es bleiben nur wenige Tage.', 'Le lot du DDT {ddt_number} chez {partner_name} expire le {deadline_date} : il reste peu de jours.'],
            'CONSIGNMENT.NOTIFY.TITLE_EXPIRED' => ['Conto deposito: termine scaduto', 'Consignment stock: deadline reached', 'Konsignationslager: Frist erreicht', 'Dépôt : délai atteint'],
            'CONSIGNMENT.NOTIFY.BODY_EXPIRED' => ['Il termine della partita del DDT {ddt_number} presso {partner_name} è scaduto il {deadline_date}.', 'The deadline of the lot of DDT {ddt_number} at {partner_name} was reached on {deadline_date}.', 'Die Frist der Partie des DDT {ddt_number} bei {partner_name} wurde am {deadline_date} erreicht.', 'Le délai du lot du DDT {ddt_number} chez {partner_name} a été atteint le {deadline_date}.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function legal(): array
    {
        return [
            'CONSIGNMENT.LEGAL.IT_EU.DISPATCH_OUT' => ['Invio in conto deposito / call-off stock senza cessione: art. 6 co. 2 lett. d DPR 633/72, art. 41-bis DL 331/93', 'Dispatch to consignment / call-off stock without supply: Art. 6 para. 2 lett. d DPR 633/72, Art. 41-bis DL 331/93', 'Versand an Konsignations- / Abruflager ohne Lieferung: Art. 6 Abs. 2 lit. d DPR 633/72, Art. 41-bis DL 331/93', 'Envoi en dépôt / stock d’appel sans livraison : art. 6 al. 2 lett. d DPR 633/72, art. 41-bis DL 331/93'],
            'CONSIGNMENT.LEGAL.IT_EU.RECEIPT_IN' => ['Carico di merce di terzi in conto deposito passivo: art. 50 co. 5-bis DL 331/93', 'Receipt of third party goods on passive consignment: Art. 50 para. 5-bis DL 331/93', 'Wareneingang fremder Ware auf passivem Konsignationslager: Art. 50 Abs. 5-bis DL 331/93', 'Entrée de marchandises de tiers en dépôt passif : art. 50 al. 5-bis DL 331/93'],
            'CONSIGNMENT.LEGAL.IT_EU.CONSUMPTION' => ['Prelievo dal conto deposito: momento impositivo della cessione (art. 6 co. 2 lett. d DPR 633/72)', 'Withdrawal from consignment stock: taxable event of the supply (Art. 6 para. 2 lett. d DPR 633/72)', 'Entnahme vom Konsignationslager: Steuertatbestand der Lieferung (Art. 6 Abs. 2 lit. d DPR 633/72)', 'Prélèvement sur le dépôt : fait générateur de la livraison (art. 6 al. 2 lett. d DPR 633/72)'],
            'CONSIGNMENT.LEGAL.IT_EU.RETURN' => ['Reso al magazzino principale: sospensione d’imposta cessata senza cessione', 'Return to the main warehouse: suspension ended without supply', 'Rückgabe ins Hauptlager: Steueraussetzung ohne Lieferung beendet', 'Retour à l’entrepôt principal : suspension terminée sans livraison'],
            'CONSIGNMENT.LEGAL.IT_EU.EXPIRY' => ['Scadenza dei 365 giorni: cessione imponibile per legge (art. 6 co. 2 lett. d DPR 633/72, art. 41-bis DL 331/93)', 'Expiry of the 365 days: supply taxable by law (Art. 6 para. 2 lett. d DPR 633/72, Art. 41-bis DL 331/93)', 'Ablauf der 365 Tage: Lieferung von Gesetzes wegen steuerbar (Art. 6 Abs. 2 lit. d DPR 633/72, Art. 41-bis DL 331/93)', 'Expiration des 365 jours : livraison imposable de plein droit (art. 6 al. 2 lett. d DPR 633/72, art. 41-bis DL 331/93)'],
            'CONSIGNMENT.LEGAL.IT_EU.VALUATION' => ['Le merci proprie presso terzi restano nell’attivo e nell’inventario fiscale (OIC 13); le merci di terzi presso di noi sono escluse dall’attivo e seguite solo per il valore assicurativo.', 'Own goods at third parties stay in the assets and in the fiscal inventory (OIC 13); third party goods at our premises are excluded from the assets and tracked for the insurance value only.', 'Eigene Ware bei Dritten bleibt in den Aktiven und im Steuerinventar (OIC 13); fremde Ware bei uns ist von den Aktiven ausgeschlossen und nur für den Versicherungswert geführt.', 'Les marchandises propres chez des tiers restent à l’actif et dans l’inventaire fiscal (OIC 13) ; celles de tiers chez nous sont exclues de l’actif et suivies pour la seule valeur d’assurance.'],
            'CONSIGNMENT.LEGAL.CH.DISPATCH_OUT' => ['Invio al Konsignationslager: nessuna fornitura fino al prelievo (AFC/ESTV MWST-Info 04 e 06)', 'Dispatch to the Konsignationslager: no supply until the withdrawal (ESTV MWST-Info 04 and 06)', 'Versand ins Konsignationslager: keine Lieferung bis zur Entnahme (ESTV MWST-Info 04 und 06)', 'Envoi au Konsignationslager : pas de livraison avant le prélèvement (AFC MWST-Info 04 et 06)'],
            'CONSIGNMENT.LEGAL.CH.RECEIPT_IN' => ['Carico di merce del fornitore in Konsignationslager: proprietà del fornitore fino al prelievo (AFC/ESTV MWST-Info 04 e 06)', 'Receipt of supplier goods in the Konsignationslager: owned by the supplier until the withdrawal (ESTV MWST-Info 04 and 06)', 'Eingang von Lieferantenware im Konsignationslager: Eigentum des Lieferanten bis zur Entnahme (ESTV MWST-Info 04 und 06)', 'Entrée de marchandises du fournisseur au Konsignationslager : propriété du fournisseur jusqu’au prélèvement (AFC MWST-Info 04 et 06)'],
            'CONSIGNMENT.LEGAL.CH.CONSUMPTION' => ['Prelievo dal Konsignationslager: momento della fornitura ai fini MWST', 'Withdrawal from the Konsignationslager: time of supply for MWST', 'Entnahme aus dem Konsignationslager: Zeitpunkt der Lieferung für die MWST', 'Prélèvement au Konsignationslager : moment de la livraison pour la TVA suisse'],
            'CONSIGNMENT.LEGAL.CH.RETURN' => ['Reso dal Konsignationslager: nessuna fornitura', 'Return from the Konsignationslager: no supply', 'Rückgabe aus dem Konsignationslager: keine Lieferung', 'Retour du Konsignationslager : pas de livraison'],
            'CONSIGNMENT.LEGAL.CH.EXPIRY' => ['Scadenza contrattuale del Konsignationslager: fatturazione del residuo', 'Contractual expiry of the Konsignationslager: invoicing of the remainder', 'Vertraglicher Ablauf des Konsignationslagers: Fakturierung des Restbestands', 'Expiration contractuelle du Konsignationslager : facturation du solde'],
            'CONSIGNMENT.LEGAL.CH.VALUATION' => ['Le merci proprie presso terzi restano a bilancio (CO art. 959c); le merci del fornitore nel nostro magazzino non entrano nell’attivo e sono seguite per l’assicurazione (incendio, furto).', 'Own goods at third parties stay on the balance sheet (CO Art. 959c); supplier goods in our warehouse are not assets and are tracked for the insurance cover (fire, theft).', 'Eigene Ware bei Dritten bleibt in der Bilanz (OR Art. 959c); Lieferantenware in unserem Lager gehört nicht zu den Aktiven und wird für die Versicherung (Feuer, Diebstahl) geführt.', 'Les marchandises propres chez des tiers restent au bilan (CO art. 959c) ; celles du fournisseur dans notre entrepôt ne sont pas des actifs et sont suivies pour l’assurance (incendie, vol).'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function register(): array
    {
        return [
            'CONSIGNMENT.REGISTER.TITLE' => ['Registro di carico e scarico del conto deposito (art. 50 co. 5-bis DL 331/93)', 'Consignment stock register (Art. 50 para. 5-bis DL 331/93)', 'Register des Konsignationslagers (Art. 50 Abs. 5-bis DL 331/93)', 'Registre du dépôt (art. 50 al. 5-bis DL 331/93)'],
            'CONSIGNMENT.REGISTER.LEGAL_BASIS' => ['INTRASTAT: sezioni 1-sexies e 2-quinquies', 'INTRASTAT: sections 1-sexies and 2-quinquies', 'INTRASTAT: Abschnitte 1-sexies und 2-quinquies', 'INTRASTAT : sections 1-sexies et 2-quinquies'],
            'CONSIGNMENT.REGISTER.COL_ENTRY_NUMBER' => ['N.', 'No.', 'Nr.', 'N°'],
            'CONSIGNMENT.REGISTER.COL_ENTRY_DATE' => ['Data', 'Date', 'Datum', 'Date'],
            'CONSIGNMENT.REGISTER.COL_MOVEMENT_TYPE' => ['Movimento', 'Movement', 'Bewegung', 'Mouvement'],
            'CONSIGNMENT.REGISTER.COL_PARTNER' => ['Partner', 'Partner', 'Partner', 'Partenaire'],
            'CONSIGNMENT.REGISTER.COL_PARTNER_VAT_NUMBER' => ['P.IVA', 'VAT no.', 'MWST-Nr.', 'N° TVA'],
            'CONSIGNMENT.REGISTER.COL_PARTNER_COUNTRY' => ['Paese', 'Country', 'Land', 'Pays'],
            'CONSIGNMENT.REGISTER.COL_DDT_NUMBER' => ['DDT', 'DDT', 'DDT', 'DDT'],
            'CONSIGNMENT.REGISTER.COL_DDT_DATE' => ['Data DDT', 'DDT date', 'DDT-Datum', 'Date DDT'],
            'CONSIGNMENT.REGISTER.COL_PRODUCT' => ['Prodotto', 'Product', 'Produkt', 'Produit'],
            'CONSIGNMENT.REGISTER.COL_BATCH_OR_SERIAL_NUMBER' => ['Lotto / matricola', 'Lot / serial', 'Charge / Serie', 'Lot / série'],
            'CONSIGNMENT.REGISTER.COL_QUANTITY_LOADED' => ['Caricato', 'Loaded', 'Eingang', 'Chargé'],
            'CONSIGNMENT.REGISTER.COL_QUANTITY_UNLOADED' => ['Scaricato', 'Unloaded', 'Ausgang', 'Déchargé'],
            'CONSIGNMENT.REGISTER.COL_QUANTITY_RETURNED' => ['Reso', 'Returned', 'Rückgabe', 'Retourné'],
            'CONSIGNMENT.REGISTER.COL_INVOICE_REFERENCE' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'CONSIGNMENT.REGISTER.COL_INTRASTAT_SECTION' => ['INTRASTAT', 'INTRASTAT', 'INTRASTAT', 'INTRASTAT'],
        ];
    }
}
