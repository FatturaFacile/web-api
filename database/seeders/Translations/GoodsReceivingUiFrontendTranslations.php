<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the goods receipt and incoming quality control screens (Mod 047): navigation, the receipt list with its filters, the receiving workbench
 * (scan bar, header, lines with the live tolerance badge, technical characteristics drawer), the tolerance approval banner and modal, the receipt detail
 * with the quarantine routing and the quality resolution, the voucher, the settings (tolerances and QC rules), the enumeration labels and the API error codes.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and domain acronyms (DDT, QC, SKU, PO) are kept where they are the common term in the warehouse.
 * Placeholders are written {name}.
 */
final class GoodsReceivingUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::enumerations(),
            self::errors(),
            self::validation(),
            self::actions(),
            self::fields(),
            self::listScreen(),
            self::workbench(),
            self::tracking(),
            self::approval(),
            self::detail(),
            self::settings(),
            self::messages(),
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
    private static function navigation(): array
    {
        return [
            'NAV.GOODS_RECEIVING' => ['Ricevimento merci e QC', 'Goods receiving & QC', 'Wareneingang und QK', 'Réception des marchandises et CQ'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'GR.STATUS.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'GR.STATUS.pending_tolerance_approval' => ['In attesa di approvazione tolleranza', 'Pending tolerance approval', 'Toleranzfreigabe ausstehend', 'En attente d’approbation de tolérance'],
            'GR.STATUS.in_quality_inspection' => ['In controllo qualità', 'In quality inspection', 'In Qualitätsprüfung', 'En contrôle qualité'],
            'GR.STATUS.posted' => ['Registrato', 'Posted', 'Gebucht', 'Comptabilisé'],
            'GR.STATUS.cancelled' => ['Annullato', 'Cancelled', 'Storniert', 'Annulé'],

            'GR.PACKAGE.intact' => ['Integro', 'Intact', 'Unversehrt', 'Intact'],
            'GR.PACKAGE.damaged' => ['Danneggiato', 'Damaged', 'Beschädigt', 'Endommagé'],
            'GR.PACKAGE.partially_damaged' => ['Parzialmente danneggiato', 'Partially damaged', 'Teilweise beschädigt', 'Partiellement endommagé'],
            'GR.PACKAGE.wet' => ['Bagnato', 'Wet', 'Nass', 'Mouillé'],
            'GR.PACKAGE.tampered' => ['Manomesso', 'Tampered', 'Manipuliert', 'Altéré'],

            'GR.TOLERANCE.within_tolerance' => ['In tolleranza', 'Within tolerance', 'Innerhalb der Toleranz', 'Dans la tolérance'],
            'GR.TOLERANCE.over_tolerance_warning' => ['Eccedenza: avviso', 'Over-delivery: warning', 'Überlieferung: Warnung', 'Surlivraison : avertissement'],
            'GR.TOLERANCE.over_tolerance_blocked' => ['Eccedenza: bloccata', 'Over-delivery: blocked', 'Überlieferung: gesperrt', 'Surlivraison : bloquée'],
            'GR.TOLERANCE.under_tolerance_warning' => ['Mancanza: avviso', 'Under-delivery: warning', 'Unterlieferung: Warnung', 'Sous-livraison : avertissement'],
            'GR.TOLERANCE.under_tolerance_blocked' => ['Mancanza: bloccata', 'Under-delivery: blocked', 'Unterlieferung: gesperrt', 'Sous-livraison : bloquée'],
            'GR.TOLERANCE.approved_override' => ['Deroga approvata', 'Approved override', 'Ausnahme genehmigt', 'Dérogation approuvée'],

            'GR.QUALITY.not_required' => ['Non richiesto', 'Not required', 'Nicht erforderlich', 'Non requis'],
            'GR.QUALITY.pending_inspection' => ['Ispezione in attesa', 'Inspection pending', 'Prüfung ausstehend', 'Inspection en attente'],
            'GR.QUALITY.passed' => ['Superato', 'Passed', 'Bestanden', 'Réussi'],
            'GR.QUALITY.downgraded' => ['Declassato', 'Downgraded', 'Herabgestuft', 'Déclassé'],
            'GR.QUALITY.rejected_to_return' => ['Respinto a reso', 'Rejected for return', 'Abgelehnt zur Rücksendung', 'Rejeté pour retour'],

            'GR.MODE.warn' => ['Solo avviso', 'Warn only', 'Nur warnen', 'Avertir seulement'],
            'GR.MODE.block_require_buyer_approval' => ['Blocca e richiedi approvazione dell’acquirente', 'Block and require buyer approval', 'Sperren und Freigabe durch den Einkauf verlangen', 'Bloquer et exiger l’approbation de l’acheteur'],

            'GR.OUTCOME.approve' => ['Approva e rilascia a magazzino', 'Approve and release to stock', 'Freigeben und ins Lager übernehmen', 'Approuver et libérer en stock'],
            'GR.OUTCOME.downgrade' => ['Declassa in un’altra ubicazione', 'Downgrade to another location', 'Herabstufen in anderen Lagerplatz', 'Déclasser vers un autre emplacement'],
            'GR.OUTCOME.reject_return' => ['Respingi e rendi al fornitore', 'Reject and return to supplier', 'Ablehnen und an Lieferant zurücksenden', 'Rejeter et retourner au fournisseur'],

            'GR.SCOPE.tenant' => ['Predefinito aziendale', 'Company default', 'Firmenstandard', 'Valeur par défaut de l’entreprise'],
            'GR.SCOPE.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'GR.SCOPE.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'GR.SCOPE.purchase_order_line' => ['Riga d’ordine di acquisto', 'Purchase order line', 'Bestellposition', 'Ligne de commande d’achat'],
            'GR.SCOPE.item_category' => ['Categoria articolo', 'Item category', 'Artikelkategorie', 'Catégorie d’article'],

            'GR.DECISION.approved' => ['Approvata', 'Approved', 'Genehmigt', 'Approuvée'],
            'GR.DECISION.rejected' => ['Respinta', 'Rejected', 'Abgelehnt', 'Rejetée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'GR.ERR.line_duplicate' => ['La riga d’ordine è già presente nell’entrata merci.', 'The order line is already on the receipt.', 'Die Bestellposition ist bereits im Wareneingang.', 'La ligne de commande figure déjà dans la réception.'],
            'GR.ERR.receipt_not_found' => ['Entrata merci non trovata.', 'Goods receipt not found.', 'Wareneingang nicht gefunden.', 'Réception de marchandises introuvable.'],
            'GR.ERR.receipt_not_posted' => ['Il buono è disponibile solo per un’entrata merci registrata.', 'The voucher is only available for a posted goods receipt.', 'Der Beleg ist nur für einen gebuchten Wareneingang verfügbar.', 'Le bon n’est disponible que pour une réception comptabilisée.'],
            'GR.ERR.generic' => ['Operazione non riuscita. Riprova.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Veuillez réessayer.'],
            'GR.ERR.po_not_receivable' => ['L’ordine di acquisto non è ricevibile (stato non valido o già completato).', 'The purchase order cannot be received (invalid status or already completed).', 'Die Bestellung kann nicht angenommen werden (ungültiger Status oder bereits abgeschlossen).', 'La commande d’achat ne peut pas être réceptionnée (statut invalide ou déjà terminée).'],
            'GR.ERR.line_not_in_order' => ['Una riga non appartiene all’ordine di acquisto selezionato.', 'A line does not belong to the selected purchase order.', 'Eine Position gehört nicht zur gewählten Bestellung.', 'Une ligne n’appartient pas à la commande d’achat sélectionnée.'],
            'GR.ERR.quantity_invalid' => ['Quantità non valida: la quantità rifiutata non può superare quella ricevuta.', 'Invalid quantity: the rejected quantity cannot exceed the received quantity.', 'Ungültige Menge: Die abgelehnte Menge darf die erhaltene Menge nicht übersteigen.', 'Quantité invalide : la quantité rejetée ne peut pas dépasser la quantité reçue.'],
            'GR.ERR.lot_required' => ['Il numero di lotto è obbligatorio per questo articolo.', 'The lot number is required for this item.', 'Die Chargennummer ist für diesen Artikel erforderlich.', 'Le numéro de lot est obligatoire pour cet article.'],
            'GR.ERR.serial_required' => ['Il numero di serie è obbligatorio per questo articolo.', 'The serial number is required for this item.', 'Die Seriennummer ist für diesen Artikel erforderlich.', 'Le numéro de série est obligatoire pour cet article.'],
            'GR.ERR.expiry_required' => ['La data di scadenza è obbligatoria per questo articolo.', 'The expiration date is required for this item.', 'Das Verfallsdatum ist für diesen Artikel erforderlich.', 'La date d’expiration est obligatoire pour cet article.'],
            'GR.ERR.tracking_quantity_mismatch' => ['La somma delle quantità di tracciabilità non corrisponde alla quantità accettata.', 'The tracking quantities do not add up to the accepted quantity.', 'Die Summe der Rückverfolgungsmengen entspricht nicht der angenommenen Menge.', 'La somme des quantités de traçabilité ne correspond pas à la quantité acceptée.'],
            'GR.ERR.serial_duplicate' => ['Un numero di serie è duplicato.', 'A serial number is duplicated.', 'Eine Seriennummer ist doppelt vorhanden.', 'Un numéro de série est en double.'],
            'GR.ERR.serial_quantity_must_be_one' => ['Ogni numero di serie deve avere quantità 1.', 'Each serial number must have quantity 1.', 'Jede Seriennummer muss die Menge 1 haben.', 'Chaque numéro de série doit avoir la quantité 1.'],
            'GR.ERR.location_required' => ['Indica l’ubicazione di destinazione.', 'The destination location is required.', 'Der Ziellagerplatz ist erforderlich.', 'L’emplacement de destination est obligatoire.'],
            'GR.ERR.location_wrong_warehouse' => ['L’ubicazione non appartiene al magazzino selezionato.', 'The location does not belong to the selected warehouse.', 'Der Lagerplatz gehört nicht zum gewählten Lager.', 'L’emplacement n’appartient pas à l’entrepôt sélectionné.'],
            'GR.ERR.warehouse_required' => ['Seleziona il magazzino di ricevimento.', 'Select the receiving warehouse.', 'Wählen Sie das Eingangslager.', 'Sélectionnez l’entrepôt de réception.'],
            'GR.ERR.package_notes_required' => ['Descrivi le condizioni dell’imballo: le note sono obbligatorie se l’imballo non è integro.', 'Describe the package condition: notes are required when the packaging is not intact.', 'Beschreiben Sie den Zustand der Verpackung: Notizen sind Pflicht, wenn sie nicht unversehrt ist.', 'Décrivez l’état de l’emballage : les notes sont obligatoires si l’emballage n’est pas intact.'],
            'GR.ERR.receipt_not_draft' => ['Solo una bozza può essere modificata o registrata.', 'Only a draft can be changed or posted.', 'Nur ein Entwurf kann geändert oder gebucht werden.', 'Seul un brouillon peut être modifié ou comptabilisé.'],
            'GR.ERR.receipt_not_pending_tolerance' => ['Il ricevimento non è in attesa di approvazione tolleranza.', 'The receipt is not waiting for tolerance approval.', 'Der Wareneingang wartet nicht auf eine Toleranzfreigabe.', 'La réception n’est pas en attente d’approbation de tolérance.'],
            'GR.ERR.receipt_has_no_lines' => ['Il ricevimento non contiene righe con quantità ricevute.', 'The receipt has no lines with received quantities.', 'Der Wareneingang enthält keine Positionen mit erhaltenen Mengen.', 'La réception ne contient aucune ligne avec des quantités reçues.'],
            'GR.ERR.tolerance_self_approval' => ['Chi ha creato il ricevimento non può approvare la propria tolleranza.', 'The creator of the receipt cannot approve its own tolerance.', 'Wer den Wareneingang erfasst hat, kann die Toleranz nicht selbst freigeben.', 'Le créateur de la réception ne peut pas approuver sa propre tolérance.'],
            'GR.ERR.tolerance_blocked' => ['La quantità supera la tolleranza ammessa: serve l’approvazione dell’acquirente.', 'The quantity exceeds the allowed tolerance: buyer approval is required.', 'Die Menge überschreitet die zulässige Toleranz: Die Freigabe des Einkaufs ist erforderlich.', 'La quantité dépasse la tolérance admise : l’approbation de l’acheteur est requise.'],
            'GR.ERR.qc_not_pending' => ['La riga non è in attesa di controllo qualità.', 'The line is not waiting for quality control.', 'Die Position wartet nicht auf eine Qualitätsprüfung.', 'La ligne n’est pas en attente de contrôle qualité.'],
            'GR.ERR.qc_inspection_blocking' => ['L’ispezione di qualità collegata è ancora aperta e blocca la risoluzione.', 'The linked quality inspection is still open and blocks the resolution.', 'Die verknüpfte Qualitätsprüfung ist noch offen und blockiert die Entscheidung.', 'L’inspection qualité liée est encore ouverte et bloque la résolution.'],
            'GR.ERR.resolution_quantity_invalid' => ['La quantità da risolvere supera quella in quarantena.', 'The quantity to resolve exceeds the quarantined quantity.', 'Die zu entscheidende Menge übersteigt die Sperrmenge.', 'La quantité à résoudre dépasse la quantité en quarantaine.'],
            'GR.ERR.destination_required_for_downgrade' => ['Per il declassamento indica l’ubicazione di destinazione.', 'A destination location is required for a downgrade.', 'Für die Herabstufung ist ein Ziellagerplatz erforderlich.', 'Un emplacement de destination est requis pour un déclassement.'],
            'GR.ERR.scope_invalid' => ['L’ambito indicato non è valido.', 'The selected scope is not valid.', 'Der gewählte Geltungsbereich ist ungültig.', 'Le périmètre indiqué n’est pas valide.'],
            'GR.ERR.tenant_default_not_removable' => ['Il valore predefinito aziendale non può essere eliminato.', 'The company default cannot be deleted.', 'Der Firmenstandard kann nicht gelöscht werden.', 'La valeur par défaut de l’entreprise ne peut pas être supprimée.'],
            'GR.ERR.receiver_not_allowed' => ['Non sei autorizzato a ricevere merce per questo ordine.', 'You are not allowed to receive goods for this order.', 'Sie sind nicht berechtigt, Ware für diese Bestellung anzunehmen.', 'Vous n’êtes pas autorisé à réceptionner des marchandises pour cette commande.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function validation(): array
    {
        return [
            'GR.VALIDATION.orderRequired' => ['Cerca e seleziona un ordine di acquisto.', 'Search and select a purchase order.', 'Bestellung suchen und auswählen.', 'Recherchez et sélectionnez une commande d’achat.'],
            'GR.VALIDATION.warehouseRequired' => ['Seleziona il magazzino di ricevimento.', 'Select the receiving warehouse.', 'Eingangslager wählen.', 'Sélectionnez l’entrepôt de réception.'],
            'GR.VALIDATION.packageNotesRequired' => ['Le note sulle condizioni dell’imballo sono obbligatorie se l’imballo non è integro.', 'Package condition notes are required when the packaging is not intact.', 'Notizen zum Verpackungszustand sind Pflicht, wenn die Verpackung nicht unversehrt ist.', 'Les notes sur l’état de l’emballage sont obligatoires si l’emballage n’est pas intact.'],
            'GR.VALIDATION.noLines' => ['Indica la quantità ricevuta di almeno una riga.', 'Enter the received quantity of at least one line.', 'Geben Sie die erhaltene Menge mindestens einer Position ein.', 'Saisissez la quantité reçue d’au moins une ligne.'],
            'GR.VALIDATION.quantityNegative' => ['Riga {line} ({sku}): le quantità non possono essere negative.', 'Line {line} ({sku}): quantities cannot be negative.', 'Position {line} ({sku}): Mengen dürfen nicht negativ sein.', 'Ligne {line} ({sku}) : les quantités ne peuvent pas être négatives.'],
            'GR.VALIDATION.rejectedExceedsReceived' => ['Riga {line} ({sku}): la quantità rifiutata supera quella ricevuta.', 'Line {line} ({sku}): the rejected quantity exceeds the received quantity.', 'Position {line} ({sku}): Die abgelehnte Menge übersteigt die erhaltene Menge.', 'Ligne {line} ({sku}) : la quantité rejetée dépasse la quantité reçue.'],
            'GR.VALIDATION.serialCountMismatch' => ['Riga {line} ({sku}): servono {expected} numeri di serie, ne sono stati inseriti {actual}.', 'Line {line} ({sku}): {expected} serial numbers are needed, {actual} were entered.', 'Position {line} ({sku}): Es werden {expected} Seriennummern benötigt, erfasst wurden {actual}.', 'Ligne {line} ({sku}) : {expected} numéros de série sont nécessaires, {actual} ont été saisis.'],
            'GR.VALIDATION.serialRequired' => ['Riga {line} ({sku}): ogni numero di serie deve essere compilato.', 'Line {line} ({sku}): every serial number must be filled in.', 'Position {line} ({sku}): Jede Seriennummer muss ausgefüllt sein.', 'Ligne {line} ({sku}) : chaque numéro de série doit être renseigné.'],
            'GR.VALIDATION.serialDuplicate' => ['Riga {line} ({sku}): numeri di serie duplicati ({serials}).', 'Line {line} ({sku}): duplicate serial numbers ({serials}).', 'Position {line} ({sku}): doppelte Seriennummern ({serials}).', 'Ligne {line} ({sku}) : numéros de série en double ({serials}).'],
            'GR.VALIDATION.trackingQuantityMismatch' => ['Riga {line} ({sku}): le quantità dei lotti sommano {actual}, la quantità accettata è {expected}.', 'Line {line} ({sku}): the lot quantities add up to {actual}, the accepted quantity is {expected}.', 'Position {line} ({sku}): Die Chargenmengen ergeben {actual}, die angenommene Menge ist {expected}.', 'Ligne {line} ({sku}) : les quantités des lots totalisent {actual}, la quantité acceptée est {expected}.'],
            'GR.VALIDATION.lotRequired' => ['Riga {line} ({sku}): il numero di lotto è obbligatorio.', 'Line {line} ({sku}): the lot number is required.', 'Position {line} ({sku}): Die Chargennummer ist erforderlich.', 'Ligne {line} ({sku}) : le numéro de lot est obligatoire.'],
            'GR.VALIDATION.expiryRequired' => ['Riga {line} ({sku}): la data di scadenza è obbligatoria.', 'Line {line} ({sku}): the expiration date is required.', 'Position {line} ({sku}): Das Verfallsdatum ist erforderlich.', 'Ligne {line} ({sku}) : la date d’expiration est obligatoire.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function actions(): array
    {
        return [
            'GR.ACTION.APPROVE_TOLERANCE' => ['Approva tolleranza', 'Approve tolerance', 'Toleranz freigeben', 'Approuver la tolérance'],
            'GR.ACTION.BACK' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'GR.ACTION.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'GR.ACTION.CANCEL_RECEIPT' => ['Annulla ricevimento', 'Cancel receipt', 'Wareneingang stornieren', 'Annuler la réception'],
            'GR.ACTION.CLOSE' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'GR.ACTION.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'GR.ACTION.DOWNLOAD_VOUCHER' => ['Scarica buono PDF', 'Download voucher PDF', 'Beleg als PDF herunterladen', 'Télécharger le bon en PDF'],
            'GR.ACTION.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'GR.ACTION.NEW_RECEIPT' => ['Nuovo ricevimento', 'New receipt', 'Neuer Wareneingang', 'Nouvelle réception'],
            'GR.ACTION.POST' => ['Registra', 'Post', 'Buchen', 'Comptabiliser'],
            'GR.ACTION.PREVIEW_VOUCHER' => ['Anteprima buono', 'Preview voucher', 'Belegvorschau', 'Aperçu du bon'],
            'GR.ACTION.RECEIVE_REMAINING' => ['Ricevi tutto il residuo', 'Receive all remaining', 'Gesamte Restmenge annehmen', 'Réceptionner tout le reste'],
            'GR.ACTION.REMOVE' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'GR.ACTION.RESET' => ['Azzera filtri', 'Reset filters', 'Filter zurücksetzen', 'Réinitialiser les filtres'],
            'GR.ACTION.RESOLVE_QUALITY' => ['Risolvi qualità', 'Resolve quality', 'Qualität entscheiden', 'Résoudre la qualité'],
            'GR.ACTION.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'GR.ACTION.SAVE_DRAFT' => ['Salva bozza', 'Save draft', 'Entwurf speichern', 'Enregistrer le brouillon'],
            'GR.ACTION.SAVE_POST' => ['Salva e registra', 'Save and post', 'Speichern und buchen', 'Enregistrer et comptabiliser'],
            'GR.ACTION.SEARCH' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'GR.ACTION.SELECT' => ['Seleziona', 'Select', 'Auswählen', 'Sélectionner'],
            'GR.ACTION.SETTINGS' => ['Impostazioni', 'Settings', 'Einstellungen', 'Paramètres'],
            'GR.ACTION.TRACKING' => ['Caratteristiche tecniche', 'Technical characteristics', 'Technische Merkmale', 'Caractéristiques techniques'],
            'GR.ACTION.VIEW' => ['Apri', 'View', 'Ansehen', 'Consulter'],
            'GR.ACTION.VOUCHER' => ['Buono PDF', 'Voucher PDF', 'Beleg-PDF', 'Bon PDF'],
            'GR.CONFIRM.POST' => ['Registrare il ricevimento a magazzino?', 'Post the receipt to stock?', 'Wareneingang ins Lager buchen?', 'Comptabiliser la réception en stock ?'],
            'GR.CONFIRM.CANCEL' => ['Annullare questo ricevimento?', 'Cancel this receipt?', 'Diesen Wareneingang stornieren?', 'Annuler cette réception ?'],
            'GR.CONFIRM.DELETE' => ['Eliminare questa bozza?', 'Delete this draft?', 'Diesen Entwurf löschen?', 'Supprimer ce brouillon ?'],
            'GR.CONFIRM.DELETE_SETTING' => ['Eliminare questa impostazione?', 'Delete this setting?', 'Diese Einstellung löschen?', 'Supprimer ce paramètre ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'GR.FIELD.ARRIVAL_DATE' => ['Data di arrivo', 'Arrival date', 'Ankunftsdatum', 'Date d’arrivée'],
            'GR.FIELD.ARRIVAL_RANGE' => ['Periodo di arrivo', 'Arrival period', 'Ankunftszeitraum', 'Période d’arrivée'],
            'GR.FIELD.CARRIER' => ['Vettore', 'Carrier', 'Frachtführer', 'Transporteur'],
            'GR.FIELD.DDT_DATE' => ['Data DDT', 'DDT date', 'Lieferscheindatum', 'Date du bon de livraison'],
            'GR.FIELD.DDT_NUMBER' => ['N. DDT fornitore', 'Supplier DDT no.', 'Lieferschein-Nr. des Lieferanten', 'N° de bon de livraison fournisseur'],
            'GR.FIELD.EXPECTED_DELIVERY' => ['Consegna prevista', 'Expected delivery', 'Voraussichtliche Lieferung', 'Livraison prévue'],
            'GR.FIELD.NOTES' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'GR.FIELD.PACKAGE_CONDITION' => ['Condizione imballo', 'Package condition', 'Verpackungszustand', 'État de l’emballage'],
            'GR.FIELD.PACKAGE_COUNT' => ['N. colli', 'Package count', 'Anzahl Packstücke', 'Nombre de colis'],
            'GR.FIELD.PACKAGE_NOTES' => ['Note sulle condizioni dell’imballo', 'Package condition notes', 'Notizen zum Verpackungszustand', 'Notes sur l’état de l’emballage'],
            'GR.FIELD.PO_NUMBER' => ['N. ordine di acquisto', 'Purchase order no.', 'Bestellnummer', 'N° de commande d’achat'],
            'GR.FIELD.RECEIPT_NUMBER' => ['N. ricevimento', 'Receipt no.', 'Wareneingangs-Nr.', 'N° de réception'],
            'GR.FIELD.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'GR.FIELD.SUPPLIER' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'GR.FIELD.TRACKING_NUMBER' => ['N. di tracking', 'Tracking number', 'Sendungsnummer', 'N° de suivi'],
            'GR.FIELD.WAREHOUSE' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'GR.COL.ACCEPTED' => ['Accettata', 'Accepted', 'Angenommen', 'Acceptée'],
            'GR.COL.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'GR.COL.DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'GR.COL.DESTINATION' => ['Ubicazione di destinazione', 'Destination location', 'Ziellagerplatz', 'Emplacement de destination'],
            'GR.COL.FINAL_DELIVERY' => ['Consegna finale', 'Final delivery', 'Schlusslieferung', 'Livraison finale'],
            'GR.COL.LINE' => ['Riga', 'Line', 'Position', 'Ligne'],
            'GR.COL.ORDERED' => ['Ordinata', 'Ordered', 'Bestellt', 'Commandée'],
            'GR.COL.PREVIOUSLY_RECEIVED' => ['Già ricevuta', 'Previously received', 'Bereits erhalten', 'Déjà reçue'],
            'GR.COL.QC' => ['QC', 'QC', 'QK', 'CQ'],
            'GR.COL.QUALITY' => ['Qualità', 'Quality', 'Qualität', 'Qualité'],
            'GR.COL.QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'GR.COL.QUARANTINED' => ['In quarantena', 'Quarantined', 'In Sperre', 'En quarantaine'],
            'GR.COL.RECEIVED' => ['Ricevuta', 'Received', 'Erhalten', 'Reçue'],
            'GR.COL.REJECTED' => ['Rifiutata', 'Rejected', 'Abgelehnt', 'Rejetée'],
            'GR.COL.REMAINING' => ['Residua', 'Remaining', 'Offen', 'Restante'],
            'GR.COL.SKU' => ['SKU', 'SKU', 'SKU', 'SKU'],
            'GR.COL.TOLERANCE' => ['Tolleranza', 'Tolerance', 'Toleranz', 'Tolérance'],
            'GR.COL.TRACKING' => ['Tracciabilità', 'Traceability', 'Rückverfolgbarkeit', 'Traçabilité'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function listScreen(): array
    {
        return [
            'GR.LIST.TITLE' => ['Ricevimento merci', 'Goods receipts', 'Wareneingänge', 'Réceptions de marchandises'],
            'GR.LIST.SUBTITLE' => ['Ricevimenti da fornitore con controllo qualità in ingresso.', 'Supplier receipts with incoming quality control.', 'Lieferantenwareneingänge mit Wareneingangsprüfung.', 'Réceptions fournisseur avec contrôle qualité à l’entrée.'],
            'GR.LIST.EMPTY' => ['Nessun ricevimento trovato.', 'No receipts found.', 'Keine Wareneingänge gefunden.', 'Aucune réception trouvée.'],
            'GR.FILTER.ALL_CONDITIONS' => ['Tutte le condizioni', 'All conditions', 'Alle Zustände', 'Tous les états'],
            'GR.FILTER.ALL_STATUSES' => ['Tutti gli stati', 'All statuses', 'Alle Status', 'Tous les statuts'],
            'GR.FILTER.ALL_SUPPLIERS' => ['Tutti i fornitori', 'All suppliers', 'Alle Lieferanten', 'Tous les fournisseurs'],
            'GR.FILTER.ALL_WAREHOUSES' => ['Tutti i magazzini', 'All warehouses', 'Alle Lager', 'Tous les entrepôts'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function workbench(): array
    {
        return [
            'GR.WORKBENCH.TITLE' => ['Nuovo ricevimento merci', 'New goods receipt', 'Neuer Wareneingang', 'Nouvelle réception de marchandises'],
            'GR.WORKBENCH.EDIT_TITLE' => ['Modifica bozza di ricevimento', 'Edit receipt draft', 'Wareneingangsentwurf bearbeiten', 'Modifier le brouillon de réception'],
            'GR.WORKBENCH.SUBTITLE' => ['Cerca l’ordine di acquisto o scansiona il codice, poi indica le quantità ricevute.', 'Find the purchase order or scan the code, then enter the received quantities.', 'Bestellung suchen oder Code scannen, danach die erhaltenen Mengen erfassen.', 'Recherchez la commande d’achat ou scannez le code, puis saisissez les quantités reçues.'],
            'GR.SCAN.LABEL' => ['Ordine di acquisto, codice a barre, SKU o fornitore', 'Purchase order, barcode, SKU or supplier', 'Bestellung, Barcode, SKU oder Lieferant', 'Commande d’achat, code-barres, SKU ou fournisseur'],
            'GR.SCAN.PLACEHOLDER' => ['Scansiona o digita e premi Invio', 'Scan or type and press Enter', 'Scannen oder tippen und Enter drücken', 'Scannez ou saisissez puis appuyez sur Entrée'],
            'GR.SCAN.SEARCH' => ['Cerca ordine', 'Find order', 'Bestellung suchen', 'Rechercher la commande'],
            'GR.SCAN.NOT_FOUND' => ['Nessun ordine di acquisto aperto trovato.', 'No open purchase order found.', 'Keine offene Bestellung gefunden.', 'Aucune commande d’achat ouverte trouvée.'],
            'GR.QC.MANDATORY' => ['Controllo qualità in ingresso obbligatorio', 'Incoming quality control is mandatory', 'Wareneingangsprüfung ist obligatorisch', 'Le contrôle qualité à l’entrée est obligatoire'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tracking(): array
    {
        return [
            'GR.TRACKING.TITLE' => ['Caratteristiche tecniche', 'Technical characteristics', 'Technische Merkmale', 'Caractéristiques techniques'],
            'GR.TRACKING.EXPECTED' => ['Quantità accettata', 'Accepted quantity', 'Angenommene Menge', 'Quantité acceptée'],
            'GR.TRACKING.ENTERED' => ['Inserita', 'Entered', 'Erfasst', 'Saisie'],
            'GR.TRACKING.LOT' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'GR.TRACKING.SERIAL' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'GR.TRACKING.SERIALS' => ['Numeri di serie (uno per riga, anche da scanner)', 'Serial numbers (one per line, scanner input works too)', 'Seriennummern (eine pro Zeile, auch per Scanner)', 'Numéros de série (un par ligne, scanner possible)'],
            'GR.TRACKING.SERIALS_PLACEHOLDER' => ['Incolla o scansiona i numeri di serie, uno per riga', 'Paste or scan the serial numbers, one per line', 'Seriennummern einfügen oder scannen, eine pro Zeile', 'Collez ou scannez les numéros de série, un par ligne'],
            'GR.TRACKING.ADD_SERIALS' => ['Aggiungi numeri di serie', 'Add serial numbers', 'Seriennummern hinzufügen', 'Ajouter les numéros de série'],
            'GR.TRACKING.SERIAL_COUNT' => ['{count} di {expected} numeri di serie', '{count} of {expected} serial numbers', '{count} von {expected} Seriennummern', '{count} sur {expected} numéros de série'],
            'GR.TRACKING.DUPLICATES' => ['Numeri di serie duplicati: {serials}', 'Duplicate serial numbers: {serials}', 'Doppelte Seriennummern: {serials}', 'Numéros de série en double : {serials}'],
            'GR.TRACKING.DUPLICATE' => ['Duplicato', 'Duplicate', 'Doppelt', 'Doublon'],
            'GR.TRACKING.EXPIRATION' => ['Data di scadenza', 'Expiration date', 'Verfallsdatum', 'Date d’expiration'],
            'GR.TRACKING.MANUFACTURING' => ['Data di produzione', 'Manufacturing date', 'Herstelldatum', 'Date de fabrication'],
            'GR.TRACKING.BIN' => ['Ubicazione di stoccaggio', 'Storage bin', 'Lagerplatz', 'Emplacement de stockage'],
            'GR.TRACKING.ADD_ROW' => ['Aggiungi lotto', 'Add lot row', 'Charge hinzufügen', 'Ajouter un lot'],
            'GR.TRACKING.APPLY' => ['Applica alla riga', 'Apply to the line', 'Auf Position anwenden', 'Appliquer à la ligne'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function approval(): array
    {
        return [
            'GR.APPROVAL.BANNER_TITLE' => ['Approvazione della tolleranza richiesta', 'Tolerance approval required', 'Toleranzfreigabe erforderlich', 'Approbation de la tolérance requise'],
            'GR.APPROVAL.BANNER_TEXT' => ['Almeno una riga supera la tolleranza ammessa. Nulla è stato registrato a magazzino finché l’acquirente non decide.', 'At least one line exceeds the allowed tolerance. Nothing has been posted to stock until the buyer decides.', 'Mindestens eine Position überschreitet die zulässige Toleranz. Bis zur Entscheidung des Einkaufs wurde nichts ins Lager gebucht.', 'Au moins une ligne dépasse la tolérance admise. Rien n’a été comptabilisé en stock tant que l’acheteur n’a pas décidé.'],
            'GR.APPROVAL.REVIEW' => ['Esamina e decidi', 'Review and decide', 'Prüfen und entscheiden', 'Examiner et décider'],
            'GR.APPROVAL.WAITING_BUYER' => ['In attesa della decisione di un acquirente autorizzato.', 'Waiting for the decision of an authorised buyer.', 'Wartet auf die Entscheidung einer berechtigten Einkaufsperson.', 'En attente de la décision d’un acheteur autorisé.'],
            'GR.APPROVAL.MODAL_TITLE' => ['Approvazione della tolleranza', 'Tolerance approval', 'Toleranzfreigabe', 'Approbation de la tolérance'],
            'GR.APPROVAL.VARIANCE' => ['Scostamento', 'Variance', 'Abweichung', 'Écart'],
            'GR.APPROVAL.ALLOWED' => ['Ammesso', 'Allowed', 'Zulässig', 'Admis'],
            'GR.APPROVAL.JUSTIFICATION' => ['Motivazione (obbligatoria)', 'Justification (required)', 'Begründung (Pflichtfeld)', 'Justification (obligatoire)'],
            'GR.APPROVAL.JUSTIFICATION_PLACEHOLDER' => ['Spiega perché approvi o respingi lo scostamento', 'Explain why you approve or reject the variance', 'Begründen Sie, warum Sie die Abweichung freigeben oder ablehnen', 'Expliquez pourquoi vous approuvez ou rejetez l’écart'],
            'GR.APPROVAL.APPROVE' => ['Approva', 'Approve', 'Freigeben', 'Approuver'],
            'GR.APPROVAL.REJECT' => ['Respingi', 'Reject', 'Ablehnen', 'Rejeter'],
            'GR.APPROVAL.REJECTED_BANNER' => ['La tolleranza è stata respinta: correggi le quantità prima di registrare di nuovo.', 'The tolerance was rejected: correct the quantities before posting again.', 'Die Toleranz wurde abgelehnt: Mengen korrigieren, bevor erneut gebucht wird.', 'La tolérance a été rejetée : corrigez les quantités avant de comptabiliser à nouveau.'],
            'GR.APPROVAL.APPROVED_BANNER' => ['La tolleranza è stata approvata: puoi registrare il ricevimento.', 'The tolerance was approved: you can post the receipt.', 'Die Toleranz wurde freigegeben: Der Wareneingang kann gebucht werden.', 'La tolérance a été approuvée : vous pouvez comptabiliser la réception.'],
            'GR.QUALITY_MODAL.TITLE' => ['Risoluzione qualità', 'Quality resolution', 'Qualitätsentscheid', 'Résolution qualité'],
            'GR.QUALITY_MODAL.QUARANTINED' => ['In quarantena', 'Quarantined', 'In Sperre', 'En quarantaine'],
            'GR.QUALITY_MODAL.QUANTITY' => ['Quantità da risolvere', 'Quantity to resolve', 'Zu entscheidende Menge', 'Quantité à résoudre'],
            'GR.QUALITY_MODAL.DESTINATION' => ['Ubicazione di destinazione', 'Destination location', 'Ziellagerplatz', 'Emplacement de destination'],
            'GR.QUALITY_MODAL.DESTINATION_PLACEHOLDER' => ['Seleziona l’ubicazione', 'Select the location', 'Lagerplatz wählen', 'Sélectionnez l’emplacement'],
            'GR.QUALITY_MODAL.NOTES' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'GR.QUALITY_MODAL.CONFIRM' => ['Conferma risoluzione', 'Confirm resolution', 'Entscheid bestätigen', 'Confirmer la résolution'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function detail(): array
    {
        return [
            'GR.DETAIL.TITLE' => ['Dettaglio ricevimento', 'Receipt detail', 'Wareneingang im Detail', 'Détail de la réception'],
            'GR.DETAIL.SUBTITLE' => ['Riepilogo di audit, righe, tracciabilità e buono interno.', 'Audit summary, lines, traceability and internal voucher.', 'Prüfübersicht, Positionen, Rückverfolgbarkeit und interner Beleg.', 'Synthèse d’audit, lignes, traçabilité et bon interne.'],
            'GR.DETAIL.SUMMARY' => ['Riepilogo', 'Summary', 'Zusammenfassung', 'Synthèse'],
            'GR.DETAIL.LINES' => ['Righe ricevute', 'Received lines', 'Erhaltene Positionen', 'Lignes reçues'],
            'GR.DETAIL.TRACEABILITY' => ['Lotti e numeri di serie', 'Lots and serial numbers', 'Chargen und Seriennummern', 'Lots et numéros de série'],
            'GR.DETAIL.TOLERANCE_DECISION' => ['Decisione sulla tolleranza', 'Tolerance decision', 'Toleranzentscheid', 'Décision sur la tolérance'],
            'GR.DETAIL.DECIDED_BY' => ['Deciso da', 'Decided by', 'Entschieden von', 'Décidé par'],
            'GR.DETAIL.DECIDED_AT' => ['Deciso il', 'Decided on', 'Entschieden am', 'Décidé le'],
            'GR.DETAIL.DECISION_NOTES' => ['Motivazione', 'Justification', 'Begründung', 'Justification'],
            'GR.DETAIL.VOUCHER_GENERATED' => ['Buono interno generato il', 'Internal voucher generated on', 'Interner Beleg erstellt am', 'Bon interne généré le'],
            'GR.DETAIL.CREATED_AT' => ['Creato il', 'Created on', 'Erstellt am', 'Créé le'],
            'GR.DETAIL.UPDATED_AT' => ['Aggiornato il', 'Updated on', 'Aktualisiert am', 'Mis à jour le'],
            'GR.QUALITY.QUARANTINE_QTY' => ['Quarantena: {quantity}', 'Quarantine: {quantity}', 'Sperre: {quantity}', 'Quarantaine : {quantity}'],
            'GR.QUALITY.INSPECTION' => ['Ispezione', 'Inspection', 'Prüfung', 'Inspection'],
            'GR.VOUCHER.PREVIEW_TITLE' => ['Buono di ricevimento interno', 'Internal goods receipt voucher', 'Interner Wareneingangsbeleg', 'Bon de réception interne'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function settings(): array
    {
        return [
            'GR.SETTINGS.TITLE' => ['Impostazioni ricevimento merci', 'Goods receiving settings', 'Einstellungen Wareneingang', 'Paramètres de réception des marchandises'],
            'GR.SETTINGS.SUBTITLE' => ['Tolleranze di consegna e regole di controllo qualità in ingresso.', 'Delivery tolerances and incoming quality control rules.', 'Liefertoleranzen und Regeln der Wareneingangsprüfung.', 'Tolérances de livraison et règles de contrôle qualité à l’entrée.'],
            'GR.SETTINGS.TOLERANCE_TAB' => ['Tolleranze di consegna', 'Delivery tolerances', 'Liefertoleranzen', 'Tolérances de livraison'],
            'GR.SETTINGS.QC_TAB' => ['Regole QC in ingresso', 'Incoming QC rules', 'Regeln der Wareneingangsprüfung', 'Règles de CQ à l’entrée'],
            'GR.SETTINGS.EFFECTIVE_DEFAULT' => ['Predefinito aziendale in vigore', 'Effective company default', 'Gültiger Firmenstandard', 'Valeur par défaut en vigueur'],
            'GR.SETTINGS.SCOPE' => ['Ambito', 'Scope', 'Geltungsbereich', 'Périmètre'],
            'GR.SETTINGS.TARGET' => ['Riferimento', 'Target', 'Bezug', 'Cible'],
            'GR.SETTINGS.TARGET_PLACEHOLDER' => ['Cerca e seleziona', 'Search and select', 'Suchen und auswählen', 'Rechercher et sélectionner'],
            'GR.SETTINGS.WHOLE_TENANT' => ['Tutta l’azienda', 'Whole company', 'Gesamte Firma', 'Toute l’entreprise'],
            'GR.SETTINGS.OVER' => ['Eccedenza ammessa', 'Allowed over-delivery', 'Zulässige Überlieferung', 'Surlivraison admise'],
            'GR.SETTINGS.UNDER' => ['Mancanza ammessa', 'Allowed under-delivery', 'Zulässige Unterlieferung', 'Sous-livraison admise'],
            'GR.SETTINGS.MODE' => ['Modalità di controllo', 'Enforcement mode', 'Kontrollmodus', 'Mode de contrôle'],
            'GR.SETTINGS.NO_SETTINGS' => ['Nessuna impostazione salvata.', 'No stored settings.', 'Keine gespeicherten Einstellungen.', 'Aucun paramètre enregistré.'],
            'GR.SETTINGS.QC_REQUIRED' => ['Controllo qualità obbligatorio', 'Quality control required', 'Qualitätsprüfung erforderlich', 'Contrôle qualité obligatoire'],
            'GR.SETTINGS.QC_YES' => ['Obbligatorio', 'Required', 'Erforderlich', 'Obligatoire'],
            'GR.SETTINGS.QC_NO' => ['Non obbligatorio', 'Not required', 'Nicht erforderlich', 'Non obligatoire'],
            'GR.SETTINGS.NO_RULES' => ['Nessuna regola QC definita.', 'No QC rules defined.', 'Keine QK-Regeln definiert.', 'Aucune règle de CQ définie.'],
            'GR.SETTINGS.CATEGORY_ID' => ['Identificativo della categoria articolo', 'Item category ID', 'ID der Artikelkategorie', 'Identifiant de la catégorie d’article'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'GR.MSG.SAVED' => ['Bozza salvata.', 'Draft saved.', 'Entwurf gespeichert.', 'Brouillon enregistré.'],
            'GR.MSG.POSTED' => ['Ricevimento registrato a magazzino.', 'Receipt posted to stock.', 'Wareneingang ins Lager gebucht.', 'Réception comptabilisée en stock.'],
            'GR.MSG.POSTED_QUARANTINE' => ['Ricevimento registrato: alcune righe sono in quarantena in attesa del controllo qualità.', 'Receipt posted: some lines are in quarantine pending quality control.', 'Wareneingang gebucht: Einzelne Positionen sind bis zur Qualitätsprüfung gesperrt.', 'Réception comptabilisée : certaines lignes sont en quarantaine dans l’attente du contrôle qualité.'],
            'GR.MSG.PENDING_APPROVAL' => ['Una riga supera la tolleranza: serve l’approvazione dell’acquirente. Nulla è stato registrato.', 'A line exceeds the tolerance: buyer approval is required. Nothing was posted.', 'Eine Position überschreitet die Toleranz: Die Freigabe des Einkaufs ist erforderlich. Es wurde nichts gebucht.', 'Une ligne dépasse la tolérance : l’approbation de l’acheteur est requise. Rien n’a été comptabilisé.'],
            'GR.MSG.TOLERANCE_APPROVED' => ['Tolleranza approvata: il ricevimento può essere registrato.', 'Tolerance approved: the receipt can now be posted.', 'Toleranz freigegeben: Der Wareneingang kann nun gebucht werden.', 'Tolérance approuvée : la réception peut maintenant être comptabilisée.'],
            'GR.MSG.TOLERANCE_REJECTED' => ['Tolleranza respinta: il ricevimento è tornato in bozza.', 'Tolerance rejected: the receipt is back to draft.', 'Toleranz abgelehnt: Der Wareneingang ist wieder ein Entwurf.', 'Tolérance rejetée : la réception est revenue en brouillon.'],
            'GR.MSG.CANCELLED' => ['Ricevimento annullato.', 'Receipt cancelled.', 'Wareneingang storniert.', 'Réception annulée.'],
            'GR.MSG.DELETED' => ['Bozza eliminata.', 'Draft deleted.', 'Entwurf gelöscht.', 'Brouillon supprimé.'],
            'GR.MSG.QUALITY_RESOLVED' => ['Risoluzione qualità registrata.', 'Quality resolution recorded.', 'Qualitätsentscheid erfasst.', 'Résolution qualité enregistrée.'],
            'GR.MSG.SETTING_SAVED' => ['Impostazione salvata.', 'Setting saved.', 'Einstellung gespeichert.', 'Paramètre enregistré.'],
            'GR.MSG.SETTING_DELETED' => ['Impostazione eliminata.', 'Setting deleted.', 'Einstellung gelöscht.', 'Paramètre supprimé.'],
            'GR.MSG.RULE_SAVED' => ['Regola QC salvata.', 'QC rule saved.', 'QK-Regel gespeichert.', 'Règle de CQ enregistrée.'],
            'GR.MSG.RULE_DELETED' => ['Regola QC eliminata.', 'QC rule deleted.', 'QK-Regel gelöscht.', 'Règle de CQ supprimée.'],
        ];
    }
}
