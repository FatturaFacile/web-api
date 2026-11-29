<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the enterprise WMS screens (issue 154): the command center, the warehouse map and bulk bin generator, the load
 * unit (LPN / SSCC) explorer, the directed putaway workbench, stock balances with the movement ledger, and carriers, shipments
 * and manifests.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (SSCC, LPN, ZPL, PDF, GS1, ABC, ADR) stay untranslated. Placeholders are written {name}. The enumeration
 * labels are the WMSENT.V.* keys; the texts of the API (errors, printed documents) come from the lang/wms_enterprise.php files.
 */
final class WmsEnterpriseUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::values(),
            self::common(),
            self::center(),
            self::map(),
            self::units(),
            self::putaway(),
            self::stock(),
            self::dispatch(),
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
            'NAV.WMS_ENT' => ['WMS Enterprise', 'Enterprise WMS', 'Enterprise-WMS', 'WMS Enterprise'],
            'NAV.WMS_ENT_CENTER' => ['Centro di controllo WMS', 'WMS command center', 'WMS-Leitstand', 'Centre de contrôle WMS'],
            'NAV.WMS_ENT_MAP' => ['Mappa del magazzino', 'Warehouse map', 'Lagerkarte', 'Carte de l’entrepôt'],
            'NAV.WMS_ENT_UNITS' => ['Unità di carico (SSCC)', 'Load units (SSCC)', 'Ladeeinheiten (SSCC)', 'Unités de charge (SSCC)'],
            'NAV.WMS_ENT_PUTAWAY' => ['Stoccaggio guidato', 'Directed putaway', 'Geführte Einlagerung', 'Rangement dirigé'],
            'NAV.WMS_ENT_STOCK' => ['Giacenze e movimenti', 'Stock and ledger', 'Bestand und Bewegungen', 'Stocks et mouvements'],
            'NAV.WMS_ENT_DISPATCH' => ['Spedizioni e corrieri', 'Shipping and carriers', 'Versand und Frachtführer', 'Expéditions et transporteurs'],
            'PAGE_TITLE.WMS_ENT_CENTER' => ['Centro di controllo del magazzino', 'Warehouse command center', 'Lager-Leitstand', 'Centre de contrôle de l’entrepôt'],
            'PAGE_TITLE.WMS_ENT_MAP' => ['Mappa 2D/3D e heatmap del magazzino', 'Warehouse 2D/3D map and heatmap', '2D/3D-Lagerkarte und Heatmap', 'Carte 2D/3D et heatmap de l’entrepôt'],
            'PAGE_TITLE.WMS_ENT_UNITS' => ['Unità di carico SSCC / LPN', 'SSCC / LPN load units', 'Ladeeinheiten SSCC / LPN', 'Unités de charge SSCC / LPN'],
            'PAGE_TITLE.WMS_ENT_PUTAWAY' => ['Postazione di stoccaggio guidato', 'Directed putaway workbench', 'Arbeitsplatz für geführte Einlagerung', 'Poste de rangement dirigé'],
            'PAGE_TITLE.WMS_ENT_STOCK' => ['Giacenze, registro movimenti e inventari', 'Stock balances, movement ledger and counts', 'Bestände, Bewegungsjournal und Inventuren', 'Stocks, journal des mouvements et inventaires'],
            'PAGE_TITLE.WMS_ENT_DISPATCH' => ['Corrieri, spedizioni e borderò', 'Carriers, shipments and manifests', 'Frachtführer, Sendungen und Manifeste', 'Transporteurs, expéditions et manifestes'],
        ];
    }

    /**
     * Labels of the enumeration values (WMSENT.V.<value>).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'WMSENT.V.created' => ['Creata', 'Created', 'Erstellt', 'Créée'],
            'WMSENT.V.open' => ['Aperta', 'Open', 'Offen', 'Ouverte'],
            'WMSENT.V.sealed' => ['Sigillata', 'Sealed', 'Versiegelt', 'Scellée'],
            'WMSENT.V.stored' => ['Stoccata', 'Stored', 'Eingelagert', 'Stockée'],
            'WMSENT.V.in_transit' => ['In transito', 'In transit', 'Im Transit', 'En transit'],
            'WMSENT.V.staged' => ['In staging', 'Staged', 'Bereitgestellt', 'En zone de préparation'],
            'WMSENT.V.shipped' => ['Spedita', 'Shipped', 'Versendet', 'Expédiée'],
            'WMSENT.V.consumed' => ['Consumata', 'Consumed', 'Verbraucht', 'Consommée'],
            'WMSENT.V.damaged' => ['Danneggiata', 'Damaged', 'Beschädigt', 'Endommagée'],
            'WMSENT.V.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'WMSENT.V.labelled' => ['Etichettata', 'Labelled', 'Etikettiert', 'Étiquetée'],
            'WMSENT.V.manifested' => ['A borderò', 'On manifest', 'Im Manifest', 'Sur manifeste'],
            'WMSENT.V.dispatched' => ['Partita', 'Dispatched', 'Abgefertigt', 'Partie'],
            'WMSENT.V.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            'WMSENT.V.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'WMSENT.V.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'WMSENT.V.hazmat' => ['Merce pericolosa', 'Hazardous goods', 'Gefahrgut', 'Marchandise dangereuse'],
            'WMSENT.V.container_euro_pallet' => ['Pallet EPAL', 'Euro pallet (EPAL)', 'Europalette (EPAL)', 'Palette Europe (EPAL)'],
            'WMSENT.V.container_industrial_pallet' => ['Pallet industriale', 'Industrial pallet', 'Industriepalette', 'Palette industrielle'],
            'WMSENT.V.container_roll_cage' => ['Roll container', 'Roll cage', 'Rollwagen', 'Roll-container'],
            'WMSENT.V.container_carton' => ['Scatola / cartone', 'Carton / box', 'Karton', 'Carton'],
            'WMSENT.V.container_tote' => ['Cassetta (tote)', 'Tote / crate', 'Kunststoffbehälter (Tote)', 'Bac (tote)'],
            'WMSENT.V.container_ibc' => ['IBC', 'IBC', 'IBC', 'IBC'],
            'WMSENT.V.container_drum' => ['Fusto', 'Drum', 'Fass', 'Fût'],
            'WMSENT.V.container_custom' => ['Personalizzato', 'Custom', 'Individuell', 'Personnalisé'],
            'WMSENT.V.storage_pallet_rack' => ['Scaffale portapallet', 'Pallet rack', 'Palettenregal', 'Rayonnage à palettes'],
            'WMSENT.V.storage_flow_rack' => ['Scaffale a gravità', 'Flow rack', 'Durchlaufregal', 'Rayonnage dynamique'],
            'WMSENT.V.storage_cantilever' => ['Scaffale a sbalzo', 'Cantilever rack', 'Kragarmregal', 'Rayonnage cantilever'],
            'WMSENT.V.storage_floor_bulk' => ['Blocco a terra', 'Floor bulk', 'Blocklager am Boden', 'Stockage au sol'],
            'WMSENT.V.storage_bin_box' => ['Cassetta a scomparti', 'Bin box', 'Fachbodenregal', 'Casier à bacs'],
            'WMSENT.V.storage_staging_lane' => ['Corsia di staging', 'Staging lane', 'Bereitstellungsspur', 'Voie de préparation'],
            'WMSENT.V.zone_receiving' => ['Ricevimento', 'Receiving', 'Wareneingang', 'Réception'],
            'WMSENT.V.zone_storage' => ['Stoccaggio', 'Storage', 'Lagerung', 'Stockage'],
            'WMSENT.V.zone_bulk' => ['Stoccaggio di massa', 'Bulk storage', 'Blocklager', 'Stockage en vrac'],
            'WMSENT.V.zone_picking' => ['Prelievo (forward picking)', 'Forward picking', 'Kommissionierzone', 'Zone de préparation'],
            'WMSENT.V.zone_cold' => ['Temperatura controllata', 'Temperature controlled', 'Temperaturgeführt', 'Température dirigée'],
            'WMSENT.V.zone_hazmat' => ['Merci pericolose (ADR)', 'Hazmat (ADR)', 'Gefahrgut (ADR)', 'Matières dangereuses (ADR)'],
            'WMSENT.V.zone_high_value' => ['Alto valore', 'High value', 'Hochwertig', 'Haute valeur'],
            'WMSENT.V.zone_packing' => ['Imballaggio', 'Packing', 'Verpackung', 'Emballage'],
            'WMSENT.V.zone_shipping' => ['Spedizione (staging)', 'Shipping (staging)', 'Versand (Bereitstellung)', 'Expédition (préparation)'],
            'WMSENT.V.zone_quarantine' => ['Quarantena', 'Quarantine', 'Quarantäne', 'Quarantaine'],
            'WMSENT.V.zone_transit' => ['Transito', 'Transit', 'Transit', 'Transit'],
            'WMSENT.V.task_putaway' => ['Stoccaggio', 'Putaway', 'Einlagerung', 'Rangement'],
            'WMSENT.V.task_pick' => ['Prelievo', 'Pick', 'Kommissionierung', 'Prélèvement'],
            'WMSENT.V.task_replenish' => ['Rifornimento', 'Replenishment', 'Nachschub', 'Réapprovisionnement'],
            'WMSENT.V.task_count' => ['Conteggio', 'Count', 'Zählung', 'Comptage'],
            'WMSENT.V.task_move' => ['Spostamento', 'Move', 'Umlagerung', 'Déplacement'],
            'WMSENT.V.stock_available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'WMSENT.V.stock_reserved' => ['Riservata', 'Reserved', 'Reserviert', 'Réservé'],
            'WMSENT.V.stock_quarantine' => ['Quarantena', 'Quarantine', 'Quarantäne', 'Quarantaine'],
            'WMSENT.V.stock_blocked' => ['Bloccata', 'Blocked', 'Gesperrt', 'Bloqué'],
            'WMSENT.V.movement_receipt' => ['Ricevimento', 'Receipt', 'Wareneingang', 'Réception'],
            'WMSENT.V.movement_putaway' => ['Stoccaggio', 'Putaway', 'Einlagerung', 'Rangement'],
            'WMSENT.V.movement_load_unit_move' => ['Spostamento unità di carico', 'Load unit move', 'Ladeeinheit umlagern', 'Déplacement d’unité de charge'],
            'WMSENT.V.movement_shipment' => ['Spedizione', 'Shipment', 'Versand', 'Expédition'],
            'WMSENT.V.movement_transfer' => ['Trasferimento', 'Transfer', 'Umlagerung', 'Transfert'],
            'WMSENT.V.movement_pick' => ['Prelievo', 'Pick', 'Kommissionierung', 'Prélèvement'],
            'WMSENT.V.movement_adjustment' => ['Rettifica', 'Adjustment', 'Korrektur', 'Ajustement'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'WMSENT.UI.common.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'WMSENT.UI.common.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'WMSENT.UI.common.confirm' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'WMSENT.UI.common.date' => ['Data', 'Date', 'Datum', 'Date'],
            'WMSENT.UI.common.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'WMSENT.UI.common.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'WMSENT.UI.common.next' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'WMSENT.UI.common.noWarehouse' => ['Seleziona un magazzino per vedere i dati.', 'Select a warehouse to see its data.', 'Wählen Sie ein Lager, um die Daten zu sehen.', 'Sélectionnez un entrepôt pour voir ses données.'],
            'WMSENT.UI.common.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'WMSENT.UI.common.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'WMSENT.UI.common.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'WMSENT.UI.common.selectWarehouse' => ['Seleziona un magazzino', 'Select a warehouse', 'Lager wählen', 'Sélectionner un entrepôt'],
            'WMSENT.UI.common.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'WMSENT.UI.common.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'WMSENT.UI.error.load' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'WMSENT.UI.error.unknown' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L’opération a échoué.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function center(): array
    {
        return [
            'WMSENT.UI.center.title' => ['Centro di controllo WMS', 'WMS command center', 'WMS-Leitstand', 'Centre de contrôle WMS'],
            'WMSENT.UI.center.subtitle' => ['Utilizzo degli spazi, lavoro aperto, unità di carico, spedizioni e cut-off dei corrieri.', 'Space utilisation, open work, load units, shipments and carrier cut-offs.', 'Raumnutzung, offene Arbeit, Ladeeinheiten, Sendungen und Cut-offs der Frachtführer.', 'Occupation des espaces, travail ouvert, unités de charge, expéditions et cut-off des transporteurs.'],
            'WMSENT.UI.center.openMap' => ['Mappa del magazzino', 'Warehouse map', 'Lagerkarte', 'Carte de l’entrepôt'],
            'WMSENT.UI.center.openUnits' => ['Unità di carico', 'Load units', 'Ladeeinheiten', 'Unités de charge'],
            'WMSENT.UI.center.openDispatch' => ['Spedizioni', 'Shipping', 'Versand', 'Expéditions'],
            'WMSENT.UI.center.occupancy' => ['Occupazione media', 'Average occupancy', 'Durchschnittliche Belegung', 'Occupation moyenne'],
            'WMSENT.UI.center.binsOccupied' => ['Ubicazioni occupate', 'Occupied bins', 'Belegte Lagerplätze', 'Emplacements occupés'],
            'WMSENT.UI.center.binsBlocked' => ['Ubicazioni bloccate', 'Blocked bins', 'Gesperrte Lagerplätze', 'Emplacements bloqués'],
            'WMSENT.UI.center.openTasks' => ['Attività aperte', 'Open tasks', 'Offene Aufgaben', 'Tâches ouvertes'],
            'WMSENT.UI.center.staged' => ['Unità in staging', 'Staged units', 'Bereitgestellte Einheiten', 'Unités en zone de préparation'],
            'WMSENT.UI.center.openShipments' => ['Spedizioni aperte', 'Open shipments', 'Offene Sendungen', 'Expéditions ouvertes'],
            'WMSENT.UI.center.tasksByType' => ['Attività aperte per tipo', 'Open tasks by type', 'Offene Aufgaben nach Typ', 'Tâches ouvertes par type'],
            'WMSENT.UI.center.openTasksPage' => ['Apri le attività', 'Open the tasks', 'Aufgaben öffnen', 'Ouvrir les tâches'],
            'WMSENT.UI.center.unitsByStatus' => ['Unità di carico per stato', 'Load units by status', 'Ladeeinheiten nach Status', 'Unités de charge par statut'],
            'WMSENT.UI.center.shipmentsByStatus' => ['Spedizioni per stato', 'Shipments by status', 'Sendungen nach Status', 'Expéditions par statut'],
            'WMSENT.UI.center.cutoffs' => ['Cut-off dei corrieri di oggi', 'Today’s carrier cut-offs', 'Cut-offs der Frachtführer heute', 'Cut-off des transporteurs aujourd’hui'],
            'WMSENT.UI.center.noCutoffs' => ['Nessun servizio con orario di cut-off.', 'No service has a cut-off time.', 'Kein Service hat eine Cut-off-Zeit.', 'Aucun service n’a d’heure de cut-off.'],
            'WMSENT.UI.center.countdown' => ['Tempo rimanente', 'Time left', 'Verbleibende Zeit', 'Temps restant'],
            'WMSENT.UI.center.cutoffPassed' => ['Cut-off superato', 'Cut-off passed', 'Cut-off überschritten', 'Cut-off dépassé'],
            'WMSENT.UI.center.trend' => ['Spedizioni partite negli ultimi giorni', 'Shipments dispatched in the last days', 'Abgefertigte Sendungen der letzten Tage', 'Expéditions parties ces derniers jours'],
            'WMSENT.UI.center.dispatched' => ['Spedizioni partite', 'Dispatched shipments', 'Abgefertigte Sendungen', 'Expéditions parties'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function map(): array
    {
        return [
            'WMSENT.UI.map.title' => ['Mappa del magazzino', 'Warehouse map', 'Lagerkarte', 'Carte de l’entrepôt'],
            'WMSENT.UI.map.subtitle' => ['Zone, corsie, scaffali e ubicazioni colorati per occupazione, velocità ABC, temperatura o blocco.', 'Zones, aisles, racks and bins coloured by occupancy, ABC velocity, temperature or lock.', 'Zonen, Gänge, Regale und Lagerplätze nach Belegung, ABC-Umschlag, Temperatur oder Sperre eingefärbt.', 'Zones, allées, rayonnages et emplacements colorés par occupation, vélocité ABC, température ou blocage.'],
            'WMSENT.UI.map.lens' => ['Vista', 'Lens', 'Ansicht', 'Vue'],
            'WMSENT.UI.map.lens_occupancy' => ['Occupazione', 'Occupancy', 'Belegung', 'Occupation'],
            'WMSENT.UI.map.lens_abc' => ['Velocità ABC', 'ABC velocity', 'ABC-Umschlag', 'Vélocité ABC'],
            'WMSENT.UI.map.lens_temperature' => ['Temperatura', 'Temperature', 'Temperatur', 'Température'],
            'WMSENT.UI.map.lens_blocked' => ['Bloccate', 'Blocked', 'Gesperrt', 'Bloqués'],
            'WMSENT.UI.map.legend' => ['Legenda', 'Legend', 'Legende', 'Légende'],
            'WMSENT.UI.map.bucket_empty' => ['Vuota', 'Empty', 'Leer', 'Vide'],
            'WMSENT.UI.map.bucket_low' => ['Fino al 50%', 'Up to 50%', 'Bis 50 %', 'Jusqu’à 50 %'],
            'WMSENT.UI.map.bucket_medium' => ['50–80%', '50–80%', '50–80 %', '50–80 %'],
            'WMSENT.UI.map.bucket_high' => ['80–100%', '80–100%', '80–100 %', '80–100 %'],
            'WMSENT.UI.map.bucket_full' => ['Piena', 'Full', 'Voll', 'Pleine'],
            'WMSENT.UI.map.bucket_blocked' => ['Bloccata', 'Blocked', 'Gesperrt', 'Bloqué'],
            'WMSENT.UI.map.bucket_unknown' => ['Senza limiti', 'No limits set', 'Ohne Limits', 'Sans limites'],
            'WMSENT.UI.map.bucket_A' => ['Classe A', 'Class A', 'Klasse A', 'Classe A'],
            'WMSENT.UI.map.bucket_B' => ['Classe B', 'Class B', 'Klasse B', 'Classe B'],
            'WMSENT.UI.map.bucket_C' => ['Classe C', 'Class C', 'Klasse C', 'Classe C'],
            'WMSENT.UI.map.bucket_none' => ['Non assegnata', 'Not assigned', 'Nicht zugeordnet', 'Non attribuée'],
            'WMSENT.UI.map.bucket_frozen' => ['Surgelato', 'Frozen', 'Tiefgekühlt', 'Surgelé'],
            'WMSENT.UI.map.bucket_chilled' => ['Refrigerato', 'Chilled', 'Gekühlt', 'Réfrigéré'],
            'WMSENT.UI.map.bucket_ambient' => ['Ambiente', 'Ambient', 'Umgebungstemperatur', 'Ambiant'],
            'WMSENT.UI.map.bucket_warm' => ['Caldo', 'Warm', 'Warm', 'Chaud'],
            'WMSENT.UI.map.bucket_free' => ['Libera', 'Free', 'Frei', 'Libre'],
            'WMSENT.UI.map.generate' => ['Genera ubicazioni', 'Generate bins', 'Lagerplätze erzeugen', 'Générer des emplacements'],
            'WMSENT.UI.map.generated' => ['Ubicazioni generate.', 'The bins were generated.', 'Die Lagerplätze wurden erzeugt.', 'Les emplacements ont été générés.'],
            'WMSENT.UI.map.binSaved' => ['Ubicazione salvata.', 'The bin was saved.', 'Der Lagerplatz wurde gespeichert.', 'L’emplacement a été enregistré.'],
            'WMSENT.UI.map.bins' => ['ubicazioni', 'bins', 'Lagerplätze', 'emplacements'],
            'WMSENT.UI.map.occupied' => ['occupate', 'occupied', 'belegt', 'occupés'],
            'WMSENT.UI.map.blocked' => ['bloccate', 'blocked', 'gesperrt', 'bloqués'],
            'WMSENT.UI.map.average' => ['occupazione media', 'average occupancy', 'durchschnittliche Belegung', 'occupation moyenne'],
            'WMSENT.UI.map.empty' => ['Nessuna ubicazione in questo magazzino: usa la procedura guidata per crearle.', 'This warehouse has no bins: use the wizard to create them.', 'Dieses Lager hat keine Lagerplätze: Erstellen Sie sie mit dem Assistenten.', 'Cet entrepôt n’a pas d’emplacements : utilisez l’assistant pour les créer.'],
            'WMSENT.UI.map.barcode' => ['Barcode', 'Barcode', 'Barcode', 'Code-barres'],
            'WMSENT.UI.map.occupancy' => ['Occupazione', 'Occupancy', 'Belegung', 'Occupation'],
            'WMSENT.UI.map.weight' => ['Peso', 'Weight', 'Gewicht', 'Poids'],
            'WMSENT.UI.map.volume' => ['Volume', 'Volume', 'Volumen', 'Volume'],
            'WMSENT.UI.map.skus' => ['Articoli', 'SKUs', 'Artikel', 'Articles'],
            'WMSENT.UI.map.units' => ['Unità di carico', 'Load units', 'Ladeeinheiten', 'Unités de charge'],
            'WMSENT.UI.map.coordinates' => ['Coordinate X / Y / Z (m)', 'Coordinates X / Y / Z (m)', 'Koordinaten X / Y / Z (m)', 'Coordonnées X / Y / Z (m)'],
            'WMSENT.UI.map.showUnits' => ['Vedi unità di carico', 'Show load units', 'Ladeeinheiten anzeigen', 'Voir les unités de charge'],
            'WMSENT.UI.map.showStock' => ['Vedi giacenze', 'Show stock', 'Bestand anzeigen', 'Voir le stock'],
            'WMSENT.UI.map.limits' => ['Limiti fisici e regole', 'Physical limits and rules', 'Physische Grenzen und Regeln', 'Limites physiques et règles'],
            'WMSENT.UI.map.storageType' => ['Tipo di stoccaggio', 'Storage type', 'Lagerart', 'Type de stockage'],
            'WMSENT.UI.map.abc' => ['Classe di velocità ABC', 'ABC velocity class', 'ABC-Umschlagklasse', 'Classe de vélocité ABC'],
            'WMSENT.UI.map.maxWeight' => ['Peso massimo (kg)', 'Maximum weight (kg)', 'Maximales Gewicht (kg)', 'Poids maximal (kg)'],
            'WMSENT.UI.map.maxVolume' => ['Volume massimo (m³)', 'Maximum volume (m³)', 'Maximales Volumen (m³)', 'Volume maximal (m³)'],
            'WMSENT.UI.map.maxUnits' => ['Unità di carico massime', 'Maximum handling units', 'Maximale Ladeeinheiten', 'Unités de manutention maximales'],
            'WMSENT.UI.map.minTemp' => ['Temperatura minima (°C)', 'Minimum temperature (°C)', 'Mindesttemperatur (°C)', 'Température minimale (°C)'],
            'WMSENT.UI.map.maxTemp' => ['Temperatura massima (°C)', 'Maximum temperature (°C)', 'Höchsttemperatur (°C)', 'Température maximale (°C)'],
            'WMSENT.UI.map.hazmat' => ['Ammessa merce pericolosa', 'Hazardous goods allowed', 'Gefahrgut zugelassen', 'Marchandises dangereuses admises'],
            'WMSENT.UI.map.locked' => ['Ubicazione bloccata', 'Bin locked', 'Lagerplatz gesperrt', 'Emplacement bloqué'],
            'WMSENT.UI.map.blockReason' => ['Motivo del blocco', 'Block reason', 'Sperrgrund', 'Motif du blocage'],
            'WMSENT.UI.map.wizardTitle' => ['Generatore di ubicazioni', 'Bin generator', 'Lagerplatz-Generator', 'Générateur d’emplacements'],
            'WMSENT.UI.map.wizardCreate' => ['Crea ubicazioni', 'Create bins', 'Lagerplätze erstellen', 'Créer les emplacements'],
            'WMSENT.UI.map.stepZone' => ['Zona e matrice', 'Zone and matrix', 'Zone und Matrix', 'Zone et matrice'],
            'WMSENT.UI.map.stepLimits' => ['Limiti e capacità', 'Limits and capacity', 'Grenzen und Kapazität', 'Limites et capacité'],
            'WMSENT.UI.map.stepReview' => ['Riepilogo', 'Review', 'Zusammenfassung', 'Récapitulatif'],
            'WMSENT.UI.map.zoneCode' => ['Codice zona', 'Zone code', 'Zonencode', 'Code de la zone'],
            'WMSENT.UI.map.zoneName' => ['Nome zona', 'Zone name', 'Zonenname', 'Nom de la zone'],
            'WMSENT.UI.map.zoneType' => ['Tipo di zona', 'Zone type', 'Zonentyp', 'Type de zone'],
            'WMSENT.UI.map.aisles' => ['Corsie', 'Aisles', 'Gänge', 'Allées'],
            'WMSENT.UI.map.racks' => ['Scaffali per corsia', 'Racks per aisle', 'Regale pro Gang', 'Rayonnages par allée'],
            'WMSENT.UI.map.shelves' => ['Livelli per scaffale', 'Levels per rack', 'Ebenen pro Regal', 'Niveaux par rayonnage'],
            'WMSENT.UI.map.binsPerShelf' => ['Ubicazioni per livello', 'Bins per level', 'Lagerplätze pro Ebene', 'Emplacements par niveau'],
            'WMSENT.UI.map.spacing' => ['Passo tra le ubicazioni (m)', 'Spacing between bins (m)', 'Abstand zwischen Lagerplätzen (m)', 'Écart entre emplacements (m)'],
            'WMSENT.UI.map.length' => ['Lunghezza (cm)', 'Length (cm)', 'Länge (cm)', 'Longueur (cm)'],
            'WMSENT.UI.map.width' => ['Larghezza (cm)', 'Width (cm)', 'Breite (cm)', 'Largeur (cm)'],
            'WMSENT.UI.map.height' => ['Altezza (cm)', 'Height (cm)', 'Höhe (cm)', 'Hauteur (cm)'],
            'WMSENT.UI.map.reviewText' => ['Verranno create {total} ubicazioni nella zona {zone}.', '{total} bins will be created in zone {zone}.', 'In der Zone {zone} werden {total} Lagerplätze erstellt.', '{total} emplacements seront créés dans la zone {zone}.'],
            'WMSENT.UI.map.tooMany' => ['Una generazione crea al massimo {max} ubicazioni.', 'One generation creates at most {max} bins.', 'Eine Erzeugung erstellt höchstens {max} Lagerplätze.', 'Une génération crée au plus {max} emplacements.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function units(): array
    {
        return [
            'WMSENT.UI.units.title' => ['Unità di carico SSCC / LPN', 'SSCC / LPN load units', 'Ladeeinheiten SSCC / LPN', 'Unités de charge SSCC / LPN'],
            'WMSENT.UI.units.subtitle' => ['Cerca o scansiona un SSCC-18, vedi l’albero pallet › colli e gestisci le unità.', 'Search or scan an SSCC-18, see the pallet › carton tree and manage the units.', 'Suchen oder scannen Sie eine SSCC-18, sehen Sie den Baum Palette › Karton und verwalten Sie die Einheiten.', 'Recherchez ou scannez un SSCC-18, voyez l’arbre palette › colis et gérez les unités.'],
            'WMSENT.UI.units.container' => ['Contenitore', 'Container', 'Behälter', 'Conteneur'],
            'WMSENT.UI.units.scan' => ['Scansiona o cerca (SSCC / LPN)', 'Scan or search (SSCC / LPN)', 'Scannen oder suchen (SSCC / LPN)', 'Scanner ou rechercher (SSCC / LPN)'],
            'WMSENT.UI.units.scanPlaceholder' => ['SSCC (00…) o LPN', 'SSCC (00…) or LPN', 'SSCC (00…) oder LPN', 'SSCC (00…) ou LPN'],
            'WMSENT.UI.units.create' => ['Nuova unità di carico', 'New load unit', 'Neue Ladeeinheit', 'Nouvelle unité de charge'],
            'WMSENT.UI.units.created' => ['Unità di carico creata.', 'The load unit was created.', 'Die Ladeeinheit wurde erstellt.', 'L’unité de charge a été créée.'],
            'WMSENT.UI.units.empty' => ['Nessuna unità di carico trovata.', 'No load unit found.', 'Keine Ladeeinheit gefunden.', 'Aucune unité de charge trouvée.'],
            'WMSENT.UI.units.lpn' => ['LPN', 'LPN', 'LPN', 'LPN'],
            'WMSENT.UI.units.lpnOptional' => ['LPN (vuoto = automatico)', 'LPN (empty = automatic)', 'LPN (leer = automatisch)', 'LPN (vide = automatique)'],
            'WMSENT.UI.units.location' => ['Ubicazione', 'Location', 'Lagerplatz', 'Emplacement'],
            'WMSENT.UI.units.grossWeight' => ['Peso lordo', 'Gross weight', 'Bruttogewicht', 'Poids brut'],
            'WMSENT.UI.units.netWeight' => ['Peso netto', 'Net weight', 'Nettogewicht', 'Poids net'],
            'WMSENT.UI.units.volume' => ['Volume', 'Volume', 'Volumen', 'Volume'],
            'WMSENT.UI.units.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'WMSENT.UI.units.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'WMSENT.UI.units.lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'WMSENT.UI.units.tare' => ['Tara (kg)', 'Tare (kg)', 'Tara (kg)', 'Tare (kg)'],
            'WMSENT.UI.units.maxWeight' => ['Peso massimo (kg)', 'Maximum weight (kg)', 'Maximales Gewicht (kg)', 'Poids maximal (kg)'],
            'WMSENT.UI.units.height' => ['Altezza (cm)', 'Height (cm)', 'Höhe (cm)', 'Hauteur (cm)'],
            'WMSENT.UI.units.hazmat' => ['Merce pericolosa', 'Hazardous goods', 'Gefahrgut', 'Marchandise dangereuse'],
            'WMSENT.UI.units.notes' => ['Note', 'Notes', 'Notizen', 'Notes'],
            'WMSENT.UI.units.pack' => ['Imballa', 'Pack', 'Packen', 'Emballer'],
            'WMSENT.UI.units.unpack' => ['Disimballa', 'Unpack', 'Auspacken', 'Déballer'],
            'WMSENT.UI.units.nest' => ['Annida', 'Nest', 'Verschachteln', 'Imbriquer'],
            'WMSENT.UI.units.unnest' => ['Estrai', 'Unnest', 'Herauslösen', 'Sortir'],
            'WMSENT.UI.units.move' => ['Sposta', 'Move', 'Bewegen', 'Déplacer'],
            'WMSENT.UI.units.split' => ['Unità divisa.', 'The unit was split.', 'Die Einheit wurde geteilt.', 'L’unité a été divisée.'],
            'WMSENT.UI.units.splitAction' => ['Dividi', 'Split', 'Teilen', 'Diviser'],
            'WMSENT.UI.units.merge' => ['Unisci', 'Merge', 'Zusammenführen', 'Fusionner'],
            'WMSENT.UI.units.seal' => ['Sigilla', 'Seal', 'Versiegeln', 'Sceller'],
            'WMSENT.UI.units.reopen' => ['Riapri', 'Reopen', 'Wieder öffnen', 'Rouvrir'],
            'WMSENT.UI.units.damage' => ['Segnala danno', 'Report damage', 'Schaden melden', 'Signaler un dommage'],
            'WMSENT.UI.units.labelPreview' => ['Anteprima etichetta', 'Label preview', 'Etikettenvorschau', 'Aperçu de l’étiquette'],
            'WMSENT.UI.units.confirmDelete' => ['Eliminare questa unità di carico vuota?', 'Delete this empty load unit?', 'Diese leere Ladeeinheit löschen?', 'Supprimer cette unité de charge vide ?'],
            'WMSENT.UI.units.contentTree' => ['Contenuto e unità annidate', 'Content and nested units', 'Inhalt und verschachtelte Einheiten', 'Contenu et unités imbriquées'],
            'WMSENT.UI.units.unitsCount' => ['unità nell’albero', 'units in the tree', 'Einheiten im Baum', 'unités dans l’arbre'],
            'WMSENT.UI.units.sealNumber' => ['Numero sigillo', 'Seal number', 'Siegelnummer', 'Numéro de scellé'],
            'WMSENT.UI.units.targetUnit' => ['Unità di destinazione', 'Target unit', 'Zieleinheit', 'Unité cible'],
            'WMSENT.UI.units.destination' => ['Ubicazione di destinazione', 'Destination bin', 'Ziellagerplatz', 'Emplacement de destination'],
            'WMSENT.UI.units.scanSource' => ['Scansiona l’ubicazione di origine (facoltativo)', 'Scan the source bin (optional)', 'Quelllagerplatz scannen (optional)', 'Scanner l’emplacement d’origine (facultatif)'],
            'WMSENT.UI.units.dialog_pack' => ['Imballa merce nell’unità', 'Pack stock into the unit', 'Ware in die Einheit packen', 'Emballer du stock dans l’unité'],
            'WMSENT.UI.units.dialog_unpack' => ['Disimballa merce dall’unità', 'Unpack stock from the unit', 'Ware aus der Einheit entnehmen', 'Déballer du stock de l’unité'],
            'WMSENT.UI.units.dialog_split' => ['Dividi l’unità in una nuova', 'Split the unit into a new one', 'Einheit in eine neue teilen', 'Diviser l’unité en une nouvelle'],
            'WMSENT.UI.units.dialog_nest' => ['Annida in un’altra unità', 'Nest in another unit', 'In eine andere Einheit verschachteln', 'Imbriquer dans une autre unité'],
            'WMSENT.UI.units.dialog_merge' => ['Unisci a un’altra unità', 'Merge into another unit', 'In eine andere Einheit zusammenführen', 'Fusionner dans une autre unité'],
            'WMSENT.UI.units.dialog_move' => ['Sposta l’unità di carico', 'Move the load unit', 'Ladeeinheit bewegen', 'Déplacer l’unité de charge'],
            'WMSENT.UI.units.dialog_seal' => ['Sigilla l’unità', 'Seal the unit', 'Einheit versiegeln', 'Sceller l’unité'],
            'WMSENT.UI.units.dialog_damage' => ['Segnala l’unità come danneggiata', 'Report the unit as damaged', 'Einheit als beschädigt melden', 'Signaler l’unité comme endommagée'],
            'WMSENT.UI.units.packed' => ['Merce imballata nell’unità.', 'The stock was packed into the unit.', 'Die Ware wurde in die Einheit gepackt.', 'Le stock a été emballé dans l’unité.'],
            'WMSENT.UI.units.unpacked' => ['Merce disimballata.', 'The stock was unpacked.', 'Die Ware wurde ausgepackt.', 'Le stock a été déballé.'],
            'WMSENT.UI.units.nested' => ['Unità annidata.', 'The unit was nested.', 'Die Einheit wurde verschachtelt.', 'L’unité a été imbriquée.'],
            'WMSENT.UI.units.unnested' => ['Unità estratta dal contenitore.', 'The unit was taken out of its container.', 'Die Einheit wurde aus dem Behälter genommen.', 'L’unité a été sortie de son conteneur.'],
            'WMSENT.UI.units.moved' => ['Unità spostata: i movimenti sono nel registro.', 'The unit was moved: the movements are in the ledger.', 'Die Einheit wurde bewegt: die Bewegungen stehen im Journal.', 'L’unité a été déplacée : les mouvements sont dans le journal.'],
            'WMSENT.UI.units.merged' => ['Unità unite.', 'The units were merged.', 'Die Einheiten wurden zusammengeführt.', 'Les unités ont été fusionnées.'],
            'WMSENT.UI.units.sealed' => ['Unità sigillata.', 'The unit was sealed.', 'Die Einheit wurde versiegelt.', 'L’unité a été scellée.'],
            'WMSENT.UI.units.reopened' => ['Sigillo rimosso.', 'The seal was removed.', 'Das Siegel wurde entfernt.', 'Le scellé a été retiré.'],
            'WMSENT.UI.units.damaged' => ['Unità segnalata come danneggiata.', 'The unit was reported as damaged.', 'Die Einheit wurde als beschädigt gemeldet.', 'L’unité a été signalée comme endommagée.'],
            'WMSENT.UI.units.deleted' => ['Unità di carico eliminata.', 'The load unit was deleted.', 'Die Ladeeinheit wurde gelöscht.', 'L’unité de charge a été supprimée.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function putaway(): array
    {
        return [
            'WMSENT.UI.putaway.title' => ['Stoccaggio guidato', 'Directed putaway', 'Geführte Einlagerung', 'Rangement dirigé'],
            'WMSENT.UI.putaway.subtitle' => ['Scansiona l’unità, scegli l’ubicazione consigliata e conferma con le scansioni.', 'Scan the unit, choose the recommended bin and confirm with the scans.', 'Scannen Sie die Einheit, wählen Sie den empfohlenen Lagerplatz und bestätigen Sie mit den Scans.', 'Scannez l’unité, choisissez l’emplacement recommandé et confirmez par les scans.'],
            'WMSENT.UI.putaway.step1' => ['1. Unità da stoccare', '1. Unit to put away', '1. Einzulagernde Einheit', '1. Unité à ranger'],
            'WMSENT.UI.putaway.step2' => ['2. Ubicazioni consigliate', '2. Recommended bins', '2. Empfohlene Lagerplätze', '2. Emplacements recommandés'],
            'WMSENT.UI.putaway.step3' => ['3. Conferma con le scansioni', '3. Confirm with the scans', '3. Mit Scans bestätigen', '3. Confirmer par les scans'],
            'WMSENT.UI.putaway.scanUnit' => ['Scansiona SSCC o LPN', 'Scan SSCC or LPN', 'SSCC oder LPN scannen', 'Scanner SSCC ou LPN'],
            'WMSENT.UI.putaway.find' => ['Trova', 'Find', 'Finden', 'Trouver'],
            'WMSENT.UI.putaway.unitNotFound' => ['Nessuna unità di carico con questo codice.', 'No load unit has this code.', 'Keine Ladeeinheit mit diesem Code.', 'Aucune unité de charge avec ce code.'],
            'WMSENT.UI.putaway.pieces' => ['pezzi', 'pieces', 'Stück', 'pièces'],
            'WMSENT.UI.putaway.suggest' => ['Calcola ubicazioni', 'Compute bins', 'Lagerplätze berechnen', 'Calculer les emplacements'],
            'WMSENT.UI.putaway.bin' => ['Ubicazione', 'Bin', 'Lagerplatz', 'Emplacement'],
            'WMSENT.UI.putaway.score' => ['Punteggio', 'Score', 'Punktzahl', 'Score'],
            'WMSENT.UI.putaway.breakdown' => ['Dettaglio del punteggio', 'Score breakdown', 'Aufschlüsselung der Punktzahl', 'Détail du score'],
            'WMSENT.UI.putaway.criterion_velocity' => ['Classe ABC', 'ABC class', 'ABC-Klasse', 'Classe ABC'],
            'WMSENT.UI.putaway.criterion_capacity' => ['Capacità residua', 'Remaining capacity', 'Restkapazität', 'Capacité restante'],
            'WMSENT.UI.putaway.criterion_consolidation' => ['Consolidamento', 'Consolidation', 'Konsolidierung', 'Consolidation'],
            'WMSENT.UI.putaway.criterion_distance' => ['Distanza dalla baia', 'Distance from dock', 'Entfernung zum Tor', 'Distance au quai'],
            'WMSENT.UI.putaway.distance' => ['Distanza (m)', 'Distance (m)', 'Entfernung (m)', 'Distance (m)'],
            'WMSENT.UI.putaway.choose' => ['Scegli', 'Choose', 'Wählen', 'Choisir'],
            'WMSENT.UI.putaway.noSuggestions' => ['Nessuna ubicazione consigliata: calcola i suggerimenti.', 'No recommended bin yet: compute the suggestions.', 'Noch kein empfohlener Lagerplatz: Vorschläge berechnen.', 'Aucun emplacement recommandé : calculez les suggestions.'],
            'WMSENT.UI.putaway.noSuggestion' => ['Nessuna ubicazione può accogliere questa unità.', 'No bin can take this unit.', 'Kein Lagerplatz kann diese Einheit aufnehmen.', 'Aucun emplacement ne peut accueillir cette unité.'],
            'WMSENT.UI.putaway.confirmText' => ['Stoccare l’unità nell’ubicazione {bin}: scansiona le due ubicazioni.', 'Put the unit away in bin {bin}: scan the two bins.', 'Einheit am Lagerplatz {bin} einlagern: scannen Sie die beiden Lagerplätze.', 'Ranger l’unité dans l’emplacement {bin} : scannez les deux emplacements.'],
            'WMSENT.UI.putaway.scanSource' => ['Scansiona l’ubicazione di origine', 'Scan the source bin', 'Quelllagerplatz scannen', 'Scanner l’emplacement d’origine'],
            'WMSENT.UI.putaway.scanDestination' => ['Scansiona l’ubicazione di destinazione', 'Scan the destination bin', 'Ziellagerplatz scannen', 'Scanner l’emplacement de destination'],
            'WMSENT.UI.putaway.destinationMismatch' => ['L’ubicazione scansionata non è quella scelta.', 'The scanned bin is not the chosen one.', 'Der gescannte Lagerplatz ist nicht der gewählte.', 'L’emplacement scanné n’est pas celui choisi.'],
            'WMSENT.UI.putaway.confirm' => ['Conferma lo stoccaggio', 'Confirm the putaway', 'Einlagerung bestätigen', 'Confirmer le rangement'],
            'WMSENT.UI.putaway.relatedWork' => ['Lavoro collegato', 'Related work', 'Zugehörige Arbeit', 'Travail associé'],
            'WMSENT.UI.putaway.openTasks' => ['Attività del magazzino', 'Warehouse tasks', 'Lageraufgaben', 'Tâches de l’entrepôt'],
            'WMSENT.UI.putaway.replenishment' => ['Rifornimenti min/max', 'Min/max replenishment', 'Min/Max-Nachschub', 'Réapprovisionnement min/max'],
            'WMSENT.UI.putaway.slotting' => ['Slotting', 'Slotting', 'Slotting', 'Slotting'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function stock(): array
    {
        return [
            'WMSENT.UI.stock.title' => ['Giacenze e registro movimenti', 'Stock balances and movement ledger', 'Bestände und Bewegungsjournal', 'Stocks et journal des mouvements'],
            'WMSENT.UI.stock.subtitle' => ['Giacenza per articolo, ubicazione e lotto; registro immutabile dei movimenti.', 'Stock by item, bin and lot; the immutable movement ledger.', 'Bestand nach Artikel, Lagerplatz und Charge; unveränderliches Bewegungsjournal.', 'Stock par article, emplacement et lot ; journal immuable des mouvements.'],
            'WMSENT.UI.stock.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'WMSENT.UI.stock.availableOnly' => ['Solo disponibile', 'Available only', 'Nur verfügbar', 'Disponible uniquement'],
            'WMSENT.UI.stock.counting' => ['Inventari e conteggi ciclici', 'Counts and cycle counting', 'Inventuren und Zykluszählung', 'Inventaires et comptages cycliques'],
            'WMSENT.UI.stock.replenishment' => ['Rifornimenti', 'Replenishment', 'Nachschub', 'Réapprovisionnement'],
            'WMSENT.UI.stock.balances' => ['Giacenze', 'Balances', 'Bestände', 'Stocks'],
            'WMSENT.UI.stock.ledger' => ['Registro movimenti', 'Movement ledger', 'Bewegungsjournal', 'Journal des mouvements'],
            'WMSENT.UI.stock.onHand' => ['Fisica', 'On hand', 'Physisch', 'Physique'],
            'WMSENT.UI.stock.reserved' => ['Riservata', 'Reserved', 'Reserviert', 'Réservé'],
            'WMSENT.UI.stock.available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'WMSENT.UI.stock.empty' => ['Nessuna giacenza con questi filtri.', 'No stock matches these filters.', 'Kein Bestand zu diesen Filtern.', 'Aucun stock pour ces filtres.'],
            'WMSENT.UI.stock.emptyLedger' => ['Nessun movimento con questi filtri.', 'No movement matches these filters.', 'Keine Bewegung zu diesen Filtern.', 'Aucun mouvement pour ces filtres.'],
            'WMSENT.UI.stock.movementType' => ['Tipo di movimento', 'Movement type', 'Bewegungsart', 'Type de mouvement'],
            'WMSENT.UI.stock.from' => ['Da', 'From', 'Von', 'De'],
            'WMSENT.UI.stock.to' => ['A', 'To', 'Nach', 'Vers'],
            'WMSENT.UI.stock.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dispatch(): array
    {
        return [
            'WMSENT.UI.dispatch.title' => ['Corrieri, spedizioni e borderò', 'Carriers, shipments and manifests', 'Frachtführer, Sendungen und Manifeste', 'Transporteurs, expéditions et manifestes'],
            'WMSENT.UI.dispatch.subtitle' => ['Servizi dei corrieri con tariffe, spedizioni dalle unità in staging, etichette e chiusura del borderò.', 'Carrier services with rates, shipments from staged units, labels and the manifest closing.', 'Frachtführer-Services mit Tarifen, Sendungen aus bereitgestellten Einheiten, Etiketten und Manifest-Abschluss.', 'Services des transporteurs avec tarifs, expéditions depuis les unités en préparation, étiquettes et clôture du manifeste.'],
            'WMSENT.UI.dispatch.shipments' => ['Spedizioni', 'Shipments', 'Sendungen', 'Expéditions'],
            'WMSENT.UI.dispatch.manifests' => ['Borderò', 'Manifests', 'Manifeste', 'Manifestes'],
            'WMSENT.UI.dispatch.services' => ['Servizi dei corrieri', 'Carrier services', 'Frachtführer-Services', 'Services des transporteurs'],
            'WMSENT.UI.dispatch.newShipment' => ['Nuova spedizione', 'New shipment', 'Neue Sendung', 'Nouvelle expédition'],
            'WMSENT.UI.dispatch.stagedCount' => ['{count} unità in staging', '{count} staged units', '{count} bereitgestellte Einheiten', '{count} unités en préparation'],
            'WMSENT.UI.dispatch.shipment' => ['Spedizione', 'Shipment', 'Sendung', 'Expédition'],
            'WMSENT.UI.dispatch.service' => ['Servizio', 'Service', 'Service', 'Service'],
            'WMSENT.UI.dispatch.carrier' => ['Corriere', 'Carrier', 'Frachtführer', 'Transporteur'],
            'WMSENT.UI.dispatch.recipient' => ['Destinatario', 'Recipient', 'Empfänger', 'Destinataire'],
            'WMSENT.UI.dispatch.packages' => ['Colli + pallet', 'Parcels + pallets', 'Pakete + Paletten', 'Colis + palettes'],
            'WMSENT.UI.dispatch.chargeable' => ['Peso tassabile', 'Chargeable weight', 'Frachtpflichtiges Gewicht', 'Poids taxable'],
            'WMSENT.UI.dispatch.cost' => ['Costo stimato', 'Estimated cost', 'Geschätzte Kosten', 'Coût estimé'],
            'WMSENT.UI.dispatch.tracking' => ['Tracking', 'Tracking', 'Tracking', 'Suivi'],
            'WMSENT.UI.dispatch.dispatch' => ['Conferma partenza', 'Confirm departure', 'Abfahrt bestätigen', 'Confirmer le départ'],
            'WMSENT.UI.dispatch.confirmDispatch' => ['Confermare la partenza? La merce in staging esce dal magazzino.', 'Confirm the departure? The staged stock leaves the warehouse.', 'Abfahrt bestätigen? Der bereitgestellte Bestand verlässt das Lager.', 'Confirmer le départ ? Le stock en préparation quitte l’entrepôt.'],
            'WMSENT.UI.dispatch.noShipments' => ['Nessuna spedizione.', 'No shipment.', 'Keine Sendung.', 'Aucune expédition.'],
            'WMSENT.UI.dispatch.shipmentCreated' => ['Spedizione creata.', 'The shipment was created.', 'Die Sendung wurde erstellt.', 'L’expédition a été créée.'],
            'WMSENT.UI.dispatch.shipmentDispatched' => ['Spedizione partita: lo stock è uscito dal magazzino.', 'Shipment dispatched: the stock left the warehouse.', 'Sendung abgefertigt: der Bestand hat das Lager verlassen.', 'Expédition partie : le stock a quitté l’entrepôt.'],
            'WMSENT.UI.dispatch.shipmentCancelled' => ['Spedizione annullata.', 'The shipment was cancelled.', 'Die Sendung wurde storniert.', 'L’expédition a été annulée.'],
            'WMSENT.UI.dispatch.stagedUnits' => ['Unità in staging', 'Staged units', 'Bereitgestellte Einheiten', 'Unités en préparation'],
            'WMSENT.UI.dispatch.address' => ['Indirizzo', 'Address', 'Adresse', 'Adresse'],
            'WMSENT.UI.dispatch.postalCode' => ['CAP', 'Postal code', 'Postleitzahl', 'Code postal'],
            'WMSENT.UI.dispatch.city' => ['Città', 'City', 'Ort', 'Ville'],
            'WMSENT.UI.dispatch.country' => ['Paese (ISO 2)', 'Country (ISO 2)', 'Land (ISO 2)', 'Pays (ISO 2)'],
            'WMSENT.UI.dispatch.rateZone' => ['Zona tariffaria', 'Rate zone', 'Tarifzone', 'Zone tarifaire'],
            'WMSENT.UI.dispatch.manifest' => ['Borderò', 'Manifest', 'Manifest', 'Manifeste'],
            'WMSENT.UI.dispatch.closeManifest' => ['Chiudi il borderò di oggi', 'Close today’s manifest', 'Manifest von heute abschliessen', 'Clôturer le manifeste du jour'],
            'WMSENT.UI.dispatch.confirmClose' => ['Chiudere il borderò con tutte le spedizioni etichettate del corriere?', 'Close the manifest with all labelled shipments of the carrier?', 'Das Manifest mit allen etikettierten Sendungen des Frachtführers abschliessen?', 'Clôturer le manifeste avec toutes les expéditions étiquetées du transporteur ?'],
            'WMSENT.UI.dispatch.manifestClosed' => ['Borderò chiuso.', 'The manifest was closed.', 'Das Manifest wurde abgeschlossen.', 'Le manifeste a été clôturé.'],
            'WMSENT.UI.dispatch.manifestDispatched' => ['Borderò partito: tutte le spedizioni sono uscite.', 'Manifest dispatched: all its shipments left.', 'Manifest abgefertigt: alle Sendungen sind abgegangen.', 'Manifeste parti : toutes les expéditions sont parties.'],
            'WMSENT.UI.dispatch.dispatchAll' => ['Conferma partenza di tutte', 'Dispatch all', 'Alle abfertigen', 'Tout expédier'],
            'WMSENT.UI.dispatch.confirmDispatchAll' => ['Confermare la partenza di tutte le spedizioni del borderò?', 'Confirm the departure of all shipments of the manifest?', 'Abfahrt aller Sendungen des Manifests bestätigen?', 'Confirmer le départ de toutes les expéditions du manifeste ?'],
            'WMSENT.UI.dispatch.noManifests' => ['Nessun borderò.', 'No manifest.', 'Kein Manifest.', 'Aucun manifeste.'],
            'WMSENT.UI.dispatch.weight' => ['Peso (kg)', 'Weight (kg)', 'Gewicht (kg)', 'Poids (kg)'],
            'WMSENT.UI.dispatch.newService' => ['Nuovo servizio', 'New service', 'Neuer Service', 'Nouveau service'],
            'WMSENT.UI.dispatch.noServices' => ['Nessun servizio configurato.', 'No service configured.', 'Kein Service konfiguriert.', 'Aucun service configuré.'],
            'WMSENT.UI.dispatch.cutoff' => ['Cut-off', 'Cut-off', 'Cut-off', 'Cut-off'],
            'WMSENT.UI.dispatch.divisor' => ['Divisore volumetrico (cm³/kg)', 'Volumetric divisor (cm³/kg)', 'Volumetrischer Teiler (cm³/kg)', 'Diviseur volumétrique (cm³/kg)'],
            'WMSENT.UI.dispatch.rates' => ['Tariffe per zona e peso', 'Rates by zone and weight', 'Tarife nach Zone und Gewicht', 'Tarifs par zone et poids'],
            'WMSENT.UI.dispatch.confirmDeleteService' => ['Eliminare questo servizio?', 'Delete this service?', 'Diesen Service löschen?', 'Supprimer ce service ?'],
            'WMSENT.UI.dispatch.serviceSaved' => ['Servizio salvato.', 'The service was saved.', 'Der Service wurde gespeichert.', 'Le service a été enregistré.'],
            'WMSENT.UI.dispatch.serviceDeleted' => ['Servizio eliminato.', 'The service was deleted.', 'Der Service wurde gelöscht.', 'Le service a été supprimé.'],
            'WMSENT.UI.dispatch.code' => ['Codice', 'Code', 'Code', 'Code'],
            'WMSENT.UI.dispatch.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'WMSENT.UI.dispatch.maxWeight' => ['Peso massimo tassabile (kg)', 'Maximum chargeable weight (kg)', 'Maximales frachtpflichtiges Gewicht (kg)', 'Poids taxable maximal (kg)'],
            'WMSENT.UI.dispatch.transitDays' => ['Giorni di transito', 'Transit days', 'Transittage', 'Jours de transit'],
            'WMSENT.UI.dispatch.currency' => ['Valuta (ISO 3)', 'Currency (ISO 3)', 'Währung (ISO 3)', 'Devise (ISO 3)'],
            'WMSENT.UI.dispatch.trackingUrl' => ['Modello URL di tracking', 'Tracking URL template', 'Tracking-URL-Vorlage', 'Modèle d’URL de suivi'],
            'WMSENT.UI.dispatch.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'WMSENT.UI.dispatch.zone' => ['Zona', 'Zone', 'Zone', 'Zone'],
            'WMSENT.UI.dispatch.upToKg' => ['Fino a (kg)', 'Up to (kg)', 'Bis (kg)', 'Jusqu’à (kg)'],
            'WMSENT.UI.dispatch.price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'WMSENT.UI.dispatch.addRate' => ['Aggiungi tariffa', 'Add rate', 'Tarif hinzufügen', 'Ajouter un tarif'],
        ];
    }
}
