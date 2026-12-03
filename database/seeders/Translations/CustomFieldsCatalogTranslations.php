<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Catalogue texts of the custom fields and print template module (Mod 010, Issue #254): API messages (MSG), domain errors (ERR), validation texts (VAL),
 * field names (FIELD), field types (TYPE), entities (ENTITY), rule operators (OP), template blocks (BLOCK), document types (DOC) and the labels printed by
 * the templates (LBL). Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH. Legal
 * acronyms (IBAN, QR-IBAN, IVA / MWST / TVA as written on documents) stay untranslated. Placeholders are written {name}. The UI texts are in
 * CustomFieldsUiFrontendTranslations.
 */
final class CustomFieldsCatalogTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::messages(),
            self::errors(),
            self::validation(),
            self::fields(),
            self::catalogs(),
            self::labels(),
            self::templates(),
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
    private static function messages(): array
    {
        return [
            'CUSTOM_FIELDS.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'CUSTOM_FIELDS.MSG.listed' => ['Elenco recuperato.', 'List retrieved.', 'Liste abgerufen.', 'Liste récupérée.'],
            'CUSTOM_FIELDS.MSG.definition_saved' => ['Campo personalizzato salvato.', 'Custom field saved.', 'Benutzerdefiniertes Feld gespeichert.', 'Champ personnalisé enregistré.'],
            'CUSTOM_FIELDS.MSG.definition_archived' => ['Campo personalizzato archiviato: i valori restano conservati.', 'Custom field archived: its values are kept.', 'Benutzerdefiniertes Feld archiviert: die Werte bleiben erhalten.', 'Champ personnalisé archivé : ses valeurs sont conservées.'],
            'CUSTOM_FIELDS.MSG.definition_restored' => ['Campo personalizzato ripristinato.', 'Custom field restored.', 'Benutzerdefiniertes Feld wiederhergestellt.', 'Champ personnalisé restauré.'],
            'CUSTOM_FIELDS.MSG.layout_saved' => ['Layout della scheda salvato.', 'Form layout saved.', 'Formularlayout gespeichert.', 'Disposition du formulaire enregistrée.'],
            'CUSTOM_FIELDS.MSG.formula_evaluated' => ['Formula calcolata.', 'Formula evaluated.', 'Formel berechnet.', 'Formule calculée.'],
            'CUSTOM_FIELDS.MSG.record_saved' => ['Campi personalizzati salvati.', 'Custom fields saved.', 'Benutzerdefinierte Felder gespeichert.', 'Champs personnalisés enregistrés.'],
            'CUSTOM_FIELDS.MSG.template_saved' => ['Modello di stampa salvato.', 'Print template saved.', 'Druckvorlage gespeichert.', 'Modèle d\'impression enregistré.'],
            'CUSTOM_FIELDS.MSG.template_deleted' => ['Modello di stampa eliminato.', 'Print template deleted.', 'Druckvorlage gelöscht.', 'Modèle d\'impression supprimé.'],
            'CUSTOM_FIELDS.MSG.template_default' => ['Modello impostato come predefinito.', 'Template set as default.', 'Vorlage als Standard festgelegt.', 'Modèle défini par défaut.'],
            'CUSTOM_FIELDS.MSG.template_exported' => ['Modello esportato.', 'Template exported.', 'Vorlage exportiert.', 'Modèle exporté.'],
            'CUSTOM_FIELDS.MSG.template_imported' => ['Importazione del modello completata.', 'Template import completed.', 'Import der Vorlage abgeschlossen.', 'Import du modèle terminé.'],
            'CUSTOM_FIELDS.MSG.template_assigned' => ['Modello di stampa assegnato al documento.', 'Print template assigned to the document.', 'Druckvorlage dem Dokument zugewiesen.', 'Modèle d\'impression attribué au document.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'CUSTOM_FIELDS.ERR.unknown_custom_field' => ['Il campo personalizzato «{key}» non esiste.', 'The custom field "{key}" does not exist.', 'Das benutzerdefinierte Feld «{key}» existiert nicht.', 'Le champ personnalisé « {key} » n\'existe pas.'],
            'CUSTOM_FIELDS.ERR.invalid_reference' => ['Il record collegato non esiste o appartiene a un\'altra azienda.', 'The referenced record does not exist or belongs to another company.', 'Der verknüpfte Datensatz existiert nicht oder gehört zu einem anderen Unternehmen.', 'L\'enregistrement lié n\'existe pas ou appartient à une autre entreprise.'],
            'CUSTOM_FIELDS.ERR.pattern_mismatch' => ['Il valore non rispetta il formato richiesto.', 'The value does not match the required format.', 'Der Wert entspricht nicht dem erforderlichen Format.', 'La valeur ne respecte pas le format requis.'],
            'CUSTOM_FIELDS.ERR.key_taken' => ['La chiave è già usata o riservata per questa entità.', 'The key is already used or reserved for this entity.', 'Der Schlüssel ist für diese Entität bereits vergeben oder reserviert.', 'La clé est déjà utilisée ou réservée pour cette entité.'],
            'CUSTOM_FIELDS.ERR.invalid_reference_target' => ['Scegli l\'entità a cui il campo fa riferimento.', 'Choose the entity the field refers to.', 'Wählen Sie die Entität, auf die das Feld verweist.', 'Choisissez l\'entité à laquelle le champ fait référence.'],
            'CUSTOM_FIELDS.ERR.invalid_rule' => ['La regola condizionale non è valida: controlla operatori e campi.', 'The conditional rule is not valid: check operators and fields.', 'Die bedingte Regel ist ungültig: Operatoren und Felder prüfen.', 'La règle conditionnelle n\'est pas valide : vérifiez opérateurs et champs.'],
            'CUSTOM_FIELDS.ERR.options_required' => ['Aggiungi almeno un\'opzione.', 'Add at least one option.', 'Fügen Sie mindestens eine Option hinzu.', 'Ajoutez au moins une option.'],
            'CUSTOM_FIELDS.ERR.options_invalid' => ['Le opzioni devono avere un valore univoco e non vuoto.', 'Options need a unique, non-empty value.', 'Optionen benötigen einen eindeutigen, nicht leeren Wert.', 'Les options doivent avoir une valeur unique et non vide.'],
            'CUSTOM_FIELDS.ERR.precision_invalid' => ['I decimali devono essere un numero da 0 a 6.', 'Decimals must be a number from 0 to 6.', 'Die Nachkommastellen müssen eine Zahl von 0 bis 6 sein.', 'Les décimales doivent être un nombre de 0 à 6.'],
            'CUSTOM_FIELDS.ERR.range_invalid' => ['Il massimo non può essere inferiore al minimo.', 'The maximum cannot be lower than the minimum.', 'Das Maximum darf nicht kleiner als das Minimum sein.', 'Le maximum ne peut pas être inférieur au minimum.'],
            'CUSTOM_FIELDS.ERR.pattern_invalid' => ['L\'espressione regolare non è valida (massimo 200 caratteri).', 'The regular expression is not valid (200 characters at most).', 'Der reguläre Ausdruck ist ungültig (höchstens 200 Zeichen).', 'L\'expression régulière n\'est pas valide (200 caractères au plus).'],
            'CUSTOM_FIELDS.ERR.formula_empty' => ['Scrivi una formula.', 'Write a formula.', 'Geben Sie eine Formel ein.', 'Saisissez une formule.'],
            'CUSTOM_FIELDS.ERR.formula_too_long' => ['La formula è troppo lunga (massimo 1000 caratteri).', 'The formula is too long (1000 characters at most).', 'Die Formel ist zu lang (höchstens 1000 Zeichen).', 'La formule est trop longue (1000 caractères au plus).'],
            'CUSTOM_FIELDS.ERR.formula_bad_number' => ['Numero non valido nella formula.', 'Invalid number in the formula.', 'Ungültige Zahl in der Formel.', 'Nombre non valide dans la formule.'],
            'CUSTOM_FIELDS.ERR.formula_unterminated_string' => ['Testo senza virgolette di chiusura nella formula.', 'Text without a closing quote in the formula.', 'Text ohne schliessendes Anführungszeichen in der Formel.', 'Texte sans guillemet fermant dans la formule.'],
            'CUSTOM_FIELDS.ERR.formula_unexpected_character' => ['Carattere non ammesso nella formula.', 'Character not allowed in the formula.', 'Unzulässiges Zeichen in der Formel.', 'Caractère non autorisé dans la formule.'],
            'CUSTOM_FIELDS.ERR.formula_unexpected_token' => ['Sintassi della formula non valida.', 'Invalid formula syntax.', 'Ungültige Formelsyntax.', 'Syntaxe de formule non valide.'],
            'CUSTOM_FIELDS.ERR.formula_unexpected_end' => ['La formula è incompleta.', 'The formula is incomplete.', 'Die Formel ist unvollständig.', 'La formule est incomplète.'],
            'CUSTOM_FIELDS.ERR.formula_unknown_function' => ['Funzione non disponibile nella formula.', 'Function not available in the formula.', 'Funktion in der Formel nicht verfügbar.', 'Fonction non disponible dans la formule.'],
            'CUSTOM_FIELDS.ERR.formula_missing_parenthesis' => ['Parentesi mancante nella formula.', 'Missing parenthesis in the formula.', 'Fehlende Klammer in der Formel.', 'Parenthèse manquante dans la formule.'],
            'CUSTOM_FIELDS.ERR.formula_too_deep' => ['La formula è troppo annidata.', 'The formula is nested too deeply.', 'Die Formel ist zu tief verschachtelt.', 'La formule est trop imbriquée.'],
            'CUSTOM_FIELDS.ERR.formula_bad_arguments' => ['Numero di argomenti non valido per la funzione.', 'Invalid number of arguments for the function.', 'Ungültige Anzahl von Argumenten für die Funktion.', 'Nombre d\'arguments non valide pour la fonction.'],
            'CUSTOM_FIELDS.ERR.formula_bad_node' => ['Formula non valida.', 'Invalid formula.', 'Ungültige Formel.', 'Formule non valide.'],
            'CUSTOM_FIELDS.ERR.formula_bad_operator' => ['Operatore non valido nella formula.', 'Invalid operator in the formula.', 'Ungültiger Operator in der Formel.', 'Opérateur non valide dans la formule.'],
            'CUSTOM_FIELDS.ERR.formula_self_reference' => ['Una formula non può leggere se stessa.', 'A formula cannot read itself.', 'Eine Formel kann sich nicht selbst lesen.', 'Une formule ne peut pas se lire elle-même.'],
            'CUSTOM_FIELDS.ERR.formula_unknown_variable' => ['La variabile «{name}» non esiste per questa entità.', 'The variable "{name}" does not exist for this entity.', 'Die Variable «{name}» existiert für diese Entität nicht.', 'La variable « {name} » n\'existe pas pour cette entité.'],
            'CUSTOM_FIELDS.ERR.formula_cycle' => ['Le formule si richiamano a vicenda in modo circolare.', 'The formulas read each other in a loop.', 'Die Formeln lesen sich gegenseitig in einer Schleife.', 'Les formules se lisent mutuellement en boucle.'],
            'CUSTOM_FIELDS.ERR.layout_unknown_field' => ['Il layout contiene il campo inesistente «{key}».', 'The layout contains the unknown field "{key}".', 'Das Layout enthält das unbekannte Feld «{key}».', 'La disposition contient le champ inconnu « {key} ».'],
            'CUSTOM_FIELDS.ERR.import_format' => ['Il file non è un modello di stampa FatturaFacile.', 'The file is not a FatturaFacile print template.', 'Die Datei ist keine FatturaFacile-Druckvorlage.', 'Le fichier n\'est pas un modèle d\'impression FatturaFacile.'],
            'CUSTOM_FIELDS.ERR.import_version' => ['Versione del file non supportata: aggiorna FatturaFacile o riesporta il modello.', 'Unsupported file version: update FatturaFacile or export the template again.', 'Nicht unterstützte Dateiversion: FatturaFacile aktualisieren oder die Vorlage erneut exportieren.', 'Version de fichier non prise en charge : mettez à jour FatturaFacile ou exportez à nouveau le modèle.'],
            'CUSTOM_FIELDS.ERR.block_not_allowed' => ['Il blocco «{type}» non è disponibile per questo tipo di documento.', 'The block "{type}" is not available for this document type.', 'Der Block «{type}» ist für diesen Dokumenttyp nicht verfügbar.', 'Le bloc « {type} » n\'est pas disponible pour ce type de document.'],
            'CUSTOM_FIELDS.ERR.import_invalid' => ['Il contenuto del modello non è valido.', 'The template content is not valid.', 'Der Inhalt der Vorlage ist ungültig.', 'Le contenu du modèle n\'est pas valide.'],
            'CUSTOM_FIELDS.ERR.system_template_readonly' => ['I modelli di sistema sono in sola lettura: duplicalo per personalizzarlo.', 'System templates are read-only: duplicate it to customise it.', 'Systemvorlagen sind schreibgeschützt: duplizieren Sie sie, um sie anzupassen.', 'Les modèles système sont en lecture seule : dupliquez-le pour le personnaliser.'],
            'CUSTOM_FIELDS.ERR.filter_operator' => ['Operatore di filtro non valido.', 'Invalid filter operator.', 'Ungültiger Filteroperator.', 'Opérateur de filtre non valide.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function validation(): array
    {
        return [
            'CUSTOM_FIELDS.VAL.required' => ['Il campo :attribute è obbligatorio.', 'The :attribute field is required.', 'Das Feld :attribute ist erforderlich.', 'Le champ :attribute est obligatoire.'],
            'CUSTOM_FIELDS.VAL.string' => [':attribute deve essere un testo.', ':attribute must be text.', ':attribute muss ein Text sein.', ':attribute doit être un texte.'],
            'CUSTOM_FIELDS.VAL.max' => [':attribute supera la lunghezza o il valore massimo consentito.', ':attribute exceeds the maximum length or value allowed.', ':attribute überschreitet die maximal zulässige Länge oder den Maximalwert.', ':attribute dépasse la longueur ou la valeur maximale autorisée.'],
            'CUSTOM_FIELDS.VAL.min' => [':attribute è inferiore al minimo consentito.', ':attribute is below the minimum allowed.', ':attribute unterschreitet das zulässige Minimum.', ':attribute est inférieur au minimum autorisé.'],
            'CUSTOM_FIELDS.VAL.in' => ['Il valore di :attribute non è consentito.', 'The value of :attribute is not allowed.', 'Der Wert von :attribute ist nicht zulässig.', 'La valeur de :attribute n\'est pas autorisée.'],
            'CUSTOM_FIELDS.VAL.array' => [':attribute deve essere un elenco.', ':attribute must be a list.', ':attribute muss eine Liste sein.', ':attribute doit être une liste.'],
            'CUSTOM_FIELDS.VAL.boolean' => [':attribute deve essere sì o no.', ':attribute must be yes or no.', ':attribute muss ja oder nein sein.', ':attribute doit être oui ou non.'],
            'CUSTOM_FIELDS.VAL.integer' => [':attribute deve essere un numero intero.', ':attribute must be a whole number.', ':attribute muss eine ganze Zahl sein.', ':attribute doit être un nombre entier.'],
            'CUSTOM_FIELDS.VAL.numeric' => [':attribute deve essere un numero.', ':attribute must be a number.', ':attribute muss eine Zahl sein.', ':attribute doit être un nombre.'],
            'CUSTOM_FIELDS.VAL.regex' => ['Il formato di :attribute non è valido.', 'The format of :attribute is not valid.', 'Das Format von :attribute ist ungültig.', 'Le format de :attribute n\'est pas valide.'],
            'CUSTOM_FIELDS.VAL.uuid' => [':attribute deve essere un identificativo valido.', ':attribute must be a valid identifier.', ':attribute muss eine gültige Kennung sein.', ':attribute doit être un identifiant valide.'],
            'CUSTOM_FIELDS.VAL.between' => [':attribute è fuori dall\'intervallo consentito.', ':attribute is outside the range allowed.', ':attribute liegt ausserhalb des zulässigen Bereichs.', ':attribute est en dehors de la plage autorisée.'],
            'CUSTOM_FIELDS.VAL.distinct' => [':attribute contiene valori duplicati.', ':attribute contains duplicate values.', ':attribute enthält doppelte Werte.', ':attribute contient des valeurs en double.'],
            'CUSTOM_FIELDS.VAL.present' => ['Il campo :attribute deve essere presente.', 'The :attribute field must be present.', 'Das Feld :attribute muss vorhanden sein.', 'Le champ :attribute doit être présent.'],
            'CUSTOM_FIELDS.VAL.required_without' => ['Indica :attribute oppure l\'alternativa.', 'Provide :attribute or the alternative.', 'Geben Sie :attribute oder die Alternative an.', 'Indiquez :attribute ou l\'alternative.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'CUSTOM_FIELDS.FIELD.entity_type' => ['Entità', 'Entity', 'Entität', 'Entité'],
            'CUSTOM_FIELDS.FIELD.key' => ['Chiave', 'Key', 'Schlüssel', 'Clé'],
            'CUSTOM_FIELDS.FIELD.label' => ['Etichetta', 'Label', 'Bezeichnung', 'Libellé'],
            'CUSTOM_FIELDS.FIELD.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'CUSTOM_FIELDS.FIELD.config' => ['Configurazione', 'Configuration', 'Konfiguration', 'Configuration'],
            'CUSTOM_FIELDS.FIELD.default_value' => ['Valore predefinito', 'Default value', 'Standardwert', 'Valeur par défaut'],
            'CUSTOM_FIELDS.FIELD.is_required' => ['Obbligatorio', 'Required', 'Pflichtfeld', 'Obligatoire'],
            'CUSTOM_FIELDS.FIELD.required_rule' => ['Regola di obbligatorietà', 'Required rule', 'Pflichtregel', 'Règle d\'obligation'],
            'CUSTOM_FIELDS.FIELD.visibility_rule' => ['Regola di visibilità', 'Visibility rule', 'Sichtbarkeitsregel', 'Règle de visibilité'],
            'CUSTOM_FIELDS.FIELD.tab_key' => ['Scheda', 'Tab', 'Registerkarte', 'Onglet'],
            'CUSTOM_FIELDS.FIELD.section_key' => ['Sezione', 'Section', 'Abschnitt', 'Section'],
            'CUSTOM_FIELDS.FIELD.position' => ['Posizione', 'Position', 'Position', 'Position'],
            'CUSTOM_FIELDS.FIELD.grid_span' => ['Larghezza in colonne', 'Width in columns', 'Breite in Spalten', 'Largeur en colonnes'],
            'CUSTOM_FIELDS.FIELD.is_active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'CUSTOM_FIELDS.FIELD.show_in_grid' => ['Mostra in elenco', 'Show in list', 'In Liste anzeigen', 'Afficher dans la liste'],
            'CUSTOM_FIELDS.FIELD.layout' => ['Layout', 'Layout', 'Layout', 'Disposition'],
            'CUSTOM_FIELDS.FIELD.items' => ['Elementi', 'Items', 'Elemente', 'Éléments'],
            'CUSTOM_FIELDS.FIELD.id' => ['Identificativo', 'Identifier', 'Kennung', 'Identifiant'],
            'CUSTOM_FIELDS.FIELD.document_type' => ['Tipo di documento', 'Document type', 'Dokumenttyp', 'Type de document'],
            'CUSTOM_FIELDS.FIELD.code' => ['Codice', 'Code', 'Code', 'Code'],
            'CUSTOM_FIELDS.FIELD.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'CUSTOM_FIELDS.FIELD.description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'CUSTOM_FIELDS.FIELD.language' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'CUSTOM_FIELDS.FIELD.brand' => ['Marchio commerciale', 'Brand', 'Marke', 'Marque'],
            'CUSTOM_FIELDS.FIELD.product_line' => ['Linea di prodotto', 'Product line', 'Produktlinie', 'Gamme de produits'],
            'CUSTOM_FIELDS.FIELD.page_format' => ['Formato pagina', 'Page format', 'Seitenformat', 'Format de page'],
            'CUSTOM_FIELDS.FIELD.orientation' => ['Orientamento', 'Orientation', 'Ausrichtung', 'Orientation'],
            'CUSTOM_FIELDS.FIELD.margins' => ['Margini', 'Margins', 'Seitenränder', 'Marges'],
            'CUSTOM_FIELDS.FIELD.top' => ['Margine superiore', 'Top margin', 'Oberer Rand', 'Marge supérieure'],
            'CUSTOM_FIELDS.FIELD.right' => ['Margine destro', 'Right margin', 'Rechter Rand', 'Marge droite'],
            'CUSTOM_FIELDS.FIELD.bottom' => ['Margine inferiore', 'Bottom margin', 'Unterer Rand', 'Marge inférieure'],
            'CUSTOM_FIELDS.FIELD.left' => ['Margine sinistro', 'Left margin', 'Linker Rand', 'Marge gauche'],
            'CUSTOM_FIELDS.FIELD.fonts' => ['Caratteri', 'Fonts', 'Schriften', 'Polices'],
            'CUSTOM_FIELDS.FIELD.body' => ['Carattere del testo', 'Body font', 'Textschrift', 'Police du texte'],
            'CUSTOM_FIELDS.FIELD.heading' => ['Carattere dei titoli', 'Heading font', 'Titelschrift', 'Police des titres'],
            'CUSTOM_FIELDS.FIELD.source' => ['Origine dei caratteri', 'Font source', 'Schriftquelle', 'Source des polices'],
            'CUSTOM_FIELDS.FIELD.size' => ['Dimensione del testo', 'Text size', 'Textgrösse', 'Taille du texte'],
            'CUSTOM_FIELDS.FIELD.palette' => ['Palette colori', 'Colour palette', 'Farbpalette', 'Palette de couleurs'],
            'CUSTOM_FIELDS.FIELD.primary' => ['Colore primario', 'Primary colour', 'Primärfarbe', 'Couleur primaire'],
            'CUSTOM_FIELDS.FIELD.secondary' => ['Colore secondario', 'Secondary colour', 'Sekundärfarbe', 'Couleur secondaire'],
            'CUSTOM_FIELDS.FIELD.accent' => ['Colore di accento', 'Accent colour', 'Akzentfarbe', 'Couleur d\'accent'],
            'CUSTOM_FIELDS.FIELD.blocks' => ['Blocchi', 'Blocks', 'Blöcke', 'Blocs'],
            'CUSTOM_FIELDS.FIELD.props' => ['Proprietà del blocco', 'Block properties', 'Blockeigenschaften', 'Propriétés du bloc'],
            'CUSTOM_FIELDS.FIELD.style' => ['Stile del blocco', 'Block style', 'Blockstil', 'Style du bloc'],
            'CUSTOM_FIELDS.FIELD.visibility' => ['Condizione di visibilità', 'Visibility condition', 'Sichtbarkeitsbedingung', 'Condition de visibilité'],
            'CUSTOM_FIELDS.FIELD.custom_css' => ['CSS personalizzato', 'Custom CSS', 'Benutzerdefiniertes CSS', 'CSS personnalisé'],
            'CUSTOM_FIELDS.FIELD.is_default' => ['Predefinito', 'Default', 'Standard', 'Par défaut'],
            'CUSTOM_FIELDS.FIELD.envelope' => ['File del modello', 'Template file', 'Vorlagendatei', 'Fichier du modèle'],
            'CUSTOM_FIELDS.FIELD.strategy' => ['Gestione dei conflitti', 'Conflict handling', 'Konfliktbehandlung', 'Gestion des conflits'],
            'CUSTOM_FIELDS.FIELD.template' => ['Modello', 'Template', 'Vorlage', 'Modèle'],
            'CUSTOM_FIELDS.FIELD.template_id' => ['Modello', 'Template', 'Vorlage', 'Modèle'],
            'CUSTOM_FIELDS.FIELD.print_template_id' => ['Modello di stampa', 'Print template', 'Druckvorlage', 'Modèle d\'impression'],
            'CUSTOM_FIELDS.FIELD.document_id' => ['Documento', 'Document', 'Dokument', 'Document'],
            'CUSTOM_FIELDS.FIELD.locale' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'CUSTOM_FIELDS.FIELD.format' => ['Formato', 'Format', 'Format', 'Format'],
            'CUSTOM_FIELDS.FIELD.expression' => ['Formula', 'Formula', 'Formel', 'Formule'],
            'CUSTOM_FIELDS.FIELD.context' => ['Valori di prova', 'Sample values', 'Testwerte', 'Valeurs d\'essai'],
            'CUSTOM_FIELDS.FIELD.custom_fields' => ['Campi personalizzati', 'Custom fields', 'Benutzerdefinierte Felder', 'Champs personnalisés'],
            'CUSTOM_FIELDS.FIELD.columns' => ['Colonne', 'Columns', 'Spalten', 'Colonnes'],
            'CUSTOM_FIELDS.FIELD.ids' => ['Selezione', 'Selection', 'Auswahl', 'Sélection'],
            'CUSTOM_FIELDS.FIELD.cf_filter' => ['Filtri sui campi personalizzati', 'Custom field filters', 'Filter auf benutzerdefinierte Felder', 'Filtres sur les champs personnalisés'],
            'CUSTOM_FIELDS.FIELD.cf_sort' => ['Ordinamento per campo personalizzato', 'Custom field sort', 'Sortierung nach benutzerdefiniertem Feld', 'Tri par champ personnalisé'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function catalogs(): array
    {
        return [
            'CUSTOM_FIELDS.TYPE.text' => ['Testo', 'Text', 'Text', 'Texte'],
            'CUSTOM_FIELDS.TYPE.number' => ['Numero', 'Number', 'Zahl', 'Nombre'],
            'CUSTOM_FIELDS.TYPE.date' => ['Data', 'Date', 'Datum', 'Date'],
            'CUSTOM_FIELDS.TYPE.boolean' => ['Sì / No', 'Yes / No', 'Ja / Nein', 'Oui / Non'],
            'CUSTOM_FIELDS.TYPE.select' => ['Scelta singola', 'Single choice', 'Einzelauswahl', 'Choix unique'],
            'CUSTOM_FIELDS.TYPE.multiselect' => ['Scelta multipla', 'Multiple choice', 'Mehrfachauswahl', 'Choix multiple'],
            'CUSTOM_FIELDS.TYPE.formula' => ['Formula calcolata', 'Calculated formula', 'Berechnete Formel', 'Formule calculée'],
            'CUSTOM_FIELDS.TYPE.entity_reference' => ['Riferimento a un\'entità', 'Entity reference', 'Verweis auf eine Entität', 'Référence à une entité'],

            'CUSTOM_FIELDS.ENTITY.customer' => ['Clienti', 'Customers', 'Kunden', 'Clients'],
            'CUSTOM_FIELDS.ENTITY.product' => ['Articoli', 'Products', 'Artikel', 'Articles'],
            'CUSTOM_FIELDS.ENTITY.quote' => ['Preventivi', 'Quotes', 'Offerten', 'Devis'],
            'CUSTOM_FIELDS.ENTITY.invoice' => ['Fatture', 'Invoices', 'Rechnungen', 'Factures'],
            'CUSTOM_FIELDS.ENTITY.delivery_note' => ['DDT', 'Delivery notes', 'Lieferscheine', 'Bons de livraison'],
            'CUSTOM_FIELDS.ENTITY.user' => ['Utenti', 'Users', 'Benutzer', 'Utilisateurs'],

            'CUSTOM_FIELDS.OP.eq' => ['è uguale a', 'equals', 'ist gleich', 'est égal à'],
            'CUSTOM_FIELDS.OP.neq' => ['è diverso da', 'does not equal', 'ist ungleich', 'est différent de'],
            'CUSTOM_FIELDS.OP.in' => ['è uno tra', 'is one of', 'ist eines von', 'est l\'un de'],
            'CUSTOM_FIELDS.OP.not_in' => ['non è uno tra', 'is none of', 'ist keines von', 'n\'est aucun de'],
            'CUSTOM_FIELDS.OP.gt' => ['è maggiore di', 'is greater than', 'ist grösser als', 'est supérieur à'],
            'CUSTOM_FIELDS.OP.gte' => ['è maggiore o uguale a', 'is greater than or equal to', 'ist grösser oder gleich', 'est supérieur ou égal à'],
            'CUSTOM_FIELDS.OP.lt' => ['è minore di', 'is less than', 'ist kleiner als', 'est inférieur à'],
            'CUSTOM_FIELDS.OP.lte' => ['è minore o uguale a', 'is less than or equal to', 'ist kleiner oder gleich', 'est inférieur ou égal à'],
            'CUSTOM_FIELDS.OP.empty' => ['è vuoto', 'is empty', 'ist leer', 'est vide'],
            'CUSTOM_FIELDS.OP.not_empty' => ['non è vuoto', 'is not empty', 'ist nicht leer', 'n\'est pas vide'],
            'CUSTOM_FIELDS.OP.contains' => ['contiene', 'contains', 'enthält', 'contient'],
            'CUSTOM_FIELDS.OP.like' => ['contiene il testo', 'contains the text', 'enthält den Text', 'contient le texte'],
            'CUSTOM_FIELDS.COMBINATOR.and' => ['Tutte le condizioni (E)', 'All conditions (AND)', 'Alle Bedingungen (UND)', 'Toutes les conditions (ET)'],
            'CUSTOM_FIELDS.COMBINATOR.or' => ['Almeno una condizione (O)', 'Any condition (OR)', 'Mindestens eine Bedingung (ODER)', 'Au moins une condition (OU)'],

            'CUSTOM_FIELDS.DOC.invoice' => ['Fatture', 'Invoices', 'Rechnungen', 'Factures'],
            'CUSTOM_FIELDS.DOC.quote' => ['Preventivi', 'Quotes', 'Offerten', 'Devis'],
            'CUSTOM_FIELDS.DOC.delivery_note' => ['DDT', 'Delivery notes', 'Lieferscheine', 'Bons de livraison'],

            'CUSTOM_FIELDS.BLOCK.company_header' => ['Intestazione societaria', 'Company header', 'Firmenkopf', 'En-tête de l\'entreprise'],
            'CUSTOM_FIELDS.BLOCK.customer_details' => ['Dati cliente', 'Customer details', 'Kundendaten', 'Données du client'],
            'CUSTOM_FIELDS.BLOCK.document_meta' => ['Numero, data, scadenza, riferimento', 'Number, date, due date, reference', 'Nummer, Datum, Fälligkeit, Referenz', 'Numéro, date, échéance, référence'],
            'CUSTOM_FIELDS.BLOCK.line_items' => ['Corpo tabella righe', 'Line items table', 'Positionstabelle', 'Tableau des lignes'],
            'CUSTOM_FIELDS.BLOCK.totals' => ['Totali', 'Totals', 'Summen', 'Totaux'],
            'CUSTOM_FIELDS.BLOCK.vat_summary' => ['Riepilogo IVA', 'VAT summary', 'MWST-Übersicht', 'Récapitulatif TVA'],
            'CUSTOM_FIELDS.BLOCK.pension_withholding' => ['Cassa previdenza e ritenute d\'acconto', 'Pension fund and withholding tax', 'Vorsorgekasse und Quellensteuer', 'Caisse de prévoyance et retenue à la source'],
            'CUSTOM_FIELDS.BLOCK.bank_details' => ['Coordinate bancarie', 'Bank details', 'Bankverbindung', 'Coordonnées bancaires'],
            'CUSTOM_FIELDS.BLOCK.swiss_qr_bill' => ['Bollettino QR svizzero', 'Swiss QR-bill', 'Schweizer QR-Rechnung', 'Facture QR suisse'],
            'CUSTOM_FIELDS.BLOCK.rich_text' => ['Testo libero', 'Free rich text', 'Freier Text', 'Texte libre'],
            'CUSTOM_FIELDS.BLOCK.custom_html' => ['HTML personalizzato', 'Custom HTML', 'Benutzerdefiniertes HTML', 'HTML personnalisé'],
            'CUSTOM_FIELDS.BLOCK.divider' => ['Linea di separazione', 'Divider', 'Trennlinie', 'Séparateur'],
            'CUSTOM_FIELDS.BLOCK.spacer' => ['Spazio vuoto', 'Spacer', 'Abstand', 'Espace'],
            'CUSTOM_FIELDS.BLOCK.footer' => ['Piè di pagina e numeri di pagina', 'Footer and page numbers', 'Fusszeile und Seitenzahlen', 'Pied de page et numéros de page'],
        ];
    }

    /**
     * Labels printed on the documents by the blocks (CUSTOM_FIELDS.LBL.*), in the language of the document.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function labels(): array
    {
        return [
            'CUSTOM_FIELDS.LBL.bill_to' => ['Fatturato a', 'Billed to', 'Rechnung an', 'Facturé à'],
            'CUSTOM_FIELDS.LBL.ship_to' => ['Destinatario', 'Ship to', 'Lieferadresse', 'Destinataire'],
            'CUSTOM_FIELDS.LBL.vat_number' => ['P. IVA / UID', 'VAT / UID no.', 'MWST- / UID-Nr.', 'N° TVA / IDE'],
            'CUSTOM_FIELDS.LBL.fiscal_code' => ['Codice fiscale', 'Tax code', 'Steuernummer', 'Code fiscal'],
            'CUSTOM_FIELDS.LBL.meta_number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'CUSTOM_FIELDS.LBL.meta_date' => ['Data', 'Date', 'Datum', 'Date'],
            'CUSTOM_FIELDS.LBL.meta_due_date' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'CUSTOM_FIELDS.LBL.meta_valid_until' => ['Valido fino al', 'Valid until', 'Gültig bis', 'Valable jusqu\'au'],
            'CUSTOM_FIELDS.LBL.meta_reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'CUSTOM_FIELDS.LBL.col_description' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'CUSTOM_FIELDS.LBL.col_quantity' => ['Q.tà', 'Qty', 'Menge', 'Qté'],
            'CUSTOM_FIELDS.LBL.col_unit_price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'CUSTOM_FIELDS.LBL.col_discount_percentage' => ['Sconto', 'Discount', 'Rabatt', 'Remise'],
            'CUSTOM_FIELDS.LBL.col_tax_rate' => ['IVA', 'VAT', 'MWST', 'TVA'],
            'CUSTOM_FIELDS.LBL.col_line_total' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'CUSTOM_FIELDS.LBL.subtotal' => ['Subtotale', 'Subtotal', 'Zwischensumme', 'Sous-total'],
            'CUSTOM_FIELDS.LBL.total_net' => ['Imponibile', 'Net total', 'Nettobetrag', 'Total net'],
            'CUSTOM_FIELDS.LBL.total_fund' => ['Cassa previdenza', 'Pension fund', 'Vorsorgekasse', 'Caisse de prévoyance'],
            'CUSTOM_FIELDS.LBL.total_tax' => ['IVA', 'VAT', 'MWST', 'TVA'],
            'CUSTOM_FIELDS.LBL.total_gross' => ['Totale', 'Total', 'Gesamtbetrag', 'Total TTC'],
            'CUSTOM_FIELDS.LBL.total_rounding' => ['Arrotondamento', 'Rounding', 'Rundung', 'Arrondi'],
            'CUSTOM_FIELDS.LBL.total_stamp_duty' => ['Bollo', 'Stamp duty', 'Stempelsteuer', 'Droit de timbre'],
            'CUSTOM_FIELDS.LBL.total_withholding_tax' => ['Ritenuta d\'acconto', 'Withholding tax', 'Quellensteuer', 'Retenue à la source'],
            'CUSTOM_FIELDS.LBL.total_enasarco' => ['ENASARCO', 'ENASARCO', 'ENASARCO', 'ENASARCO'],
            'CUSTOM_FIELDS.LBL.total_split_payment' => ['IVA a split payment', 'Split payment VAT', 'MWST im Split-Payment', 'TVA en split payment'],
            'CUSTOM_FIELDS.LBL.total_due' => ['Netto a pagare', 'Amount due', 'Zu zahlender Betrag', 'Net à payer'],
            'CUSTOM_FIELDS.LBL.total_paid' => ['Già pagato', 'Already paid', 'Bereits bezahlt', 'Déjà payé'],
            'CUSTOM_FIELDS.LBL.total_balance' => ['Saldo', 'Balance', 'Saldo', 'Solde'],
            'CUSTOM_FIELDS.LBL.vat_summary' => ['Riepilogo IVA', 'VAT summary', 'MWST-Übersicht', 'Récapitulatif TVA'],
            'CUSTOM_FIELDS.LBL.vat_rate' => ['Aliquota', 'Rate', 'Satz', 'Taux'],
            'CUSTOM_FIELDS.LBL.vat_base' => ['Imponibile', 'Taxable amount', 'Steuerbasis', 'Base imposable'],
            'CUSTOM_FIELDS.LBL.vat_amount' => ['Imposta', 'Tax', 'Steuer', 'Taxe'],
            'CUSTOM_FIELDS.LBL.fund' => ['Cassa previdenza', 'Pension fund', 'Vorsorgekasse', 'Caisse de prévoyance'],
            'CUSTOM_FIELDS.LBL.withholding_tax' => ['Ritenuta d\'acconto', 'Withholding tax', 'Quellensteuer', 'Retenue à la source'],
            'CUSTOM_FIELDS.LBL.enasarco' => ['ENASARCO', 'ENASARCO', 'ENASARCO', 'ENASARCO'],
            'CUSTOM_FIELDS.LBL.stamp_duty' => ['Bollo', 'Stamp duty', 'Stempelsteuer', 'Droit de timbre'],
            'CUSTOM_FIELDS.LBL.bank_details' => ['Coordinate bancarie', 'Bank details', 'Bankverbindung', 'Coordonnées bancaires'],
            'CUSTOM_FIELDS.LBL.bank_name' => ['Banca', 'Bank', 'Bank', 'Banque'],
            'CUSTOM_FIELDS.LBL.iban' => ['IBAN', 'IBAN', 'IBAN', 'IBAN'],
            'CUSTOM_FIELDS.LBL.payment_method' => ['Modalità di pagamento', 'Payment method', 'Zahlungsart', 'Mode de paiement'],
            'CUSTOM_FIELDS.LBL.payment_terms' => ['Termini di pagamento', 'Payment terms', 'Zahlungsbedingungen', 'Conditions de paiement'],
            'CUSTOM_FIELDS.LBL.qr_receipt' => ['Ricevuta', 'Receipt', 'Empfangsschein', 'Récépissé'],
            'CUSTOM_FIELDS.LBL.qr_payment_part' => ['Sezione di pagamento', 'Payment part', 'Zahlteil', 'Section paiement'],
            'CUSTOM_FIELDS.LBL.qr_account_payable_to' => ['Conto / Pagabile a', 'Account / Payable to', 'Konto / Zahlbar an', 'Compte / Payable à'],
            'CUSTOM_FIELDS.LBL.qr_reference' => ['Riferimento', 'Reference', 'Referenz', 'Référence'],
            'CUSTOM_FIELDS.LBL.qr_additional_information' => ['Informazioni aggiuntive', 'Additional information', 'Zusätzliche Informationen', 'Informations supplémentaires'],
            'CUSTOM_FIELDS.LBL.qr_payable_by' => ['Pagabile da', 'Payable by', 'Zahlbar durch', 'Payable par'],
            'CUSTOM_FIELDS.LBL.qr_payable_by_name' => ['Pagabile da (nome/indirizzo)', 'Payable by (name/address)', 'Zahlbar durch (Name/Adresse)', 'Payable par (nom/adresse)'],
            'CUSTOM_FIELDS.LBL.qr_currency' => ['Valuta', 'Currency', 'Währung', 'Monnaie'],
            'CUSTOM_FIELDS.LBL.qr_amount' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'CUSTOM_FIELDS.LBL.qr_acceptance_point' => ['Punto di accettazione', 'Acceptance point', 'Annahmestelle', 'Point de dépôt'],
            'CUSTOM_FIELDS.LBL.qr_separate_before_paying_in' => ['Da staccare prima del versamento', 'Separate before paying in', 'Vor der Einzahlung abzutrennen', 'À détacher avant le versement'],
            'CUSTOM_FIELDS.LBL.copy' => ['copia', 'copy', 'Kopie', 'copie'],
            'CUSTOM_FIELDS.LBL.footer_thanks' => ['Grazie per la fiducia accordataci.', 'Thank you for your business.', 'Vielen Dank für Ihr Vertrauen.', 'Merci de votre confiance.'],
            'CUSTOM_FIELDS.LBL.footer_quote_validity' => ['L\'offerta è valida fino alla data indicata.', 'This quote is valid until the date shown.', 'Diese Offerte ist bis zum angegebenen Datum gültig.', 'Ce devis est valable jusqu\'à la date indiquée.'],
            'CUSTOM_FIELDS.LBL.footer_delivery_note' => ['Il destinatario verifichi la merce alla consegna.', 'The recipient must check the goods on delivery.', 'Der Empfänger prüft die Ware bei Lieferung.', 'Le destinataire vérifie la marchandise à la livraison.'],
        ];
    }

    /**
     * Name and description of the system print templates (CustomFieldsPrintTemplateSeeder stores these keys in the template row).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function templates(): array
    {
        return [
            'CUSTOM_FIELDS.TPL.standard-clean-invoice.name' => ['Fattura standard pulita', 'Standard clean invoice', 'Standard-Rechnung, schlicht', 'Facture standard épurée'],
            'CUSTOM_FIELDS.TPL.standard-clean-invoice.description' => ['Intestazione, dati cliente, righe, riepilogo IVA, cassa previdenza e ritenute, coordinate bancarie.', 'Header, customer details, lines, VAT summary, pension fund and withholding tax, bank details.', 'Kopf, Kundendaten, Positionen, MWST-Übersicht, Vorsorgekasse und Quellensteuer, Bankverbindung.', 'En-tête, données du client, lignes, récapitulatif TVA, caisse de prévoyance et retenues, coordonnées bancaires.'],
            'CUSTOM_FIELDS.TPL.modern-branded-qr-invoice.name' => ['Fattura moderna con bollettino QR svizzero', 'Modern branded invoice with Swiss QR-bill', 'Moderne Rechnung mit Schweizer QR-Rechnung', 'Facture moderne avec facture QR suisse'],
            'CUSTOM_FIELDS.TPL.modern-branded-qr-invoice.description' => ['Colori e caratteri del marchio, con sezione di pagamento QR svizzera a fine documento.', 'Brand colours and fonts, with the Swiss QR payment slip at the end of the document.', 'Markenfarben und -schriften, mit dem Schweizer QR-Zahlteil am Ende des Dokuments.', 'Couleurs et polices de la marque, avec la section de paiement QR suisse en fin de document.'],
            'CUSTOM_FIELDS.TPL.standard-quote.name' => ['Preventivo standard', 'Standard quote', 'Standard-Offerte', 'Devis standard'],
            'CUSTOM_FIELDS.TPL.standard-quote.description' => ['Intestazione, dati cliente, validità, righe, totali e riepilogo IVA.', 'Header, customer details, validity, lines, totals and VAT summary.', 'Kopf, Kundendaten, Gültigkeit, Positionen, Summen und MWST-Übersicht.', 'En-tête, données du client, validité, lignes, totaux et récapitulatif TVA.'],
            'CUSTOM_FIELDS.TPL.standard-delivery-note.name' => ['DDT standard', 'Standard delivery note', 'Standard-Lieferschein', 'Bon de livraison standard'],
            'CUSTOM_FIELDS.TPL.standard-delivery-note.description' => ['Intestazione, destinatario, riferimenti e righe con le quantità, senza prezzi.', 'Header, recipient, references and lines with quantities, without prices.', 'Kopf, Empfänger, Referenzen und Positionen mit Mengen, ohne Preise.', 'En-tête, destinataire, références et lignes avec quantités, sans prix.'],
        ];
    }
}
