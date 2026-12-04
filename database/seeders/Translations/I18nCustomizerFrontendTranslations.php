<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the i18n customizer (Mod 131, issue #377): the in-context visual editor and its drawer, the live placeholder
 * validation, the fiscal protection messages, the terminology administration page (dictionary explorer, vertical presets, import and
 * export), plus the names of the vertical presets and the reasons the API reports for a refused text.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the English text en-US, the German text de-CH and the
 * French text fr-CH. Legal acronyms (SDI, QR-Bill, LIVA, MWST, DPR) stay untranslated. Placeholders are written {name}.
 */
final class I18nCustomizerFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::inspector(),
            self::drawer(),
            self::validation(),
            self::fiscal(),
            self::admin(),
            self::presets(),
            self::exchange(),
            self::reasons(),
        );
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.I18N_CUSTOMIZER' => ['Terminologia e traduzioni', 'Terminology and translations', 'Terminologie und Übersetzungen', 'Terminologie et traductions'],
            'BREADCRUMB.I18N_CUSTOMIZER' => ['Terminologia e traduzioni', 'Terminology and translations', 'Terminologie und Übersetzungen', 'Terminologie et traductions'],
            'I18N_CUSTOMIZER.TITLE' => ['Terminologia e traduzioni', 'Terminology and translations', 'Terminologie und Übersetzungen', 'Terminologie et traductions'],
            'I18N_CUSTOMIZER.SUBTITLE' => ['Personalizza i testi dell’interfaccia per la tua azienda senza toccare i testi di legge.', 'Customise the interface texts for your company without touching the statutory texts.', 'Passen Sie die Texte der Oberfläche für Ihr Unternehmen an, ohne die gesetzlichen Texte zu ändern.', 'Personnalisez les textes de l’interface pour votre entreprise sans toucher aux textes légaux.'],
            'I18N_CUSTOMIZER.LIVE_UPDATED' => ['Le traduzioni sono state aggiornate.', 'The translations were updated.', 'Die Übersetzungen wurden aktualisiert.', 'Les traductions ont été mises à jour.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function inspector(): array
    {
        return [
            'I18N_CUSTOMIZER.INSPECTOR.TOGGLE' => ['Editor visivo delle traduzioni', 'Visual translation editor', 'Visueller Übersetzungseditor', 'Éditeur visuel des traductions'],
            'I18N_CUSTOMIZER.INSPECTOR.ACTIVE_HINT' => ['Clicca un testo per modificarlo. Alt + Maiusc + clic funziona sempre.', 'Click a text to edit it. Alt + Shift + click always works.', 'Klicken Sie auf einen Text, um ihn zu bearbeiten. Alt + Umschalt + Klick funktioniert immer.', 'Cliquez sur un texte pour le modifier. Alt + Maj + clic fonctionne toujours.'],
            'I18N_CUSTOMIZER.INSPECTOR.ENABLE' => ['Attiva l’editor visivo', 'Turn the visual editor on', 'Visuellen Editor einschalten', 'Activer l’éditeur visuel'],
            'I18N_CUSTOMIZER.INSPECTOR.DISABLE' => ['Disattiva l’editor visivo', 'Turn the visual editor off', 'Visuellen Editor ausschalten', 'Désactiver l’éditeur visuel'],
            'I18N_CUSTOMIZER.INSPECTOR.OPEN_ADMIN' => ['Gestisci la terminologia', 'Manage terminology', 'Terminologie verwalten', 'Gérer la terminologie'],
            'I18N_CUSTOMIZER.INSPECTOR.STATUS_DEFAULT' => ['Testo di sistema', 'System text', 'Systemtext', 'Texte du système'],
            'I18N_CUSTOMIZER.INSPECTOR.STATUS_OVERRIDDEN' => ['Personalizzato dall’azienda', 'Customised by the company', 'Vom Unternehmen angepasst', 'Personnalisé par l’entreprise'],
            'I18N_CUSTOMIZER.INSPECTOR.STATUS_PROTECTED' => ['Protetto fiscalmente', 'Fiscally protected', 'Steuerlich geschützt', 'Protégé fiscalement'],
            'I18N_CUSTOMIZER.INSPECTOR.NOT_FOUND' => ['Nessuna chiave di traduzione trovata per questo elemento.', 'No translation key found for this element.', 'Für dieses Element wurde kein Übersetzungsschlüssel gefunden.', 'Aucune clé de traduction trouvée pour cet élément.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function drawer(): array
    {
        return [
            'I18N_CUSTOMIZER.DRAWER.TITLE' => ['Modifica traduzione', 'Edit translation', 'Übersetzung bearbeiten', 'Modifier la traduction'],
            'I18N_CUSTOMIZER.DRAWER.RESOURCE_KEY' => ['Chiave tecnica', 'Technical key', 'Technischer Schlüssel', 'Clé technique'],
            'I18N_CUSTOMIZER.DRAWER.MODULE_SCOPE' => ['Modulo', 'Module', 'Modul', 'Module'],
            'I18N_CUSTOMIZER.DRAWER.COPY_KEY' => ['Copia la chiave', 'Copy the key', 'Schlüssel kopieren', 'Copier la clé'],
            'I18N_CUSTOMIZER.DRAWER.COPIED' => ['Chiave copiata.', 'Key copied.', 'Schlüssel kopiert.', 'Clé copiée.'],
            'I18N_CUSTOMIZER.DRAWER.SYSTEM_DEFAULT' => ['Testo di sistema', 'System default', 'Systemstandard', 'Texte par défaut'],
            'I18N_CUSTOMIZER.DRAWER.CUSTOM_VALUE' => ['Testo dell’azienda', 'Company text', 'Text des Unternehmens', 'Texte de l’entreprise'],
            'I18N_CUSTOMIZER.DRAWER.PLACEHOLDERS' => ['Segnaposto da mantenere', 'Placeholders to keep', 'Beizubehaltende Platzhalter', 'Variables à conserver'],
            'I18N_CUSTOMIZER.DRAWER.INSERT_PLACEHOLDER' => ['Inserisci {placeholder}', 'Insert {placeholder}', '{placeholder} einfügen', 'Insérer {placeholder}'],
            'I18N_CUSTOMIZER.DRAWER.SAVE' => ['Salva e applica subito', 'Save and apply live', 'Speichern und sofort anwenden', 'Enregistrer et appliquer'],
            'I18N_CUSTOMIZER.DRAWER.RESET' => ['Ripristina il testo di sistema', 'Reset to system default', 'Auf Systemstandard zurücksetzen', 'Rétablir le texte du système'],
            'I18N_CUSTOMIZER.DRAWER.RESET_CONFIRM' => ['Ripristinare il testo di sistema in tutte le lingue?', 'Reset the system text in every language?', 'Den Systemtext in allen Sprachen wiederherstellen?', 'Rétablir le texte du système dans toutes les langues ?'],
            'I18N_CUSTOMIZER.DRAWER.CONFIRM_YES' => ['Ripristina', 'Reset', 'Zurücksetzen', 'Rétablir'],
            'I18N_CUSTOMIZER.DRAWER.CONFIRM_NO' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'I18N_CUSTOMIZER.DRAWER.CLOSE' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'I18N_CUSTOMIZER.DRAWER.SAVED' => ['Traduzione salvata e applicata.', 'Translation saved and applied.', 'Übersetzung gespeichert und angewendet.', 'Traduction enregistrée et appliquée.'],
            'I18N_CUSTOMIZER.DRAWER.RESET_DONE' => ['Testo di sistema ripristinato.', 'System text restored.', 'Systemtext wiederhergestellt.', 'Texte du système rétabli.'],
            'I18N_CUSTOMIZER.DRAWER.LOAD_ERROR' => ['Impossibile caricare la traduzione.', 'The translation could not be loaded.', 'Die Übersetzung konnte nicht geladen werden.', 'La traduction n’a pas pu être chargée.'],
            'I18N_CUSTOMIZER.DRAWER.SAVE_ERROR' => ['Impossibile salvare la traduzione.', 'The translation could not be saved.', 'Die Übersetzung konnte nicht gespeichert werden.', 'La traduction n’a pas pu être enregistrée.'],
            'I18N_CUSTOMIZER.DRAWER.EMPTY_HINT' => ['Lascia vuoto per usare il testo di sistema.', 'Leave empty to use the system text.', 'Leer lassen, um den Systemtext zu verwenden.', 'Laissez vide pour utiliser le texte du système.'],
            'I18N_CUSTOMIZER.DRAWER.UNCHANGED' => ['Nessuna modifica da salvare.', 'No changes to save.', 'Keine Änderungen zu speichern.', 'Aucune modification à enregistrer.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function validation(): array
    {
        return [
            'I18N_CUSTOMIZER.VALIDATION.MISSING_PLACEHOLDER' => ['Manca il segnaposto {placeholder}.', 'The placeholder {placeholder} is missing.', 'Der Platzhalter {placeholder} fehlt.', 'La variable {placeholder} est manquante.'],
            'I18N_CUSTOMIZER.VALIDATION.UNKNOWN_PLACEHOLDER' => ['Il segnaposto {placeholder} non esiste nel testo di sistema.', 'The placeholder {placeholder} does not exist in the system text.', 'Der Platzhalter {placeholder} existiert im Systemtext nicht.', 'La variable {placeholder} n’existe pas dans le texte du système.'],
            'I18N_CUSTOMIZER.VALIDATION.UNBALANCED_BRACES' => ['Le parentesi graffe non sono bilanciate.', 'The curly braces are not balanced.', 'Die geschweiften Klammern sind nicht ausgeglichen.', 'Les accolades ne sont pas équilibrées.'],
            'I18N_CUSTOMIZER.VALIDATION.MALFORMED_PLACEHOLDER' => ['Segnaposto non valido: {placeholder}.', 'Malformed placeholder: {placeholder}.', 'Ungültiger Platzhalter: {placeholder}.', 'Variable non valide : {placeholder}.'],
            'I18N_CUSTOMIZER.VALIDATION.ICU_TYPE_MISMATCH' => ['Il blocco {placeholder} deve mantenere il tipo del testo di sistema.', 'The block {placeholder} must keep the type of the system text.', 'Der Block {placeholder} muss den Typ des Systemtexts behalten.', 'Le bloc {placeholder} doit garder le type du texte du système.'],
            'I18N_CUSTOMIZER.VALIDATION.ICU_MISSING_OTHER' => ['Il blocco {placeholder} richiede il ramo "other".', 'The block {placeholder} requires the "other" branch.', 'Der Block {placeholder} benötigt den Zweig "other".', 'Le bloc {placeholder} requiert la branche "other".'],
            'I18N_CUSTOMIZER.VALIDATION.EMPTY_VALUE' => ['Il testo non può essere vuoto.', 'The text cannot be empty.', 'Der Text darf nicht leer sein.', 'Le texte ne peut pas être vide.'],
            'I18N_CUSTOMIZER.VALIDATION.TOO_LONG' => ['Il testo supera {max} caratteri.', 'The text is longer than {max} characters.', 'Der Text ist länger als {max} Zeichen.', 'Le texte dépasse {max} caractères.'],
            'I18N_CUSTOMIZER.VALIDATION.SERVER_REJECTED' => ['Il testo è stato rifiutato dal server: {reason}', 'The server rejected the text: {reason}', 'Der Server hat den Text abgelehnt: {reason}', 'Le serveur a refusé le texte : {reason}'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fiscal(): array
    {
        return [
            'I18N_CUSTOMIZER.FISCAL.BLOCK_TITLE' => ['Testo di legge non modificabile', 'Statutory text that cannot be changed', 'Gesetzlicher Text, nicht änderbar', 'Texte légal non modifiable'],
            'I18N_CUSTOMIZER.FISCAL.BLOCK_BODY' => ['Questo testo è richiesto dalla legge su stampe e XML ufficiali (QR-Bill, LIVA / MWST, FatturaPA SDI, DPR 633/72): non può essere personalizzato.', 'The law requires this text on official prints and XML (QR-Bill, LIVA / MWST, FatturaPA SDI, DPR 633/72): it cannot be customised.', 'Dieser Text ist für offizielle Ausdrucke und XML gesetzlich vorgeschrieben (QR-Bill, LIVA / MWST, FatturaPA SDI, DPR 633/72): Er kann nicht angepasst werden.', 'La loi exige ce texte sur les impressions et XML officiels (QR-Bill, LIVA / MWST, FatturaPA SDI, DPR 633/72) : il ne peut pas être personnalisé.'],
            'I18N_CUSTOMIZER.FISCAL.WARN_TITLE' => ['Etichetta di un concetto fiscale', 'Label of a fiscal concept', 'Bezeichnung eines steuerlichen Begriffs', 'Libellé d’un concept fiscal'],
            'I18N_CUSTOMIZER.FISCAL.WARN_BODY' => ['Puoi cambiare solo l’etichetta nell’interfaccia. Stampe, PDF e XML ufficiali continueranno a usare il testo di legge.', 'You can only change the label in the interface. Official prints, PDF and XML keep using the statutory text.', 'Sie können nur die Bezeichnung in der Oberfläche ändern. Offizielle Ausdrucke, PDF und XML verwenden weiterhin den gesetzlichen Text.', 'Vous ne pouvez changer que le libellé dans l’interface. Les impressions, PDF et XML officiels continuent d’utiliser le texte légal.'],
            'I18N_CUSTOMIZER.FISCAL.ACK_LABEL' => ['Ho capito: cambio solo l’etichetta dell’interfaccia.', 'I understand: I only change the interface label.', 'Verstanden: Ich ändere nur die Bezeichnung der Oberfläche.', 'Compris : je ne change que le libellé de l’interface.'],
            'I18N_CUSTOMIZER.PROTECTION.REASON_STATUTORY' => ['Testo di legge di un documento ufficiale.', 'Statutory text of an official document.', 'Gesetzlicher Text eines offiziellen Dokuments.', 'Texte légal d’un document officiel.'],
            'I18N_CUSTOMIZER.PROTECTION.REASON_FISCAL_LABEL' => ['Etichetta di un concetto fiscale: le stampe ufficiali usano il testo di sistema.', 'Label of a fiscal concept: official prints use the system text.', 'Bezeichnung eines steuerlichen Begriffs: Offizielle Ausdrucke verwenden den Systemtext.', 'Libellé d’un concept fiscal : les impressions officielles utilisent le texte du système.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function admin(): array
    {
        return [
            'I18N_CUSTOMIZER.ADMIN.TAB_DICTIONARY' => ['Dizionario', 'Dictionary', 'Wörterbuch', 'Dictionnaire'],
            'I18N_CUSTOMIZER.ADMIN.TAB_PRESETS' => ['Preset di settore', 'Vertical presets', 'Branchen-Presets', 'Préréglages sectoriels'],
            'I18N_CUSTOMIZER.ADMIN.TAB_EXCHANGE' => ['Importa / Esporta', 'Import / Export', 'Import / Export', 'Importer / Exporter'],
            'I18N_CUSTOMIZER.ADMIN.SEARCH' => ['Cerca per chiave, testo di sistema o testo personalizzato', 'Search by key, system text or custom text', 'Nach Schlüssel, Systemtext oder eigenem Text suchen', 'Rechercher par clé, texte du système ou texte personnalisé'],
            'I18N_CUSTOMIZER.ADMIN.FILTER_MODULE' => ['Modulo', 'Module', 'Modul', 'Module'],
            'I18N_CUSTOMIZER.ADMIN.FILTER_LOCALE' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'I18N_CUSTOMIZER.ADMIN.FILTER_ALL' => ['Tutti', 'All', 'Alle', 'Tous'],
            'I18N_CUSTOMIZER.ADMIN.FILTER_OVERRIDDEN' => ['Solo personalizzati', 'Customised only', 'Nur angepasste', 'Personnalisés uniquement'],
            'I18N_CUSTOMIZER.ADMIN.FILTER_FISCAL' => ['Solo protetti fiscalmente', 'Fiscally protected only', 'Nur steuerlich geschützte', 'Protégés fiscalement uniquement'],
            'I18N_CUSTOMIZER.ADMIN.COL_KEY' => ['Chiave', 'Key', 'Schlüssel', 'Clé'],
            'I18N_CUSTOMIZER.ADMIN.COL_MODULE' => ['Modulo', 'Module', 'Modul', 'Module'],
            'I18N_CUSTOMIZER.ADMIN.COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'I18N_CUSTOMIZER.ADMIN.COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'I18N_CUSTOMIZER.ADMIN.STATUS_SYSTEM' => ['Sistema', 'System', 'System', 'Système'],
            'I18N_CUSTOMIZER.ADMIN.STATUS_OVERRIDE' => ['Personalizzato', 'Customised', 'Angepasst', 'Personnalisé'],
            'I18N_CUSTOMIZER.ADMIN.STATUS_PRESET' => ['Da preset', 'From preset', 'Aus Preset', 'Du préréglage'],
            'I18N_CUSTOMIZER.ADMIN.STATUS_LEGACY' => ['Personalizzato (storico)', 'Customised (legacy)', 'Angepasst (älter)', 'Personnalisé (ancien)'],
            'I18N_CUSTOMIZER.ADMIN.PROTECTED_BLOCK' => ['Testo di legge', 'Statutory text', 'Gesetzlicher Text', 'Texte légal'],
            'I18N_CUSTOMIZER.ADMIN.PROTECTED_WARN' => ['Etichetta fiscale', 'Fiscal label', 'Steuerliche Bezeichnung', 'Libellé fiscal'],
            'I18N_CUSTOMIZER.ADMIN.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'I18N_CUSTOMIZER.ADMIN.SAVE_ROW' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'I18N_CUSTOMIZER.ADMIN.RESET_KEY' => ['Ripristina', 'Reset', 'Zurücksetzen', 'Rétablir'],
            'I18N_CUSTOMIZER.ADMIN.RESET_KEY_CONFIRM' => ['Ripristinare il testo di sistema per questa chiave?', 'Reset this key to the system text?', 'Diesen Schlüssel auf den Systemtext zurücksetzen?', 'Rétablir le texte du système pour cette clé ?'],
            'I18N_CUSTOMIZER.ADMIN.RESET_MODULE' => ['Ripristina il modulo', 'Reset the module', 'Modul zurücksetzen', 'Rétablir le module'],
            'I18N_CUSTOMIZER.ADMIN.RESET_MODULE_CONFIRM' => ['Ripristinare tutti i testi del modulo selezionato?', 'Reset every text of the selected module?', 'Alle Texte des gewählten Moduls zurücksetzen?', 'Rétablir tous les textes du module sélectionné ?'],
            'I18N_CUSTOMIZER.ADMIN.RESET_ALL' => ['Ripristina tutto', 'Reset everything', 'Alles zurücksetzen', 'Tout rétablir'],
            'I18N_CUSTOMIZER.ADMIN.RESET_ALL_CONFIRM' => ['Ripristinare tutte le personalizzazioni dell’azienda?', 'Reset every customisation of the company?', 'Alle Anpassungen des Unternehmens zurücksetzen?', 'Rétablir toutes les personnalisations de l’entreprise ?'],
            'I18N_CUSTOMIZER.ADMIN.RESET_DONE' => ['{count} testi ripristinati.', '{count} texts reset.', '{count} Texte zurückgesetzt.', '{count} textes rétablis.'],
            'I18N_CUSTOMIZER.ADMIN.EMPTY' => ['Nessun testo trovato.', 'No texts found.', 'Keine Texte gefunden.', 'Aucun texte trouvé.'],
            'I18N_CUSTOMIZER.ADMIN.LOAD_ERROR' => ['Impossibile caricare il dizionario.', 'The dictionary could not be loaded.', 'Das Wörterbuch konnte nicht geladen werden.', 'Le dictionnaire n’a pas pu être chargé.'],
            'I18N_CUSTOMIZER.ADMIN.SAVED' => ['Traduzioni salvate.', 'Translations saved.', 'Übersetzungen gespeichert.', 'Traductions enregistrées.'],
            'I18N_CUSTOMIZER.ADMIN.SAVE_ERROR' => ['Impossibile salvare le traduzioni.', 'The translations could not be saved.', 'Die Übersetzungen konnten nicht gespeichert werden.', 'Les traductions n’ont pas pu être enregistrées.'],
            'I18N_CUSTOMIZER.ADMIN.TOTAL' => ['{total} testi', '{total} texts', '{total} Texte', '{total} textes'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function presets(): array
    {
        return [
            'I18N_CUSTOMIZER.PRESETS.APPLY' => ['Applica il preset', 'Apply the preset', 'Preset anwenden', 'Appliquer le préréglage'],
            'I18N_CUSTOMIZER.PRESETS.ROLLBACK' => ['Annulla il preset', 'Roll back the preset', 'Preset zurücknehmen', 'Annuler le préréglage'],
            'I18N_CUSTOMIZER.PRESETS.ROLLBACK_CONFIRM' => ['Annullare il preset? I testi che hai scritto a mano restano.', 'Roll back the preset? The texts you wrote by hand stay.', 'Das Preset zurücknehmen? Von Hand geschriebene Texte bleiben erhalten.', 'Annuler le préréglage ? Les textes écrits à la main sont conservés.'],
            'I18N_CUSTOMIZER.PRESETS.PREVIEW' => ['Anteprima delle differenze', 'Preview the differences', 'Unterschiede ansehen', 'Aperçu des différences'],
            'I18N_CUSTOMIZER.PRESETS.PREVIEW_TITLE' => ['Anteprima del preset {name}', 'Preview of the preset {name}', 'Vorschau des Presets {name}', 'Aperçu du préréglage {name}'],
            'I18N_CUSTOMIZER.PRESETS.APPLIED' => ['Applicato', 'Applied', 'Angewendet', 'Appliqué'],
            'I18N_CUSTOMIZER.PRESETS.NOT_APPLIED' => ['Non applicato', 'Not applied', 'Nicht angewendet', 'Non appliqué'],
            'I18N_CUSTOMIZER.PRESETS.OUTDATED' => ['Il preset è stato aggiornato dopo l’applicazione.', 'The preset changed after it was applied.', 'Das Preset wurde nach der Anwendung geändert.', 'Le préréglage a changé depuis son application.'],
            'I18N_CUSTOMIZER.PRESETS.KEYS' => ['{count} testi', '{count} texts', '{count} Texte', '{count} textes'],
            'I18N_CUSTOMIZER.PRESETS.AUTO_APPLY' => ['Si applica all’attivazione del modulo', 'Applied when the module is activated', 'Wird bei Aktivierung des Moduls angewendet', 'Appliqué à l’activation du module'],
            'I18N_CUSTOMIZER.PRESETS.OVERWRITE_LABEL' => ['Sovrascrivi le mie personalizzazioni manuali', 'Overwrite my manual customisations', 'Meine manuellen Anpassungen überschreiben', 'Écraser mes personnalisations manuelles'],
            'I18N_CUSTOMIZER.PRESETS.OVERWRITE_HELP' => ['Se disattivato, i testi che hai già personalizzato restano invariati.', 'When off, the texts you already customised stay unchanged.', 'Ist die Option aus, bleiben bereits angepasste Texte unverändert.', 'Si l’option est désactivée, les textes déjà personnalisés restent inchangés.'],
            'I18N_CUSTOMIZER.PRESETS.COL_CURRENT' => ['Testo attuale', 'Current text', 'Aktueller Text', 'Texte actuel'],
            'I18N_CUSTOMIZER.PRESETS.COL_PRESET' => ['Testo del preset', 'Preset text', 'Preset-Text', 'Texte du préréglage'],
            'I18N_CUSTOMIZER.PRESETS.COL_STATUS' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'I18N_CUSTOMIZER.PRESETS.APPLIED_RESULT' => ['{applied} testi applicati, {skipped} saltati.', '{applied} texts applied, {skipped} skipped.', '{applied} Texte angewendet, {skipped} übersprungen.', '{applied} textes appliqués, {skipped} ignorés.'],
            'I18N_CUSTOMIZER.PRESETS.ROLLED_BACK' => ['Preset annullato: {reverted} testi ripristinati.', 'Preset rolled back: {reverted} texts restored.', 'Preset zurückgenommen: {reverted} Texte wiederhergestellt.', 'Préréglage annulé : {reverted} textes rétablis.'],
            'I18N_CUSTOMIZER.PRESETS.EMPTY' => ['Nessun preset disponibile.', 'No preset available.', 'Kein Preset verfügbar.', 'Aucun préréglage disponible.'],
            'I18N_CUSTOMIZER.PRESETS.LOAD_ERROR' => ['Impossibile caricare i preset.', 'The presets could not be loaded.', 'Die Presets konnten nicht geladen werden.', 'Les préréglages n’ont pas pu être chargés.'],
            'I18N_CUSTOMIZER.PRESETS.ACTION_ERROR' => ['Operazione sul preset non riuscita.', 'The preset operation failed.', 'Die Preset-Operation ist fehlgeschlagen.', 'L’opération sur le préréglage a échoué.'],
            'I18N_CUSTOMIZER.PRESETS.FUNERAL_140.NAME' => ['Onoranze funebri', 'Funeral services', 'Bestattungsdienste', 'Pompes funèbres'],
            'I18N_CUSTOMIZER.PRESETS.FUNERAL_140.DESCRIPTION' => ['Terminologia per imprese di onoranze funebri: defunto, famiglia, cerimonia, feretro.', 'Terminology for funeral homes: deceased, family, ceremony, casket.', 'Terminologie für Bestattungsunternehmen: Verstorbene, Angehörige, Trauerfeier, Sarg.', 'Terminologie pour les pompes funèbres : défunt, famille, cérémonie, cercueil.'],
            'I18N_CUSTOMIZER.PRESETS.LEGAL_157.NAME' => ['Studi legali', 'Law firms', 'Anwaltskanzleien', 'Cabinets d’avocats'],
            'I18N_CUSTOMIZER.PRESETS.LEGAL_157.DESCRIPTION' => ['Terminologia per studi legali: cliente, mandato, pratica, parcella.', 'Terminology for law firms: client, mandate, matter, fee note.', 'Terminologie für Anwaltskanzleien: Mandant, Mandat, Fall, Honorarnote.', 'Terminologie pour les cabinets d’avocats : client, mandat, dossier, note d’honoraires.'],
            'I18N_CUSTOMIZER.PRESETS.REAL_ESTATE_132.NAME' => ['Immobiliare', 'Real estate', 'Immobilien', 'Immobilier'],
            'I18N_CUSTOMIZER.PRESETS.REAL_ESTATE_132.DESCRIPTION' => ['Terminologia per agenzie immobiliari: immobile, mandato di vendita, acquirente, provvigione.', 'Terminology for real estate agencies: property, listing, buyer, commission.', 'Terminologie für Immobilienagenturen: Objekt, Verkaufsmandat, Käufer, Provision.', 'Terminologie pour les agences immobilières : bien, mandat de vente, acquéreur, commission.'],
            'I18N_CUSTOMIZER.PRESETS.CONSTRUCTION_110.NAME' => ['Edilizia e cantieri', 'Construction', 'Bau und Baustellen', 'Construction et chantiers'],
            'I18N_CUSTOMIZER.PRESETS.CONSTRUCTION_110.DESCRIPTION' => ['Terminologia per imprese edili: cantiere, committente, stato avanzamento lavori, subappaltatore.', 'Terminology for builders: site, principal, progress statement, subcontractor.', 'Terminologie für Bauunternehmen: Baustelle, Bauherr, Baufortschritt, Subunternehmer.', 'Terminologie pour les entreprises du bâtiment : chantier, maître d’ouvrage, état d’avancement, sous-traitant.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function exchange(): array
    {
        return [
            'I18N_CUSTOMIZER.EXCHANGE.EXPORT_TITLE' => ['Esporta', 'Export', 'Exportieren', 'Exporter'],
            'I18N_CUSTOMIZER.EXCHANGE.FORMAT' => ['Formato', 'Format', 'Format', 'Format'],
            'I18N_CUSTOMIZER.EXCHANGE.SCOPE' => ['Contenuto', 'Content', 'Inhalt', 'Contenu'],
            'I18N_CUSTOMIZER.EXCHANGE.SCOPE_OVERRIDES' => ['Solo le mie personalizzazioni', 'Only my customisations', 'Nur meine Anpassungen', 'Seulement mes personnalisations'],
            'I18N_CUSTOMIZER.EXCHANGE.SCOPE_ALL' => ['Tutto il dizionario', 'The whole dictionary', 'Das gesamte Wörterbuch', 'Tout le dictionnaire'],
            'I18N_CUSTOMIZER.EXCHANGE.EXPORT_BUTTON' => ['Scarica il file', 'Download the file', 'Datei herunterladen', 'Télécharger le fichier'],
            'I18N_CUSTOMIZER.EXCHANGE.EXPORT_ERROR' => ['Esportazione non riuscita.', 'The export failed.', 'Der Export ist fehlgeschlagen.', 'L’exportation a échoué.'],
            'I18N_CUSTOMIZER.EXCHANGE.IMPORT_TITLE' => ['Importa', 'Import', 'Importieren', 'Importer'],
            'I18N_CUSTOMIZER.EXCHANGE.UPLOAD_HINT' => ['Trascina qui un file JSON, XLIFF o CSV, oppure clicca per sceglierlo.', 'Drop a JSON, XLIFF or CSV file here, or click to choose one.', 'Ziehen Sie eine JSON-, XLIFF- oder CSV-Datei hierher oder klicken Sie zur Auswahl.', 'Déposez ici un fichier JSON, XLIFF ou CSV, ou cliquez pour en choisir un.'],
            'I18N_CUSTOMIZER.EXCHANGE.PREVIEW' => ['Verifica senza salvare', 'Check without saving', 'Prüfen ohne Speichern', 'Vérifier sans enregistrer'],
            'I18N_CUSTOMIZER.EXCHANGE.COMMIT' => ['Importa i testi validi', 'Import the valid texts', 'Gültige Texte importieren', 'Importer les textes valides'],
            'I18N_CUSTOMIZER.EXCHANGE.ACK_FISCAL' => ['Confermo le etichette fiscali (solo interfaccia)', 'I confirm the fiscal labels (interface only)', 'Ich bestätige die steuerlichen Bezeichnungen (nur Oberfläche)', 'Je confirme les libellés fiscaux (interface seulement)'],
            'I18N_CUSTOMIZER.EXCHANGE.SUMMARY' => ['{valid} validi, {warnings} avvisi, {rejected} rifiutati.', '{valid} valid, {warnings} warnings, {rejected} rejected.', '{valid} gültig, {warnings} Hinweise, {rejected} abgelehnt.', '{valid} valides, {warnings} avertissements, {rejected} refusés.'],
            'I18N_CUSTOMIZER.EXCHANGE.IMPORTED' => ['{applied} testi importati.', '{applied} texts imported.', '{applied} Texte importiert.', '{applied} textes importés.'],
            'I18N_CUSTOMIZER.EXCHANGE.IMPORT_ERROR' => ['Importazione non riuscita.', 'The import failed.', 'Der Import ist fehlgeschlagen.', 'L’importation a échoué.'],
            'I18N_CUSTOMIZER.EXCHANGE.TAB_VALID' => ['Validi', 'Valid', 'Gültig', 'Valides'],
            'I18N_CUSTOMIZER.EXCHANGE.TAB_WARNINGS' => ['Avvisi fiscali', 'Fiscal warnings', 'Steuerliche Hinweise', 'Avertissements fiscaux'],
            'I18N_CUSTOMIZER.EXCHANGE.TAB_REJECTED' => ['Rifiutati', 'Rejected', 'Abgelehnt', 'Refusés'],
            'I18N_CUSTOMIZER.EXCHANGE.COL_REASON' => ['Motivo', 'Reason', 'Grund', 'Motif'],
            'I18N_CUSTOMIZER.EXCHANGE.COL_LOCALE' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'I18N_CUSTOMIZER.EXCHANGE.COL_VALUE' => ['Nuovo testo', 'New text', 'Neuer Text', 'Nouveau texte'],
        ];
    }

    /**
     * The reasons the API reports for a refused or skipped text.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reasons(): array
    {
        return [
            'I18N_CUSTOMIZER.REASON.FISCAL_PROTECTED' => ['Testo di legge non modificabile', 'Statutory text that cannot be changed', 'Gesetzlicher Text, nicht änderbar', 'Texte légal non modifiable'],
            'I18N_CUSTOMIZER.REASON.FISCAL_ACKNOWLEDGEMENT_REQUIRED' => ['Etichetta fiscale: serve la conferma dell’avviso', 'Fiscal label: the warning must be acknowledged', 'Steuerliche Bezeichnung: Der Hinweis muss bestätigt werden', 'Libellé fiscal : l’avertissement doit être confirmé'],
            'I18N_CUSTOMIZER.REASON.UNKNOWN_KEY' => ['Chiave sconosciuta', 'Unknown key', 'Unbekannter Schlüssel', 'Clé inconnue'],
            'I18N_CUSTOMIZER.REASON.INVALID_KEY' => ['Chiave non valida', 'Invalid key', 'Ungültiger Schlüssel', 'Clé non valide'],
            'I18N_CUSTOMIZER.REASON.EMPTY_VALUE' => ['Testo vuoto', 'Empty text', 'Leerer Text', 'Texte vide'],
            'I18N_CUSTOMIZER.REASON.TOO_LONG' => ['Testo troppo lungo', 'Text too long', 'Text zu lang', 'Texte trop long'],
            'I18N_CUSTOMIZER.REASON.INVALID_PLACEHOLDERS' => ['Segnaposto non validi', 'Invalid placeholders', 'Ungültige Platzhalter', 'Variables non valides'],
            'I18N_CUSTOMIZER.REASON.UNSUPPORTED_LOCALE' => ['Lingua non supportata', 'Unsupported language', 'Nicht unterstützte Sprache', 'Langue non prise en charge'],
            'I18N_CUSTOMIZER.REASON.MANUAL_OVERRIDE' => ['Personalizzato a mano: mantenuto', 'Customised by hand: kept', 'Von Hand angepasst: beibehalten', 'Personnalisé à la main : conservé'],
            'I18N_CUSTOMIZER.REASON.WILL_APPLY' => ['Sarà applicato', 'Will be applied', 'Wird angewendet', 'Sera appliqué'],
            'I18N_CUSTOMIZER.REASON.UNCHANGED' => ['Già uguale', 'Already the same', 'Bereits identisch', 'Déjà identique'],
        ];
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
}
