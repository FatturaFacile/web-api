<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the custom fields, form builder and print template designer (Mod 010, Issue #254): navigation and page titles, the form builder, the
 * runtime form, the grid tools, the print template list and the three pane template designer. Each entry is [it, en, de, fr]; the Italian text serves
 * it-CH and it-IT, the German text de-CH and the French text fr-CH. Legal acronyms (QR-IBAN, IVA, SDI) stay untranslated. The names of the fields, the
 * field types, the entities, the rule operators, the template blocks, the printed labels and the API codes (CUSTOM_FIELDS.FIELD.*, TYPE.*, ENTITY.*, OP.*,
 * BLOCK.*, LBL.*, MSG.*, ERR.*, VAL.*) are in CustomFieldsCatalogTranslations and are not repeated here.
 */
final class CustomFieldsUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::general(),
            self::builder(),
            self::runtime(),
            self::grid(),
            self::templates(),
            self::designer(),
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
            'NAV.CUSTOM_FIELDS' => ['Campi personalizzati', 'Custom fields', 'Benutzerdefinierte Felder', 'Champs personnalisés'],
            'NAV.CUSTOM_FIELDS_BUILDER' => ['Costruttore di moduli', 'Form builder', 'Formular-Designer', 'Constructeur de formulaires'],
            'NAV.CUSTOM_FIELDS_TEMPLATES' => ['Modelli di stampa', 'Print templates', 'Druckvorlagen', 'Modèles d\'impression'],
            'NAV.CUSTOM_FIELDS_DESIGNER' => ['Designer del modello', 'Template designer', 'Vorlagen-Designer', 'Concepteur de modèle'],
            'PAGE_TITLE.CUSTOM_FIELDS_BUILDER' => ['Costruttore di moduli', 'Form builder', 'Formular-Designer', 'Constructeur de formulaires'],
            'PAGE_TITLE.CUSTOM_FIELDS_TEMPLATES' => ['Modelli di stampa', 'Print templates', 'Druckvorlagen', 'Modèles d\'impression'],
            'PAGE_TITLE.CUSTOM_FIELDS_DESIGNER' => ['Designer del modello di stampa', 'Print template designer', 'Druckvorlagen-Designer', 'Concepteur de modèle d\'impression'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function general(): array
    {
        return [
            'CUSTOM_FIELDS.UI.apply' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'CUSTOM_FIELDS.UI.archive' => ['Archivia', 'Archive', 'Archivieren', 'Archiver'],
            'CUSTOM_FIELDS.UI.archived' => ['Archiviati', 'Archived', 'Archiviert', 'Archivés'],
            'CUSTOM_FIELDS.UI.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'CUSTOM_FIELDS.UI.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'CUSTOM_FIELDS.UI.clear' => ['Azzera', 'Clear', 'Zurücksetzen', 'Effacer'],
            'CUSTOM_FIELDS.UI.delete' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'CUSTOM_FIELDS.UI.duplicate' => ['Duplica', 'Duplicate', 'Duplizieren', 'Dupliquer'],
            'CUSTOM_FIELDS.UI.edit' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'CUSTOM_FIELDS.UI.error_generic' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L\'opération a échoué.'],
            'CUSTOM_FIELDS.UI.loading' => ['Caricamento in corso…', 'Loading…', 'Wird geladen…', 'Chargement en cours…'],
            'CUSTOM_FIELDS.UI.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'CUSTOM_FIELDS.UI.restore' => ['Ripristina', 'Restore', 'Wiederherstellen', 'Restaurer'],
            'CUSTOM_FIELDS.UI.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'CUSTOM_FIELDS.UI.view' => ['Visualizza', 'View', 'Anzeigen', 'Afficher'],
            'CUSTOM_FIELDS.UI.design' => ['Progetta', 'Design', 'Gestalten', 'Concevoir'],
            'CUSTOM_FIELDS.UI.columns' => ['Numero di colonne', 'Number of columns', 'Anzahl Spalten', 'Nombre de colonnes'],
            'CUSTOM_FIELDS.UI.system' => ['Di sistema', 'System', 'System', 'Système'],
            'CUSTOM_FIELDS.UI.default_tab' => ['Generale', 'General', 'Allgemein', 'Général'],
            'CUSTOM_FIELDS.UI.default_section' => ['Campi personalizzati', 'Custom fields', 'Benutzerdefinierte Felder', 'Champs personnalisés'],
            'CUSTOM_FIELDS.UI.entity' => ['Entità', 'Entity', 'Entität', 'Entité'],
            'CUSTOM_FIELDS.UI.record_tab_title' => ['Campi personalizzati', 'Custom fields', 'Benutzerdefinierte Felder', 'Champs personnalisés'],
            'CUSTOM_FIELDS.UI.customer_custom_fields' => ['Campi personalizzati', 'Custom fields', 'Benutzerdefinierte Felder', 'Champs personnalisés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function builder(): array
    {
        return [
            'CUSTOM_FIELDS.UI.builder_title' => ['Costruttore di moduli', 'Form builder', 'Formular-Designer', 'Constructeur de formulaires'],
            'CUSTOM_FIELDS.UI.builder_subtitle' => [
                'Aggiungi campi ai moduli di clienti, articoli, preventivi, fatture e DDT trascinandoli nelle schede e nelle sezioni.',
                'Add fields to the forms of customers, products, quotes, invoices and delivery notes by dragging them into tabs and sections.',
                'Fügen Sie den Formularen von Kunden, Artikeln, Offerten, Rechnungen und Lieferscheinen Felder hinzu, indem Sie sie in Register und Abschnitte ziehen.',
                'Ajoutez des champs aux formulaires des clients, articles, devis, factures et bons de livraison en les glissant dans les onglets et les sections.',
            ],
            'CUSTOM_FIELDS.UI.palette' => ['Tipi di campo', 'Field types', 'Feldtypen', 'Types de champ'],
            'CUSTOM_FIELDS.UI.palette_hint' => [
                'Trascina un tipo nel modulo oppure fai clic per aggiungerlo.',
                'Drag a type into the form or click it to add it.',
                'Ziehen Sie einen Typ in das Formular oder klicken Sie darauf, um ihn hinzuzufügen.',
                'Glissez un type dans le formulaire ou cliquez dessus pour l\'ajouter.',
            ],
            'CUSTOM_FIELDS.UI.new_field' => ['Nuovo campo', 'New field', 'Neues Feld', 'Nouveau champ'],
            'CUSTOM_FIELDS.UI.edit_field' => ['Modifica campo', 'Edit field', 'Feld bearbeiten', 'Modifier le champ'],
            'CUSTOM_FIELDS.UI.add_tab' => ['Aggiungi scheda', 'Add tab', 'Register hinzufügen', 'Ajouter un onglet'],
            'CUSTOM_FIELDS.UI.new_tab' => ['Nuova scheda', 'New tab', 'Neues Register', 'Nouvel onglet'],
            'CUSTOM_FIELDS.UI.tab_name' => ['Nome della scheda', 'Tab name', 'Name des Registers', 'Nom de l\'onglet'],
            'CUSTOM_FIELDS.UI.remove_tab' => ['Rimuovi scheda', 'Remove tab', 'Register entfernen', 'Supprimer l\'onglet'],
            'CUSTOM_FIELDS.UI.confirm_remove_tab' => [
                'Rimuovere la scheda? I campi che contiene passano alla prima scheda.',
                'Remove the tab? Its fields move to the first tab.',
                'Register entfernen? Die enthaltenen Felder wechseln in das erste Register.',
                'Supprimer l\'onglet ? Ses champs passent dans le premier onglet.',
            ],
            'CUSTOM_FIELDS.UI.add_section' => ['Aggiungi sezione', 'Add section', 'Abschnitt hinzufügen', 'Ajouter une section'],
            'CUSTOM_FIELDS.UI.section_name' => ['Nome della sezione', 'Section name', 'Name des Abschnitts', 'Nom de la section'],
            'CUSTOM_FIELDS.UI.remove_section' => ['Rimuovi sezione', 'Remove section', 'Abschnitt entfernen', 'Supprimer la section'],
            'CUSTOM_FIELDS.UI.collapsible' => ['Comprimibile', 'Collapsible', 'Einklappbar', 'Repliable'],
            'CUSTOM_FIELDS.UI.collapsed' => ['Compressa all\'apertura', 'Collapsed on open', 'Beim Öffnen eingeklappt', 'Repliée à l\'ouverture'],
            'CUSTOM_FIELDS.UI.drop_here' => ['Trascina qui un campo', 'Drop a field here', 'Feld hier ablegen', 'Déposez un champ ici'],
            'CUSTOM_FIELDS.UI.save_layout' => ['Salva layout', 'Save layout', 'Layout speichern', 'Enregistrer la disposition'],
            'CUSTOM_FIELDS.UI.layout_saved' => ['Layout salvato.', 'Layout saved.', 'Layout gespeichert.', 'Disposition enregistrée.'],
            'CUSTOM_FIELDS.UI.field_saved' => ['Campo salvato.', 'Field saved.', 'Feld gespeichert.', 'Champ enregistré.'],
            'CUSTOM_FIELDS.UI.field_archived' => ['Campo archiviato: i valori restano conservati.', 'Field archived: its values are kept.', 'Feld archiviert: die Werte bleiben erhalten.', 'Champ archivé : ses valeurs sont conservées.'],
            'CUSTOM_FIELDS.UI.field_restored' => ['Campo ripristinato.', 'Field restored.', 'Feld wiederhergestellt.', 'Champ restauré.'],
            'CUSTOM_FIELDS.UI.confirm_archive' => [
                'Archiviare il campo? Scompare dai moduli ma i valori già inseriti restano conservati.',
                'Archive the field? It disappears from the forms but the values already entered are kept.',
                'Feld archivieren? Es verschwindet aus den Formularen, die bereits erfassten Werte bleiben jedoch erhalten.',
                'Archiver le champ ? Il disparaît des formulaires mais les valeurs déjà saisies sont conservées.',
            ],
            'CUSTOM_FIELDS.UI.no_archived' => ['Nessun campo archiviato.', 'No archived fields.', 'Keine archivierten Felder.', 'Aucun champ archivé.'],
            'CUSTOM_FIELDS.UI.help_text' => ['Testo di aiuto', 'Help text', 'Hilfetext', 'Texte d\'aide'],
            'CUSTOM_FIELDS.UI.placeholder' => ['Segnaposto', 'Placeholder', 'Platzhalter', 'Texte indicatif'],
            'CUSTOM_FIELDS.UI.required_hint' => [
                'Obbligatorio sempre, oppure solo quando la regola qui sotto è soddisfatta.',
                'Always required, or only when the rule below is met.',
                'Immer erforderlich oder nur, wenn die folgende Regel erfüllt ist.',
                'Toujours obligatoire, ou seulement lorsque la règle ci-dessous est remplie.',
            ],
            'CUSTOM_FIELDS.UI.visibility_hint' => [
                'Il campo è mostrato sempre, oppure solo quando la regola è soddisfatta.',
                'The field is always shown, or only when the rule is met.',
                'Das Feld wird immer angezeigt oder nur, wenn die Regel erfüllt ist.',
                'Le champ est toujours affiché, ou seulement lorsque la règle est remplie.',
            ],
            'CUSTOM_FIELDS.UI.conditional' => ['Condizionale', 'Conditional', 'Bedingt', 'Conditionnel'],
            'CUSTOM_FIELDS.UI.rule_add_condition' => ['Aggiungi condizione', 'Add condition', 'Bedingung hinzufügen', 'Ajouter une condition'],
            'CUSTOM_FIELDS.UI.rule_add_group' => ['Aggiungi gruppo', 'Add group', 'Gruppe hinzufügen', 'Ajouter un groupe'],
            'CUSTOM_FIELDS.UI.rule_remove' => ['Rimuovi', 'Remove', 'Entfernen', 'Retirer'],
            'CUSTOM_FIELDS.UI.rule_remove_group' => ['Rimuovi gruppo', 'Remove group', 'Gruppe entfernen', 'Retirer le groupe'],
            'CUSTOM_FIELDS.UI.rule_combinator' => ['Combinazione', 'Combination', 'Verknüpfung', 'Combinaison'],
            'CUSTOM_FIELDS.UI.rule_field' => ['Campo', 'Field', 'Feld', 'Champ'],
            'CUSTOM_FIELDS.UI.rule_value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'CUSTOM_FIELDS.UI.rule_value_list' => ['Valori separati da virgola', 'Comma separated values', 'Durch Komma getrennte Werte', 'Valeurs séparées par des virgules'],
            'CUSTOM_FIELDS.UI.options' => ['Opzioni', 'Options', 'Optionen', 'Options'],
            'CUSTOM_FIELDS.UI.add_option' => ['Aggiungi opzione', 'Add option', 'Option hinzufügen', 'Ajouter une option'],
            'CUSTOM_FIELDS.UI.option_label' => ['Etichetta dell\'opzione', 'Option label', 'Bezeichnung der Option', 'Libellé de l\'option'],
            'CUSTOM_FIELDS.UI.option_value' => ['Valore dell\'opzione', 'Option value', 'Wert der Option', 'Valeur de l\'option'],
            'CUSTOM_FIELDS.UI.min' => ['Minimo', 'Minimum', 'Minimum', 'Minimum'],
            'CUSTOM_FIELDS.UI.max' => ['Massimo', 'Maximum', 'Maximum', 'Maximum'],
            'CUSTOM_FIELDS.UI.min_length' => ['Lunghezza minima', 'Minimum length', 'Minimale Länge', 'Longueur minimale'],
            'CUSTOM_FIELDS.UI.max_length' => ['Lunghezza massima', 'Maximum length', 'Maximale Länge', 'Longueur maximale'],
            'CUSTOM_FIELDS.UI.pattern' => ['Espressione regolare', 'Regular expression', 'Regulärer Ausdruck', 'Expression régulière'],
            'CUSTOM_FIELDS.UI.precision' => ['Decimali', 'Decimals', 'Dezimalstellen', 'Décimales'],
            'CUSTOM_FIELDS.UI.multiline' => ['Testo su più righe', 'Multi-line text', 'Mehrzeiliger Text', 'Texte sur plusieurs lignes'],
            'CUSTOM_FIELDS.UI.include_time' => ['Includi l\'ora', 'Include the time', 'Uhrzeit einschliessen', 'Inclure l\'heure'],
            'CUSTOM_FIELDS.UI.formula' => ['Formula', 'Formula', 'Formel', 'Formule'],
            'CUSTOM_FIELDS.UI.formula_variables' => ['Campi utilizzabili', 'Available fields', 'Verfügbare Felder', 'Champs disponibles'],
            'CUSTOM_FIELDS.UI.formula_preview' => ['Anteprima del calcolo', 'Calculation preview', 'Vorschau der Berechnung', 'Aperçu du calcul'],
            'CUSTOM_FIELDS.UI.formula_check_server' => ['Verifica sul server', 'Check on the server', 'Auf dem Server prüfen', 'Vérifier sur le serveur'],
            'CUSTOM_FIELDS.UI.formula_server_result' => ['Risultato del server', 'Server result', 'Ergebnis des Servers', 'Résultat du serveur'],
            'CUSTOM_FIELDS.UI.target_entity' => ['Entità collegata', 'Linked entity', 'Verknüpfte Entität', 'Entité liée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function runtime(): array
    {
        return [
            'CUSTOM_FIELDS.UI.err_required' => ['Campo obbligatorio.', 'This field is required.', 'Dieses Feld ist erforderlich.', 'Ce champ est obligatoire.'],
            'CUSTOM_FIELDS.UI.err_min' => ['Valore inferiore al minimo consentito.', 'The value is below the allowed minimum.', 'Der Wert liegt unter dem zulässigen Minimum.', 'La valeur est inférieure au minimum autorisé.'],
            'CUSTOM_FIELDS.UI.err_max' => ['Valore superiore al massimo consentito.', 'The value is above the allowed maximum.', 'Der Wert liegt über dem zulässigen Maximum.', 'La valeur dépasse le maximum autorisé.'],
            'CUSTOM_FIELDS.UI.err_pattern' => ['Il valore non rispetta il formato richiesto.', 'The value does not match the required format.', 'Der Wert entspricht nicht dem verlangten Format.', 'La valeur ne respecte pas le format requis.'],
            'CUSTOM_FIELDS.UI.err_number' => ['Inserisci un numero valido.', 'Enter a valid number.', 'Geben Sie eine gültige Zahl ein.', 'Saisissez un nombre valide.'],
            'CUSTOM_FIELDS.UI.err_option' => ['Scegli un valore tra quelli disponibili.', 'Choose one of the available values.', 'Wählen Sie einen der verfügbaren Werte.', 'Choisissez l\'une des valeurs disponibles.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function grid(): array
    {
        return [
            'CUSTOM_FIELDS.UI.grid_columns' => ['Colonne personalizzate', 'Custom columns', 'Benutzerdefinierte Spalten', 'Colonnes personnalisées'],
            'CUSTOM_FIELDS.UI.grid_filters' => ['Filtri personalizzati', 'Custom filters', 'Benutzerdefinierte Filter', 'Filtres personnalisés'],
            'CUSTOM_FIELDS.UI.grid_export' => ['Esporta', 'Export', 'Exportieren', 'Exporter'],
            'CUSTOM_FIELDS.UI.export_csv' => ['Esporta in CSV', 'Export as CSV', 'Als CSV exportieren', 'Exporter en CSV'],
            'CUSTOM_FIELDS.UI.export_xlsx' => ['Esporta in Excel', 'Export as Excel', 'Als Excel exportieren', 'Exporter en Excel'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function templates(): array
    {
        return [
            'CUSTOM_FIELDS.UI.templates_title' => ['Modelli di stampa', 'Print templates', 'Druckvorlagen', 'Modèles d\'impression'],
            'CUSTOM_FIELDS.UI.templates_subtitle' => [
                'Crea più modelli PDF per marchio, linea di prodotto e lingua. Il modello predefinito è scelto in automatico, ma puoi cambiarlo su ogni documento.',
                'Create several PDF templates per brand, product line and language. The default template is picked automatically, and you can override it on each document.',
                'Erstellen Sie mehrere PDF-Vorlagen pro Marke, Produktlinie und Sprache. Die Standardvorlage wird automatisch gewählt und kann pro Dokument überschrieben werden.',
                'Créez plusieurs modèles PDF par marque, ligne de produits et langue. Le modèle par défaut est choisi automatiquement et peut être remplacé sur chaque document.',
            ],
            'CUSTOM_FIELDS.UI.new_template' => ['Nuovo modello', 'New template', 'Neue Vorlage', 'Nouveau modèle'],
            'CUSTOM_FIELDS.UI.template_default' => ['Predefinito', 'Default', 'Standard', 'Par défaut'],
            'CUSTOM_FIELDS.UI.make_default' => ['Imposta come predefinito', 'Make default', 'Als Standard festlegen', 'Définir par défaut'],
            'CUSTOM_FIELDS.UI.template_saved' => ['Modello salvato.', 'Template saved.', 'Vorlage gespeichert.', 'Modèle enregistré.'],
            'CUSTOM_FIELDS.UI.template_deleted' => ['Modello eliminato.', 'Template deleted.', 'Vorlage gelöscht.', 'Modèle supprimé.'],
            'CUSTOM_FIELDS.UI.confirm_delete_template' => ['Eliminare il modello?', 'Delete the template?', 'Vorlage löschen?', 'Supprimer le modèle ?'],
            'CUSTOM_FIELDS.UI.template_scope_hint' => [
                'Marchio, linea di prodotto e lingua restringono i documenti a cui il modello si applica; lasciali vuoti per applicarlo a tutti.',
                'Brand, product line and language narrow the documents the template applies to; leave them empty to apply it to all.',
                'Marke, Produktlinie und Sprache schränken die Dokumente ein, für die die Vorlage gilt; leer lassen, damit sie für alle gilt.',
                'La marque, la ligne de produits et la langue limitent les documents concernés ; laissez-les vides pour les appliquer à tous.',
            ],
            'CUSTOM_FIELDS.UI.system_readonly' => [
                'Modello di sistema: non è modificabile, ma puoi duplicarlo.',
                'System template: it cannot be edited, but you can duplicate it.',
                'Systemvorlage: Sie kann nicht bearbeitet, aber dupliziert werden.',
                'Modèle système : il n\'est pas modifiable, mais vous pouvez le dupliquer.',
            ],
            'CUSTOM_FIELDS.UI.duplicate_to_edit' => ['Duplica per modificare', 'Duplicate to edit', 'Zum Bearbeiten duplizieren', 'Dupliquer pour modifier'],
            'CUSTOM_FIELDS.UI.import' => ['Importa', 'Import', 'Importieren', 'Importer'],
            'CUSTOM_FIELDS.UI.import_json' => ['Importa da JSON', 'Import from JSON', 'Aus JSON importieren', 'Importer depuis JSON'],
            'CUSTOM_FIELDS.UI.export_json' => ['Esporta in JSON', 'Export as JSON', 'Als JSON exportieren', 'Exporter en JSON'],
            'CUSTOM_FIELDS.UI.import_strategy_hint' => [
                'Se esiste già un modello con lo stesso codice scegli cosa fare.',
                'If a template with the same code already exists, choose what to do.',
                'Wenn bereits eine Vorlage mit demselben Code existiert, wählen Sie das Vorgehen.',
                'Si un modèle avec le même code existe déjà, choisissez quoi faire.',
            ],
            'CUSTOM_FIELDS.UI.strategy_skip' => ['Salta', 'Skip', 'Überspringen', 'Ignorer'],
            'CUSTOM_FIELDS.UI.strategy_rename' => ['Importa con un altro codice', 'Import with a new code', 'Mit neuem Code importieren', 'Importer avec un nouveau code'],
            'CUSTOM_FIELDS.UI.strategy_replace' => ['Sostituisci', 'Replace', 'Ersetzen', 'Remplacer'],
            'CUSTOM_FIELDS.UI.import_created' => ['Modello importato.', 'Template imported.', 'Vorlage importiert.', 'Modèle importé.'],
            'CUSTOM_FIELDS.UI.import_skipped' => ['Modello già presente: importazione saltata.', 'The template already exists: import skipped.', 'Die Vorlage existiert bereits: Import übersprungen.', 'Le modèle existe déjà : importation ignorée.'],
            'CUSTOM_FIELDS.UI.import_replaced' => ['Modello esistente sostituito.', 'Existing template replaced.', 'Bestehende Vorlage ersetzt.', 'Modèle existant remplacé.'],
            'CUSTOM_FIELDS.UI.import_unreadable' => ['Il file non è un modello di stampa valido.', 'The file is not a valid print template.', 'Die Datei ist keine gültige Druckvorlage.', 'Le fichier n\'est pas un modèle d\'impression valide.'],
            'CUSTOM_FIELDS.UI.import_missing_fields' => [
                'Alcuni campi personalizzati usati dal modello non esistono in questo ambiente.',
                'Some custom fields used by the template do not exist in this environment.',
                'Einige vom Modell verwendete benutzerdefinierte Felder existieren in dieser Umgebung nicht.',
                'Certains champs personnalisés utilisés par le modèle n\'existent pas dans cet environnement.',
            ],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function designer(): array
    {
        return [
            'CUSTOM_FIELDS.UI.designer_title_new' => ['Nuovo modello di stampa', 'New print template', 'Neue Druckvorlage', 'Nouveau modèle d\'impression'],
            'CUSTOM_FIELDS.UI.designer_title_edit' => ['Modifica modello di stampa', 'Edit print template', 'Druckvorlage bearbeiten', 'Modifier le modèle d\'impression'],
            'CUSTOM_FIELDS.UI.designer_subtitle' => [
                'Trascina i blocchi nella pagina, regola le proprietà a destra e controlla l\'anteprima PDF dal vivo.',
                'Drag blocks onto the page, adjust their properties on the right and check the live PDF preview.',
                'Ziehen Sie Blöcke auf die Seite, passen Sie rechts ihre Eigenschaften an und prüfen Sie die PDF-Live-Vorschau.',
                'Glissez les blocs sur la page, réglez leurs propriétés à droite et vérifiez l\'aperçu PDF en direct.',
            ],
            'CUSTOM_FIELDS.UI.palette_blocks_hint' => [
                'Trascina un blocco nella pagina oppure fai clic per aggiungerlo.',
                'Drag a block onto the page or click it to add it.',
                'Ziehen Sie einen Block auf die Seite oder klicken Sie darauf, um ihn hinzuzufügen.',
                'Glissez un bloc sur la page ou cliquez dessus pour l\'ajouter.',
            ],
            'CUSTOM_FIELDS.UI.drop_blocks_here' => ['Trascina qui i blocchi della pagina', 'Drop the page blocks here', 'Seitenblöcke hier ablegen', 'Déposez ici les blocs de la page'],
            'CUSTOM_FIELDS.UI.select_block' => ['Seleziona un blocco per modificarne le proprietà.', 'Select a block to edit its properties.', 'Wählen Sie einen Block, um seine Eigenschaften zu bearbeiten.', 'Sélectionnez un bloc pour modifier ses propriétés.'],
            'CUSTOM_FIELDS.UI.inspector_template' => ['Modello', 'Template', 'Vorlage', 'Modèle'],
            'CUSTOM_FIELDS.UI.inspector_page' => ['Pagina', 'Page', 'Seite', 'Page'],
            'CUSTOM_FIELDS.UI.inspector_block' => ['Blocco', 'Block', 'Block', 'Bloc'],
            'CUSTOM_FIELDS.UI.live_preview' => ['Anteprima PDF dal vivo', 'Live PDF preview', 'PDF-Live-Vorschau', 'Aperçu PDF en direct'],
            'CUSTOM_FIELDS.UI.preview_pdf' => ['Anteprima PDF', 'PDF preview', 'PDF-Vorschau', 'Aperçu PDF'],
            'CUSTOM_FIELDS.UI.preview_loading' => ['Generazione dell\'anteprima…', 'Generating the preview…', 'Vorschau wird erstellt…', 'Génération de l\'aperçu…'],
            'CUSTOM_FIELDS.UI.preview_failed' => ['Anteprima non disponibile.', 'The preview is not available.', 'Die Vorschau ist nicht verfügbar.', 'L\'aperçu n\'est pas disponible.'],
            'CUSTOM_FIELDS.UI.preview_document_id' => ['Documento di esempio (facoltativo)', 'Sample document (optional)', 'Beispieldokument (optional)', 'Document d\'exemple (facultatif)'],
            'CUSTOM_FIELDS.UI.block_visibility_hint' => [
                'Il blocco è stampato sempre, oppure solo quando la regola è soddisfatta.',
                'The block is always printed, or only when the rule is met.',
                'Der Block wird immer gedruckt oder nur, wenn die Regel erfüllt ist.',
                'Le bloc est toujours imprimé, ou seulement lorsque la règle est remplie.',
            ],
            'CUSTOM_FIELDS.UI.insert_field' => ['Inserisci campo', 'Insert field', 'Feld einfügen', 'Insérer un champ'],
            'CUSTOM_FIELDS.UI.free_text' => ['Testo libero', 'Free text', 'Freitext', 'Texte libre'],
            'CUSTOM_FIELDS.UI.rich_text_placeholder' => [
                'Scrivi il testo: usa {{variabile}} per inserire un dato del documento.',
                'Write the text: use {{variable}} to insert a document value.',
                'Text eingeben: Mit {{Variable}} fügen Sie einen Wert des Dokuments ein.',
                'Saisissez le texte : utilisez {{variable}} pour insérer une valeur du document.',
            ],
            'CUSTOM_FIELDS.UI.typography' => ['Tipografia', 'Typography', 'Typografie', 'Typographie'],
            'CUSTOM_FIELDS.UI.font_system' => ['Carattere di sistema', 'System font', 'Systemschrift', 'Police système'],
            'CUSTOM_FIELDS.UI.font_google' => ['Google Fonts (solo con motore Chromium)', 'Google Fonts (Chromium engine only)', 'Google Fonts (nur mit Chromium-Engine)', 'Google Fonts (moteur Chromium uniquement)'],
            'CUSTOM_FIELDS.UI.font_size' => ['Dimensione del carattere', 'Font size', 'Schriftgrösse', 'Taille de police'],
            'CUSTOM_FIELDS.UI.font_weight' => ['Spessore', 'Weight', 'Schriftstärke', 'Graisse'],
            'CUSTOM_FIELDS.UI.weight_normal' => ['Normale', 'Normal', 'Normal', 'Normal'],
            'CUSTOM_FIELDS.UI.weight_semibold' => ['Semi-grassetto', 'Semi-bold', 'Halbfett', 'Demi-gras'],
            'CUSTOM_FIELDS.UI.weight_bold' => ['Grassetto', 'Bold', 'Fett', 'Gras'],
            'CUSTOM_FIELDS.UI.text_colour' => ['Colore del testo', 'Text colour', 'Textfarbe', 'Couleur du texte'],
            'CUSTOM_FIELDS.UI.background' => ['Sfondo', 'Background', 'Hintergrund', 'Arrière-plan'],
            'CUSTOM_FIELDS.UI.align' => ['Allineamento', 'Alignment', 'Ausrichtung', 'Alignement'],
            'CUSTOM_FIELDS.UI.align_left' => ['A sinistra', 'Left', 'Links', 'À gauche'],
            'CUSTOM_FIELDS.UI.align_center' => ['Al centro', 'Centre', 'Zentriert', 'Au centre'],
            'CUSTOM_FIELDS.UI.align_right' => ['A destra', 'Right', 'Rechts', 'À droite'],
            'CUSTOM_FIELDS.UI.spacing_borders' => ['Spaziatura e bordi', 'Spacing and borders', 'Abstände und Rahmen', 'Espacement et bordures'],
            'CUSTOM_FIELDS.UI.padding_mm' => ['Margine interno (mm)', 'Padding (mm)', 'Innenabstand (mm)', 'Marge interne (mm)'],
            'CUSTOM_FIELDS.UI.margin_mm' => ['Margine (mm)', 'Margin (mm)', 'Rand (mm)', 'Marge (mm)'],
            'CUSTOM_FIELDS.UI.border_width' => ['Spessore del bordo', 'Border width', 'Rahmenstärke', 'Épaisseur de la bordure'],
            'CUSTOM_FIELDS.UI.border_colour' => ['Colore del bordo', 'Border colour', 'Rahmenfarbe', 'Couleur de la bordure'],
            'CUSTOM_FIELDS.UI.border_radius' => ['Angoli arrotondati', 'Rounded corners', 'Abgerundete Ecken', 'Coins arrondis'],
            'CUSTOM_FIELDS.UI.page_break_before' => ['Vai a pagina nuova prima del blocco', 'Start a new page before the block', 'Vor dem Block eine neue Seite beginnen', 'Commencer une nouvelle page avant le bloc'],
            'CUSTOM_FIELDS.UI.page_numbers' => ['Numeri di pagina', 'Page numbers', 'Seitenzahlen', 'Numéros de page'],
            'CUSTOM_FIELDS.UI.portrait' => ['Verticale', 'Portrait', 'Hochformat', 'Portrait'],
            'CUSTOM_FIELDS.UI.landscape' => ['Orizzontale', 'Landscape', 'Querformat', 'Paysage'],
            'CUSTOM_FIELDS.UI.height_mm' => ['Altezza (mm)', 'Height (mm)', 'Höhe (mm)', 'Hauteur (mm)'],
            'CUSTOM_FIELDS.UI.logo_height' => ['Altezza del logo (mm)', 'Logo height (mm)', 'Logohöhe (mm)', 'Hauteur du logo (mm)'],
            'CUSTOM_FIELDS.UI.thickness' => ['Spessore', 'Thickness', 'Stärke', 'Épaisseur'],
            'CUSTOM_FIELDS.UI.footer_text' => ['Testo a piè di pagina', 'Footer text', 'Fusszeile', 'Texte de pied de page'],
            'CUSTOM_FIELDS.UI.columns_short' => ['Colonne', 'Columns', 'Spalten', 'Colonnes'],
            'CUSTOM_FIELDS.UI.zebra' => ['Righe alternate', 'Alternating rows', 'Abwechselnde Zeilen', 'Lignes alternées'],
            'CUSTOM_FIELDS.UI.show_logo' => ['Mostra il logo', 'Show the logo', 'Logo anzeigen', 'Afficher le logo'],
            'CUSTOM_FIELDS.UI.show_contacts' => ['Mostra i contatti', 'Show the contacts', 'Kontaktdaten anzeigen', 'Afficher les contacts'],
            'CUSTOM_FIELDS.UI.show_fiscal_code' => ['Mostra P.IVA e codice fiscale', 'Show VAT number and tax code', 'MWST-Nummer und Steuernummer anzeigen', 'Afficher le numéro de TVA et le code fiscal'],
            'CUSTOM_FIELDS.UI.show_method' => ['Mostra il metodo di pagamento', 'Show the payment method', 'Zahlungsart anzeigen', 'Afficher le mode de paiement'],
            'CUSTOM_FIELDS.UI.show_scissors' => ['Mostra la linea di taglio', 'Show the cut line', 'Schnittlinie anzeigen', 'Afficher la ligne de coupe'],
            'CUSTOM_FIELDS.UI.show_subtotal' => ['Mostra il subtotale', 'Show the subtotal', 'Zwischensumme anzeigen', 'Afficher le sous-total'],
            'CUSTOM_FIELDS.UI.show_terms' => ['Mostra le condizioni', 'Show the terms', 'Bedingungen anzeigen', 'Afficher les conditions'],
            'CUSTOM_FIELDS.UI.show_vat' => ['Mostra il riepilogo IVA', 'Show the VAT summary', 'MWST-Zusammenfassung anzeigen', 'Afficher le récapitulatif TVA'],
        ];
    }
}
