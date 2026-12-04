<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the logistics screens of the WMS (Epic 153): the carton types and item profiles, the automatic cartonization
 * of the packing workbench, the multi-order pallet consolidation and the live boards of the warehouse dashboard (dock bays,
 * stock alerts, inbound and outbound queues).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (ASN, DDT, LPN, SSCC, SKU) stay untranslated. Placeholders are written {name}. The enumeration labels are
 * the WMSLOG.V.* keys; the texts of the API (errors, notes) come from the lang/wms_picking.php files of the API.
 */
final class WmsLogisticsUiFrontendTranslations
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
            self::cartons(),
            self::cartonization(),
            self::pallets(),
            self::dashboard(),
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
            'NAV.WMS_CARTON_TYPES' => ['Cartoni e profili articolo', 'Cartons and item profiles', 'Kartons und Artikelprofile', 'Cartons et profils d’article'],
            'NAV.WMS_PALLET_BUILDS' => ['Consolidamento bancali', 'Pallet consolidation', 'Palettenkonsolidierung', 'Consolidation de palettes'],
            'PAGE_TITLE.WMS_CARTON_TYPES' => ['Cartoni e profili articolo', 'Cartons and item profiles', 'Kartons und Artikelprofile', 'Cartons et profils d’article'],
            'PAGE_TITLE.WMS_PALLET_BUILDS' => ['Consolidamento bancali multi-ordine', 'Multi-order pallet consolidation', 'Mehrbestellungs-Palettenkonsolidierung', 'Consolidation de palettes multi-commandes'],
        ];
    }

    /**
     * Labels of the values the screens show as tags and select options (WMSLOG.V.<value>).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'WMSLOG.V.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'WMSLOG.V.inactive' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'WMSLOG.V.noDimensions' => ['Senza dimensioni', 'No dimensions', 'Ohne Abmessungen', 'Sans dimensions'],
            'WMSLOG.V.free' => ['Libera', 'Free', 'Frei', 'Libre'],
            'WMSLOG.V.occupied' => ['Occupata', 'Occupied', 'Belegt', 'Occupée'],
            'WMSLOG.V.blocked' => ['Bloccata', 'Blocked', 'Gesperrt', 'Bloquée'],
            'WMSLOG.V.dir_inbound' => ['Ingresso', 'Inbound', 'Wareneingang', 'Entrée'],
            'WMSLOG.V.dir_outbound' => ['Uscita', 'Outbound', 'Warenausgang', 'Sortie'],
            'WMSLOG.V.dir_both' => ['Ingresso e uscita', 'Inbound and outbound', 'Ein- und Ausgang', 'Entrée et sortie'],
            'WMSLOG.V.critical' => ['Critica', 'Critical', 'Kritisch', 'Critique'],
            'WMSLOG.V.low' => ['Sotto scorta', 'Low', 'Niedrig', 'Faible'],
            'WMSLOG.V.overdue' => ['In ritardo', 'Overdue', 'Überfällig', 'En retard'],
            'WMSLOG.V.asn_submitted' => ['Annunciato', 'Announced', 'Angekündigt', 'Annoncé'],
            'WMSLOG.V.asn_receiving' => ['In ricezione', 'Being received', 'Im Wareneingang', 'En réception'],
            'WMSLOG.V.receipt_draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'WMSLOG.V.receipt_pending_tolerance_approval' => ['Attesa approvazione tolleranza', 'Awaiting tolerance approval', 'Wartet auf Toleranzfreigabe', 'En attente d’approbation de tolérance'],
            'WMSLOG.V.receipt_in_quality_inspection' => ['In controllo qualità', 'In quality inspection', 'In Qualitätsprüfung', 'En contrôle qualité'],
            'WMSLOG.V.stage_pick' => ['Da prelevare', 'To pick', 'Zu kommissionieren', 'À prélever'],
            'WMSLOG.V.stage_pack' => ['Da imballare', 'To pack', 'Zu verpacken', 'À emballer'],
            'WMSLOG.V.shipment_draft' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'WMSLOG.V.shipment_labelled' => ['Etichettata', 'Labelled', 'Etikettiert', 'Étiquetée'],
            'WMSLOG.V.shipment_manifested' => ['In distinta', 'On manifest', 'Im Manifest', 'Sur manifeste'],
            'WMSLOG.V.postal_code' => ['CAP e paese', 'Postal code and country', 'PLZ und Land', 'Code postal et pays'],
            'WMSLOG.V.address' => ['Indirizzo completo', 'Whole address', 'Vollständige Adresse', 'Adresse complète'],
            'WMSLOG.V.euro_pallet' => ['Europallet 120 × 80', 'Euro pallet 120 × 80', 'Europalette 120 × 80', 'Palette europe 120 × 80'],
            'WMSLOG.V.industrial_pallet' => ['Bancale industriale 120 × 100', 'Industrial pallet 120 × 100', 'Industriepalette 120 × 100', 'Palette industrielle 120 × 100'],
            'WMSLOG.V.roll_cage' => ['Roll container 80 × 70', 'Roll cage 80 × 70', 'Rollwagen 80 × 70', 'Rolls 80 × 70'],
            'WMSLOG.V.capped' => ['Strato superiore chiuso', 'Top layer closed', 'Oberste Lage geschlossen', 'Couche supérieure fermée'],
            'WMSLOG.V.built' => ['Costruito', 'Built', 'Aufgebaut', 'Constituée'],
            'WMSLOG.V.dissolved' => ['Sciolto', 'Dissolved', 'Aufgelöst', 'Défaite'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'WMSLOG.UI.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'WMSLOG.UI.no' => ['No', 'No', 'Nein', 'Non'],
            'WMSLOG.UI.action.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'WMSLOG.UI.action.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'WMSLOG.UI.action.reset' => ['Azzera', 'Reset', 'Zurücksetzen', 'Réinitialiser'],
            'WMSLOG.UI.action.search' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'WMSLOG.UI.confirm.delete' => ['Eliminare questo elemento?', 'Delete this item?', 'Diesen Eintrag löschen?', 'Supprimer cet élément ?'],
            'WMSLOG.UI.confirm.reset' => ['Azzerare il profilo logistico dell’articolo?', 'Reset the logistic profile of the item?', 'Das Logistikprofil des Artikels zurücksetzen?', 'Réinitialiser le profil logistique de l’article ?'],
            'WMSLOG.UI.column.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'WMSLOG.UI.column.dimensions' => ['Dimensioni (cm)', 'Dimensions (cm)', 'Abmessungen (cm)', 'Dimensions (cm)'],
            'WMSLOG.UI.column.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'WMSLOG.UI.column.volume' => ['Volume', 'Volume', 'Volumen', 'Volume'],
            'WMSLOG.UI.field.code' => ['Codice', 'Code', 'Code', 'Code'],
            'WMSLOG.UI.field.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'WMSLOG.UI.field.length' => ['Lunghezza (cm)', 'Length (cm)', 'Länge (cm)', 'Longueur (cm)'],
            'WMSLOG.UI.field.width' => ['Larghezza (cm)', 'Width (cm)', 'Breite (cm)', 'Largeur (cm)'],
            'WMSLOG.UI.field.height' => ['Altezza (cm)', 'Height (cm)', 'Höhe (cm)', 'Hauteur (cm)'],
            'WMSLOG.UI.field.tare' => ['Tara (kg)', 'Tare (kg)', 'Leergewicht (kg)', 'Tare (kg)'],
            'WMSLOG.UI.field.maxWeight' => ['Peso massimo (kg)', 'Maximum weight (kg)', 'Höchstgewicht (kg)', 'Poids maximal (kg)'],
            'WMSLOG.UI.field.unitCost' => ['Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'],
            'WMSLOG.UI.field.active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'WMSLOG.UI.field.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function cartons(): array
    {
        return [
            'WMSLOG.UI.cartons.subtitle' => [
                'Cartoni da cui la cartonizzazione automatica propone i colli, e dimensioni degli articoli.',
                'Cartons the automatic cartonization proposes parcels from, and the dimensions of the items.',
                'Kartons, aus denen die automatische Kartonwahl Packstücke vorschlägt, und Abmessungen der Artikel.',
                'Cartons à partir desquels le cartonnage automatique propose les colis, et dimensions des articles.',
            ],
            'WMSLOG.UI.cartons.tabTypes' => ['Tipi di cartone', 'Carton types', 'Kartonarten', 'Types de carton'],
            'WMSLOG.UI.cartons.tabProfiles' => ['Profili articolo', 'Item profiles', 'Artikelprofile', 'Profils d’article'],
            'WMSLOG.UI.cartons.add' => ['Nuovo cartone', 'New carton', 'Neuer Karton', 'Nouveau carton'],
            'WMSLOG.UI.cartons.type' => ['Tipo di cartone', 'Carton type', 'Kartonart', 'Type de carton'],
            'WMSLOG.UI.cartons.saved' => ['Cartone salvato.', 'Carton saved.', 'Karton gespeichert.', 'Carton enregistré.'],
            'WMSLOG.UI.cartons.deleted' => ['Cartone eliminato.', 'Carton deleted.', 'Karton gelöscht.', 'Carton supprimé.'],
            'WMSLOG.UI.profile.search' => ['Cerca per SKU o nome', 'Search by SKU or name', 'Nach SKU oder Name suchen', 'Rechercher par SKU ou nom'],
            'WMSLOG.UI.profile.missingOnly' => ['Solo senza dimensioni', 'Only without dimensions', 'Nur ohne Abmessungen', 'Seulement sans dimensions'],
            'WMSLOG.UI.profile.sku' => ['SKU', 'SKU', 'SKU', 'SKU'],
            'WMSLOG.UI.profile.weight' => ['Peso (kg)', 'Weight (kg)', 'Gewicht (kg)', 'Poids (kg)'],
            'WMSLOG.UI.profile.stackable' => ['Sovrapponibile', 'Stackable', 'Stapelbar', 'Gerbable'],
            'WMSLOG.UI.profile.edit' => ['Profilo logistico dell’articolo', 'Logistic profile of the item', 'Logistikprofil des Artikels', 'Profil logistique de l’article'],
            'WMSLOG.UI.profile.dimensionsHint' => [
                'Lunghezza, larghezza e altezza vanno indicate tutte, oppure nessuna. Senza dimensioni la cartonizzazione considera solo il peso.',
                'Give length, width and height all together, or none. Without dimensions the cartonization considers the weight only.',
                'Länge, Breite und Höhe zusammen angeben, oder keine. Ohne Abmessungen berücksichtigt die Kartonwahl nur das Gewicht.',
                'Indiquez la longueur, la largeur et la hauteur ensemble, ou aucune. Sans dimensions, le cartonnage ne tient compte que du poids.',
            ],
            'WMSLOG.UI.profile.saved' => ['Profilo salvato.', 'Profile saved.', 'Profil gespeichert.', 'Profil enregistré.'],
            'WMSLOG.UI.profile.resetDone' => ['Profilo azzerato.', 'Profile reset.', 'Profil zurückgesetzt.', 'Profil réinitialisé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function cartonization(): array
    {
        return [
            'WMSLOG.UI.carton.propose' => ['Cartonizzazione automatica', 'Auto-cartonize', 'Automatische Kartonwahl', 'Cartonnage automatique'],
            'WMSLOG.UI.carton.title' => ['Colli proposti', 'Proposed parcels', 'Vorgeschlagene Packstücke', 'Colis proposés'],
            'WMSLOG.UI.carton.summary' => [
                '{parcels} colli, peso lordo complessivo {weight} kg.',
                '{parcels} parcels, total gross weight {weight} kg.',
                '{parcels} Packstücke, Gesamtbruttogewicht {weight} kg.',
                '{parcels} colis, poids brut total {weight} kg.',
            ],
            'WMSLOG.UI.carton.replaceOpen' => ['Sostituisci i colli aperti', 'Replace the open parcels', 'Offene Packstücke ersetzen', 'Remplacer les colis ouverts'],
            'WMSLOG.UI.carton.carton' => ['Cartone', 'Carton', 'Karton', 'Carton'],
            'WMSLOG.UI.carton.fill' => ['Riempimento', 'Fill', 'Füllgrad', 'Remplissage'],
            'WMSLOG.UI.carton.gross' => ['Peso lordo', 'Gross weight', 'Bruttogewicht', 'Poids brut'],
            'WMSLOG.UI.carton.content' => ['Contenuto', 'Content', 'Inhalt', 'Contenu'],
            'WMSLOG.UI.carton.apply' => ['Crea i colli', 'Create the parcels', 'Packstücke anlegen', 'Créer les colis'],
            'WMSLOG.UI.carton.dismiss' => ['Scarta la proposta', 'Discard the proposal', 'Vorschlag verwerfen', 'Écarter la proposition'],
            'WMSLOG.UI.carton.applied' => ['{count} colli creati.', '{count} parcels created.', '{count} Packstücke angelegt.', '{count} colis créés.'],
            'WMSLOG.UI.carton.unpackable' => ['Articoli che non entrano in nessun cartone', 'Items that fit no carton', 'Artikel, die in keinen Karton passen', 'Articles qui ne tiennent dans aucun carton'],
            'WMSLOG.UI.carton.missingDimensions' => [
                'Dimensioni non note per: {skus}. La proposta tiene conto solo del peso di questi articoli.',
                'Dimensions unknown for: {skus}. The proposal considers only the weight of these items.',
                'Abmessungen unbekannt für: {skus}. Der Vorschlag berücksichtigt bei diesen Artikeln nur das Gewicht.',
                'Dimensions inconnues pour : {skus}. La proposition ne tient compte que du poids de ces articles.',
            ],
            'WMSLOG.UI.carton.reason.volume' => ['volume insufficiente', 'not enough volume', 'Volumen reicht nicht', 'volume insuffisant'],
            'WMSLOG.UI.carton.reason.weight' => ['peso oltre il massimo', 'weight above the maximum', 'Gewicht über dem Höchstwert', 'poids supérieur au maximum'],
            'WMSLOG.UI.carton.reason.dimensions' => ['dimensioni troppo grandi', 'dimensions too large', 'Abmessungen zu groß', 'dimensions trop grandes'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function pallets(): array
    {
        return [
            'WMSLOG.UI.pallets.subtitle' => [
                'Colli chiusi di più ordini verso la stessa destinazione e lo stesso corriere, caricati su bancali nei limiti di peso, altezza e ingombro.',
                'Closed parcels of several orders going to the same destination with the same carrier, loaded on pallets within the weight, height and footprint limits.',
                'Geschlossene Packstücke mehrerer Bestellungen zum selben Ziel mit demselben Frachtführer, auf Paletten innerhalb der Gewichts-, Höhen- und Grundflächengrenzen.',
                'Colis fermés de plusieurs commandes vers la même destination avec le même transporteur, chargés sur des palettes dans les limites de poids, de hauteur et d’emprise.',
            ],
            'WMSLOG.UI.pallets.carrier' => ['Corriere', 'Carrier', 'Frachtführer', 'Transporteur'],
            'WMSLOG.UI.pallets.groupBy' => ['Destinazione per', 'Destination by', 'Ziel nach', 'Destination par'],
            'WMSLOG.UI.pallets.container' => ['Tipo di bancale', 'Pallet type', 'Palettenart', 'Type de palette'],
            'WMSLOG.UI.pallets.maxWeight' => ['Peso massimo lordo (kg)', 'Maximum gross weight (kg)', 'Höchstbruttogewicht (kg)', 'Poids brut maximal (kg)'],
            'WMSLOG.UI.pallets.maxHeight' => ['Altezza massima carico (cm)', 'Maximum load height (cm)', 'Maximale Ladehöhe (cm)', 'Hauteur maximale de chargement (cm)'],
            'WMSLOG.UI.pallets.plan' => ['Pianifica i bancali', 'Plan the pallets', 'Paletten planen', 'Planifier les palettes'],
            'WMSLOG.UI.pallets.build' => ['Costruisci i bancali', 'Build the pallets', 'Paletten aufbauen', 'Constituer les palettes'],
            'WMSLOG.UI.pallets.planTitle' => ['Piano dei bancali', 'Pallet plan', 'Palettenplan', 'Plan des palettes'],
            'WMSLOG.UI.pallets.summary' => [
                '{pallets} bancali, {parcels} colli, {orders} ordini.',
                '{pallets} pallets, {parcels} parcels, {orders} orders.',
                '{pallets} Paletten, {parcels} Packstücke, {orders} Bestellungen.',
                '{pallets} palettes, {parcels} colis, {orders} commandes.',
            ],
            'WMSLOG.UI.pallets.noGroups' => ['Nessun collo chiuso da consolidare.', 'No closed parcels to consolidate.', 'Keine geschlossenen Packstücke zu konsolidieren.', 'Aucun colis fermé à consolider.'],
            'WMSLOG.UI.pallets.unplaced' => ['{count} colli non collocabili', '{count} parcels cannot be placed', '{count} Packstücke nicht platzierbar', '{count} colis ne peuvent pas être placés'],
            'WMSLOG.UI.pallets.reason.dimensions' => ['dimensioni mancanti', 'dimensions missing', 'Abmessungen fehlen', 'dimensions manquantes'],
            'WMSLOG.UI.pallets.reason.footprint' => ['ingombro oltre il bancale', 'footprint larger than the pallet', 'Grundfläche größer als die Palette', 'emprise supérieure à la palette'],
            'WMSLOG.UI.pallets.reason.height' => ['altezza oltre il limite', 'height above the limit', 'Höhe über dem Limit', 'hauteur au-delà de la limite'],
            'WMSLOG.UI.pallets.reason.weight' => ['peso oltre il limite', 'weight above the limit', 'Gewicht über dem Limit', 'poids au-delà de la limite'],
            'WMSLOG.UI.pallets.parcels' => ['Colli', 'Parcels', 'Packstücke', 'Colis'],
            'WMSLOG.UI.pallets.orders' => ['Ordini', 'Orders', 'Bestellungen', 'Commandes'],
            'WMSLOG.UI.pallets.layers' => ['Strati', 'Layers', 'Lagen', 'Couches'],
            'WMSLOG.UI.pallets.weight' => ['Peso lordo', 'Gross weight', 'Bruttogewicht', 'Poids brut'],
            'WMSLOG.UI.pallets.height' => ['Altezza', 'Height', 'Höhe', 'Hauteur'],
            'WMSLOG.UI.pallets.volume' => ['Volume', 'Volume', 'Volumen', 'Volume'],
            'WMSLOG.UI.pallets.fill' => ['Riempimento', 'Fill', 'Füllgrad', 'Remplissage'],
            'WMSLOG.UI.pallets.content' => ['Contenuto', 'Content', 'Inhalt', 'Contenu'],
            'WMSLOG.UI.pallets.showContent' => ['Mostra gli strati', 'Show the layers', 'Lagen anzeigen', 'Afficher les couches'],
            'WMSLOG.UI.pallets.layer' => ['Strato {n}', 'Layer {n}', 'Lage {n}', 'Couche {n}'],
            'WMSLOG.UI.pallets.built' => ['Bancali costruiti', 'Built pallets', 'Aufgebaute Paletten', 'Palettes constituées'],
            'WMSLOG.UI.pallets.builtOk' => ['{count} bancali costruiti.', '{count} pallets built.', '{count} Paletten aufgebaut.', '{count} palettes constituées.'],
            'WMSLOG.UI.pallets.lpn' => ['LPN', 'LPN', 'LPN', 'LPN'],
            'WMSLOG.UI.pallets.sscc' => ['SSCC', 'SSCC', 'SSCC', 'SSCC'],
            'WMSLOG.UI.pallets.destination' => ['Destinazione', 'Destination', 'Ziel', 'Destination'],
            'WMSLOG.UI.pallets.dissolve' => ['Scioglie', 'Dissolve', 'Auflösen', 'Défaire'],
            'WMSLOG.UI.pallets.dissolveConfirm' => ['Sciogliere il bancale? I colli tornano disponibili.', 'Dissolve the pallet? Its parcels become available again.', 'Palette auflösen? Die Packstücke werden wieder frei.', 'Défaire la palette ? Ses colis redeviennent disponibles.'],
            'WMSLOG.UI.pallets.dissolved' => ['Bancale sciolto.', 'Pallet dissolved.', 'Palette aufgelöst.', 'Palette défaite.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function dashboard(): array
    {
        return [
            'WMSLOG.UI.dash.none' => ['Nessun elemento.', 'Nothing to show.', 'Keine Einträge.', 'Aucun élément.'],
            'WMSLOG.UI.dash.docks.title' => ['Baie di carico in tempo reale', 'Dock bays live', 'Laderampen live', 'Quais en temps réel'],
            'WMSLOG.UI.dash.docks.none' => ['Nessuna baia definita.', 'No dock bay defined.', 'Keine Laderampe definiert.', 'Aucun quai défini.'],
            'WMSLOG.UI.dash.docks.current' => ['Al molo', 'At the door', 'An der Rampe', 'Au quai'],
            'WMSLOG.UI.dash.docks.next' => ['Prossimo', 'Next', 'Nächster', 'Suivant'],
            'WMSLOG.UI.dash.stock.title' => ['Allarmi di scorta', 'Stock alerts', 'Bestandswarnungen', 'Alertes de stock'],
            'WMSLOG.UI.dash.stock.low' => ['Sotto scorta', 'Low stock', 'Niedriger Bestand', 'Stock faible'],
            'WMSLOG.UI.dash.stock.critical' => ['Critici', 'Critical', 'Kritisch', 'Critiques'],
            'WMSLOG.UI.dash.stock.expiring' => ['Lotti in scadenza', 'Expiring lots', 'Ablaufende Chargen', 'Lots bientôt périmés'],
            'WMSLOG.UI.dash.stock.expired' => ['Lotti scaduti', 'Expired lots', 'Abgelaufene Chargen', 'Lots périmés'],
            'WMSLOG.UI.dash.stock.quarantined' => ['In quarantena', 'Quarantined', 'In Quarantäne', 'En quarantaine'],
            'WMSLOG.UI.dash.stock.lowTitle' => ['Articoli sotto il punto di riordino', 'Items at or under the reorder point', 'Artikel am oder unter dem Meldebestand', 'Articles au point de commande ou en dessous'],
            'WMSLOG.UI.dash.stock.expiringTitle' => ['Lotti in scadenza', 'Lots about to expire', 'Chargen kurz vor dem Ablauf', 'Lots sur le point d’expirer'],
            'WMSLOG.UI.dash.stock.quarantinedTitle' => ['Merce in quarantena', 'Quarantined stock', 'Ware in Quarantäne', 'Marchandise en quarantaine'],
            'WMSLOG.UI.dash.stock.expiredTag' => ['Scaduto', 'Expired', 'Abgelaufen', 'Périmé'],
            'WMSLOG.UI.dash.inbound.title' => ['Coda in ingresso', 'Inbound queue', 'Eingangswarteschlange', 'File d’entrée'],
            'WMSLOG.UI.dash.inbound.asns' => ['ASN attesi', 'Expected ASNs', 'Erwartete ASN', 'ASN attendus'],
            'WMSLOG.UI.dash.inbound.overdue' => ['ASN in ritardo', 'Overdue ASNs', 'Überfällige ASN', 'ASN en retard'],
            'WMSLOG.UI.dash.inbound.receipts' => ['Ricevimenti aperti', 'Open receipts', 'Offene Wareneingänge', 'Réceptions ouvertes'],
            'WMSLOG.UI.dash.inbound.inTransit' => ['Trasferimenti in transito', 'Transfers in transit', 'Umlagerungen unterwegs', 'Transferts en transit'],
            'WMSLOG.UI.dash.inbound.units' => ['Unità di carico in transito', 'Load units in transit', 'Ladeeinheiten unterwegs', 'Unités de charge en transit'],
            'WMSLOG.UI.dash.outbound.title' => ['Coda in uscita', 'Outbound queue', 'Ausgangswarteschlange', 'File de sortie'],
            'WMSLOG.UI.dash.outbound.awaitingWave' => ['Ordini da pianificare', 'Orders to wave', 'Zu planende Bestellungen', 'Commandes à planifier'],
            'WMSLOG.UI.dash.outbound.awaitingPick' => ['In attesa di prelievo', 'Awaiting pick', 'Warten auf Kommissionierung', 'En attente de prélèvement'],
            'WMSLOG.UI.dash.outbound.awaitingPack' => ['In attesa di imballo', 'Awaiting pack', 'Warten auf Verpackung', 'En attente d’emballage'],
            'WMSLOG.UI.dash.outbound.awaitingShip' => ['In attesa di spedizione', 'Awaiting shipment', 'Warten auf Versand', 'En attente d’expédition'],
            'WMSLOG.UI.dash.outbound.orders' => ['Ordini in prelievo e imballo', 'Orders in pick and pack', 'Bestellungen in Kommissionierung und Verpackung', 'Commandes en prélèvement et emballage'],
            'WMSLOG.UI.dash.outbound.shipments' => ['Spedizioni non ancora partite', 'Shipments not dispatched yet', 'Noch nicht versandte Sendungen', 'Expéditions pas encore parties'],
            'WMSLOG.UI.dash.col.warehouse' => ['Magazzino', 'Warehouse', 'Lager', 'Entrepôt'],
            'WMSLOG.UI.dash.col.available' => ['Disponibile', 'Available', 'Verfügbar', 'Disponible'],
            'WMSLOG.UI.dash.col.reorder' => ['Riordino', 'Reorder point', 'Meldebestand', 'Point de commande'],
            'WMSLOG.UI.dash.col.lot' => ['Lotto', 'Lot', 'Charge', 'Lot'],
            'WMSLOG.UI.dash.col.expires' => ['Scadenza', 'Expires', 'Verfällt', 'Expire'],
            'WMSLOG.UI.dash.col.daysLeft' => ['Giorni residui', 'Days left', 'Verbleibende Tage', 'Jours restants'],
            'WMSLOG.UI.dash.col.quantity' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'WMSLOG.UI.dash.col.reason' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'WMSLOG.UI.dash.col.since' => ['Dal', 'Since', 'Seit', 'Depuis'],
            'WMSLOG.UI.dash.col.asn' => ['ASN', 'ASN', 'ASN', 'ASN'],
            'WMSLOG.UI.dash.col.ddt' => ['DDT fornitore', 'Supplier DDT', 'Lieferschein', 'BL fournisseur'],
            'WMSLOG.UI.dash.col.carrier' => ['Corriere', 'Carrier', 'Frachtführer', 'Transporteur'],
            'WMSLOG.UI.dash.col.expected' => ['Arrivo atteso', 'Expected arrival', 'Erwartete Ankunft', 'Arrivée attendue'],
            'WMSLOG.UI.dash.col.packages' => ['Colli', 'Packages', 'Packstücke', 'Colis'],
            'WMSLOG.UI.dash.col.receipt' => ['Ricevimento', 'Receipt', 'Wareneingang', 'Réception'],
            'WMSLOG.UI.dash.col.arrival' => ['Arrivo', 'Arrival', 'Ankunft', 'Arrivée'],
            'WMSLOG.UI.dash.col.transfer' => ['Trasferimento', 'Transfer', 'Umlagerung', 'Transfert'],
            'WMSLOG.UI.dash.col.from' => ['Da', 'From', 'Von', 'De'],
            'WMSLOG.UI.dash.col.to' => ['A', 'To', 'Nach', 'Vers'],
            'WMSLOG.UI.dash.col.shipped' => ['Partito il', 'Shipped on', 'Versandt am', 'Parti le'],
            'WMSLOG.UI.dash.col.order' => ['Ordine', 'Order', 'Bestellung', 'Commande'],
            'WMSLOG.UI.dash.col.wave' => ['Onda', 'Wave', 'Welle', 'Vague'],
            'WMSLOG.UI.dash.col.stage' => ['Fase', 'Stage', 'Phase', 'Étape'],
            'WMSLOG.UI.dash.col.shipment' => ['Spedizione', 'Shipment', 'Sendung', 'Expédition'],
            'WMSLOG.UI.dash.col.planned' => ['Pianificata', 'Planned', 'Geplant', 'Planifiée'],
            'WMSLOG.UI.dash.col.parcels' => ['Colli', 'Parcels', 'Packstücke', 'Colis'],
            'WMSLOG.UI.dash.col.pallets' => ['Bancali', 'Pallets', 'Paletten', 'Palettes'],
        ];
    }
}
