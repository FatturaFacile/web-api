<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the wave and batch picking optimization screens (Mod 056): navigation and page titles, the wave console with the
 * planner and its preview, the wave detail with the serpentine route map, the guided pick execution with the short pick declaration,
 * the packing workbench and the settings of rules, carts and stations.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (SSCC, ZPL, PDF, DDT) stay untranslated. Placeholders are written {name}. The enumeration labels are the
 * WMSPICK.V.* keys; the texts of the API (errors, printed documents) come from the lang/wms_picking.php files of the API.
 */
final class WavePickingUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::values(),
            self::general(),
            self::console(),
            self::detail(),
            self::execution(),
            self::packing(),
            self::settings(),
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
            'NAV.WMS_PICKING' => ['Picking', 'Picking', 'Kommissionierung', 'Préparation de commandes'],
            'NAV.WMS_PACKING' => ['Imballaggio', 'Packing', 'Verpackung', 'Emballage'],
            'NAV.WMS_PICKING_WAVES' => ['Wave di picking', 'Picking waves', 'Kommissionierwellen', 'Vagues de préparation'],
            'NAV.WMS_PICKING_WAVE' => ['Dettaglio wave', 'Wave detail', 'Wellendetail', 'Détail de la vague'],
            'NAV.WMS_PICKING_EXECUTE' => ['Esecuzione picking', 'Pick execution', 'Kommissionierung ausführen', 'Exécution du picking'],
            'NAV.WMS_PICKING_SETTINGS' => ['Impostazioni picking', 'Picking settings', 'Kommissioniereinstellungen', 'Paramètres du picking'],
            'NAV.WMS_PACKING_WORKBENCH' => ['Postazione di imballaggio', 'Packing workbench', 'Packplatz', 'Poste d’emballage'],
            'PAGE_TITLE.WMS_PICKING_WAVES' => ['Wave e batch picking', 'Wave and batch picking', 'Wellen- und Batch-Kommissionierung', 'Picking par vagues et par lots'],
            'PAGE_TITLE.WMS_PICKING_WAVE' => ['Dettaglio wave di picking', 'Picking wave detail', 'Details der Kommissionierwelle', 'Détail de la vague de préparation'],
            'PAGE_TITLE.WMS_PICKING_EXECUTE' => ['Esecuzione guidata del picking', 'Guided pick execution', 'Geführte Kommissionierung', 'Exécution guidée du picking'],
            'PAGE_TITLE.WMS_PICKING_SETTINGS' => ['Regole di wave, carrelli e postazioni', 'Wave rules, carts and stations', 'Wellenregeln, Wagen und Stationen', 'Règles de vague, chariots et postes'],
            'PAGE_TITLE.WMS_PACKING_WORKBENCH' => ['Postazione di imballaggio', 'Packing workbench', 'Packplatz', 'Poste d’emballage'],
        ];
    }

    /**
     * Labels of the enumeration values (WMSPICK.V.<value>).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'WMSPICK.V.wave' => ['Wave', 'Wave', 'Welle', 'Vague'],
            'WMSPICK.V.batch' => ['Batch', 'Batch', 'Batch', 'Lot'],
            'WMSPICK.V.cluster' => ['Cluster (carrello)', 'Cluster (cart)', 'Cluster (Wagen)', 'Cluster (chariot)'],
            'WMSPICK.V.zone' => ['Per zona', 'Zone', 'Zonenweise', 'Par zone'],
            'WMSPICK.V.draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'WMSPICK.V.released' => ['Rilasciata', 'Released', 'Freigegeben', 'Libérée'],
            'WMSPICK.V.in_progress' => ['In corso', 'In progress', 'In Bearbeitung', 'En cours'],
            'WMSPICK.V.partially_picked' => ['Prelevata in parte', 'Partially picked', 'Teilweise kommissioniert', 'Partiellement préparée'],
            'WMSPICK.V.picked' => ['Prelevata', 'Picked', 'Kommissioniert', 'Préparée'],
            'WMSPICK.V.packing' => ['In imballaggio', 'Packing', 'In Verpackung', 'En emballage'],
            'WMSPICK.V.completed' => ['Completata', 'Completed', 'Abgeschlossen', 'Terminée'],
            'WMSPICK.V.cancelled' => ['Annullata', 'Cancelled', 'Storniert', 'Annulée'],
            'WMSPICK.V.pending' => ['Da fare', 'Pending', 'Offen', 'À faire'],
            'WMSPICK.V.picking' => ['In prelievo', 'Picking', 'In Kommissionierung', 'En préparation'],
            'WMSPICK.V.staged' => ['In consolidamento', 'Consolidating', 'In Konsolidierung', 'En consolidation'],
            'WMSPICK.V.packed' => ['Imballato', 'Packed', 'Verpackt', 'Emballé'],
            'WMSPICK.V.short_picked' => ['Prelevato in difetto', 'Short picked', 'Mindermenge kommissioniert', 'Préparé en défaut'],
            'WMSPICK.V.skipped' => ['Saltato', 'Skipped', 'Übersprungen', 'Ignoré'],
            'WMSPICK.V.out_of_stock' => ['Merce assente', 'Out of stock', 'Ware nicht vorhanden', 'Marchandise absente'],
            'WMSPICK.V.damaged' => ['Merce danneggiata', 'Damaged', 'Ware beschädigt', 'Marchandise endommagée'],
            'WMSPICK.V.missing_location' => ['Ubicazione non trovata', 'Location not found', 'Lagerplatz nicht gefunden', 'Emplacement introuvable'],
            'WMSPICK.V.other' => ['Altro', 'Other', 'Anderes', 'Autre'],
            'WMSPICK.V.available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'WMSPICK.V.in_use' => ['In uso', 'In use', 'In Verwendung', 'En service'],
            'WMSPICK.V.maintenance' => ['In manutenzione', 'Under maintenance', 'In Wartung', 'En maintenance'],
            'WMSPICK.V.manual' => ['Manuale', 'Manual', 'Manuell', 'Manuel'],
            'WMSPICK.V.serial_bridge' => ['Bilancia seriale (bridge)', 'Serial scale (bridge)', 'Serielle Waage (Bridge)', 'Balance série (passerelle)'],
            'WMSPICK.V.network_tcp' => ['Bilancia di rete (TCP)', 'Network scale (TCP)', 'Netzwerkwaage (TCP)', 'Balance réseau (TCP)'],
            'WMSPICK.V.theoretical' => ['Peso teorico', 'Theoretical weight', 'Theoretisches Gewicht', 'Poids théorique'],
            'WMSPICK.V.scale' => ['Bilancia', 'Scale', 'Waage', 'Balance'],
            'WMSPICK.V.all' => ['Tutte', 'All', 'Alle', 'Toutes'],
            'WMSPICK.V.express' => ['Espressa', 'Express', 'Express', 'Express'],
            'WMSPICK.V.standard' => ['Standard', 'Standard', 'Standard', 'Standard'],
            'WMSPICK.V.economy' => ['Economica', 'Economy', 'Economy', 'Économique'],
            'WMSPICK.V.open' => ['Aperto', 'Open', 'Offen', 'Ouvert'],
            'WMSPICK.V.weighing' => ['In pesatura', 'Weighing', 'In Wägung', 'En pesée'],
            'WMSPICK.V.closed' => ['Chiuso', 'Closed', 'Geschlossen', 'Fermé'],
            'WMSPICK.V.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'WMSPICK.V.inactive' => ['Non attiva', 'Inactive', 'Inaktiv', 'Inactive'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'WMSPICK.UI.error.unknown' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut.', 'L’opération a échoué. Réessayez.'],
            'WMSPICK.UI.action.cancel' => ['Annulla', 'Cancel', 'Stornieren', 'Annuler'],
            'WMSPICK.UI.action.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'WMSPICK.UI.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'WMSPICK.UI.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'WMSPICK.UI.action.execute' => ['Esegui', 'Execute', 'Ausführen', 'Exécuter'],
            'WMSPICK.UI.action.pack' => ['Imballa', 'Pack', 'Verpacken', 'Emballer'],
            'WMSPICK.UI.action.printPickList' => ['Stampa lista di prelievo', 'Print pick list', 'Pickliste drucken', 'Imprimer la liste de prélèvement'],
            'WMSPICK.UI.action.recalculate' => ['Ricalcola percorso', 'Recalculate route', 'Route neu berechnen', 'Recalculer le parcours'],
            'WMSPICK.UI.action.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'WMSPICK.UI.action.release' => ['Rilascia', 'Release', 'Freigeben', 'Libérer'],
            'WMSPICK.UI.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'WMSPICK.UI.column.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'WMSPICK.UI.column.destination' => ['Destinazione', 'Destination', 'Ziel', 'Destination'],
            'WMSPICK.UI.column.distance' => ['Distanza', 'Distance', 'Distanz', 'Distance'],
            'WMSPICK.UI.column.handoff' => ['Passaggio', 'Hand-off', 'Übergabe', 'Passage'],
            'WMSPICK.UI.column.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'WMSPICK.UI.column.lines' => ['Righe', 'Lines', 'Positionen', 'Lignes'],
            'WMSPICK.UI.column.location' => ['Ubicazione', 'Location', 'Lagerplatz', 'Emplacement'],
            'WMSPICK.UI.column.operator' => ['Operatore', 'Operator', 'Bediener', 'Opérateur'],
            'WMSPICK.UI.column.order' => ['Ordine', 'Order', 'Auftrag', 'Commande'],
            'WMSPICK.UI.column.ordered' => ['Ordinato', 'Ordered', 'Bestellt', 'Commandé'],
            'WMSPICK.UI.column.orders' => ['Ordini', 'Orders', 'Aufträge', 'Commandes'],
            'WMSPICK.UI.column.packed' => ['Imballato', 'Packed', 'Verpackt', 'Emballé'],
            'WMSPICK.UI.column.picked' => ['Prelevato', 'Picked', 'Kommissioniert', 'Préparé'],
            'WMSPICK.UI.column.progress' => ['Avanzamento', 'Progress', 'Fortschritt', 'Avancement'],
            'WMSPICK.UI.column.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'WMSPICK.UI.column.remaining' => ['Residuo', 'Remaining', 'Rest', 'Reste'],
            'WMSPICK.UI.column.shortage' => ['Carenza', 'Shortage', 'Fehlmenge', 'Manque'],
            'WMSPICK.UI.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'WMSPICK.UI.column.strategy' => ['Strategia', 'Strategy', 'Strategie', 'Stratégie'],
            'WMSPICK.UI.column.tote' => ['Contenitore', 'Tote', 'Behälter', 'Bac'],
            'WMSPICK.UI.column.units' => ['Unità', 'Units', 'Einheiten', 'Unités'],
            'WMSPICK.UI.column.wave' => ['Wave', 'Wave', 'Welle', 'Vague'],
            'WMSPICK.UI.column.zone' => ['Zona', 'Zone', 'Zone', 'Zone'],
            'WMSPICK.UI.confirm.cancelWave' => ['Annullare la wave? Le riserve di magazzino saranno rilasciate.', 'Cancel the wave? The stock reservations will be released.', 'Welle stornieren? Die Lagerreservierungen werden freigegeben.', 'Annuler la vague ? Les réservations de stock seront libérées.'],
            'WMSPICK.UI.confirm.delete' => ['Eliminare definitivamente?', 'Delete permanently?', 'Endgültig löschen?', 'Supprimer définitivement ?'],
            'WMSPICK.UI.confirm.deleteWave' => ['Eliminare la wave in bozza?', 'Delete the draft wave?', 'Die Entwurfswelle löschen?', 'Supprimer la vague brouillon ?'],
            'WMSPICK.UI.field.active' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'WMSPICK.UI.field.autoRelease' => ['Rilascio automatico', 'Automatic release', 'Automatische Freigabe', 'Libération automatique'],
            'WMSPICK.UI.field.barcode' => ['Codice a barre', 'Barcode', 'Barcode', 'Code-barres'],
            'WMSPICK.UI.field.carriers' => ['Vettori', 'Carriers', 'Frachtführer', 'Transporteurs'],
            'WMSPICK.UI.field.cart' => ['Carrello', 'Cart', 'Wagen', 'Chariot'],
            'WMSPICK.UI.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'WMSPICK.UI.field.countries' => ['Paesi (codici, separati da virgola)', 'Countries (codes, comma separated)', 'Länder (Codes, durch Komma getrennt)', 'Pays (codes, séparés par une virgule)'],
            'WMSPICK.UI.field.customer' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'WMSPICK.UI.field.cutoff' => ['Orario limite', 'Cut-off time', 'Annahmeschluss', 'Heure limite'],
            'WMSPICK.UI.field.deliveryFrom' => ['Consegna dal', 'Delivery from', 'Lieferung ab', 'Livraison du'],
            'WMSPICK.UI.field.deliveryPriority' => ['Priorità di consegna', 'Delivery priority', 'Lieferpriorität', 'Priorité de livraison'],
            'WMSPICK.UI.field.deliveryTo' => ['Consegna al', 'Delivery to', 'Lieferung bis', 'Livraison au'],
            'WMSPICK.UI.field.docPrinter' => ['Stampante documenti', 'Document printer', 'Dokumentendrucker', 'Imprimante de documents'],
            'WMSPICK.UI.field.labelPrinter' => ['Stampante etichette', 'Label printer', 'Etikettendrucker', 'Imprimante d’étiquettes'],
            'WMSPICK.UI.field.maxLines' => ['Righe massime per wave', 'Maximum lines per wave', 'Maximale Positionen je Welle', 'Lignes maximum par vague'],
            'WMSPICK.UI.field.maxOrders' => ['Ordini massimi per wave', 'Maximum orders per wave', 'Maximale Aufträge je Welle', 'Commandes maximum par vague'],
            'WMSPICK.UI.field.maxWeight' => ['Peso massimo (kg)', 'Maximum weight (kg)', 'Maximalgewicht (kg)', 'Poids maximum (kg)'],
            'WMSPICK.UI.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'WMSPICK.UI.field.operator' => ['Operatore', 'Operator', 'Bediener', 'Opérateur'],
            'WMSPICK.UI.field.postalPrefixes' => ['Prefissi CAP (separati da virgola)', 'Postal code prefixes (comma separated)', 'PLZ-Präfixe (durch Komma getrennt)', 'Préfixes de code postal (séparés par une virgule)'],
            'WMSPICK.UI.field.priority' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'WMSPICK.UI.field.productLine' => ['Categoria prodotto', 'Product category', 'Produktkategorie', 'Catégorie de produit'],
            'WMSPICK.UI.field.rule' => ['Regola di wave', 'Wave rule', 'Wellenregel', 'Règle de vague'],
            'WMSPICK.UI.field.scaleEndpoint' => ['Indirizzo della bilancia', 'Scale address', 'Adresse der Waage', 'Adresse de la balance'],
            'WMSPICK.UI.field.scaleMode' => ['Modalità bilancia', 'Scale mode', 'Waagenmodus', 'Mode de la balance'],
            'WMSPICK.UI.field.shippingZone' => ['Zona di spedizione', 'Shipping zone', 'Versandzone', 'Zone d’expédition'],
            'WMSPICK.UI.field.singleLine' => ['Solo ordini a riga singola', 'Single-line orders only', 'Nur Einzelpositionsaufträge', 'Commandes à une seule ligne'],
            'WMSPICK.UI.field.slotCount' => ['Scomparti', 'Compartments', 'Fächer', 'Compartiments'],
            'WMSPICK.UI.field.station' => ['Postazione', 'Station', 'Station', 'Poste'],
            'WMSPICK.UI.field.strategy' => ['Strategia di picking', 'Picking strategy', 'Kommissionierstrategie', 'Stratégie de picking'],
            'WMSPICK.UI.field.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'WMSPICK.UI.filter.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'WMSPICK.UI.filter.search' => ['Cerca per numero di wave', 'Search by wave number', 'Nach Wellennummer suchen', 'Rechercher par numéro de vague'],
            'WMSPICK.UI.kpi.assigned' => ['Assegnata a', 'Assigned to', 'Zugewiesen an', 'Affectée à'],
            'WMSPICK.UI.kpi.lines' => ['Righe', 'Lines', 'Positionen', 'Lignes'],
            'WMSPICK.UI.kpi.orders' => ['Ordini', 'Orders', 'Aufträge', 'Commandes'],
            'WMSPICK.UI.kpi.saved' => ['Percorso risparmiato', 'Walk saved', 'Eingesparter Weg', 'Parcours économisé'],
            'WMSPICK.UI.kpi.slots' => ['Scomparti del carrello', 'Cart compartments', 'Wagenfächer', 'Compartiments du chariot'],
            'WMSPICK.UI.kpi.tasks' => ['Attività', 'Tasks', 'Aufgaben', 'Tâches'],
            'WMSPICK.UI.kpi.units' => ['Unità', 'Units', 'Einheiten', 'Unités'],
            'WMSPICK.UI.kpi.walk' => ['Percorso stimato', 'Estimated walk', 'Geschätzter Weg', 'Parcours estimé'],
            'WMSPICK.UI.kpi.weight' => ['Peso', 'Weight', 'Gewicht', 'Poids'],
            'WMSPICK.UI.map.depot' => ['Partenza', 'Depot', 'Start', 'Départ'],
            'WMSPICK.UI.map.label' => ['Schema del magazzino con il percorso serpentina di prelievo', 'Warehouse floor plan with the serpentine pick route', 'Lagerplan mit der Serpentinen-Pickroute', 'Plan de l’entrepôt avec le parcours de prélèvement en serpentin'],
            'WMSPICK.UI.map.step' => ['Tappa', 'Stop', 'Halt', 'Étape'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function console(): array
    {
        return [
            'WMSPICK.UI.waves.subtitle' => ['Pianifica, simula e rilascia le wave di picking', 'Plan, simulate and release the picking waves', 'Kommissionierwellen planen, simulieren und freigeben', 'Planifiez, simulez et libérez les vagues de picking'],
            'WMSPICK.UI.waves.list' => ['Wave', 'Waves', 'Wellen', 'Vagues'],
            'WMSPICK.UI.waves.empty' => ['Nessuna wave trovata', 'No waves found', 'Keine Wellen gefunden', 'Aucune vague trouvée'],
            'WMSPICK.UI.waves.generated' => ['Wave {number} creata', 'Wave {number} created', 'Welle {number} erstellt', 'Vague {number} créée'],
            'WMSPICK.UI.waves.released' => ['Wave {number} rilasciata', 'Wave {number} released', 'Welle {number} freigegeben', 'Vague {number} libérée'],
            'WMSPICK.UI.waves.cancelled' => ['Wave {number} annullata', 'Wave {number} cancelled', 'Welle {number} storniert', 'Vague {number} annulée'],
            'WMSPICK.UI.waves.deleted' => ['Wave {number} eliminata', 'Wave {number} deleted', 'Welle {number} gelöscht', 'Vague {number} supprimée'],
            'WMSPICK.UI.waves.assigned' => ['Wave {number} assegnata', 'Wave {number} assigned', 'Welle {number} zugewiesen', 'Vague {number} affectée'],
            'WMSPICK.UI.planner.title' => ['Nuova wave', 'New wave', 'Neue Welle', 'Nouvelle vague'],
            'WMSPICK.UI.planner.noRule' => ['Nessuna regola (filtri manuali)', 'No rule (manual filters)', 'Keine Regel (manuelle Filter)', 'Aucune règle (filtres manuels)'],
            'WMSPICK.UI.planner.preview' => ['Simula wave', 'Simulate wave', 'Welle simulieren', 'Simuler la vague'],
            'WMSPICK.UI.strategyHelp.wave' => ['Un unico percorso per tutti gli ordini, una riga di prelievo per riga ordine.', 'One route for all orders, one pick line per order line.', 'Eine Route für alle Aufträge, eine Pickposition je Auftragsposition.', 'Un seul parcours pour toutes les commandes, une ligne de prélèvement par ligne de commande.'],
            'WMSPICK.UI.strategyHelp.batch' => ['Le righe uguali (articolo, ubicazione, lotto) sono prelevate una volta sola e poi smistate sugli ordini.', 'Identical lines (item, location, lot) are picked once and sorted to the orders afterwards.', 'Gleiche Positionen (Artikel, Lagerplatz, Charge) werden einmal kommissioniert und danach auf die Aufträge verteilt.', 'Les lignes identiques (article, emplacement, lot) sont prélevées une fois puis réparties sur les commandes.'],
            'WMSPICK.UI.strategyHelp.cluster' => ['Prelievo su carrello: uno scomparto per ordine, nessuno smistamento successivo.', 'Pick to cart: one compartment per order, no sorting afterwards.', 'Kommissionierung auf Wagen: ein Fach je Auftrag, keine spätere Sortierung.', 'Prélèvement sur chariot : un compartiment par commande, aucun tri ensuite.'],
            'WMSPICK.UI.strategyHelp.zone' => ['Un’attività per zona con passaggio sequenziale; il consolidamento avviene in imballaggio.', 'One task per zone with a sequential hand-off; the consolidation happens at packing.', 'Eine Aufgabe je Zone mit sequenzieller Übergabe; die Konsolidierung erfolgt beim Verpacken.', 'Une tâche par zone avec passage séquentiel ; la consolidation se fait à l’emballage.'],
            'WMSPICK.UI.preview.title' => ['Simulazione della wave', 'Wave simulation', 'Wellensimulation', 'Simulation de la vague'],
            'WMSPICK.UI.preview.walk' => ['Percorso a piedi', 'Walking distance', 'Gehstrecke', 'Distance à pied'],
            'WMSPICK.UI.preview.optimised' => ['con il percorso ottimizzato', 'with the optimised route', 'mit der optimierten Route', 'avec le parcours optimisé'],
            'WMSPICK.UI.preview.baseline' => ['preparando un ordine alla volta', 'picking one order at a time', 'bei Kommissionierung Auftrag für Auftrag', 'en préparant une commande à la fois'],
            'WMSPICK.UI.preview.saved' => ['Percorso risparmiato', 'Walk saved', 'Eingesparter Weg', 'Parcours économisé'],
            'WMSPICK.UI.preview.empty' => ['Nessun ordine corrisponde ai filtri.', 'No order matches the filters.', 'Kein Auftrag entspricht den Filtern.', 'Aucune commande ne correspond aux filtres.'],
            'WMSPICK.UI.preview.partial' => ['Parziale', 'Partial', 'Teilweise', 'Partielle'],
            'WMSPICK.UI.preview.skipped' => ['Ordini esclusi', 'Excluded orders', 'Ausgeschlossene Aufträge', 'Commandes exclues'],
            'WMSPICK.UI.preview.skip.max_lines' => ['limite di righe raggiunto', 'line limit reached', 'Positionslimit erreicht', 'limite de lignes atteinte'],
            'WMSPICK.UI.preview.skip.max_weight' => ['limite di peso raggiunto', 'weight limit reached', 'Gewichtslimit erreicht', 'limite de poids atteinte'],
            'WMSPICK.UI.preview.skip.no_stock' => ['nessuna giacenza disponibile', 'no stock available', 'kein Bestand verfügbar', 'aucun stock disponible'],
            'WMSPICK.UI.preview.confirm' => ['Crea la wave', 'Create the wave', 'Welle erstellen', 'Créer la vague'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function detail(): array
    {
        return [
            'WMSPICK.UI.detail.subtitle' => ['Percorso, ordini e attività della wave', 'Route, orders and tasks of the wave', 'Route, Aufträge und Aufgaben der Welle', 'Parcours, commandes et tâches de la vague'],
            'WMSPICK.UI.detail.tabRoute' => ['Percorso', 'Route', 'Route', 'Parcours'],
            'WMSPICK.UI.detail.tabOrders' => ['Ordini e scomparti', 'Orders and compartments', 'Aufträge und Fächer', 'Commandes et compartiments'],
            'WMSPICK.UI.detail.tabTasks' => ['Attività', 'Tasks', 'Aufgaben', 'Tâches'],
            'WMSPICK.UI.detail.tabZones' => ['Zone e passaggi', 'Zones and hand-offs', 'Zonen und Übergaben', 'Zones et passages'],
            'WMSPICK.UI.detail.task' => ['Attività', 'Task', 'Aufgabe', 'Tâche'],
            'WMSPICK.UI.detail.releasedDone' => ['Wave rilasciata.', 'Wave released.', 'Welle freigegeben.', 'Vague libérée.'],
            'WMSPICK.UI.detail.recalculatedDone' => ['Percorso ricalcolato.', 'Route recalculated.', 'Route neu berechnet.', 'Parcours recalculé.'],
            'WMSPICK.UI.detail.cancelledDone' => ['Wave annullata.', 'Wave cancelled.', 'Welle storniert.', 'Vague annulée.'],
            'WMSPICK.UI.detail.assignedDone' => ['Operatore assegnato.', 'Operator assigned.', 'Bediener zugewiesen.', 'Opérateur affecté.'],
            'WMSPICK.UI.detail.cartAssignedDone' => ['Carrello assegnato.', 'Cart assigned.', 'Wagen zugewiesen.', 'Chariot affecté.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function execution(): array
    {
        return [
            'WMSPICK.UI.exec.subtitle' => ['Un passo alla volta: scansiona ubicazione, articolo e scomparto', 'One stop at a time: scan the location, the item and the compartment', 'Ein Halt nach dem anderen: Lagerplatz, Artikel und Fach scannen', 'Une étape à la fois : scannez l’emplacement, l’article et le compartiment'],
            'WMSPICK.UI.exec.goTo' => ['Vai a', 'Go to', 'Gehe zu', 'Aller à'],
            'WMSPICK.UI.exec.toSlot' => ['Scomparto', 'Compartment', 'Fach', 'Compartiment'],
            'WMSPICK.UI.exec.confirm' => ['Conferma prelievo', 'Confirm pick', 'Pick bestätigen', 'Confirmer le prélèvement'],
            'WMSPICK.UI.exec.skip' => ['Salta', 'Skip', 'Überspringen', 'Ignorer'],
            'WMSPICK.UI.exec.short' => ['Quantità insufficiente', 'Short pick', 'Mindermenge', 'Quantité insuffisante'],
            'WMSPICK.UI.exec.confirmed' => ['Prelievo confermato.', 'Pick confirmed.', 'Pick bestätigt.', 'Prélèvement confirmé.'],
            'WMSPICK.UI.exec.skipped' => ['Tappa saltata, tornerà alla fine.', 'Stop skipped, it will come back at the end.', 'Halt übersprungen, er kommt am Ende wieder.', 'Étape ignorée, elle reviendra à la fin.'],
            'WMSPICK.UI.exec.shortDone' => ['Prelievo in difetto registrato.', 'Short pick recorded.', 'Mindermenge erfasst.', 'Prélèvement en défaut enregistré.'],
            'WMSPICK.UI.exec.reconciled' => ['Rettifica {reference} di {adjusted} unità registrata.', 'Adjustment {reference} of {adjusted} units recorded.', 'Berichtigung {reference} über {adjusted} Einheiten erfasst.', 'Régularisation {reference} de {adjusted} unités enregistrée.'],
            'WMSPICK.UI.exec.finished' => ['Attività completata', 'Task completed', 'Aufgabe abgeschlossen', 'Tâche terminée'],
            'WMSPICK.UI.exec.backToWave' => ['Torna alla wave', 'Back to the wave', 'Zurück zur Welle', 'Retour à la vague'],
            'WMSPICK.UI.exec.step.location' => ['Ubicazione', 'Location', 'Lagerplatz', 'Emplacement'],
            'WMSPICK.UI.exec.step.item' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'WMSPICK.UI.exec.step.slot' => ['Scomparto', 'Compartment', 'Fach', 'Compartiment'],
            'WMSPICK.UI.exec.scanPrompt.location' => ['Scansiona il codice a barre dell’ubicazione', 'Scan the location barcode', 'Barcode des Lagerplatzes scannen', 'Scannez le code-barres de l’emplacement'],
            'WMSPICK.UI.exec.scanPrompt.item' => ['Scansiona il codice a barre dell’articolo', 'Scan the item barcode', 'Barcode des Artikels scannen', 'Scannez le code-barres de l’article'],
            'WMSPICK.UI.exec.scanPrompt.slot' => ['Scansiona il codice a barre dello scomparto', 'Scan the compartment barcode', 'Barcode des Fachs scannen', 'Scannez le code-barres du compartiment'],
            'WMSPICK.UI.exec.scan.wrong_location' => ['Ubicazione sbagliata: vai alla ubicazione indicata.', 'Wrong location: go to the location shown.', 'Falscher Lagerplatz: gehen Sie zum angezeigten Lagerplatz.', 'Mauvais emplacement : allez à l’emplacement indiqué.'],
            'WMSPICK.UI.exec.scan.wrong_item' => ['Articolo sbagliato: non è quello richiesto.', 'Wrong item: it is not the one requested.', 'Falscher Artikel: nicht der angeforderte.', 'Mauvais article : ce n’est pas celui demandé.'],
            'WMSPICK.UI.exec.scan.wrong_slot' => ['Scomparto sbagliato: usa quello indicato.', 'Wrong compartment: use the one shown.', 'Falsches Fach: verwenden Sie das angezeigte.', 'Mauvais compartiment : utilisez celui indiqué.'],
            'WMSPICK.UI.exec.scan.slot_not_required' => ['Questa tappa non richiede lo scomparto.', 'This stop does not need a compartment.', 'Dieser Halt benötigt kein Fach.', 'Cette étape ne nécessite pas de compartiment.'],
            'WMSPICK.UI.exec.scan.unknown_step' => ['Scansione non riconosciuta.', 'Scan not recognised.', 'Scan nicht erkannt.', 'Scan non reconnu.'],
            'WMSPICK.UI.short.title' => ['Quantità insufficiente', 'Short pick', 'Mindermenge', 'Quantité insuffisante'],
            'WMSPICK.UI.short.requested' => ['Richiesta', 'Requested', 'Angefordert', 'Demandée'],
            'WMSPICK.UI.short.found' => ['Quantità trovata', 'Quantity found', 'Gefundene Menge', 'Quantité trouvée'],
            'WMSPICK.UI.short.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'WMSPICK.UI.short.reconciliation' => ['Riconciliazione di magazzino', 'Stock reconciliation', 'Bestandsabgleich', 'Réconciliation du stock'],
            'WMSPICK.UI.short.missing' => ['Mancante', 'Missing', 'Fehlend', 'Manquant'],
            'WMSPICK.UI.short.bookBefore' => ['Giacenza contabile prima', 'Book stock before', 'Buchbestand vorher', 'Stock comptable avant'],
            'WMSPICK.UI.short.adjustment' => ['Rettifica', 'Adjustment', 'Berichtigung', 'Régularisation'],
            'WMSPICK.UI.short.bookAfter' => ['Giacenza contabile dopo', 'Book stock after', 'Buchbestand nachher', 'Stock comptable après'],
            'WMSPICK.UI.short.notice' => ['La rettifica di inventario viene registrata subito e il resto dell’ordine può essere riassegnato.', 'The inventory adjustment is posted immediately and the rest of the order can be re-allocated.', 'Die Bestandsberichtigung wird sofort gebucht und der Rest des Auftrags kann neu zugeteilt werden.', 'La régularisation d’inventaire est comptabilisée immédiatement et le reste de la commande peut être réaffecté.'],
            'WMSPICK.UI.short.preview' => ['Mostra effetto', 'Show effect', 'Auswirkung anzeigen', 'Afficher l’effet'],
            'WMSPICK.UI.short.confirm' => ['Conferma e rettifica', 'Confirm and adjust', 'Bestätigen und berichtigen', 'Confirmer et régulariser'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function packing(): array
    {
        return [
            'WMSPICK.UI.pack.subtitle' => ['Una scansione apre l’ordine, un clic lo chiude con DDT, etichette SSCC e packing list', 'One scan opens the order, one click closes it with delivery note, SSCC labels and packing list', 'Ein Scan öffnet den Auftrag, ein Klick schliesst ihn mit Lieferschein, SSCC-Etiketten und Packliste', 'Un scan ouvre la commande, un clic la clôture avec bon de livraison, étiquettes SSCC et liste de colisage'],
            'WMSPICK.UI.pack.scanPrompt' => ['Scansiona ordine, wave, contenitore o scomparto', 'Scan an order, wave, tote or compartment', 'Auftrag, Welle, Behälter oder Fach scannen', 'Scannez une commande, une vague, un bac ou un compartiment'],
            'WMSPICK.UI.pack.fullscreen' => ['Schermo intero', 'Full screen', 'Vollbild', 'Plein écran'],
            'WMSPICK.UI.pack.deliveryNote' => ['DDT', 'Delivery note', 'Lieferschein', 'Bon de livraison'],
            'WMSPICK.UI.pack.parcels' => ['Colli', 'Parcels', 'Pakete', 'Colis'],
            'WMSPICK.UI.pack.packingList' => ['Packing list', 'Packing list', 'Packliste', 'Liste de colisage'],
            'WMSPICK.UI.pack.nextOrder' => ['Prossimo ordine', 'Next order', 'Nächster Auftrag', 'Commande suivante'],
            'WMSPICK.UI.pack.cancelSession' => ['Annulla imballaggio', 'Cancel packing', 'Verpackung abbrechen', 'Annuler l’emballage'],
            'WMSPICK.UI.pack.sessionCancelled' => ['Imballaggio annullato.', 'Packing cancelled.', 'Verpackung abgebrochen.', 'Emballage annulé.'],
            'WMSPICK.UI.pack.ventilate' => ['Scansiona un articolo per sapere in quale ordine va', 'Scan an item to see which order it goes into', 'Artikel scannen, um den Auftrag zu sehen', 'Scannez un article pour voir dans quelle commande il va'],
            'WMSPICK.UI.pack.addParcel' => ['Aggiungi collo', 'Add parcel', 'Paket hinzufügen', 'Ajouter un colis'],
            'WMSPICK.UI.pack.deleteParcel' => ['Elimina collo', 'Delete parcel', 'Paket löschen', 'Supprimer le colis'],
            'WMSPICK.UI.pack.packaging' => ['Imballo', 'Packaging', 'Verpackung', 'Emballage'],
            'WMSPICK.UI.pack.saveContent' => ['Salva contenuto', 'Save content', 'Inhalt speichern', 'Enregistrer le contenu'],
            'WMSPICK.UI.pack.theoretical' => ['Peso teorico', 'Theoretical weight', 'Theoretisches Gewicht', 'Poids théorique'],
            'WMSPICK.UI.pack.scale' => ['Bilancia', 'Scale', 'Waage', 'Balance'],
            'WMSPICK.UI.pack.scaleOffline' => ['non disponibile', 'not available', 'nicht verfügbar', 'indisponible'],
            'WMSPICK.UI.pack.recorded' => ['Peso registrato', 'Recorded weight', 'Erfasstes Gewicht', 'Poids enregistré'],
            'WMSPICK.UI.pack.useScale' => ['Usa la bilancia', 'Use the scale', 'Waage verwenden', 'Utiliser la balance'],
            'WMSPICK.UI.pack.useTheoretical' => ['Usa il peso teorico', 'Use the theoretical weight', 'Theoretisches Gewicht verwenden', 'Utiliser le poids théorique'],
            'WMSPICK.UI.pack.manualWeight' => ['Peso manuale (kg)', 'Manual weight (kg)', 'Manuelles Gewicht (kg)', 'Poids manuel (kg)'],
            'WMSPICK.UI.pack.saveWeight' => ['Registra peso', 'Record weight', 'Gewicht erfassen', 'Enregistrer le poids'],
            'WMSPICK.UI.pack.parcelClosed' => ['Collo chiuso, etichetta SSCC generata.', 'Parcel closed, SSCC label generated.', 'Paket geschlossen, SSCC-Etikett erzeugt.', 'Colis clôturé, étiquette SSCC générée.'],
            'WMSPICK.UI.pack.orderClosed' => ['Ordine chiuso, DDT emesso.', 'Order closed, delivery note issued.', 'Auftrag abgeschlossen, Lieferschein erstellt.', 'Commande clôturée, bon de livraison émis.'],
            'WMSPICK.UI.pack.labelFormat' => ['Formato etichetta', 'Label format', 'Etikettenformat', 'Format d’étiquette'],
            'WMSPICK.UI.pack.labelZpl' => ['Etichetta ZPL', 'ZPL label', 'ZPL-Etikett', 'Étiquette ZPL'],
            'WMSPICK.UI.pack.labelPdf' => ['Etichetta PDF', 'PDF label', 'PDF-Etikett', 'Étiquette PDF'],
            'WMSPICK.UI.pack.closeOrder' => ['Chiudi ordine, DDT ed etichette', 'Close order, delivery note and labels', 'Auftrag, Lieferschein und Etiketten abschliessen', 'Clôturer commande, bon de livraison et étiquettes'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function settings(): array
    {
        return [
            'WMSPICK.UI.settings.subtitle' => ['Regole di wave, carrelli e postazioni di imballaggio', 'Wave rules, carts and packing stations', 'Wellenregeln, Wagen und Packstationen', 'Règles de vague, chariots et postes d’emballage'],
            'WMSPICK.UI.settings.rules' => ['Regole di wave', 'Wave rules', 'Wellenregeln', 'Règles de vague'],
            'WMSPICK.UI.settings.rule' => ['Regola di wave', 'Wave rule', 'Wellenregel', 'Règle de vague'],
            'WMSPICK.UI.settings.newRule' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'WMSPICK.UI.settings.carts' => ['Carrelli', 'Carts', 'Wagen', 'Chariots'],
            'WMSPICK.UI.settings.cart' => ['Carrello', 'Cart', 'Wagen', 'Chariot'],
            'WMSPICK.UI.settings.newCart' => ['Nuovo carrello', 'New cart', 'Neuer Wagen', 'Nouveau chariot'],
            'WMSPICK.UI.settings.printSlots' => ['Stampa i codici degli scomparti', 'Print the compartment codes', 'Fachcodes drucken', 'Imprimer les codes des compartiments'],
            'WMSPICK.UI.settings.stations' => ['Postazioni', 'Stations', 'Stationen', 'Postes'],
            'WMSPICK.UI.settings.station' => ['Postazione', 'Station', 'Station', 'Poste'],
            'WMSPICK.UI.settings.newStation' => ['Nuova postazione', 'New station', 'Neue Station', 'Nouveau poste'],
            'WMSPICK.UI.settings.saved' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'WMSPICK.UI.settings.deleted' => ['Eliminato.', 'Deleted.', 'Gelöscht.', 'Supprimé.'],
        ];
    }
}
