<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the mobile and handheld scanning screens (Mod 055, issue 342): the scanner terminal (inspector, receiving,
 * putaway, picking, packing and inventory count flows) and the supervisor console (live scan activity, devices and scanner
 * profiles, the GS1 parser playground and the offline sync conflicts).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (SSCC, GTIN, GS1, EPC, RFID, AI, LPN, FEFO, SKU) stay untranslated. Placeholders are written {name}.
 * The enumeration labels are the WMSSCAN.V.* keys, the texts of the error codes of the API are WMSSCAN.ERR.*; the feedback
 * messages themselves (the banner after a scan) come already translated from the API (lang/wms_scanning.php).
 */
final class WmsScanningUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::values(),
            self::errors(),
            self::common(),
            self::terminal(),
            self::settings(),
            self::inspector(),
            self::receiving(),
            self::putaway(),
            self::picking(),
            self::packing(),
            self::count(),
            self::console(),
            self::activity(),
            self::devices(),
            self::profiles(),
            self::playground(),
            self::conflicts(),
            self::resolution(),
            self::transfer(),
            self::conflictPolicies(),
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
            'NAV.WMS_SCAN_TERMINAL' => ['Terminale di scansione', 'Scanner terminal', 'Scan-Terminal', 'Terminal de scan'],
            'NAV.WMS_SCAN_CONSOLE' => ['Console di scansione', 'Scanning console', 'Scan-Konsole', 'Console de scan'],
            'PAGE_TITLE.WMS_SCAN_TERMINAL' => ['Terminale palmare: scansione, GS1 e RFID', 'Handheld terminal: scanning, GS1 and RFID', 'Handterminal: Scannen, GS1 und RFID', 'Terminal portable : scan, GS1 et RFID'],
            'PAGE_TITLE.WMS_SCAN_CONSOLE' => ['Console di scansione, dispositivi e sincronizzazione', 'Scanning console, devices and synchronisation', 'Scan-Konsole, Geräte und Synchronisierung', 'Console de scan, appareils et synchronisation'],
        ];
    }

    /**
     * Labels of the enumeration values (WMSSCAN.V.<group>_<value>).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'WMSSCAN.V.signal_idle' => ['Pronto', 'Ready', 'Bereit', 'Prêt'],
            'WMSSCAN.V.signal_success' => ['Riuscito', 'Success', 'Erfolgreich', 'Réussi'],
            'WMSSCAN.V.signal_warning' => ['Attenzione', 'Warning', 'Achtung', 'Attention'],
            'WMSSCAN.V.signal_error' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'WMSSCAN.V.workflow_lookup' => ['Ispettore', 'Inspector', 'Inspektor', 'Inspecteur'],
            'WMSSCAN.V.workflow_receiving' => ['Ricevimento', 'Receiving', 'Wareneingang', 'Réception'],
            'WMSSCAN.V.workflow_putaway' => ['Stoccaggio', 'Putaway', 'Einlagerung', 'Rangement'],
            'WMSSCAN.V.workflow_picking' => ['Prelievo', 'Picking', 'Kommissionierung', 'Préparation'],
            'WMSSCAN.V.workflow_packing' => ['Imballaggio', 'Packing', 'Verpackung', 'Emballage'],
            'WMSSCAN.V.workflow_inventory_count' => ['Inventario', 'Inventory count', 'Inventur', 'Inventaire'],
            'WMSSCAN.V.driver_zebra_datawedge' => ['Zebra DataWedge', 'Zebra DataWedge', 'Zebra DataWedge', 'Zebra DataWedge'],
            'WMSSCAN.V.driver_honeywell_mobility' => ['Honeywell Mobility', 'Honeywell Mobility', 'Honeywell Mobility', 'Honeywell Mobility'],
            'WMSSCAN.V.driver_datalogic_sdk' => ['Datalogic SDK', 'Datalogic SDK', 'Datalogic SDK', 'Datalogic SDK'],
            'WMSSCAN.V.driver_uhf_rfid_reader' => ['Lettore RFID UHF', 'UHF RFID reader', 'UHF-RFID-Leser', 'Lecteur RFID UHF'],
            'WMSSCAN.V.driver_mobile_camera' => ['Fotocamera del dispositivo', 'Mobile camera', 'Gerätekamera', 'Caméra de l’appareil'],
            'WMSSCAN.V.driver_keyboard_wedge' => ['Scanner come tastiera (keyboard wedge)', 'Keyboard wedge scanner', 'Scanner als Tastatur (Keyboard-Wedge)', 'Scanner en émulation clavier (keyboard wedge)'],
            'WMSSCAN.V.status_active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'WMSSCAN.V.status_inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'WMSSCAN.V.status_retired' => ['Dismesso', 'Retired', 'Ausgemustert', 'Retiré'],
            'WMSSCAN.V.sync_processed' => ['Elaborato', 'Processed', 'Verarbeitet', 'Traité'],
            'WMSSCAN.V.sync_conflict' => ['Conflitto', 'Conflict', 'Konflikt', 'Conflit'],
            'WMSSCAN.V.sync_resolved' => ['Risolto', 'Resolved', 'Gelöst', 'Résolu'],
            'WMSSCAN.V.sync_discarded' => ['Scartato', 'Discarded', 'Verworfen', 'Rejeté'],
            'WMSSCAN.V.reason_out_of_stock' => ['Esaurito', 'Out of stock', 'Nicht auf Lager', 'Rupture de stock'],
            'WMSSCAN.V.reason_damaged' => ['Danneggiato', 'Damaged', 'Beschädigt', 'Endommagé'],
            'WMSSCAN.V.reason_missing_location' => ['Ubicazione mancante', 'Missing location', 'Lagerplatz fehlt', 'Emplacement manquant'],
            'WMSSCAN.V.reason_other' => ['Altro', 'Other', 'Anderes', 'Autre'],
            'WMSSCAN.V.container_euro_pallet' => ['Pallet EPAL', 'Euro pallet (EPAL)', 'Europalette (EPAL)', 'Palette Europe (EPAL)'],
            'WMSSCAN.V.container_industrial_pallet' => ['Pallet industriale', 'Industrial pallet', 'Industriepalette', 'Palette industrielle'],
            'WMSSCAN.V.container_roll_cage' => ['Roll container', 'Roll cage', 'Rollwagen', 'Roll-container'],
            'WMSSCAN.V.container_carton' => ['Scatola / cartone', 'Carton / box', 'Karton', 'Carton'],
            'WMSSCAN.V.container_tote' => ['Cassetta (tote)', 'Tote / crate', 'Kunststoffbehälter (Tote)', 'Bac (tote)'],
            'WMSSCAN.V.container_ibc' => ['Cisternetta IBC', 'IBC tank', 'IBC-Behälter', 'Cuve IBC'],
            'WMSSCAN.V.container_drum' => ['Fusto', 'Drum', 'Fass', 'Fût'],
            'WMSSCAN.V.container_custom' => ['Altro contenitore', 'Other container', 'Anderer Behälter', 'Autre contenant'],
            'WMSSCAN.V.action_retry' => ['Riprova', 'Retry', 'Wiederholen', 'Réessayer'],
            'WMSSCAN.V.action_accept' => ['Accetta', 'Accept', 'Akzeptieren', 'Accepter'],
            'WMSSCAN.V.action_discard' => ['Scarta', 'Discard', 'Verwerfen', 'Rejeter'],
            'WMSSCAN.V.operation_commit' => ['Registrazione', 'Posting', 'Buchung', 'Enregistrement'],
            'WMSSCAN.V.operation_burst' => ['Conteggio a raffica', 'Burst count', 'Serienzählung', 'Comptage en rafale'],
            'WMSSCAN.V.entity_load_unit' => ['Unità di carico', 'Load unit', 'Ladeeinheit', 'Unité de charge'],
            'WMSSCAN.V.entity_bin' => ['Ubicazione', 'Bin', 'Lagerplatz', 'Emplacement'],
            'WMSSCAN.V.entity_serial' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'WMSSCAN.V.entity_lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'WMSSCAN.V.entity_item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'WMSSCAN.V.entity_unknown' => ['Non riconosciuto', 'Not recognised', 'Nicht erkannt', 'Non reconnu'],
            'WMSSCAN.V.expiry_none' => ['Senza scadenza', 'No expiry', 'Ohne Ablaufdatum', 'Sans péremption'],
            'WMSSCAN.V.expiry_valid' => ['Valido', 'Valid', 'Gültig', 'Valide'],
            'WMSSCAN.V.expiry_near_expiry' => ['In scadenza', 'Near expiry', 'Bald ablaufend', 'Bientôt périmé'],
            'WMSSCAN.V.expiry_expired' => ['Scaduto', 'Expired', 'Abgelaufen', 'Périmé'],
            'WMSSCAN.V.lot_none' => ['Nessun lotto', 'No lot', 'Keine Charge', 'Aucun lot'],
            'WMSSCAN.V.lot_existing' => ['Lotto esistente', 'Existing lot', 'Bestehende Charge', 'Lot existant'],
            'WMSSCAN.V.lot_creatable' => ['Nuovo lotto (creabile)', 'New lot (can be created)', 'Neue Charge (anlegbar)', 'Nouveau lot (créable)'],
            'WMSSCAN.V.lot_new' => ['Nuovo lotto', 'New lot', 'Neue Charge', 'Nouveau lot'],
            'WMSSCAN.V.lot_quarantined' => ['In quarantena', 'Quarantined', 'In Quarantäne', 'En quarantaine'],
            'WMSSCAN.V.match_gtin' => ['GTIN', 'GTIN', 'GTIN', 'GTIN'],
            'WMSSCAN.V.match_sku' => ['SKU', 'SKU', 'SKU', 'SKU'],
            'WMSSCAN.V.match_bin' => ['Ubicazione', 'Bin', 'Lagerplatz', 'Emplacement'],
            'WMSSCAN.V.match_sscc' => ['SSCC', 'SSCC', 'SSCC', 'SSCC'],
            'WMSSCAN.V.match_lpn' => ['LPN', 'LPN', 'LPN', 'LPN'],
            'WMSSCAN.V.match_lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'WMSSCAN.V.match_serial' => ['Seriale', 'Serial', 'Seriennr.', 'Série'],
            'WMSSCAN.V.bin_locked' => ['Bloccata', 'Locked', 'Gesperrt', 'Verrouillé'],
            'WMSSCAN.V.tracking_none' => ['Nessuna', 'None', 'Keine', 'Aucune'],
            'WMSSCAN.V.tracking_lot' => ['Per lotto', 'By lot', 'Chargenverfolgt', 'Par lot'],
            'WMSSCAN.V.tracking_serial' => ['Per numero di serie', 'By serial number', 'Seriennummernverfolgt', 'Par numéro de série'],
            'WMSSCAN.V.valid_yes' => ['Valido', 'Valid', 'Gültig', 'Valide'],
            'WMSSCAN.V.valid_no' => ['Non valido', 'Invalid', 'Ungültig', 'Invalide'],
            'WMSSCAN.V.next_document' => ['scansiona il documento', 'scan the document', 'Dokument scannen', 'scanner le document'],
            'WMSSCAN.V.next_location' => ['scansiona l’ubicazione', 'scan the location', 'Lagerplatz scannen', 'scanner l’emplacement'],
            'WMSSCAN.V.next_item' => ['scansiona l’articolo', 'scan the item', 'Artikel scannen', 'scanner l’article'],
            'WMSSCAN.V.next_destination' => ['scansiona l’ubicazione di destinazione', 'scan the destination bin', 'Zielplatz scannen', 'scanner l’emplacement de destination'],
            'WMSSCAN.V.next_bin' => ['scansiona l’ubicazione', 'scan the bin', 'Lagerplatz scannen', 'scanner l’emplacement'],
            'WMSSCAN.V.next_container' => ['scansiona il collo', 'scan the parcel', 'Packstück scannen', 'scanner le colis'],
            'WMSSCAN.V.next_confirm' => ['conferma il prelievo', 'confirm the pick', 'Entnahme bestätigen', 'confirmer le prélèvement'],
            'WMSSCAN.V.next_next_line' => ['passa alla riga successiva', 'go to the next line', 'weiter zur nächsten Zeile', 'passer à la ligne suivante'],
            'WMSSCAN.V.next_seal' => ['sigilla il collo', 'seal the parcel', 'Packstück versiegeln', 'sceller le colis'],
            'WMSSCAN.V.link_online' => ['Online', 'Online', 'Online', 'En ligne'],
            'WMSSCAN.V.link_offline' => ['Offline', 'Offline', 'Offline', 'Hors ligne'],
            'WMSSCAN.V.registry_registered' => ['Registrato', 'Registered', 'Registriert', 'Enregistré'],
            'WMSSCAN.V.registry_unregistered' => ['Non registrato', 'Not registered', 'Nicht registriert', 'Non enregistré'],
            'WMSSCAN.V.suffix_Enter' => ['Invio', 'Enter', 'Eingabetaste', 'Entrée'],
            'WMSSCAN.V.suffix_Tab' => ['Tabulazione', 'Tab', 'Tabulator', 'Tabulation'],
            'WMSSCAN.V.suffix_none' => ['Nessuno (il codice finisce con una pausa)', 'None (the code ends on a pause)', 'Keiner (der Code endet mit einer Pause)', 'Aucun (le code se termine par une pause)'],
            'WMSSCAN.V.cue_chime_high' => ['Campanello acuto', 'High chime', 'Heller Glockenton', 'Carillon aigu'],
            'WMSSCAN.V.cue_beep_double' => ['Doppio bip', 'Double beep', 'Doppelter Piepton', 'Double bip'],
            'WMSSCAN.V.cue_buzz_low' => ['Ronzio grave', 'Low buzz', 'Tiefes Summen', 'Bourdonnement grave'],
            'WMSSCAN.V.led_green' => ['Verde', 'Green', 'Grün', 'Vert'],
            'WMSSCAN.V.led_amber' => ['Ambra', 'Amber', 'Orange', 'Ambre'],
            'WMSSCAN.V.led_red' => ['Rosso', 'Red', 'Rot', 'Rouge'],
            'WMSSCAN.V.led_off' => ['Spento', 'Off', 'Aus', 'Éteint'],
            'WMSSCAN.V.flag_default' => ['Predefinito', 'Default', 'Standard', 'Par défaut'],
            'WMSSCAN.V.flag_active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'WMSSCAN.V.flag_inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'WMSSCAN.V.check_bin_verified' => ['Ubicazione verificata', 'Bin verified', 'Lagerplatz geprüft', 'Emplacement vérifié'],
            'WMSSCAN.V.check_bin_pending' => ['Ubicazione da verificare', 'Bin not verified', 'Lagerplatz nicht geprüft', 'Emplacement à vérifier'],
            'WMSSCAN.V.check_item_verified' => ['Articolo verificato', 'Item verified', 'Artikel geprüft', 'Article vérifié'],
            'WMSSCAN.V.check_item_pending' => ['Articolo da verificare', 'Item not verified', 'Artikel nicht geprüft', 'Article à vérifier'],
            'WMSSCAN.V.count_blind' => ['Conteggio alla cieca', 'Blind count', 'Blindzählung', 'Comptage à l’aveugle'],
            'WMSSCAN.V.feed_pending' => ['In attesa', 'Waiting', 'Wartet', 'En attente'],
            'WMSSCAN.V.feed_sent' => ['Inviato', 'Sent', 'Gesendet', 'Envoyé'],
            'WMSSCAN.V.feed_unresolved' => ['Non riconosciuto', 'Not recognised', 'Nicht erkannt', 'Non reconnu'],
            'WMSSCAN.V.feed_queued' => ['In coda offline', 'Queued offline', 'Offline in Warteschlange', 'En file hors ligne'],
            'WMSSCAN.V.feed_refused' => ['Rifiutato', 'Refused', 'Abgelehnt', 'Refusé'],
        ];
    }

    /**
     * Texts of the error and warning codes the API sends (WMSSCAN.ERR.<code>), shown next to a scan in the logs.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'WMSSCAN.ERR.bin_locked' => ['Ubicazione bloccata', 'Bin locked', 'Lagerplatz gesperrt', 'Emplacement verrouillé'],
            'WMSSCAN.ERR.container_closed' => ['Collo già chiuso', 'Parcel already closed', 'Packstück bereits geschlossen', 'Colis déjà fermé'],
            'WMSSCAN.ERR.container_invalid' => ['Tipo di contenitore non valido', 'Invalid container type', 'Ungültiger Behältertyp', 'Type de contenant invalide'],
            'WMSSCAN.ERR.count_partial' => ['Conteggio parziale', 'Partial count', 'Teilweise gezählt', 'Comptage partiel'],
            'WMSSCAN.ERR.decode_issues' => ['Codice con anomalie', 'Code with issues', 'Code mit Auffälligkeiten', 'Code avec anomalies'],
            'WMSSCAN.ERR.document_not_found' => ['Documento non trovato', 'Document not found', 'Dokument nicht gefunden', 'Document introuvable'],
            'WMSSCAN.ERR.document_not_receivable' => ['Documento non ricevibile', 'Document cannot be received', 'Dokument nicht empfangbar', 'Document non réceptionnable'],
            'WMSSCAN.ERR.expired' => ['Lotto scaduto', 'Expired', 'Abgelaufen', 'Périmé'],
            'WMSSCAN.ERR.fefo_violation' => ['Non rispetta il FEFO', 'FEFO violation', 'FEFO-Verstoss', 'Non-respect du FEFO'],
            'WMSSCAN.ERR.line_closed' => ['Riga già chiusa', 'Line already closed', 'Zeile bereits geschlossen', 'Ligne déjà clôturée'],
            'WMSSCAN.ERR.lot_quarantined' => ['Lotto in quarantena', 'Lot in quarantine', 'Charge in Quarantäne', 'Lot en quarantaine'],
            'WMSSCAN.ERR.lot_required' => ['Lotto obbligatorio', 'Lot required', 'Charge erforderlich', 'Lot obligatoire'],
            'WMSSCAN.ERR.near_expiry' => ['Scadenza vicina', 'Near expiry', 'Ablaufdatum nah', 'Péremption proche'],
            'WMSSCAN.ERR.no_putaway_location' => ['Nessuna ubicazione di stoccaggio', 'No putaway location', 'Kein Einlagerungsplatz', 'Aucun emplacement de rangement'],
            'WMSSCAN.ERR.not_enough_stock' => ['Giacenza insufficiente', 'Not enough stock', 'Bestand nicht ausreichend', 'Stock insuffisant'],
            'WMSSCAN.ERR.not_found' => ['Codice non trovato', 'Code not found', 'Code nicht gefunden', 'Code introuvable'],
            'WMSSCAN.ERR.nothing_counted' => ['Nulla contato', 'Nothing counted', 'Nichts gezählt', 'Rien de compté'],
            'WMSSCAN.ERR.over_pick' => ['Prelievo oltre la quantità', 'Over pick', 'Zu viel entnommen', 'Prélèvement excessif'],
            'WMSSCAN.ERR.over_receipt' => ['Ricevimento oltre l’ordinato', 'Over receipt', 'Überlieferung', 'Sur-réception'],
            'WMSSCAN.ERR.pick_short' => ['Prelievo parziale', 'Short pick', 'Teilentnahme', 'Prélèvement partiel'],
            'WMSSCAN.ERR.procurement_rule' => ['Regola degli acquisti', 'Procurement rule', 'Einkaufsregel', 'Règle d’achat'],
            'WMSSCAN.ERR.quantity_invalid' => ['Quantità non valida', 'Invalid quantity', 'Ungültige Menge', 'Quantité invalide'],
            'WMSSCAN.ERR.record_missing' => ['Record non più presente', 'Record no longer exists', 'Datensatz nicht mehr vorhanden', 'Enregistrement inexistant'],
            'WMSSCAN.ERR.rule_violation' => ['Regola di magazzino violata', 'Warehouse rule violated', 'Lagerregel verletzt', 'Règle d’entrepôt violée'],
            'WMSSCAN.ERR.same_bin' => ['Stessa ubicazione di origine', 'Same bin as the source', 'Gleicher Lagerplatz wie die Quelle', 'Même emplacement que la source'],
            'WMSSCAN.ERR.serial_duplicate' => ['Numero di serie già presente', 'Serial number already exists', 'Seriennummer bereits vorhanden', 'Numéro de série déjà existant'],
            'WMSSCAN.ERR.serial_quantity' => ['Un seriale vale una sola unità', 'One serial number means one unit', 'Eine Seriennummer entspricht einer Einheit', 'Un numéro de série vaut une unité'],
            'WMSSCAN.ERR.serial_required' => ['Numero di serie obbligatorio', 'Serial number required', 'Seriennummer erforderlich', 'Numéro de série obligatoire'],
            'WMSSCAN.ERR.serial_unavailable' => ['Numero di serie non disponibile', 'Serial number unavailable', 'Seriennummer nicht verfügbar', 'Numéro de série indisponible'],
            'WMSSCAN.ERR.session_locked' => ['Sessione di inventario bloccata', 'Count session locked', 'Inventursitzung gesperrt', 'Session d’inventaire verrouillée'],
            'WMSSCAN.ERR.session_closed' => ['Sessione di inventario chiusa', 'Count session closed', 'Inventursitzung geschlossen', 'Session d’inventaire clôturée'],
            'WMSSCAN.ERR.short_reason_required' => ['Motivo del prelievo parziale obbligatorio', 'Short pick reason required', 'Grund für Teilentnahme erforderlich', 'Motif du prélèvement partiel obligatoire'],
            'WMSSCAN.ERR.source_incomplete' => ['Origine incompleta', 'Incomplete source', 'Quelle unvollständig', 'Source incomplète'],
            'WMSSCAN.ERR.stock_rule' => ['Regola di giacenza', 'Stock rule', 'Bestandsregel', 'Règle de stock'],
            'WMSSCAN.ERR.unknown_bin' => ['Ubicazione sconosciuta', 'Unknown bin', 'Unbekannter Lagerplatz', 'Emplacement inconnu'],
            'WMSSCAN.ERR.unknown_item' => ['Articolo sconosciuto', 'Unknown item', 'Unbekannter Artikel', 'Article inconnu'],
            'WMSSCAN.ERR.unknown_load_unit' => ['Unità di carico sconosciuta', 'Unknown load unit', 'Unbekannte Ladeeinheit', 'Unité de charge inconnue'],
            'WMSSCAN.ERR.unknown_pick_line' => ['Riga di prelievo sconosciuta', 'Unknown pick line', 'Unbekannte Entnahmezeile', 'Ligne de prélèvement inconnue'],
            'WMSSCAN.ERR.unknown_session' => ['Sessione di inventario sconosciuta', 'Unknown count session', 'Unbekannte Inventursitzung', 'Session d’inventaire inconnue'],
            'WMSSCAN.ERR.unknown_workflow' => ['Flusso sconosciuto', 'Unknown flow', 'Unbekannter Ablauf', 'Flux inconnu'],
            'WMSSCAN.ERR.weight_mismatch' => ['Peso diverso dall’atteso', 'Weight differs from the expected one', 'Gewicht weicht vom erwarteten ab', 'Poids différent de l’attendu'],
            'WMSSCAN.ERR.wrong_bin' => ['Ubicazione errata', 'Wrong bin', 'Falscher Lagerplatz', 'Mauvais emplacement'],
            'WMSSCAN.ERR.wrong_item' => ['Articolo errato', 'Wrong item', 'Falscher Artikel', 'Mauvais article'],
            'WMSSCAN.ERR.wrong_lot' => ['Lotto errato', 'Wrong lot', 'Falsche Charge', 'Mauvais lot'],
            'WMSSCAN.ERR.wrong_warehouse' => ['Magazzino errato', 'Wrong warehouse', 'Falsches Lager', 'Mauvais entrepôt'],
            'WMSSCAN.ERR.offline_unverified' => ['Accettato offline senza verifica', 'Accepted offline without a check', 'Offline ohne Prüfung akzeptiert', 'Accepté hors ligne sans vérification'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'WMSSCAN.UI.common.backspace' => ['Cancella l’ultima cifra', 'Delete the last digit', 'Letzte Ziffer löschen', 'Effacer le dernier chiffre'],
            'WMSSCAN.UI.common.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'WMSSCAN.UI.common.clear' => ['Azzera', 'Clear', 'Leeren', 'Effacer'],
            'WMSSCAN.UI.common.confirm' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'WMSSCAN.UI.common.decrease' => ['Diminuisci', 'Decrease', 'Verringern', 'Diminuer'],
            'WMSSCAN.UI.common.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'WMSSCAN.UI.common.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'WMSSCAN.UI.common.increase' => ['Aumenta', 'Increase', 'Erhöhen', 'Augmenter'],
            'WMSSCAN.UI.common.keypad' => ['Tastierino numerico', 'Numeric keypad', 'Zahlenblock', 'Pavé numérique'],
            'WMSSCAN.UI.common.ok' => ['OK', 'OK', 'OK', 'OK'],
            'WMSSCAN.UI.common.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'WMSSCAN.UI.common.queuedTag' => ['in coda', 'queued', 'in Warteschlange', 'en file'],
            'WMSSCAN.UI.common.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'WMSSCAN.UI.error.commit' => ['Impossibile registrare l’operazione.', 'The operation could not be posted.', 'Der Vorgang konnte nicht gebucht werden.', 'L’opération n’a pas pu être enregistrée.'],
            'WMSSCAN.UI.error.load' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Les données n’ont pas pu être chargées.'],
            'WMSSCAN.UI.error.save' => ['Impossibile salvare.', 'It could not be saved.', 'Das Speichern war nicht möglich.', 'L’enregistrement a échoué.'],
            'WMSSCAN.UI.error.unknown' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
            'WMSSCAN.UI.error.verify' => ['Impossibile verificare la lettura.', 'The scan could not be checked.', 'Der Scan konnte nicht geprüft werden.', 'Le scan n’a pas pu être vérifié.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function terminal(): array
    {
        return [
            'WMSSCAN.UI.term.title' => ['Terminale di scansione', 'Scanner terminal', 'Scan-Terminal', 'Terminal de scan'],
            'WMSSCAN.UI.term.subtitle' => ['Terminale palmare per codici a barre, QR e RFID.', 'Handheld terminal for barcodes, QR codes and RFID.', 'Handterminal für Barcodes, QR-Codes und RFID.', 'Terminal portable pour codes-barres, QR codes et RFID.'],
            'WMSSCAN.UI.term.toolbar' => ['Barra del terminale', 'Terminal toolbar', 'Terminal-Werkzeugleiste', 'Barre du terminal'],
            'WMSSCAN.UI.term.workflow' => ['Flusso di lavoro', 'Workflow', 'Arbeitsablauf', 'Flux de travail'],
            'WMSSCAN.UI.term.ready' => ['Pronto: scansiona un codice.', 'Ready: scan a code.', 'Bereit: Code scannen.', 'Prêt : scannez un code.'],
            'WMSSCAN.UI.term.nextExpected' => ['Prossimo passo: {step}', 'Next: {step}', 'Nächster Schritt: {step}', 'Étape suivante : {step}'],
            'WMSSCAN.UI.term.entryLabel' => ['Codice da leggere', 'Code to read', 'Zu lesender Code', 'Code à lire'],
            'WMSSCAN.UI.term.entryPlaceholder' => ['Digita o incolla un codice', 'Type or paste a code', 'Code eintippen oder einfügen', 'Saisissez ou collez un code'],
            'WMSSCAN.UI.term.submit' => ['Leggi', 'Read', 'Lesen', 'Lire'],
            'WMSSCAN.UI.term.pending' => ['{count} in coda', '{count} queued', '{count} in Warteschlange', '{count} en file'],
            'WMSSCAN.UI.term.conflicts' => ['{count} in conflitto', '{count} in conflict', '{count} im Konflikt', '{count} en conflit'],
            'WMSSCAN.UI.term.syncNow' => ['Sincronizza', 'Sync now', 'Jetzt synchronisieren', 'Synchroniser'],
            'WMSSCAN.UI.term.mute' => ['Disattiva i suoni', 'Mute sounds', 'Töne ausschalten', 'Couper les sons'],
            'WMSSCAN.UI.term.unmute' => ['Attiva i suoni', 'Turn sounds on', 'Töne einschalten', 'Activer les sons'],
            'WMSSCAN.UI.term.fullscreen' => ['Schermo intero', 'Full screen', 'Vollbild', 'Plein écran'],
            'WMSSCAN.UI.term.exitFullscreen' => ['Esci dallo schermo intero', 'Leave full screen', 'Vollbild beenden', 'Quitter le plein écran'],
            'WMSSCAN.UI.term.noFullscreen' => ['Lo schermo intero non è disponibile su questo dispositivo.', 'Full screen is not available on this device.', 'Vollbild ist auf diesem Gerät nicht verfügbar.', 'Le plein écran n’est pas disponible sur cet appareil.'],
            'WMSSCAN.UI.term.settings' => ['Impostazioni', 'Settings', 'Einstellungen', 'Paramètres'],
            'WMSSCAN.UI.term.alreadyPosted' => ['Operazione già registrata in precedenza.', 'The operation had already been posted.', 'Der Vorgang wurde bereits gebucht.', 'L’opération avait déjà été enregistrée.'],
            'WMSSCAN.UI.term.offlineNoLookup' => ['Offline: la ricerca del codice non è disponibile.', 'Offline: the code lookup is not available.', 'Offline: die Code-Abfrage ist nicht verfügbar.', 'Hors ligne : la recherche du code n’est pas disponible.'],
            'WMSSCAN.UI.term.offlineUnverified' => ['Offline: lettura accettata senza verifica. Il server la controllerà alla sincronizzazione.', 'Offline: scan accepted without a check. The server checks it when the queue is synchronised.', 'Offline: Scan ohne Prüfung akzeptiert. Der Server prüft ihn bei der Synchronisierung.', 'Hors ligne : scan accepté sans vérification. Le serveur le contrôlera à la synchronisation.'],
            'WMSSCAN.UI.term.queued' => ['Offline: operazione messa in coda ({count} in attesa).', 'Offline: operation queued ({count} waiting).', 'Offline: Vorgang eingereiht ({count} wartend).', 'Hors ligne : opération mise en file ({count} en attente).'],
            'WMSSCAN.UI.term.queueFailed' => ['Impossibile salvare l’operazione nella coda offline.', 'The operation could not be saved in the offline queue.', 'Der Vorgang konnte nicht in der Offline-Warteschlange gespeichert werden.', 'L’opération n’a pas pu être enregistrée dans la file hors ligne.'],
            'WMSSCAN.UI.term.registered' => ['Dispositivo registrato.', 'Device registered.', 'Gerät registriert.', 'Appareil enregistré.'],
            'WMSSCAN.UI.term.registerFailed' => ['Impossibile registrare il dispositivo.', 'The device could not be registered.', 'Das Gerät konnte nicht registriert werden.', 'L’appareil n’a pas pu être enregistré.'],
            'WMSSCAN.UI.term.snapshotLoaded' => ['Dati offline aggiornati.', 'Offline data updated.', 'Offline-Daten aktualisiert.', 'Données hors ligne mises à jour.'],
            'WMSSCAN.UI.term.snapshotFailed' => ['Impossibile scaricare i dati offline.', 'The offline data could not be downloaded.', 'Die Offline-Daten konnten nicht geladen werden.', 'Les données hors ligne n’ont pas pu être téléchargées.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function settings(): array
    {
        return [
            'WMSSCAN.UI.set.location' => ['Magazzino di lavoro', 'Working warehouse', 'Arbeitslager', 'Entrepôt de travail'],
            'WMSSCAN.UI.set.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'WMSSCAN.UI.set.selectWarehouse' => ['Seleziona il magazzino', 'Select the warehouse', 'Lager auswählen', 'Sélectionnez l’entrepôt'],
            'WMSSCAN.UI.set.device' => ['Dispositivo', 'Device', 'Gerät', 'Appareil'],
            'WMSSCAN.UI.set.deviceUid' => ['ID del dispositivo', 'Device ID', 'Geräte-ID', 'ID de l’appareil'],
            'WMSSCAN.UI.set.deviceName' => ['Nome del dispositivo', 'Device name', 'Gerätename', 'Nom de l’appareil'],
            'WMSSCAN.UI.set.driver' => ['Tipo di lettore', 'Reader type', 'Lesertyp', 'Type de lecteur'],
            'WMSSCAN.UI.set.registry' => ['Registro dispositivi', 'Device registry', 'Geräteregister', 'Registre des appareils'],
            'WMSSCAN.UI.set.register' => ['Registra nel registro', 'Register in the registry', 'Im Register anmelden', 'Enregistrer dans le registre'],
            'WMSSCAN.UI.set.regenerate' => ['Genera un nuovo ID', 'Generate a new ID', 'Neue ID erzeugen', 'Générer un nouvel ID'],
            'WMSSCAN.UI.set.wedge' => ['Scanner come tastiera', 'Keyboard wedge scanner', 'Scanner als Tastatur', 'Scanner en émulation clavier'],
            'WMSSCAN.UI.set.wedgeHelp' => ['Lo scanner scrive i caratteri molto in fretta e li chiude con un tasto finale: così il terminale li distingue dalla digitazione di una persona.', 'The scanner types the characters very fast and ends them with a closing key: that is how the terminal tells them from a person typing.', 'Der Scanner tippt die Zeichen sehr schnell und schliesst sie mit einer Endtaste ab: So unterscheidet das Terminal sie vom Tippen einer Person.', 'Le scanner saisit les caractères très vite et les termine par une touche finale : le terminal les distingue ainsi de la frappe d’une personne.'],
            'WMSSCAN.UI.set.prefix' => ['Prefisso', 'Prefix', 'Präfix', 'Préfixe'],
            'WMSSCAN.UI.set.suffix' => ['Suffisso (tasto finale)', 'Suffix (closing key)', 'Suffix (Endtaste)', 'Suffixe (touche finale)'],
            'WMSSCAN.UI.set.interChar' => ['Pausa massima tra i tasti (ms)', 'Longest gap between keys (ms)', 'Längste Pause zwischen Tasten (ms)', 'Pause maximale entre les touches (ms)'],
            'WMSSCAN.UI.set.minLength' => ['Lunghezza minima del codice', 'Shortest code length', 'Minimale Codelänge', 'Longueur minimale du code'],
            'WMSSCAN.UI.set.resetWedge' => ['Ripristina i valori predefiniti', 'Restore the defaults', 'Standardwerte wiederherstellen', 'Rétablir les valeurs par défaut'],
            'WMSSCAN.UI.set.useProfile' => ['Usa le impostazioni del profilo', 'Use the profile settings', 'Profil-Einstellungen verwenden', 'Utiliser les paramètres du profil'],
            'WMSSCAN.UI.set.feedback' => ['Suono e vibrazione', 'Sound and vibration', 'Ton und Vibration', 'Son et vibration'],
            'WMSSCAN.UI.set.mute' => ['Disattiva suoni e vibrazione', 'Mute sound and vibration', 'Ton und Vibration ausschalten', 'Couper le son et la vibration'],
            'WMSSCAN.UI.set.noAudio' => ['Il browser non supporta l’audio.', 'The browser does not support audio.', 'Der Browser unterstützt keinen Ton.', 'Le navigateur ne prend pas en charge le son.'],
            'WMSSCAN.UI.set.noVibration' => ['Il dispositivo non supporta la vibrazione.', 'The device does not support vibration.', 'Das Gerät unterstützt keine Vibration.', 'L’appareil ne prend pas en charge la vibration.'],
            'WMSSCAN.UI.set.queue' => ['Coda offline', 'Offline queue', 'Offline-Warteschlange', 'File hors ligne'],
            'WMSSCAN.UI.set.queued' => ['Eventi in coda', 'Queued events', 'Eingereihte Ereignisse', 'Événements en file'],
            'WMSSCAN.UI.set.conflicts' => ['Conflitti', 'Conflicts', 'Konflikte', 'Conflits'],
            'WMSSCAN.UI.set.lastSync' => ['Ultima sincronizzazione', 'Last synchronisation', 'Letzte Synchronisierung', 'Dernière synchronisation'],
            'WMSSCAN.UI.set.lastSyncResult' => ['{processed} elaborati, {duplicates} doppi, {conflicts} in conflitto', '{processed} processed, {duplicates} duplicates, {conflicts} in conflict', '{processed} verarbeitet, {duplicates} doppelt, {conflicts} im Konflikt', '{processed} traités, {duplicates} doublons, {conflicts} en conflit'],
            'WMSSCAN.UI.set.snapshot' => ['Dati offline aggiornati al', 'Offline data updated at', 'Offline-Daten aktualisiert am', 'Données hors ligne mises à jour le'],
            'WMSSCAN.UI.set.pull' => ['Scarica i dati offline', 'Download the offline data', 'Offline-Daten laden', 'Télécharger les données hors ligne'],
            'WMSSCAN.UI.set.ackConflicts' => ['Azzera i conflitti', 'Clear the conflicts', 'Konflikte zurücksetzen', 'Effacer les conflits'],
            'WMSSCAN.UI.set.rejected' => ['Eventi rifiutati dal server', 'Events refused by the server', 'Vom Server abgelehnte Ereignisse', 'Événements refusés par le serveur'],
            'WMSSCAN.UI.set.discard' => ['Scarta', 'Discard', 'Verwerfen', 'Rejeter'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function inspector(): array
    {
        return [
            'WMSSCAN.UI.insp.prompt' => ['Scansiona un codice a barre, QR o tag RFID per vederne il contenuto.', 'Scan a barcode, QR code or RFID tag to see what it holds.', 'Scannen Sie einen Barcode, QR-Code oder RFID-Tag, um den Inhalt zu sehen.', 'Scannez un code-barres, un QR code ou un tag RFID pour voir son contenu.'],
            'WMSSCAN.UI.insp.decoded' => ['Codice letto', 'Code read', 'Gelesener Code', 'Code lu'],
            'WMSSCAN.UI.insp.resolved' => ['Cosa corrisponde in magazzino', 'What it matches in the warehouse', 'Entspricht im Lager', 'Correspondance dans l’entrepôt'],
            'WMSSCAN.UI.insp.recent' => ['Ultime letture', 'Recent scans', 'Letzte Scans', 'Derniers scans'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function receiving(): array
    {
        return [
            'WMSSCAN.UI.recv.step_document' => ['Documento', 'Document', 'Dokument', 'Document'],
            'WMSSCAN.UI.recv.step_location' => ['Ubicazione', 'Location', 'Lagerplatz', 'Emplacement'],
            'WMSSCAN.UI.recv.step_item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'WMSSCAN.UI.recv.scanDocument' => ['Scansiona il numero dell’ordine d’acquisto.', 'Scan the purchase order number.', 'Scannen Sie die Bestellnummer.', 'Scannez le numéro de commande d’achat.'],
            'WMSSCAN.UI.recv.scanLocation' => ['Scansiona l’ubicazione di ricevimento.', 'Scan the receiving location.', 'Scannen Sie den Wareneingangsplatz.', 'Scannez l’emplacement de réception.'],
            'WMSSCAN.UI.recv.scanItem' => ['Scansiona l’articolo.', 'Scan the item.', 'Scannen Sie den Artikel.', 'Scannez l’article.'],
            'WMSSCAN.UI.recv.withoutOrder' => ['Ricevi senza ordine', 'Receive without an order', 'Ohne Bestellung empfangen', 'Réceptionner sans commande'],
            'WMSSCAN.UI.recv.order' => ['Ordine d’acquisto', 'Purchase order', 'Bestellung', 'Commande d’achat'],
            'WMSSCAN.UI.recv.location' => ['Ubicazione', 'Location', 'Lagerplatz', 'Emplacement'],
            'WMSSCAN.UI.recv.sku' => ['SKU', 'SKU', 'SKU', 'SKU'],
            'WMSSCAN.UI.recv.ordered' => ['Ordinato', 'Ordered', 'Bestellt', 'Commandé'],
            'WMSSCAN.UI.recv.received' => ['Ricevuto', 'Received', 'Geliefert', 'Reçu'],
            'WMSSCAN.UI.recv.remaining' => ['Residuo', 'Remaining', 'Offen', 'Reste'],
            'WMSSCAN.UI.recv.itemTitle' => ['Articolo da ricevere', 'Item to receive', 'Zu empfangender Artikel', 'Article à réceptionner'],
            'WMSSCAN.UI.recv.scanned' => ['Letto', 'Scanned', 'Gelesen', 'Lu'],
            'WMSSCAN.UI.recv.lotNumber' => ['Numero di lotto', 'Lot number', 'Chargennummer', 'Numéro de lot'],
            'WMSSCAN.UI.recv.expiry' => ['Scadenza', 'Expiry date', 'Ablaufdatum', 'Date de péremption'],
            'WMSSCAN.UI.recv.serial' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'WMSSCAN.UI.recv.deliveryNote' => ['Bolla del fornitore', 'Supplier delivery note', 'Lieferschein des Lieferanten', 'Bon de livraison du fournisseur'],
            'WMSSCAN.UI.recv.allowOver' => ['Consenti ricevimento in eccesso', 'Allow over-receipt', 'Überlieferung zulassen', 'Autoriser la sur-réception'],
            'WMSSCAN.UI.recv.createLoadUnit' => ['Crea unità di carico (LPN)', 'Create a load unit (LPN)', 'Ladeeinheit (LPN) anlegen', 'Créer une unité de charge (LPN)'],
            'WMSSCAN.UI.recv.container' => ['Tipo di contenitore', 'Container type', 'Behältertyp', 'Type de contenant'],
            'WMSSCAN.UI.recv.check' => ['Verifica', 'Check', 'Prüfen', 'Vérifier'],
            'WMSSCAN.UI.recv.confirm' => ['Conferma ricevimento', 'Confirm receipt', 'Wareneingang bestätigen', 'Confirmer la réception'],
            'WMSSCAN.UI.recv.log' => ['Ricevuto in questa sessione', 'Received in this session', 'In dieser Sitzung empfangen', 'Réceptionné dans cette session'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function putaway(): array
    {
        return [
            'WMSSCAN.UI.put.sourceKind' => ['Tipo di origine', 'Kind of source', 'Art der Quelle', 'Type de source'],
            'WMSSCAN.UI.put.kindLoadUnit' => ['Unità di carico', 'Load unit', 'Ladeeinheit', 'Unité de charge'],
            'WMSSCAN.UI.put.kindItem' => ['Articolo con ubicazione', 'Item with its bin', 'Artikel mit Lagerplatz', 'Article avec son emplacement'],
            'WMSSCAN.UI.put.prompt_bin' => ['Scansiona l’ubicazione di origine.', 'Scan the source bin.', 'Scannen Sie den Quellplatz.', 'Scannez l’emplacement source.'],
            'WMSSCAN.UI.put.prompt_source' => ['Scansiona l’unità di carico (SSCC o LPN) o l’articolo.', 'Scan the load unit (SSCC or LPN) or the item.', 'Scannen Sie die Ladeeinheit (SSCC oder LPN) oder den Artikel.', 'Scannez l’unité de charge (SSCC ou LPN) ou l’article.'],
            'WMSSCAN.UI.put.prompt_destination' => ['Scansiona l’ubicazione di destinazione o scegli un suggerimento.', 'Scan the destination bin or pick a suggestion.', 'Scannen Sie den Zielplatz oder wählen Sie einen Vorschlag.', 'Scannez l’emplacement de destination ou choisissez une suggestion.'],
            'WMSSCAN.UI.put.sourceBin' => ['Ubicazione di origine', 'Source bin', 'Quellplatz', 'Emplacement source'],
            'WMSSCAN.UI.put.changeBin' => ['Cambia ubicazione di origine', 'Change the source bin', 'Quellplatz ändern', 'Changer l’emplacement source'],
            'WMSSCAN.UI.put.sourceTitle' => ['Origine', 'Source', 'Quelle', 'Source'],
            'WMSSCAN.UI.put.suggested' => ['Ubicazioni suggerite', 'Suggested bins', 'Vorgeschlagene Lagerplätze', 'Emplacements suggérés'],
            'WMSSCAN.UI.put.zone' => ['Zona', 'Zone', 'Zone', 'Zone'],
            'WMSSCAN.UI.put.score' => ['Punteggio', 'Score', 'Punktzahl', 'Score'],
            'WMSSCAN.UI.put.choose' => ['Scegli', 'Choose', 'Wählen', 'Choisir'],
            'WMSSCAN.UI.put.override' => ['Consenti una destinazione diversa dai suggerimenti', 'Allow a destination other than the suggestions', 'Ziel abweichend von den Vorschlägen zulassen', 'Autoriser une destination différente des suggestions'],
            'WMSSCAN.UI.put.confirm' => ['Conferma spostamento', 'Confirm the move', 'Umlagerung bestätigen', 'Confirmer le déplacement'],
            'WMSSCAN.UI.put.needsOnline' => ['Per leggere l’origine serve la connessione: il sistema deve proporre le ubicazioni.', 'A connection is needed to read the source: the system has to suggest the bins.', 'Zum Lesen der Quelle ist eine Verbindung nötig: Das System muss die Lagerplätze vorschlagen.', 'Une connexion est nécessaire pour lire la source : le système doit proposer les emplacements.'],
            'WMSSCAN.UI.put.log' => ['Spostamenti eseguiti', 'Moves done', 'Ausgeführte Umlagerungen', 'Déplacements effectués'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function picking(): array
    {
        return [
            'WMSSCAN.UI.pick.chooseLine' => ['Scegli una riga di prelievo oppure scansiona la sua ubicazione.', 'Choose a pick line or scan its bin.', 'Wählen Sie eine Entnahmezeile oder scannen Sie deren Lagerplatz.', 'Choisissez une ligne de prélèvement ou scannez son emplacement.'],
            'WMSSCAN.UI.pick.lineId' => ['ID riga di prelievo', 'Pick line ID', 'ID der Entnahmezeile', 'ID de la ligne de prélèvement'],
            'WMSSCAN.UI.pick.useLine' => ['Usa questa riga', 'Use this line', 'Diese Zeile verwenden', 'Utiliser cette ligne'],
            'WMSSCAN.UI.pick.refresh' => ['Aggiorna i dati', 'Refresh the data', 'Daten aktualisieren', 'Actualiser les données'],
            'WMSSCAN.UI.pick.noLines' => ['Nessuna riga di prelievo aperta: aggiorna i dati.', 'No open pick line: refresh the data.', 'Keine offene Entnahmezeile: Daten aktualisieren.', 'Aucune ligne de prélèvement ouverte : actualisez les données.'],
            'WMSSCAN.UI.pick.list' => ['Lista', 'List', 'Liste', 'Liste'],
            'WMSSCAN.UI.pick.sequence' => ['Sequenza', 'Sequence', 'Reihenfolge', 'Séquence'],
            'WMSSCAN.UI.pick.toPick' => ['Da prelevare', 'To pick', 'Zu entnehmen', 'À prélever'],
            'WMSSCAN.UI.pick.scanned' => ['Letto', 'Scanned', 'Gelesen', 'Lu'],
            'WMSSCAN.UI.pick.start' => ['Inizia', 'Start', 'Starten', 'Démarrer'],
            'WMSSCAN.UI.pick.scanBin' => ['Scansiona l’ubicazione.', 'Scan the bin.', 'Scannen Sie den Lagerplatz.', 'Scannez l’emplacement.'],
            'WMSSCAN.UI.pick.scanItem' => ['Scansiona l’articolo.', 'Scan the item.', 'Scannen Sie den Artikel.', 'Scannez l’article.'],
            'WMSSCAN.UI.pick.perScan' => ['Quantità per lettura', 'Quantity per scan', 'Menge pro Scan', 'Quantité par scan'],
            'WMSSCAN.UI.pick.backToList' => ['Torna all’elenco', 'Back to the list', 'Zurück zur Liste', 'Retour à la liste'],
            'WMSSCAN.UI.pick.short' => ['Prelievo parziale', 'Short pick', 'Teilentnahme', 'Prélèvement partiel'],
            'WMSSCAN.UI.pick.confirm' => ['Conferma prelievo', 'Confirm the pick', 'Entnahme bestätigen', 'Confirmer le prélèvement'],
            'WMSSCAN.UI.pick.shortTitle' => ['Prelievo parziale', 'Short pick', 'Teilentnahme', 'Prélèvement partiel'],
            'WMSSCAN.UI.pick.shortConfirm' => ['Conferma prelievo parziale', 'Confirm the short pick', 'Teilentnahme bestätigen', 'Confirmer le prélèvement partiel'],
            'WMSSCAN.UI.pick.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'WMSSCAN.UI.pick.shortQuantity' => ['Quantità prelevata', 'Quantity picked', 'Entnommene Menge', 'Quantité prélevée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function packing(): array
    {
        return [
            'WMSSCAN.UI.pack.existing' => ['Collo esistente', 'Existing parcel', 'Bestehendes Packstück', 'Colis existant'],
            'WMSSCAN.UI.pack.openNew' => ['Apri un nuovo collo', 'Open a new parcel', 'Neues Packstück öffnen', 'Ouvrir un nouveau colis'],
            'WMSSCAN.UI.pack.scanContainer' => ['Scansiona l’SSCC o l’LPN del collo.', 'Scan the SSCC or LPN of the parcel.', 'Scannen Sie die SSCC oder LPN des Packstücks.', 'Scannez le SSCC ou le LPN du colis.'],
            'WMSSCAN.UI.pack.scanBin' => ['Scansiona l’ubicazione dove preparare il collo.', 'Scan the bin where the parcel is prepared.', 'Scannen Sie den Lagerplatz, an dem das Packstück vorbereitet wird.', 'Scannez l’emplacement où le colis est préparé.'],
            'WMSSCAN.UI.pack.bin' => ['Ubicazione di imballaggio', 'Packing bin', 'Packplatz', 'Emplacement d’emballage'],
            'WMSSCAN.UI.pack.open' => ['Apri collo', 'Open the parcel', 'Packstück öffnen', 'Ouvrir le colis'],
            'WMSSCAN.UI.pack.needsOnline' => ['Per aprire o leggere un collo serve la connessione.', 'A connection is needed to open or read a parcel.', 'Zum Öffnen oder Lesen eines Packstücks ist eine Verbindung nötig.', 'Une connexion est nécessaire pour ouvrir ou lire un colis.'],
            'WMSSCAN.UI.pack.expectedWeight' => ['Peso lordo atteso', 'Expected gross weight', 'Erwartetes Bruttogewicht', 'Poids brut attendu'],
            'WMSSCAN.UI.pack.scanItem' => ['Scansiona l’articolo da imballare.', 'Scan the item to pack.', 'Scannen Sie den zu verpackenden Artikel.', 'Scannez l’article à emballer.'],
            'WMSSCAN.UI.pack.add' => ['Aggiungi al collo', 'Add to the parcel', 'Zum Packstück hinzufügen', 'Ajouter au colis'],
            'WMSSCAN.UI.pack.toWeight' => ['Pesa e sigilla', 'Weigh and seal', 'Wiegen und versiegeln', 'Peser et sceller'],
            'WMSSCAN.UI.pack.weigh' => ['Pesa il collo e inserisci il peso lordo.', 'Weigh the parcel and enter the gross weight.', 'Wiegen Sie das Packstück und geben Sie das Bruttogewicht ein.', 'Pesez le colis et saisissez le poids brut.'],
            'WMSSCAN.UI.pack.grossWeight' => ['Peso lordo (kg)', 'Gross weight (kg)', 'Bruttogewicht (kg)', 'Poids brut (kg)'],
            'WMSSCAN.UI.pack.sealNumber' => ['Numero sigillo (facoltativo)', 'Seal number (optional)', 'Siegelnummer (optional)', 'Numéro de scellé (facultatif)'],
            'WMSSCAN.UI.pack.backToItems' => ['Torna agli articoli', 'Back to the items', 'Zurück zu den Artikeln', 'Retour aux articles'],
            'WMSSCAN.UI.pack.checkWeight' => ['Controlla il peso', 'Check the weight', 'Gewicht prüfen', 'Contrôler le poids'],
            'WMSSCAN.UI.pack.seal' => ['Sigilla il collo', 'Seal the parcel', 'Packstück versiegeln', 'Sceller le colis'],
            'WMSSCAN.UI.pack.sealed' => ['Collo sigillato e pronto per la spedizione.', 'Parcel sealed and ready for dispatch.', 'Packstück versiegelt und versandbereit.', 'Colis scellé et prêt pour l’expédition.'],
            'WMSSCAN.UI.pack.next' => ['Nuovo collo', 'New parcel', 'Neues Packstück', 'Nouveau colis'],
            'WMSSCAN.UI.pack.log' => ['Articoli imballati', 'Items packed', 'Verpackte Artikel', 'Articles emballés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function count(): array
    {
        return [
            'WMSSCAN.UI.count.session' => ['Sessione di inventario', 'Count session', 'Inventursitzung', 'Session d’inventaire'],
            'WMSSCAN.UI.count.selectSession' => ['Seleziona una sessione di inventario', 'Select a count session', 'Inventursitzung auswählen', 'Sélectionnez une session d’inventaire'],
            'WMSSCAN.UI.count.noSessions' => ['Nessuna sessione di inventario aperta: aggiorna i dati.', 'No open count session: refresh the data.', 'Keine offene Inventursitzung: Daten aktualisieren.', 'Aucune session d’inventaire ouverte : actualisez les données.'],
            'WMSSCAN.UI.count.counter' => ['Unità contate', 'Units counted', 'Gezählte Einheiten', 'Unités comptées'],
            'WMSSCAN.UI.count.pending' => ['(+{count} in attesa)', '(+{count} waiting)', '(+{count} wartend)', '(+{count} en attente)'],
            'WMSSCAN.UI.count.currentBin' => ['Ubicazione corrente', 'Current bin', 'Aktueller Lagerplatz', 'Emplacement actuel'],
            'WMSSCAN.UI.count.duplicates' => ['Letture doppie ignorate', 'Repeated reads ignored', 'Doppelte Lesungen ignoriert', 'Lectures en double ignorées'],
            'WMSSCAN.UI.count.mode' => ['Modalità', 'Mode', 'Modus', 'Mode'],
            'WMSSCAN.UI.count.prompt' => ['Scansiona un’ubicazione, poi gli articoli: ogni lettura aumenta il conteggio.', 'Scan a bin, then the items: every scan adds to the count.', 'Scannen Sie einen Lagerplatz, dann die Artikel: Jeder Scan erhöht die Zählung.', 'Scannez un emplacement, puis les articles : chaque scan augmente le comptage.'],
            'WMSSCAN.UI.count.pasteTags' => ['Incolla tag RFID', 'Paste RFID tags', 'RFID-Tags einfügen', 'Coller des tags RFID'],
            'WMSSCAN.UI.count.sendNow' => ['Invia ora', 'Send now', 'Jetzt senden', 'Envoyer maintenant'],
            'WMSSCAN.UI.count.override' => ['Correzione manuale della quantità', 'Manual quantity override', 'Manuelle Mengenkorrektur', 'Correction manuelle de la quantité'],
            'WMSSCAN.UI.count.overrideFor' => ['Ultimo codice letto:', 'Last code read:', 'Zuletzt gelesener Code:', 'Dernier code lu :'],
            'WMSSCAN.UI.count.setQuantity' => ['Imposta quantità', 'Set the quantity', 'Menge setzen', 'Définir la quantité'],
            'WMSSCAN.UI.count.feed' => ['Letture recenti', 'Recent scans', 'Letzte Scans', 'Derniers scans'],
            'WMSSCAN.UI.count.feedEmpty' => ['Scansiona le ubicazioni e gli articoli (o i tag RFID) per iniziare.', 'Scan bins and items (or RFID tags) to start.', 'Scannen Sie Lagerplätze und Artikel (oder RFID-Tags), um zu beginnen.', 'Scannez des emplacements et des articles (ou des tags RFID) pour commencer.'],
            'WMSSCAN.UI.count.lines' => ['Righe contate', 'Counted lines', 'Gezählte Zeilen', 'Lignes comptées'],
            'WMSSCAN.UI.count.counted' => ['Contato', 'Counted', 'Gezählt', 'Compté'],
            'WMSSCAN.UI.count.system' => ['A sistema', 'In the system', 'Im System', 'Dans le système'],
            'WMSSCAN.UI.count.variance' => ['Differenza', 'Variance', 'Differenz', 'Écart'],
            'WMSSCAN.UI.count.summary' => ['Riepilogo differenze', 'Variance summary', 'Differenzübersicht', 'Récapitulatif des écarts'],
            'WMSSCAN.UI.count.linesTotal' => ['Righe totali', 'Total lines', 'Zeilen insgesamt', 'Lignes au total'],
            'WMSSCAN.UI.count.linesCounted' => ['Righe contate', 'Lines counted', 'Gezählte Zeilen', 'Lignes comptées'],
            'WMSSCAN.UI.count.linesVariance' => ['Righe con differenza', 'Lines with a variance', 'Zeilen mit Differenz', 'Lignes avec écart'],
            'WMSSCAN.UI.count.varianceValue' => ['Valore delle differenze', 'Value of the variances', 'Wert der Differenzen', 'Valeur des écarts'],
            'WMSSCAN.UI.count.recount' => ['Righe da ricontare', 'Lines to recount', 'Neu zu zählende Zeilen', 'Lignes à recompter'],
            'WMSSCAN.UI.count.reconcile' => ['Approva e registra', 'Approve and post', 'Genehmigen und buchen', 'Approuver et enregistrer'],
            'WMSSCAN.UI.count.confirmReconcile' => ['Approvare il conteggio e registrare le differenze come rettifica di magazzino?', 'Approve the count and post the differences as a stock adjustment?', 'Die Zählung genehmigen und die Differenzen als Bestandskorrektur buchen?', 'Approuver le comptage et enregistrer les écarts comme ajustement de stock ?'],
            'WMSSCAN.UI.count.reconciled' => ['Conteggio approvato: le differenze sono state registrate.', 'Count approved: the differences were posted.', 'Zählung genehmigt: Die Differenzen wurden gebucht.', 'Comptage approuvé : les écarts ont été enregistrés.'],
            'WMSSCAN.UI.count.reconcileFailed' => ['Impossibile approvare il conteggio.', 'The count could not be approved.', 'Die Zählung konnte nicht genehmigt werden.', 'Le comptage n’a pas pu être approuvé.'],
            'WMSSCAN.UI.count.pasteTitle' => ['Incolla un elenco di tag RFID (EPC)', 'Paste a list of RFID tags (EPC)', 'Liste von RFID-Tags (EPC) einfügen', 'Coller une liste de tags RFID (EPC)'],
            'WMSSCAN.UI.count.pasteLabel' => ['Tag RFID (esadecimali o urn:epc), uno per riga', 'RFID tags (hexadecimal or urn:epc), one per line', 'RFID-Tags (hexadezimal oder urn:epc), einer pro Zeile', 'Tags RFID (hexadécimaux ou urn:epc), un par ligne'],
            'WMSSCAN.UI.count.pasteSummary' => ['{tags} tag validi, {duplicates} doppi ignorati, {invalid} non validi.', '{tags} valid tags, {duplicates} duplicates ignored, {invalid} invalid.', '{tags} gültige Tags, {duplicates} Doppelte ignoriert, {invalid} ungültig.', '{tags} tags valides, {duplicates} doublons ignorés, {invalid} invalides.'],
            'WMSSCAN.UI.count.pasteSend' => ['Invia i tag', 'Send the tags', 'Tags senden', 'Envoyer les tags'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function console(): array
    {
        return [
            'WMSSCAN.UI.con.title' => ['Console di scansione', 'Scanning console', 'Scan-Konsole', 'Console de scan'],
            'WMSSCAN.UI.con.subtitle' => ['Attività dei terminali, dispositivi e profili, analisi dei codici GS1 e conflitti di sincronizzazione.', 'Terminal activity, devices and profiles, GS1 code analysis and synchronisation conflicts.', 'Terminal-Aktivität, Geräte und Profile, GS1-Code-Analyse und Synchronisierungskonflikte.', 'Activité des terminaux, appareils et profils, analyse des codes GS1 et conflits de synchronisation.'],
            'WMSSCAN.UI.con.tabActivity' => ['Attività in tempo reale', 'Live activity', 'Live-Aktivität', 'Activité en direct'],
            'WMSSCAN.UI.con.tabDevices' => ['Dispositivi e profili', 'Devices and profiles', 'Geräte und Profile', 'Appareils et profils'],
            'WMSSCAN.UI.con.tabPlayground' => ['Analizzatore GS1', 'GS1 parser', 'GS1-Analyse', 'Analyseur GS1'],
            'WMSSCAN.UI.con.tabConflicts' => ['Conflitti di sincronizzazione ({count})', 'Sync conflicts ({count})', 'Synchronisierungskonflikte ({count})', 'Conflits de synchronisation ({count})'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function activity(): array
    {
        return [
            'WMSSCAN.UI.act.scans' => ['Scansioni (24 ore)', 'Scans (24 hours)', 'Scans (24 Stunden)', 'Scans (24 heures)'],
            'WMSSCAN.UI.act.success' => ['Riuscite', 'Successful', 'Erfolgreich', 'Réussis'],
            'WMSSCAN.UI.act.warnings' => ['Avvisi', 'Warnings', 'Warnungen', 'Avertissements'],
            'WMSSCAN.UI.act.errors' => ['Errori', 'Errors', 'Fehler', 'Erreurs'],
            'WMSSCAN.UI.act.errorRate' => ['Tasso di errore', 'Error rate', 'Fehlerquote', 'Taux d’erreur'],
            'WMSSCAN.UI.act.latency' => ['Latenza media', 'Average latency', 'Durchschnittliche Latenz', 'Latence moyenne'],
            'WMSSCAN.UI.act.devicesOnline' => ['Dispositivi online', 'Devices online', 'Geräte online', 'Appareils en ligne'],
            'WMSSCAN.UI.act.openConflicts' => ['Conflitti aperti', 'Open conflicts', 'Offene Konflikte', 'Conflits ouverts'],
            'WMSSCAN.UI.act.window' => ['Ultime {hours} ore. Scansioni per flusso:', 'Last {hours} hours. Scans by flow:', 'Letzte {hours} Stunden. Scans pro Ablauf:', 'Dernières {hours} heures. Scans par flux :'],
            'WMSSCAN.UI.act.device' => ['Dispositivo', 'Device', 'Gerät', 'Appareil'],
            'WMSSCAN.UI.act.workflow' => ['Flusso', 'Flow', 'Ablauf', 'Flux'],
            'WMSSCAN.UI.act.signal' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'WMSSCAN.UI.act.dateRange' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'WMSSCAN.UI.act.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'WMSSCAN.UI.act.searchHint' => ['Codice o messaggio', 'Code or message', 'Code oder Meldung', 'Code ou message'],
            'WMSSCAN.UI.act.autoRefresh' => ['Aggiornamento automatico', 'Auto-refresh', 'Automatisch aktualisieren', 'Actualisation automatique'],
            'WMSSCAN.UI.act.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'WMSSCAN.UI.act.time' => ['Data e ora', 'Date and time', 'Datum und Zeit', 'Date et heure'],
            'WMSSCAN.UI.act.code' => ['Codice letto', 'Scanned code', 'Gelesener Code', 'Code lu'],
            'WMSSCAN.UI.act.resolved' => ['Riconosciuto come', 'Recognised as', 'Erkannt als', 'Reconnu comme'],
            'WMSSCAN.UI.act.message' => ['Messaggio', 'Message', 'Meldung', 'Message'],
            'WMSSCAN.UI.act.latencyShort' => ['Latenza (ms)', 'Latency (ms)', 'Latenz (ms)', 'Latence (ms)'],
            'WMSSCAN.UI.act.empty' => ['Nessuna scansione con questi filtri.', 'No scans match these filters.', 'Keine Scans mit diesen Filtern.', 'Aucun scan pour ces filtres.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function devices(): array
    {
        return [
            'WMSSCAN.UI.dev.devices' => ['Dispositivi', 'Devices', 'Geräte', 'Appareils'],
            'WMSSCAN.UI.dev.register' => ['Registra dispositivo', 'Register a device', 'Gerät registrieren', 'Enregistrer un appareil'],
            'WMSSCAN.UI.dev.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'WMSSCAN.UI.dev.driver' => ['Tipo di lettore', 'Reader type', 'Lesertyp', 'Type de lecteur'],
            'WMSSCAN.UI.dev.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'WMSSCAN.UI.dev.link' => ['Collegamento', 'Connection', 'Verbindung', 'Connexion'],
            'WMSSCAN.UI.dev.battery' => ['Batteria', 'Battery', 'Akku', 'Batterie'],
            'WMSSCAN.UI.dev.charging' => ['in carica', 'charging', 'lädt', 'en charge'],
            'WMSSCAN.UI.dev.heartbeat' => ['Ultimo segnale', 'Last heartbeat', 'Letztes Lebenszeichen', 'Dernier signal'],
            'WMSSCAN.UI.dev.never' => ['Mai', 'Never', 'Nie', 'Jamais'],
            'WMSSCAN.UI.dev.age_seconds' => ['{value} s fa', '{value} s ago', 'vor {value} s', 'il y a {value} s'],
            'WMSSCAN.UI.dev.age_minutes' => ['{value} min fa', '{value} min ago', 'vor {value} Min.', 'il y a {value} min'],
            'WMSSCAN.UI.dev.age_hours' => ['{value} h fa', '{value} h ago', 'vor {value} Std.', 'il y a {value} h'],
            'WMSSCAN.UI.dev.age_days' => ['{value} giorni fa', '{value} days ago', 'vor {value} Tagen', 'il y a {value} jours'],
            'WMSSCAN.UI.dev.profile' => ['Profilo', 'Profile', 'Profil', 'Profil'],
            'WMSSCAN.UI.dev.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'WMSSCAN.UI.dev.provisioning' => ['Configurazione', 'Provisioning', 'Provisionierung', 'Provisionnement'],
            'WMSSCAN.UI.dev.retire' => ['Dismetti', 'Retire', 'Ausmustern', 'Retirer'],
            'WMSSCAN.UI.dev.confirmRetire' => ['Dismettere il dispositivo?', 'Retire this device?', 'Dieses Gerät ausmustern?', 'Retirer cet appareil ?'],
            'WMSSCAN.UI.dev.confirmDelete' => ['Eliminare il dispositivo? Lo storico delle scansioni resta.', 'Delete this device? Its scan history stays.', 'Dieses Gerät löschen? Der Scan-Verlauf bleibt erhalten.', 'Supprimer cet appareil ? L’historique des scans est conservé.'],
            'WMSSCAN.UI.dev.empty' => ['Nessun dispositivo registrato.', 'No device registered.', 'Kein Gerät registriert.', 'Aucun appareil enregistré.'],
            'WMSSCAN.UI.dev.formTitle' => ['Dispositivo di scansione', 'Scanning device', 'Scan-Gerät', 'Appareil de scan'],
            'WMSSCAN.UI.dev.uid' => ['ID univoco del dispositivo', 'Unique device ID', 'Eindeutige Geräte-ID', 'ID unique de l’appareil'],
            'WMSSCAN.UI.dev.model' => ['Modello', 'Model', 'Modell', 'Modèle'],
            'WMSSCAN.UI.dev.os' => ['Sistema operativo', 'Operating system', 'Betriebssystem', 'Système d’exploitation'],
            'WMSSCAN.UI.dev.app' => ['Versione dell’app', 'App version', 'App-Version', 'Version de l’application'],
            'WMSSCAN.UI.dev.saved' => ['Dispositivo salvato.', 'Device saved.', 'Gerät gespeichert.', 'Appareil enregistré.'],
            'WMSSCAN.UI.dev.retired' => ['Dispositivo dismesso.', 'Device retired.', 'Gerät ausgemustert.', 'Appareil retiré.'],
            'WMSSCAN.UI.dev.deleted' => ['Dispositivo eliminato.', 'Device deleted.', 'Gerät gelöscht.', 'Appareil supprimé.'],
            'WMSSCAN.UI.dev.provisioningTitle' => ['Configurazione del dispositivo', 'Device provisioning', 'Gerätekonfiguration', 'Configuration de l’appareil'],
            'WMSSCAN.UI.dev.format' => ['Formato', 'Format', 'Format', 'Format'],
            'WMSSCAN.UI.dev.file' => ['Nome del file', 'File name', 'Dateiname', 'Nom du fichier'],
            'WMSSCAN.UI.dev.checksum' => ['Checksum (SHA-256)', 'Checksum (SHA-256)', 'Prüfsumme (SHA-256)', 'Somme de contrôle (SHA-256)'],
            'WMSSCAN.UI.dev.copy' => ['Copia il JSON', 'Copy the JSON', 'JSON kopieren', 'Copier le JSON'],
            'WMSSCAN.UI.dev.download' => ['Scarica il file', 'Download the file', 'Datei herunterladen', 'Télécharger le fichier'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function profiles(): array
    {
        return [
            'WMSSCAN.UI.prof.profiles' => ['Profili dei lettori', 'Scanner profiles', 'Scanner-Profile', 'Profils de lecteurs'],
            'WMSSCAN.UI.prof.create' => ['Nuovo profilo', 'New profile', 'Neues Profil', 'Nouveau profil'],
            'WMSSCAN.UI.prof.code' => ['Codice', 'Code', 'Code', 'Code'],
            'WMSSCAN.UI.prof.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'WMSSCAN.UI.prof.flags' => ['Stato', 'State', 'Zustand', 'État'],
            'WMSSCAN.UI.prof.devices' => ['Dispositivi', 'Devices', 'Geräte', 'Appareils'],
            'WMSSCAN.UI.prof.empty' => ['Nessun profilo.', 'No profile.', 'Kein Profil.', 'Aucun profil.'],
            'WMSSCAN.UI.prof.confirmDelete' => ['Eliminare il profilo?', 'Delete this profile?', 'Dieses Profil löschen?', 'Supprimer ce profil ?'],
            'WMSSCAN.UI.prof.formTitle' => ['Profilo del lettore', 'Scanner profile', 'Scanner-Profil', 'Profil du lecteur'],
            'WMSSCAN.UI.prof.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'WMSSCAN.UI.prof.isDefault' => ['Predefinito per il tipo di lettore', 'Default for the reader type', 'Standard für den Lesertyp', 'Par défaut pour le type de lecteur'],
            'WMSSCAN.UI.prof.isActive' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'WMSSCAN.UI.prof.driverSettings' => ['Impostazioni del lettore', 'Reader settings', 'Leser-Einstellungen', 'Paramètres du lecteur'],
            'WMSSCAN.UI.prof.useDefaults' => ['Usa i valori predefiniti', 'Use the defaults', 'Standardwerte verwenden', 'Utiliser les valeurs par défaut'],
            'WMSSCAN.UI.prof.noDriverSettings' => ['Questo tipo di lettore non ha impostazioni specifiche.', 'This reader type has no specific settings.', 'Dieser Lesertyp hat keine eigenen Einstellungen.', 'Ce type de lecteur n’a pas de paramètres spécifiques.'],
            'WMSSCAN.UI.prof.field_action' => ['Azione dell’intent', 'Intent action', 'Intent-Aktion', 'Action de l’intent'],
            'WMSSCAN.UI.prof.field_category' => ['Categoria dell’intent', 'Intent category', 'Intent-Kategorie', 'Catégorie de l’intent'],
            'WMSSCAN.UI.prof.field_intent_delivery' => ['Consegna dell’intent (0 = attività, 1 = servizio, 2 = broadcast)', 'Intent delivery (0 = activity, 1 = service, 2 = broadcast)', 'Intent-Zustellung (0 = Activity, 1 = Service, 2 = Broadcast)', 'Livraison de l’intent (0 = activité, 1 = service, 2 = broadcast)'],
            'WMSSCAN.UI.prof.field_scanner_selection' => ['Selezione dello scanner', 'Scanner selection', 'Scanner-Auswahl', 'Sélection du scanner'],
            'WMSSCAN.UI.prof.field_data_extra' => ['Chiave del dato (extra)', 'Data key (extra)', 'Datenschlüssel (Extra)', 'Clé de la donnée (extra)'],
            'WMSSCAN.UI.prof.field_antenna_power_dbm' => ['Potenza dell’antenna (dBm)', 'Antenna power (dBm)', 'Antennenleistung (dBm)', 'Puissance de l’antenne (dBm)'],
            'WMSSCAN.UI.prof.field_session' => ['Sessione UHF', 'UHF session', 'UHF-Session', 'Session UHF'],
            'WMSSCAN.UI.prof.field_rssi_threshold_dbm' => ['Soglia RSSI (dBm)', 'RSSI threshold (dBm)', 'RSSI-Schwelle (dBm)', 'Seuil RSSI (dBm)'],
            'WMSSCAN.UI.prof.field_dedup_window_ms' => ['Finestra anti-duplicati (ms)', 'De-duplication window (ms)', 'Duplikatfenster (ms)', 'Fenêtre anti-doublons (ms)'],
            'WMSSCAN.UI.prof.field_torch' => ['Torcia', 'Torch', 'Taschenlampe', 'Lampe torche'],
            'WMSSCAN.UI.prof.field_scan_interval_ms' => ['Intervallo di lettura (ms)', 'Scan interval (ms)', 'Scan-Intervall (ms)', 'Intervalle de lecture (ms)'],
            'WMSSCAN.UI.prof.symbologies' => ['Simbologie abilitate', 'Enabled symbologies', 'Aktivierte Symbologien', 'Symbologies activées'],
            'WMSSCAN.UI.prof.feedback' => ['Feedback per esito', 'Feedback by outcome', 'Rückmeldung je Ergebnis', 'Retour par résultat'],
            'WMSSCAN.UI.prof.beep' => ['Segnale acustico', 'Sound', 'Signalton', 'Signal sonore'],
            'WMSSCAN.UI.prof.vibrate' => ['Vibrazione (ms, separati da virgola)', 'Vibration (ms, comma separated)', 'Vibration (ms, durch Komma getrennt)', 'Vibration (ms, séparées par une virgule)'],
            'WMSSCAN.UI.prof.led' => ['LED', 'LED', 'LED', 'LED'],
            'WMSSCAN.UI.prof.duration' => ['Durata (ms)', 'Duration (ms)', 'Dauer (ms)', 'Durée (ms)'],
            'WMSSCAN.UI.prof.wedge' => ['Impostazioni keyboard wedge', 'Keyboard wedge settings', 'Keyboard-Wedge-Einstellungen', 'Paramètres keyboard wedge'],
            'WMSSCAN.UI.prof.saved' => ['Profilo salvato.', 'Profile saved.', 'Profil gespeichert.', 'Profil enregistré.'],
            'WMSSCAN.UI.prof.deleted' => ['Profilo eliminato.', 'Profile deleted.', 'Profil gelöscht.', 'Profil supprimé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function playground(): array
    {
        return [
            'WMSSCAN.UI.play.help' => ['Incolla o scansiona un codice GS1-128, DataMatrix, QR o EPC per vedere ogni identificatore applicativo (AI).', 'Paste or scan a GS1-128, DataMatrix, QR or EPC code to see every application identifier (AI).', 'Fügen Sie einen GS1-128-, DataMatrix-, QR- oder EPC-Code ein oder scannen Sie ihn, um jeden Anwendungsidentifikator (AI) zu sehen.', 'Collez ou scannez un code GS1-128, DataMatrix, QR ou EPC pour voir chaque identifiant d’application (AI).'],
            'WMSSCAN.UI.play.input' => ['Codice da analizzare', 'Code to analyse', 'Zu analysierender Code', 'Code à analyser'],
            'WMSSCAN.UI.play.placeholder' => ['(01)09506000134352(17)271231(10)LOT42', '(01)09506000134352(17)271231(10)LOT42', '(01)09506000134352(17)271231(10)LOT42', '(01)09506000134352(17)271231(10)LOT42'],
            'WMSSCAN.UI.play.decode' => ['Analizza', 'Analyse', 'Analysieren', 'Analyser'],
            'WMSSCAN.UI.play.decoded' => ['Contenuto del codice', 'Content of the code', 'Inhalt des Codes', 'Contenu du code'],
            'WMSSCAN.UI.play.resolved' => ['Corrispondenze in magazzino', 'Matches in the warehouse', 'Treffer im Lager', 'Correspondances dans l’entrepôt'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function conflicts(): array
    {
        return [
            'WMSSCAN.UI.conf.open' => ['Conflitti aperti', 'Open conflicts', 'Offene Konflikte', 'Conflits ouverts'],
            'WMSSCAN.UI.conf.device' => ['Dispositivo', 'Device', 'Gerät', 'Appareil'],
            'WMSSCAN.UI.conf.sequence' => ['N. sequenza', 'Sequence no.', 'Folgenr.', 'N° de séquence'],
            'WMSSCAN.UI.conf.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'WMSSCAN.UI.conf.payload' => ['Dati dell’evento', 'Event data', 'Ereignisdaten', 'Données de l’événement'],
            'WMSSCAN.UI.conf.result' => ['Ultima risposta del sistema', 'Last answer of the system', 'Letzte Antwort des Systems', 'Dernière réponse du système'],
            'WMSSCAN.UI.conf.empty' => ['Nessun conflitto aperto.', 'No open conflict.', 'Kein offener Konflikt.', 'Aucun conflit ouvert.'],
            'WMSSCAN.UI.conf.log' => ['Registro di sincronizzazione', 'Synchronisation log', 'Synchronisierungsprotokoll', 'Journal de synchronisation'],
            'WMSSCAN.UI.conf.logEmpty' => ['Nessun evento sincronizzato.', 'No synchronised event.', 'Kein synchronisiertes Ereignis.', 'Aucun événement synchronisé.'],
            'WMSSCAN.UI.conf.processed' => ['Elaborato il', 'Processed at', 'Verarbeitet am', 'Traité le'],
            'WMSSCAN.UI.conf.resolution' => ['Decisione', 'Decision', 'Entscheidung', 'Décision'],
            'WMSSCAN.UI.conf.note' => ['Nota (facoltativa)', 'Note (optional)', 'Notiz (optional)', 'Note (facultative)'],
            'WMSSCAN.UI.conf.hint_retry' => ['L’evento viene rielaborato ora con le regole attuali.', 'The event is processed again now with the current rules.', 'Das Ereignis wird jetzt mit den aktuellen Regeln erneut verarbeitet.', 'L’événement est retraité maintenant avec les règles actuelles.'],
            'WMSSCAN.UI.conf.hint_accept' => ['Segna l’evento come già gestito a mano: non verrà registrato nulla.', 'Marks the event as already handled by hand: nothing will be posted.', 'Markiert das Ereignis als von Hand erledigt: Es wird nichts gebucht.', 'Marque l’événement comme déjà traité à la main : rien ne sera enregistré.'],
            'WMSSCAN.UI.conf.hint_discard' => ['Scarta l’evento: non verrà mai registrato.', 'Discards the event: it will never be posted.', 'Verwirft das Ereignis: Es wird nie gebucht.', 'Rejette l’événement : il ne sera jamais enregistré.'],
            'WMSSCAN.UI.conf.done_retry' => ['L’evento è stato rielaborato.', 'The event was processed again.', 'Das Ereignis wurde erneut verarbeitet.', 'L’événement a été retraité.'],
            'WMSSCAN.UI.conf.done_accept' => ['L’evento è stato segnato come gestito a mano.', 'The event was marked as handled by hand.', 'Das Ereignis wurde als von Hand erledigt markiert.', 'L’événement a été marqué comme traité à la main.'],
            'WMSSCAN.UI.conf.done_discard' => ['L’evento è stato scartato.', 'The event was discarded.', 'Das Ereignis wurde verworfen.', 'L’événement a été rejeté.'],
        ];
    }

    /**
     * What a decoded scan resolved to (item, lot, serial, bin, load unit, stock) and the GS1 element table.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function resolution(): array
    {
        return [
            'WMSSCAN.UI.res.symbology' => ['Simbologia', 'Symbology', 'Symbologie', 'Symbologie'],
            'WMSSCAN.UI.res.kind' => ['Tipo di codice', 'Kind of code', 'Code-Art', 'Type de code'],
            'WMSSCAN.UI.res.normalized' => ['Codice normalizzato', 'Normalised code', 'Normalisierter Code', 'Code normalisé'],
            'WMSSCAN.UI.res.valid' => ['Valido', 'Valid', 'Gültig', 'Valide'],
            'WMSSCAN.UI.res.ai' => ['AI', 'AI', 'AI', 'AI'],
            'WMSSCAN.UI.res.aiLabel' => ['Significato', 'Meaning', 'Bedeutung', 'Signification'],
            'WMSSCAN.UI.res.rawValue' => ['Valore grezzo', 'Raw value', 'Rohwert', 'Valeur brute'],
            'WMSSCAN.UI.res.parsedValue' => ['Valore interpretato', 'Parsed value', 'Interpretierter Wert', 'Valeur interprétée'],
            'WMSSCAN.UI.res.noElements' => ['Nessun identificatore GS1 in questo codice.', 'No GS1 identifier in this code.', 'Kein GS1-Identifikator in diesem Code.', 'Aucun identifiant GS1 dans ce code.'],
            'WMSSCAN.UI.res.sku' => ['SKU', 'SKU', 'SKU', 'SKU'],
            'WMSSCAN.UI.res.name' => ['Descrizione', 'Description', 'Bezeichnung', 'Désignation'],
            'WMSSCAN.UI.res.tracking' => ['Tracciabilità', 'Tracking', 'Rückverfolgung', 'Traçabilité'],
            'WMSSCAN.UI.res.uom' => ['Unità di misura', 'Unit of measure', 'Masseinheit', 'Unité de mesure'],
            'WMSSCAN.UI.res.gtin' => ['GTIN', 'GTIN', 'GTIN', 'GTIN'],
            'WMSSCAN.UI.res.lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'WMSSCAN.UI.res.lotState' => ['Stato del lotto', 'Lot status', 'Chargenstatus', 'Statut du lot'],
            'WMSSCAN.UI.res.expiry' => ['Scadenza', 'Expiry', 'Ablaufdatum', 'Péremption'],
            'WMSSCAN.UI.res.daysLeft' => ['{days} giorni', '{days} days', '{days} Tage', '{days} jours'],
            'WMSSCAN.UI.res.serial' => ['Numero di serie', 'Serial number', 'Seriennummer', 'Numéro de série'],
            'WMSSCAN.UI.res.serialStatus' => ['Stato del seriale', 'Serial status', 'Seriennummernstatus', 'Statut du numéro de série'],
            'WMSSCAN.UI.res.bin' => ['Ubicazione', 'Bin', 'Lagerplatz', 'Emplacement'],
            'WMSSCAN.UI.res.zone' => ['Zona', 'Zone', 'Zone', 'Zone'],
            'WMSSCAN.UI.res.binState' => ['Stato dell’ubicazione', 'Bin status', 'Lagerplatzstatus', 'Statut de l’emplacement'],
            'WMSSCAN.UI.res.lpn' => ['LPN', 'LPN', 'LPN', 'LPN'],
            'WMSSCAN.UI.res.sscc' => ['SSCC', 'SSCC', 'SSCC', 'SSCC'],
            'WMSSCAN.UI.res.unitStatus' => ['Stato dell’unità', 'Unit status', 'Einheitenstatus', 'Statut de l’unité'],
            'WMSSCAN.UI.res.container' => ['Contenitore', 'Container', 'Behälter', 'Contenant'],
            'WMSSCAN.UI.res.scannedQuantity' => ['Quantità nel codice', 'Quantity in the code', 'Menge im Code', 'Quantité dans le code'],
            'WMSSCAN.UI.res.weight_net_weight_kg' => ['Peso netto (kg)', 'Net weight (kg)', 'Nettogewicht (kg)', 'Poids net (kg)'],
            'WMSSCAN.UI.res.weight_gross_weight_kg' => ['Peso lordo (kg)', 'Gross weight (kg)', 'Bruttogewicht (kg)', 'Poids brut (kg)'],
            'WMSSCAN.UI.res.stock' => ['Disponibilità', 'Availability', 'Verfügbarkeit', 'Disponibilité'],
            'WMSSCAN.UI.res.onHand' => ['Giacenza', 'On hand', 'Bestand', 'En stock'],
            'WMSSCAN.UI.res.reserved' => ['Impegnato', 'Reserved', 'Reserviert', 'Réservé'],
            'WMSSCAN.UI.res.available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
        ];
    }

    /**
     * The transfer flow of the terminal: move between bins, ship an approved transfer order, receive one in transit (epic 153).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function transfer(): array
    {
        return [
            'WMSSCAN.V.workflow_transfer' => ['Trasferimento', 'Transfer', 'Umlagerung', 'Transfert'],
            'WMSSCAN.V.leg_move' => ['Sposta', 'Move', 'Verschieben', 'Déplacer'],
            'WMSSCAN.V.leg_ship' => ['Spedisci', 'Ship', 'Versenden', 'Expédier'],
            'WMSSCAN.V.leg_receive' => ['Ricevi', 'Receive', 'Empfangen', 'Réceptionner'],
            'WMSSCAN.V.transfer_approved' => ['Approvato', 'Approved', 'Genehmigt', 'Approuvé'],
            'WMSSCAN.V.transfer_in_transit' => ['In transito', 'In transit', 'Unterwegs', 'En transit'],
            'WMSSCAN.V.transfer_partially_received' => ['Ricevuto in parte', 'Partially received', 'Teilweise empfangen', 'Partiellement réceptionné'],
            'WMSSCAN.V.next_source' => ['scansiona l’ubicazione di origine', 'scan the source bin', 'Quellplatz scannen', 'scanner l’emplacement source'],
            'WMSSCAN.V.match_aic' => ['Codice AIC', 'AIC code', 'AIC-Code', 'Code AIC'],
            'WMSSCAN.UI.xfer.legKind' => ['Cosa fare con il trasferimento', 'What to do with the transfer', 'Was mit der Umlagerung geschehen soll', 'Que faire du transfert'],
            'WMSSCAN.UI.xfer.prompt_order' => ['Scansiona l’ordine di trasferimento', 'Scan the transfer order', 'Umlagerungsauftrag scannen', 'Scannez l’ordre de transfert'],
            'WMSSCAN.UI.xfer.prompt_source' => ['Scansiona l’ubicazione di origine', 'Scan the source bin', 'Quelllagerplatz scannen', 'Scannez l’emplacement source'],
            'WMSSCAN.UI.xfer.prompt_item' => ['Scansiona l’articolo (o tocca una riga)', 'Scan the item (or tap a line)', 'Artikel scannen (oder Zeile antippen)', 'Scannez l’article (ou touchez une ligne)'],
            'WMSSCAN.UI.xfer.prompt_destination' => ['Scansiona l’ubicazione di destinazione', 'Scan the destination bin', 'Ziellagerplatz scannen', 'Scannez l’emplacement de destination'],
            'WMSSCAN.UI.xfer.order' => ['Ordine di trasferimento', 'Transfer order', 'Umlagerungsauftrag', 'Ordre de transfert'],
            'WMSSCAN.UI.xfer.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'WMSSCAN.UI.xfer.sourceBin' => ['Ubicazione di origine', 'Source bin', 'Quelllagerplatz', 'Emplacement source'],
            'WMSSCAN.UI.xfer.destinationBin' => ['Ubicazione di destinazione', 'Destination bin', 'Ziellagerplatz', 'Emplacement de destination'],
            'WMSSCAN.UI.xfer.moveItem' => ['Articolo da spostare', 'Item to move', 'Zu verschiebender Artikel', 'Article à déplacer'],
            'WMSSCAN.UI.xfer.changeBin' => ['Cambia ubicazione di origine', 'Change the source bin', 'Quelllagerplatz ändern', 'Changer l’emplacement source'],
            'WMSSCAN.UI.xfer.damaged' => ['Unità danneggiate', 'Damaged units', 'Beschädigte Einheiten', 'Unités endommagées'],
            'WMSSCAN.UI.xfer.linesTitle' => ['Righe dell’ordine', 'Order lines', 'Auftragspositionen', 'Lignes de l’ordre'],
            'WMSSCAN.UI.xfer.open' => ['Da fare', 'Open', 'Offen', 'Ouvert'],
            'WMSSCAN.UI.xfer.scanned' => ['Letto', 'Scanned', 'Gescannt', 'Scanné'],
            'WMSSCAN.UI.xfer.addOpen' => ['Prendi tutto il residuo', 'Take all that is open', 'Gesamten Rest übernehmen', 'Prendre tout le reste'],
            'WMSSCAN.UI.xfer.override' => ['Spedisci anche se mancano righe (autorizzazione)', 'Ship even if lines are missing (override)', 'Auch bei fehlenden Positionen versenden (Freigabe)', 'Expédier même s’il manque des lignes (dérogation)'],
            'WMSSCAN.UI.xfer.final' => ['Ricevimento finale: ciò che manca è una differenza', 'Final receipt: whatever is missing is a shortage', 'Endgültiger Empfang: Fehlendes ist eine Fehlmenge', 'Réception finale : ce qui manque est un manquant'],
            'WMSSCAN.UI.xfer.confirmShip' => ['Conferma la spedizione', 'Confirm the shipment', 'Versand bestätigen', 'Confirmer l’expédition'],
            'WMSSCAN.UI.xfer.confirmReceive' => ['Conferma il ricevimento', 'Confirm the receipt', 'Empfang bestätigen', 'Confirmer la réception'],
            'WMSSCAN.UI.xfer.log' => ['Ultimi trasferimenti', 'Latest transfers', 'Letzte Umlagerungen', 'Derniers transferts'],
            'WMSSCAN.UI.xfer.orderUnknownOffline' => ['Offline: questo ordine non è nei dati scaricati o non è adatto a questa operazione.', 'Offline: this order is not in the downloaded data or does not suit this operation.', 'Offline: Dieser Auftrag ist nicht in den geladenen Daten oder passt nicht zu diesem Vorgang.', 'Hors ligne : cet ordre n’est pas dans les données téléchargées ou ne convient pas à cette opération.'],
            'WMSSCAN.UI.xfer.needsOnlineItems' => ['Offline gli articoli non si riconoscono: usa “Prendi tutto il residuo” sulle righe.', 'Items cannot be recognised offline: use “Take all that is open” on the lines.', 'Offline werden Artikel nicht erkannt: „Gesamten Rest übernehmen“ bei den Positionen verwenden.', 'Hors ligne les articles ne sont pas reconnus : utilisez « Prendre tout le reste » sur les lignes.'],
            'WMSSCAN.ERR.transfer_leg_invalid' => ['Operazione di trasferimento non valida', 'Invalid transfer operation', 'Ungültiger Umlagerungsvorgang', 'Opération de transfert invalide'],
            'WMSSCAN.ERR.transfer_order_required' => ['Ordine di trasferimento mancante', 'Transfer order missing', 'Umlagerungsauftrag fehlt', 'Ordre de transfert manquant'],
            'WMSSCAN.ERR.transfer_order_not_found' => ['Ordine di trasferimento non trovato', 'Transfer order not found', 'Umlagerungsauftrag nicht gefunden', 'Ordre de transfert introuvable'],
            'WMSSCAN.ERR.transfer_not_shippable' => ['Trasferimento non spedibile', 'Transfer cannot be shipped', 'Umlagerung nicht versendbar', 'Transfert non expédiable'],
            'WMSSCAN.ERR.transfer_not_receivable' => ['Trasferimento non ricevibile', 'Transfer cannot be received', 'Umlagerung nicht empfangbar', 'Transfert non réceptionnable'],
            'WMSSCAN.ERR.transfer_wrong_source_warehouse' => ['Ubicazione fuori dal magazzino di origine', 'Bin outside the source warehouse', 'Lagerplatz ausserhalb des Quelllagers', 'Emplacement hors de l’entrepôt source'],
            'WMSSCAN.ERR.transfer_wrong_item' => ['Articolo non presente nel trasferimento', 'Item not in the transfer', 'Artikel nicht in der Umlagerung', 'Article absent du transfert'],
            'WMSSCAN.ERR.transfer_over_quantity' => ['Quantità oltre le righe del trasferimento', 'Quantity above the transfer lines', 'Menge über den Umlagerungspositionen', 'Quantité au-dessus des lignes du transfert'],
            'WMSSCAN.ERR.transfer_incomplete' => ['Righe del trasferimento non completate', 'Transfer lines not complete', 'Umlagerungspositionen nicht vollständig', 'Lignes du transfert incomplètes'],
            'WMSSCAN.ERR.transfer_lines_required' => ['Nessun articolo letto per il trasferimento', 'No item scanned for the transfer', 'Kein Artikel für die Umlagerung gescannt', 'Aucun article scanné pour le transfert'],
            'WMSSCAN.ERR.transfer_not_transit_bin' => ['Non è l’ubicazione di transito di destinazione', 'Not the destination in-transit bin', 'Nicht der Transitplatz des Ziels', 'Pas l’emplacement de transit de destination'],
            'WMSSCAN.ERR.transfer_wrong_destination' => ['Ubicazione di destinazione non idonea', 'Destination bin not suitable', 'Ziellagerplatz nicht geeignet', 'Emplacement de destination inadapté'],
            'WMSSCAN.ERR.transfer_discrepancy' => ['Ricevuto con differenza', 'Received with a discrepancy', 'Mit Abweichung empfangen', 'Réceptionné avec un écart'],
            'WMSSCAN.ERR.stale_count' => ['Conteggio superato da un altro terminale', 'Count out of date: another terminal counted later', 'Zählung veraltet: ein anderes Terminal hat später gezählt', 'Comptage dépassé : un autre terminal a compté plus tard'],
        ];
    }

    /**
     * The conflict policy of the offline sync (epic 153): the choices, the settings control and what the sync log shows.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function conflictPolicies(): array
    {
        return [
            'WMSSCAN.V.action_auto' => ['Automatica (politica)', 'Automatic (policy)', 'Automatisch (Richtlinie)', 'Automatique (politique)'],
            'WMSSCAN.V.policy_manual' => ['Decide il supervisore', 'Supervisor decides', 'Vorgesetzter entscheidet', 'Le superviseur décide'],
            'WMSSCAN.V.policy_server_wins' => ['Vince il server', 'Server wins', 'Server gewinnt', 'Le serveur gagne'],
            'WMSSCAN.V.policy_last_write_wins' => ['Vince l’ultima scrittura', 'Last write wins', 'Letzter Schreibvorgang gewinnt', 'La dernière écriture gagne'],
            'WMSSCAN.V.policy_merge_quantities' => ['Unisci le quantità', 'Merge quantities', 'Mengen zusammenführen', 'Fusionner les quantités'],
            'WMSSCAN.V.policy_hint_manual' => ['Ogni evento rifiutato resta in conflitto finché un supervisore lo risolve.', 'Every refused event stays a conflict until a supervisor resolves it.', 'Jedes abgelehnte Ereignis bleibt ein Konflikt, bis ein Vorgesetzter es löst.', 'Chaque événement refusé reste un conflit jusqu’à ce qu’un superviseur le résolve.'],
            'WMSSCAN.V.policy_hint_server_wins' => ['Lo stato del server resta com’è: l’evento offline rifiutato viene scartato.', 'The server state stays as it is: the refused offline event is dropped.', 'Der Serverstand bleibt, wie er ist: Das abgelehnte Offline-Ereignis wird verworfen.', 'L’état du serveur reste tel quel : l’événement hors ligne refusé est abandonné.'],
            'WMSSCAN.V.policy_hint_last_write_wins' => ['Conta l’orario della lettura sul terminale: se un altro dispositivo ha scritto dopo, l’evento viene scartato; altrimenti viene applicato di nuovo con le deroghe consentite.', 'The time of the scan on the terminal counts: if another device wrote later the event is dropped; otherwise it is applied again with the overrides allowed.', 'Es zählt die Zeit des Scans am Terminal: Hat ein anderes Gerät später geschrieben, wird das Ereignis verworfen; sonst wird es mit erlaubten Ausnahmen erneut angewendet.', 'L’heure du scan sur le terminal compte : si un autre appareil a écrit plus tard l’événement est abandonné ; sinon il est appliqué de nouveau avec les dérogations autorisées.'],
            'WMSSCAN.V.policy_hint_merge_quantities' => ['Per i conteggi: le quantità rifiutate vengono sommate al conteggio attuale invece di sostituirlo. Gli altri flussi restano al supervisore.', 'For counts: the refused quantities are added to the current count instead of replacing it. Other flows stay with the supervisor.', 'Bei Zählungen: Die abgelehnten Mengen werden zur aktuellen Zählung addiert statt sie zu ersetzen. Andere Abläufe bleiben beim Vorgesetzten.', 'Pour les comptages : les quantités refusées sont ajoutées au comptage actuel au lieu de le remplacer. Les autres flux restent au superviseur.'],
            'WMSSCAN.UI.conf.policyTitle' => ['Risoluzione automatica dei conflitti', 'Automatic conflict resolution', 'Automatische Konfliktlösung', 'Résolution automatique des conflits'],
            'WMSSCAN.UI.conf.policyHelp' => ['Vale per tutti i terminali, salvo i profili dei lettori che hanno una politica propria. Ogni decisione automatica resta nel registro di sincronizzazione.', 'It applies to every terminal, except scanner profiles that have a policy of their own. Every automatic decision stays in the synchronisation log.', 'Gilt für alle Terminals, ausser Scanner-Profilen mit eigener Richtlinie. Jede automatische Entscheidung bleibt im Synchronisierungsprotokoll.', 'Elle s’applique à tous les terminaux, sauf aux profils de lecteurs qui ont leur propre politique. Chaque décision automatique reste dans le journal de synchronisation.'],
            'WMSSCAN.UI.conf.policy' => ['Politica dei conflitti', 'Conflict policy', 'Konfliktrichtlinie', 'Politique de conflit'],
            'WMSSCAN.UI.conf.policySaved' => ['Politica dei conflitti salvata.', 'Conflict policy saved.', 'Konfliktrichtlinie gespeichert.', 'Politique de conflit enregistrée.'],
            'WMSSCAN.UI.prof.conflictPolicy' => ['Politica dei conflitti del profilo', 'Conflict policy of the profile', 'Konfliktrichtlinie des Profils', 'Politique de conflit du profil'],
            'WMSSCAN.UI.prof.policyInherit' => ['Segue l’impostazione generale', 'Follows the general setting', 'Folgt der allgemeinen Einstellung', 'Suit le réglage général'],
            'WMSSCAN.UI.set.lastSyncAuto' => ['Chiusi in automatico dalla politica', 'Closed automatically by the policy', 'Automatisch durch die Richtlinie geschlossen', 'Clos automatiquement par la politique'],
            'WMSSCAN.UI.set.policy' => ['Politica dei conflitti', 'Conflict policy', 'Konfliktrichtlinie', 'Politique de conflit'],
        ];
    }
}
