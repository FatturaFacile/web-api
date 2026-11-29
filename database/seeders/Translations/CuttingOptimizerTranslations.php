<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Texts of the 1D / 2D cutting stock and nesting optimizer (Mod 359): navigation and page titles, the job list, the planner workspace with the
 * KPI strip and the parameters, the demand editor, the interactive pattern viewer, the shop-floor execution and CNC exports, the WMS remnant rack with
 * the defect zone editor, the stock profiles, the enumeration labels (CUTTING.V.*) and the API messages / error codes (CUTTING.MSG.* and CUTTING.ERR.*,
 * taken from lang/<locale>/cutting_optimizer.php).
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (CNC, DXF, XML, CSV, G-code, PDF, QR) stay untranslated. Placeholders are written {name}.
 */
final class CuttingOptimizerTranslations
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
            self::jobs(),
            self::workspace(),
            self::parameters(),
            self::demand(),
            self::viewer(),
            self::execution(),
            self::remnants(),
            self::stock(),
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

        /** @var array<string, array<string, string>> $lang */
        $lang = require dirname(__DIR__, 3).'/lang/'.$locale.'/cutting_optimizer.php';

        foreach (['messages' => 'CUTTING.MSG.', 'errors' => 'CUTTING.ERR.'] as $group => $prefix) {
            foreach ($lang[$group] as $code => $text) {
                $resolved[$prefix.$code] = (string) preg_replace('/:([a-z_]+)/', '{$1}', $text);
            }
        }

        return $resolved;
    }

    /**
     * @return callable(string, string, string, string): array{0: string, 1: string, 2: string, 3: string}
     */
    private static function tuple(): callable
    {
        return static fn (string $it, string $en, string $de, string $fr): array => [$it, $en, $de, $fr];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        $v = self::tuple();

        return [
            'NAV.CUTTING' => $v('Taglio e nesting', 'Cutting & nesting', 'Zuschnitt & Nesting', 'Découpe et nesting'),
            'NAV.CUTTING_JOBS' => $v('Lavori di taglio', 'Cutting jobs', 'Zuschnittaufträge', 'Travaux de découpe'),
            'NAV.CUTTING_REMNANTS' => $v('Sfridi riutilizzabili', 'Reusable remnants', 'Wiederverwendbare Reststücke', 'Chutes réutilisables'),
            'NAV.CUTTING_STOCK' => $v('Magazzino barre e lastre', 'Bar and sheet stock', 'Stangen- und Plattenlager', 'Stock de barres et de plaques'),
            'NAV.CUTTING_WORKSPACE' => $v('Pianificazione taglio', 'Cutting planner', 'Zuschnittplanung', 'Planification de découpe'),
            'PAGE_TITLE.CUTTING_JOBS' => $v('Ottimizzatore di taglio 1D/2D', '1D/2D cutting optimizer', '1D/2D-Zuschnittoptimierer', 'Optimiseur de découpe 1D/2D'),
            'PAGE_TITLE.CUTTING_REMNANTS' => $v('Sfridi riutilizzabili (Reststücke)', 'Reusable remnants (Reststücke)', 'Wiederverwendbare Reststücke', 'Chutes réutilisables'),
            'PAGE_TITLE.CUTTING_STOCK' => $v('Magazzino barre e lastre', 'Bar and sheet stock', 'Stangen- und Plattenlager', 'Stock de barres et de plaques'),
            'PAGE_TITLE.CUTTING_WORKSPACE' => $v('Pianificazione del taglio', 'Cutting planner', 'Zuschnittplanung', 'Planification de la découpe'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.V.1D_Linear' => $v('Lineare 1D (barre, profili, tubi)', 'Linear 1D (bars, profiles, tubes)', 'Linear 1D (Stangen, Profile, Rohre)', 'Linéaire 1D (barres, profilés, tubes)'),
            'CUTTING.V.2D_Guillotine' => $v('Ghigliottina 2D (pannelli)', 'Guillotine 2D (panels)', 'Guillotine 2D (Platten)', 'Guillotine 2D (panneaux)'),
            'CUTTING.V.2D_TrueShapeDxf' => $v('Nesting 2D forme reali / DXF', '2D true-shape nesting / DXF', '2D-Nesting Echtform / DXF', 'Nesting 2D formes réelles / DXF'),
            'CUTTING.V.Draft' => $v('Bozza', 'Draft', 'Entwurf', 'Brouillon'),
            'CUTTING.V.Solved' => $v('Calcolato', 'Solved', 'Berechnet', 'Calculé'),
            'CUTTING.V.PartiallyExecuted' => $v('Eseguito in parte', 'Partially executed', 'Teilweise ausgeführt', 'Partiellement exécuté'),
            'CUTTING.V.Executed' => $v('Eseguito', 'Executed', 'Ausgeführt', 'Exécuté'),
            'CUTTING.V.Cancelled' => $v('Annullato', 'Cancelled', 'Storniert', 'Annulé'),
            'CUTTING.V.Standalone' => $v('Manuale', 'Standalone', 'Manuell', 'Manuel'),
            'CUTTING.V.ProductionOrder' => $v('Ordine di produzione', 'Production order', 'Fertigungsauftrag', 'Ordre de fabrication'),
            'CUTTING.V.Quote' => $v('Preventivo', 'Quote', 'Angebot', 'Devis'),
            'CUTTING.V.None' => $v('Nessuna', 'None', 'Keine', 'Aucun'),
            'CUTTING.V.Horizontal' => $v('Orizzontale', 'Horizontal', 'Horizontal', 'Horizontal'),
            'CUTTING.V.Vertical' => $v('Verticale', 'Vertical', 'Vertikal', 'Vertical'),
            'CUTTING.V.Available' => $v('Disponibile', 'Available', 'Verfügbar', 'Disponible'),
            'CUTTING.V.Reserved' => $v('Riservato', 'Reserved', 'Reserviert', 'Réservé'),
            'CUTTING.V.Consumed' => $v('Consumato', 'Consumed', 'Verbraucht', 'Consommé'),
            'CUTTING.V.Scrapped' => $v('Rottamato', 'Scrapped', 'Verschrottet', 'Mis au rebut'),
            'CUTTING.V.Pending' => $v('Da eseguire', 'Pending', 'Ausstehend', 'En attente'),
            'CUTTING.V.InProgress' => $v('In corso', 'In progress', 'In Arbeit', 'En cours'),
            'CUTTING.V.LINEAR' => $v('Barra / profilo', 'Bar / profile', 'Stange / Profil', 'Barre / profilé'),
            'CUTTING.V.SHEET' => $v('Lastra / pannello', 'Sheet / panel', 'Platte / Tafel', 'Plaque / panneau'),
            'CUTTING.V.PROFILE' => $v('Magazzino vergine', 'Virgin stock', 'Neuware', 'Stock neuf'),
            'CUTTING.V.REMNANT' => $v('Sfrido riutilizzato', 'Reused remnant', 'Wiederverwendetes Reststück', 'Chute réutilisée'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.UI.action.back' => $v('Indietro', 'Back', 'Zurück', 'Retour'),
            'CUTTING.UI.action.cancel' => $v('Annulla', 'Cancel', 'Abbrechen', 'Annuler'),
            'CUTTING.UI.action.cancel_job' => $v('Annulla lavoro', 'Cancel job', 'Auftrag stornieren', 'Annuler le travail'),
            'CUTTING.UI.action.create' => $v('Crea', 'Create', 'Erstellen', 'Créer'),
            'CUTTING.UI.action.delete' => $v('Elimina', 'Delete', 'Löschen', 'Supprimer'),
            'CUTTING.UI.action.edit' => $v('Modifica', 'Edit', 'Bearbeiten', 'Modifier'),
            'CUTTING.UI.action.open' => $v('Apri', 'Open', 'Öffnen', 'Ouvrir'),
            'CUTTING.UI.action.save' => $v('Salva', 'Save', 'Speichern', 'Enregistrer'),
            'CUTTING.UI.action.search' => $v('Cerca', 'Search', 'Suchen', 'Rechercher'),
            'CUTTING.UI.column.barcode' => $v('Codice a barre', 'Barcode', 'Barcode', 'Code-barres'),
            'CUTTING.UI.column.code' => $v('Codice', 'Code', 'Code', 'Code'),
            'CUTTING.UI.column.defects' => $v('Difetti', 'Defects', 'Fehler', 'Défauts'),
            'CUTTING.UI.column.dimensions' => $v('Dimensioni', 'Dimensions', 'Abmessungen', 'Dimensions'),
            'CUTTING.UI.column.name' => $v('Nome', 'Name', 'Name', 'Nom'),
            'CUTTING.UI.column.status' => $v('Stato', 'Status', 'Status', 'Statut'),
            'CUTTING.UI.column.value' => $v('Valore', 'Value', 'Wert', 'Valeur'),
            'CUTTING.UI.confirm.cancel' => $v('Annullare il lavoro e rilasciare gli sfridi riservati?', 'Cancel the job and release the reserved remnants?', 'Auftrag stornieren und reservierte Reststücke freigeben?', 'Annuler le travail et libérer les chutes réservées ?'),
            'CUTTING.UI.confirm.delete' => $v('Eliminare definitivamente?', 'Delete permanently?', 'Endgültig löschen?', 'Supprimer définitivement ?'),
            'CUTTING.UI.error.unknown' => $v('Operazione non riuscita. Riprova.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte erneut versuchen.', 'L’opération a échoué. Veuillez réessayer.'),
            'CUTTING.UI.field.alloy' => $v('Lega', 'Alloy', 'Legierung', 'Alliage'),
            'CUTTING.UI.field.angles' => $v('Angoli sx / dx', 'Angles L / R', 'Winkel L / R', 'Angles G / D'),
            'CUTTING.UI.field.assembly_position' => $v('Posizione di montaggio', 'Assembly position', 'Montageposition', 'Position de montage'),
            'CUTTING.UI.field.color' => $v('Colore', 'Colour', 'Farbe', 'Couleur'),
            'CUTTING.UI.field.contour' => $v('Contorno (forma reale)', 'Contour (true shape)', 'Kontur (Echtform)', 'Contour (forme réelle)'),
            'CUTTING.UI.field.contour_hint' => $v('JSON [[x,y],…], coppie x,y una per riga o polilinea DXF incollata; punti letti', 'JSON [[x,y],…], x,y pairs one per line or a pasted DXF polyline; points read', 'JSON [[x,y],…], x,y-Paare pro Zeile oder eingefügte DXF-Polylinie; gelesene Punkte', 'JSON [[x,y],…], paires x,y par ligne ou polyligne DXF collée ; points lus'),
            'CUTTING.UI.field.customer_reference' => $v('Cliente / commessa', 'Customer / order', 'Kunde / Auftrag', 'Client / commande'),
            'CUTTING.UI.field.finish' => $v('Finitura', 'Finish', 'Oberfläche', 'Finition'),
            'CUTTING.UI.field.grain_direction' => $v('Venatura', 'Grain direction', 'Maserung', 'Sens du fil'),
            'CUTTING.UI.field.kind' => $v('Tipo di materiale', 'Material kind', 'Materialart', 'Type de matériau'),
            'CUTTING.UI.field.label' => $v('Descrizione', 'Description', 'Beschreibung', 'Description'),
            'CUTTING.UI.field.left_angle_deg' => $v('Angolo sinistro (°)', 'Left angle (°)', 'Linker Winkel (°)', 'Angle gauche (°)'),
            'CUTTING.UI.field.length_mm' => $v('Lunghezza (mm)', 'Length (mm)', 'Länge (mm)', 'Longueur (mm)'),
            'CUTTING.UI.field.location' => $v('Ubicazione', 'Location', 'Lagerort', 'Emplacement'),
            'CUTTING.UI.field.material' => $v('Materiale', 'Material', 'Material', 'Matériau'),
            'CUTTING.UI.field.optimization_type' => $v('Tipo di ottimizzazione', 'Optimization type', 'Optimierungsart', 'Type d’optimisation'),
            'CUTTING.UI.field.quantity' => $v('Quantità', 'Quantity', 'Menge', 'Quantité'),
            'CUTTING.UI.field.right_angle_deg' => $v('Angolo destro (°)', 'Right angle (°)', 'Rechter Winkel (°)', 'Angle droit (°)'),
            'CUTTING.UI.field.source_reference' => $v('Origine', 'Source', 'Herkunft', 'Origine'),
            'CUTTING.UI.field.thickness_mm' => $v('Spessore (mm)', 'Thickness (mm)', 'Dicke (mm)', 'Épaisseur (mm)'),
            'CUTTING.UI.field.width_mm' => $v('Larghezza (mm)', 'Width (mm)', 'Breite (mm)', 'Largeur (mm)'),
            'CUTTING.UI.filter.all' => $v('Tutti', 'All', 'Alle', 'Tous'),
            'CUTTING.UI.filter.min_length' => $v('Lunghezza minima (mm)', 'Minimum length (mm)', 'Mindestlänge (mm)', 'Longueur minimale (mm)'),
            'CUTTING.UI.filter.search' => $v('Cerca', 'Search', 'Suche', 'Recherche'),
            'CUTTING.UI.tab.demand' => $v('Fabbisogno', 'Demand', 'Bedarf', 'Besoin'),
            'CUTTING.UI.tab.patterns' => $v('Schemi di taglio', 'Cutting patterns', 'Zuschnittpläne', 'Plans de coupe'),
            'CUTTING.UI.tab.rack' => $v('Vista scaffale', 'Rack view', 'Regalansicht', 'Vue des rayonnages'),
            'CUTTING.UI.tab.table' => $v('Elenco', 'List', 'Liste', 'Liste'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function jobs(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.UI.jobs.cancelled' => $v('Lavoro annullato.', 'Job cancelled.', 'Auftrag storniert.', 'Travail annulé.'),
            'CUTTING.UI.jobs.deleted' => $v('Lavoro eliminato.', 'Job deleted.', 'Auftrag gelöscht.', 'Travail supprimé.'),
            'CUTTING.UI.jobs.empty' => $v('Nessun lavoro di taglio.', 'No cutting jobs.', 'Keine Zuschnittaufträge.', 'Aucun travail de découpe.'),
            'CUTTING.UI.jobs.new' => $v('Nuovo lavoro di taglio', 'New cutting job', 'Neuer Zuschnittauftrag', 'Nouveau travail de découpe'),
            'CUTTING.UI.jobs.simulation' => $v('Simulazione', 'Simulation', 'Simulation', 'Simulation'),
            'CUTTING.UI.jobs.simulation_hint' => $v('Simulazione (preventivo): non blocca sfridi né magazzino', 'Simulation (quote): locks no remnants or stock', 'Simulation (Angebot): sperrt weder Reststücke noch Bestand', 'Simulation (devis) : ne bloque ni chutes ni stock'),
            'CUTTING.UI.jobs.subtitle' => $v('Sessioni di ottimizzazione di barre, profili, pannelli e lamiere con priorità agli sfridi.', 'Optimization sessions for bars, profiles, panels and sheet metal with remnant priority.', 'Optimierungssitzungen für Stangen, Profile, Platten und Bleche mit Reststück-Vorrang.', 'Sessions d’optimisation de barres, profilés, panneaux et tôles avec priorité aux chutes.'),
            'CUTTING.UI.kpi.before' => $v('Senza ottimizzazione', 'Without optimization', 'Ohne Optimierung', 'Sans optimisation'),
            'CUTTING.UI.kpi.cost' => $v('Costo materiale stimato', 'Estimated material cost', 'Geschätzte Materialkosten', 'Coût matière estimé'),
            'CUTTING.UI.kpi.remnants_reused' => $v('Sfridi riutilizzati', 'Remnants reused', 'Wiederverwendete Reststücke', 'Chutes réutilisées'),
            'CUTTING.UI.kpi.reusable' => $v('Sfrido riutilizzabile', 'Reusable remnant', 'Wiederverwendbarer Rest', 'Chute réutilisable'),
            'CUTTING.UI.kpi.saving' => $v('risparmio', 'saving', 'Ersparnis', 'économie'),
            'CUTTING.UI.kpi.scrap' => $v('Scarto', 'Scrap', 'Verschnitt', 'Rebut'),
            'CUTTING.UI.kpi.stock_used' => $v('Barre / lastre vergini', 'Virgin bars / sheets', 'Neue Stangen / Platten', 'Barres / plaques neuves'),
            'CUTTING.UI.kpi.title' => $v('Indicatori del lavoro', 'Job indicators', 'Auftragskennzahlen', 'Indicateurs du travail'),
            'CUTTING.UI.kpi.unplaced' => $v('Pezzi non collocati', 'Unplaced pieces', 'Nicht platzierte Teile', 'Pièces non placées'),
            'CUTTING.UI.kpi.yield' => $v('Resa materiale', 'Material yield', 'Materialausbeute', 'Rendement matière'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function workspace(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.UI.workspace.no_patterns' => $v('Nessuno schema: calcola il lavoro per generarli.', 'No patterns yet: solve the job to generate them.', 'Noch keine Pläne: Auftrag berechnen, um sie zu erzeugen.', 'Aucun plan : calculez le travail pour les générer.'),
            'CUTTING.UI.workspace.parameters' => $v('Parametri tecnologici', 'Technological parameters', 'Technologische Parameter', 'Paramètres technologiques'),
            'CUTTING.UI.workspace.parameters_saved' => $v('Parametri salvati. Ricalcola il lavoro.', 'Parameters saved. Solve the job again.', 'Parameter gespeichert. Auftrag neu berechnen.', 'Paramètres enregistrés. Recalculez le travail.'),
            'CUTTING.UI.workspace.simulate' => $v('Simula', 'Simulate', 'Simulieren', 'Simuler'),
            'CUTTING.UI.workspace.solve' => $v('Calcola', 'Solve', 'Berechnen', 'Calculer'),
            'CUTTING.UI.workspace.solved' => $v('Schemi di taglio generati.', 'Cutting patterns generated.', 'Zuschnittpläne erzeugt.', 'Plans de coupe générés.'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function parameters(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.UI.param.allow_90_deg_rotation' => $v('Consenti rotazione di 90°', 'Allow 90° rotation', '90°-Drehung erlauben', 'Autoriser la rotation de 90°'),
            'CUTTING.UI.param.blade_kerf_mm' => $v('Spessore lama / kerf (mm)', 'Blade kerf (mm)', 'Schnittfuge (mm)', 'Trait de scie (mm)'),
            'CUTTING.UI.param.clamp_grip_mm' => $v('Presa pinza (mm)', 'Clamp grip (mm)', 'Spannzange (mm)', 'Prise de pince (mm)'),
            'CUTTING.UI.param.enforce_grain_direction' => $v('Rispetta la venatura', 'Enforce grain direction', 'Maserungsrichtung einhalten', 'Respecter le sens du fil'),
            'CUTTING.UI.param.head_trim_mm' => $v('Refilo di testa (mm)', 'Head trim (mm)', 'Kopfbeschnitt (mm)', 'Rognage de tête (mm)'),
            'CUTTING.UI.param.min_reusable_remnant_height_mm' => $v('Spessore minimo sfrido (mm)', 'Minimum remnant thickness (mm)', 'Mindestdicke Reststück (mm)', 'Épaisseur minimale de chute (mm)'),
            'CUTTING.UI.param.min_reusable_remnant_length_mm' => $v('Lunghezza minima sfrido (mm)', 'Minimum remnant length (mm)', 'Mindestlänge Reststück (mm)', 'Longueur minimale de chute (mm)'),
            'CUTTING.UI.param.min_reusable_remnant_width_mm' => $v('Larghezza minima sfrido (mm)', 'Minimum remnant width (mm)', 'Mindestbreite Reststück (mm)', 'Largeur minimale de chute (mm)'),
            'CUTTING.UI.param.part_spacing_mm' => $v('Distanza tra i pezzi (mm)', 'Part spacing (mm)', 'Teileabstand (mm)', 'Espacement des pièces (mm)'),
            'CUTTING.UI.param.remnant_priority_enabled' => $v('Usa prima gli sfridi', 'Use remnants first', 'Reststücke zuerst verwenden', 'Utiliser d’abord les chutes'),
            'CUTTING.UI.param.tail_trim_mm' => $v('Refilo di coda (mm)', 'Tail trim (mm)', 'Endbeschnitt (mm)', 'Rognage de queue (mm)'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function demand(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.UI.demand.add' => $v('Aggiungi pezzo', 'Add piece', 'Teil hinzufügen', 'Ajouter une pièce'),
            'CUTTING.UI.demand.add_line' => $v('Aggiungi riga all’importazione', 'Add line to the import', 'Zeile zum Import hinzufügen', 'Ajouter la ligne à l’import'),
            'CUTTING.UI.demand.deleted' => $v('Riga eliminata.', 'Line deleted.', 'Position gelöscht.', 'Ligne supprimée.'),
            'CUTTING.UI.demand.empty' => $v('Nessun pezzo richiesto.', 'No pieces required.', 'Kein Bedarf erfasst.', 'Aucune pièce demandée.'),
            'CUTTING.UI.demand.import' => $v('Importa da ordini / preventivo', 'Import from orders / quote', 'Aus Aufträgen / Angebot importieren', 'Importer depuis ordres / devis'),
            'CUTTING.UI.demand.import_do' => $v('Importa', 'Import', 'Importieren', 'Importer'),
            'CUTTING.UI.demand.imported' => $v('Righe importate.', 'Lines imported.', 'Positionen importiert.', 'Lignes importées.'),
            'CUTTING.UI.demand.line' => $v('Riga di taglio', 'Cut line', 'Zuschnittposition', 'Ligne de coupe'),
            'CUTTING.UI.demand.lines' => $v('Righe', 'Lines', 'Positionen', 'Lignes'),
            'CUTTING.UI.demand.pieces' => $v('Pezzi', 'Pieces', 'Teile', 'Pièces'),
            'CUTTING.UI.demand.saved' => $v('Fabbisogno salvato.', 'Demand saved.', 'Bedarf gespeichert.', 'Besoin enregistré.'),
            'CUTTING.UI.demand.source' => $v('Origine', 'Source', 'Herkunft', 'Origine'),
            'CUTTING.UI.demand.source_type' => $v('Tipo di origine', 'Source type', 'Herkunftsart', 'Type d’origine'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function viewer(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.UI.viewer.angles' => $v('Angoli', 'Angles', 'Winkel', 'Angles'),
            'CUTTING.UI.viewer.aria' => $v('Schema di taglio in scala: usa + e − per lo zoom, le frecce per spostare', 'Cutting pattern to scale: use + and − to zoom, arrow keys to pan', 'Zuschnittplan maßstäblich: + und − zum Zoomen, Pfeiltasten zum Verschieben', 'Plan de coupe à l’échelle : + et − pour zoomer, flèches pour déplacer'),
            'CUTTING.UI.viewer.first' => $v('Primo passo', 'First step', 'Erster Schritt', 'Première étape'),
            'CUTTING.UI.viewer.last' => $v('Ultimo passo', 'Last step', 'Letzter Schritt', 'Dernière étape'),
            'CUTTING.UI.viewer.legend_cut' => $v('Linee di taglio numerate', 'Numbered cut lines', 'Nummerierte Schnittlinien', 'Lignes de coupe numérotées'),
            'CUTTING.UI.viewer.legend_defect' => $v('Zona di difetto', 'Defect zone', 'Fehlerzone', 'Zone de défaut'),
            'CUTTING.UI.viewer.legend_remnant' => $v('Sfrido riutilizzabile', 'Reusable remnant', 'Wiederverwendbarer Rest', 'Chute réutilisable'),
            'CUTTING.UI.viewer.legend_scrap' => $v('Scarto', 'Scrap', 'Verschnitt', 'Rebut'),
            'CUTTING.UI.viewer.next' => $v('Passo successivo', 'Next step', 'Nächster Schritt', 'Étape suivante'),
            'CUTTING.UI.viewer.pause' => $v('Pausa', 'Pause', 'Pause', 'Pause'),
            'CUTTING.UI.viewer.piece' => $v('Pezzo', 'Piece', 'Teil', 'Pièce'),
            'CUTTING.UI.viewer.play' => $v('Riproduci', 'Play', 'Abspielen', 'Lecture'),
            'CUTTING.UI.viewer.prev' => $v('Passo precedente', 'Previous step', 'Vorheriger Schritt', 'Étape précédente'),
            'CUTTING.UI.viewer.reset' => $v('Adatta', 'Fit', 'Einpassen', 'Ajuster'),
            'CUTTING.UI.viewer.stage' => $v('fase', 'stage', 'Stufe', 'étape de coupe'),
            'CUTTING.UI.viewer.step' => $v('Passo', 'Step', 'Schritt', 'Étape'),
            'CUTTING.UI.viewer.toolbar' => $v('Comandi del visualizzatore', 'Viewer controls', 'Anzeigesteuerung', 'Commandes du visualiseur'),
            'CUTTING.UI.viewer.zoom_in' => $v('Ingrandisci', 'Zoom in', 'Vergrößern', 'Agrandir'),
            'CUTTING.UI.viewer.zoom_out' => $v('Riduci', 'Zoom out', 'Verkleinern', 'Réduire'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function execution(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.UI.exec.confirm_pattern' => $v('Conferma schema e registra sfridi', 'Confirm pattern and register remnants', 'Plan bestätigen und Reststücke erfassen', 'Confirmer le plan et enregistrer les chutes'),
            'CUTTING.UI.exec.confirm_pattern_hint' => $v('Scala la barra o lastra dal magazzino e registra gli sfridi nel WMS. Confermare?', 'Deducts the bar or sheet from stock and registers the remnants in the WMS. Confirm?', 'Bucht die Stange oder Platte vom Bestand ab und erfasst die Reststücke im WMS. Bestätigen?', 'Décompte la barre ou la plaque du stock et enregistre les chutes dans le WMS. Confirmer ?'),
            'CUTTING.UI.exec.confirm_step' => $v('Conferma taglio', 'Confirm cut', 'Schnitt bestätigen', 'Confirmer la coupe'),
            'CUTTING.UI.exec.labels' => $v('Etichette da stampare', 'Labels to print', 'Zu druckende Etiketten', 'Étiquettes à imprimer'),
            'CUTTING.UI.exec.location' => $v('Ubicazione nuovi sfridi', 'Location of new remnants', 'Lagerort neuer Reststücke', 'Emplacement des nouvelles chutes'),
            'CUTTING.UI.exec.locked' => $v('Il lavoro non è eseguibile (simulazione, bozza, annullato o già eseguito).', 'The job cannot be executed (simulation, draft, cancelled or already executed).', 'Der Auftrag ist nicht ausführbar (Simulation, Entwurf, storniert oder bereits ausgeführt).', 'Le travail n’est pas exécutable (simulation, brouillon, annulé ou déjà exécuté).'),
            'CUTTING.UI.exec.new_remnants' => $v('Nuovi sfridi riutilizzabili', 'New reusable remnants', 'Neue wiederverwendbare Reststücke', 'Nouvelles chutes réutilisables'),
            'CUTTING.UI.exec.pattern_executed' => $v('Schema eseguito, sfridi registrati.', 'Pattern executed, remnants registered.', 'Plan ausgeführt, Reststücke erfasst.', 'Plan exécuté, chutes enregistrées.'),
            'CUTTING.UI.exec.pieces_cut' => $v('pezzi tagliati', 'pieces cut', 'Teile geschnitten', 'pièces coupées'),
            'CUTTING.UI.exec.registered' => $v('Registrato nel WMS', 'Registered in the WMS', 'Im WMS erfasst', 'Enregistré dans le WMS'),
            'CUTTING.UI.exec.step_confirmed' => $v('Taglio confermato.', 'Cut confirmed.', 'Schnitt bestätigt.', 'Coupe confirmée.'),
            'CUTTING.UI.exec.title' => $v('Esecuzione dello schema', 'Pattern execution', 'Planausführung', 'Exécution du plan'),
            'CUTTING.UI.export.csv' => $v('Distinta CSV', 'CSV cut list', 'CSV-Zuschnittliste', 'Liste de coupe CSV'),
            'CUTTING.UI.export.xml' => $v('Schema XML', 'XML cut schema', 'XML-Schnittschema', 'Schéma de coupe XML'),
            'CUTTING.UI.export.dxf' => $v('Layout DXF', 'DXF layout', 'DXF-Layout', 'Plan DXF'),
            'CUTTING.UI.export.gcode' => $v('Programma G-code ISO', 'ISO G-code program', 'ISO-G-Code-Programm', 'Programme G-code ISO'),
            'CUTTING.UI.export.labels' => $v('Distinte ed etichette PDF', 'Cut sheets and labels PDF', 'Zuschnittlisten und Etiketten PDF', 'Feuilles de coupe et étiquettes PDF'),
            'CUTTING.UI.export.done' => $v('File scaricato.', 'File downloaded.', 'Datei heruntergeladen.', 'Fichier téléchargé.'),
            'CUTTING.UI.export.title' => $v('Esportazioni CNC e reparto', 'CNC and shop-floor exports', 'CNC- und Werkstattexporte', 'Exports CNC et atelier'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function remnants(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.UI.remnants.available' => $v('Sfridi disponibili', 'Available remnants', 'Verfügbare Reststücke', 'Chutes disponibles'),
            'CUTTING.UI.remnants.barcode_auto' => $v('Generato automaticamente se vuoto', 'Generated automatically when empty', 'Automatisch erzeugt, wenn leer', 'Généré automatiquement si vide'),
            'CUTTING.UI.remnants.deleted' => $v('Sfrido eliminato.', 'Remnant deleted.', 'Reststück gelöscht.', 'Chute supprimée.'),
            'CUTTING.UI.remnants.edit' => $v('Modifica sfrido', 'Edit remnant', 'Reststück bearbeiten', 'Modifier la chute'),
            'CUTTING.UI.remnants.empty' => $v('Nessuno sfrido registrato.', 'No remnants registered.', 'Keine Reststücke erfasst.', 'Aucune chute enregistrée.'),
            'CUTTING.UI.remnants.new' => $v('Nuovo sfrido', 'New remnant', 'Neues Reststück', 'Nouvelle chute'),
            'CUTTING.UI.remnants.no_location' => $v('Senza ubicazione', 'No location', 'Ohne Lagerort', 'Sans emplacement'),
            'CUTTING.UI.remnants.saved' => $v('Sfrido salvato.', 'Remnant saved.', 'Reststück gespeichert.', 'Chute enregistrée.'),
            'CUTTING.UI.remnants.subtitle' => $v('Sfridi (Reststücke) tracciati a magazzino con codice a barre, dimensioni, ubicazione e valore.', 'Offcuts (Reststücke) tracked in the warehouse with barcode, size, location and value.', 'Im Lager verfolgte Reststücke mit Barcode, Maßen, Lagerort und Wert.', 'Chutes suivies en entrepôt avec code-barres, dimensions, emplacement et valeur.'),
            'CUTTING.UI.remnants.value' => $v('Valore', 'Value', 'Wert', 'Valeur'),
            'CUTTING.UI.defect.aria' => $v('Lastra: trascina per mappare le zone di difetto', 'Slab: drag to map the defect zones', 'Platte: ziehen, um Fehlerzonen zu markieren', 'Plaque : glissez pour cartographier les zones de défaut'),
            'CUTTING.UI.defect.clear' => $v('Rimuovi tutte', 'Clear all', 'Alle entfernen', 'Tout effacer'),
            'CUTTING.UI.defect.edit' => $v('Zone di difetto', 'Defect zones', 'Fehlerzonen', 'Zones de défaut'),
            'CUTTING.UI.defect.hint' => $v('Trascina un rettangolo sulla lastra; clicca una zona per rimuoverla.', 'Drag a rectangle over the slab; click a zone to remove it.', 'Rechteck über die Platte ziehen; Zone anklicken, um sie zu entfernen.', 'Faites glisser un rectangle sur la plaque ; cliquez une zone pour la retirer.'),
            'CUTTING.UI.defect.remove' => $v('Rimuovi', 'Remove', 'Entfernen', 'Retirer'),
            'CUTTING.UI.defect.saved' => $v('Zone di difetto salvate.', 'Defect zones saved.', 'Fehlerzonen gespeichert.', 'Zones de défaut enregistrées.'),
            'CUTTING.UI.defect.type' => $v('Tipo di difetto', 'Defect type', 'Fehlerart', 'Type de défaut'),
            'CUTTING.UI.defect.type_knot' => $v('Nodo', 'Knot', 'Ast', 'Nœud'),
            'CUTTING.UI.defect.type_crack' => $v('Crepa', 'Crack', 'Riss', 'Fissure'),
            'CUTTING.UI.defect.type_vein' => $v('Venatura', 'Vein', 'Ader', 'Veine'),
            'CUTTING.UI.defect.type_stain' => $v('Macchia', 'Stain', 'Fleck', 'Tache'),
            'CUTTING.UI.defect.zones' => $v('zone', 'zones', 'Zonen', 'zones'),
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function stock(): array
    {
        $v = self::tuple();

        return [
            'CUTTING.UI.stock.active' => $v('Attivo', 'Active', 'Aktiv', 'Actif'),
            'CUTTING.UI.stock.available' => $v('Quantità disponibile', 'Available quantity', 'Verfügbare Menge', 'Quantité disponible'),
            'CUTTING.UI.stock.deleted' => $v('Profilo eliminato.', 'Profile deleted.', 'Profil gelöscht.', 'Profil supprimé.'),
            'CUTTING.UI.stock.edit' => $v('Modifica profilo', 'Edit profile', 'Profil bearbeiten', 'Modifier le profil'),
            'CUTTING.UI.stock.empty' => $v('Nessun profilo di magazzino.', 'No stock profiles.', 'Keine Lagerprofile.', 'Aucun profil de stock.'),
            'CUTTING.UI.stock.inactive' => $v('Non attivo', 'Inactive', 'Inaktiv', 'Inactif'),
            'CUTTING.UI.stock.new' => $v('Nuovo profilo', 'New profile', 'Neues Profil', 'Nouveau profil'),
            'CUTTING.UI.stock.saved' => $v('Profilo salvato.', 'Profile saved.', 'Profil gespeichert.', 'Profil enregistré.'),
            'CUTTING.UI.stock.subtitle' => $v('Lunghezze commerciali di barre e formati standard di lastre con costo e disponibilità.', 'Commercial bar lengths and standard sheet formats with cost and availability.', 'Handelsübliche Stangenlängen und Standardplattenformate mit Kosten und Verfügbarkeit.', 'Longueurs commerciales de barres et formats standard de plaques avec coût et disponibilité.'),
            'CUTTING.UI.stock.unit_cost' => $v('Costo unitario', 'Unit cost', 'Stückkosten', 'Coût unitaire'),
            'CUTTING.UI.stock.unlimited_hint' => $v('Vuoto = illimitato', 'Empty = unlimited', 'Leer = unbegrenzt', 'Vide = illimité'),
        ];
    }
}
