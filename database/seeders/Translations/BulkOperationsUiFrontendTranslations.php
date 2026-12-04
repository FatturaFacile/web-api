<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the bulk operations screens (issue 279): the operation history, the guided import wizard, the export drawer,
 * the bulk update and rollback center, and the data quality and deduplication dashboard.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (CSV, XLSX, IBAN, UID, IVA, P.IVA, SDI) stay untranslated. Placeholders are written {name}; an apostrophe
 * is written as a typographic one (’) because ICU message syntax reserves the straight one. The labels of the catalog (entities,
 * fields, dedupe keys, normalizers, rules, statuses, types, strategies, update modes, errors) are the BULK.* keys of the API.
 */
final class BulkOperationsUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::common(),
            self::values(),
            self::history(),
            self::wizard(),
            self::exports(),
            self::update(),
            self::quality(),
            self::errors(),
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
            'NAV.BULK_OPERATIONS' => ['Strumenti dati', 'Data tools', 'Datenwerkzeuge', 'Outils de données'],
            'NAV.BULK_HISTORY' => ['Storico operazioni', 'Operation history', 'Operationsverlauf', 'Historique des opérations'],
            'NAV.BULK_IMPORT' => ['Importazione guidata', 'Guided import', 'Geführter Import', 'Import guidé'],
            'NAV.BULK_UPDATE' => ['Aggiornamento massivo', 'Bulk update', 'Massenaktualisierung', 'Mise à jour en masse'],
            'NAV.BULK_QUALITY' => ['Qualità dei dati', 'Data quality', 'Datenqualität', 'Qualité des données'],
            'PAGE_TITLE.BULK_HISTORY' => ['Strumenti dati · Storico', 'Data tools · History', 'Datenwerkzeuge · Verlauf', 'Outils de données · Historique'],
            'PAGE_TITLE.BULK_IMPORT' => ['Strumenti dati · Importazione guidata', 'Data tools · Guided import', 'Datenwerkzeuge · Geführter Import', 'Outils de données · Import guidé'],
            'PAGE_TITLE.BULK_UPDATE' => ['Strumenti dati · Aggiornamento massivo', 'Data tools · Bulk update', 'Datenwerkzeuge · Massenaktualisierung', 'Outils de données · Mise à jour en masse'],
            'PAGE_TITLE.BULK_QUALITY' => ['Strumenti dati · Qualità dei dati', 'Data tools · Data quality', 'Datenwerkzeuge · Datenqualität', 'Outils de données · Qualité des données'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'BULKUI.common.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'BULKUI.common.all' => ['Tutti', 'All', 'Alle', 'Tous'],
            'BULKUI.common.back' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'BULKUI.common.bom' => ['Aggiungi BOM UTF-8', 'Add UTF-8 BOM', 'UTF-8-BOM hinzufügen', 'Ajouter le BOM UTF-8'],
            'BULKUI.common.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'BULKUI.common.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'BULKUI.common.confirm' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'BULKUI.common.delimiter' => ['Separatore', 'Delimiter', 'Trennzeichen', 'Séparateur'],
            'BULKUI.common.encoding' => ['Codifica', 'Encoding', 'Kodierung', 'Encodage'],
            'BULKUI.common.entity' => ['Entità', 'Entity', 'Entität', 'Entité'],
            'BULKUI.common.format' => ['Formato', 'Format', 'Format', 'Format'],
            'BULKUI.common.no' => ['No', 'No', 'Nein', 'Non'],
            'BULKUI.common.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'BULKUI.common.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'BULKUI.common.resetFilters' => ['Azzera filtri', 'Reset filters', 'Filter zurücksetzen', 'Réinitialiser les filtres'],
            'BULKUI.common.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'BULKUI.common.selectAll' => ['Seleziona tutto', 'Select all', 'Alle auswählen', 'Tout sélectionner'],
            'BULKUI.common.selectNone' => ['Deseleziona tutto', 'Select none', 'Auswahl aufheben', 'Tout désélectionner'],
            'BULKUI.common.selectEntity' => ['Seleziona un’entità', 'Select an entity', 'Entität auswählen', 'Sélectionner une entité'],
        ];
    }

    /**
     * Labels of the values the API returns (formats, delimiters, severities, row statuses and so on).
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function values(): array
    {
        return [
            'BULKUI.format.csv' => ['CSV', 'CSV', 'CSV', 'CSV'],
            'BULKUI.format.xlsx' => ['XLSX', 'XLSX', 'XLSX', 'XLSX'],
            'BULKUI.delimiter.comma' => ['Virgola ( , )', 'Comma ( , )', 'Komma ( , )', 'Virgule ( , )'],
            'BULKUI.delimiter.semicolon' => ['Punto e virgola ( ; )', 'Semicolon ( ; )', 'Semikolon ( ; )', 'Point-virgule ( ; )'],
            'BULKUI.delimiter.tab' => ['Tabulazione', 'Tab', 'Tabulator', 'Tabulation'],
            'BULKUI.delimiter.pipe' => ['Barra verticale ( | )', 'Pipe ( | )', 'Senkrechter Strich ( | )', 'Barre verticale ( | )'],
            'BULKUI.delimiter.other' => ['Altro', 'Other', 'Andere', 'Autre'],
            'BULKUI.changeMode.set' => ['Imposta valore', 'Set value', 'Wert setzen', 'Définir la valeur'],
            'BULKUI.changeMode.clear' => ['Svuota il campo', 'Clear the field', 'Feld leeren', 'Vider le champ'],
            'BULKUI.changeMode.increase_percent' => ['Aumenta di una percentuale (%)', 'Increase by a percentage (%)', 'Um einen Prozentsatz erhöhen (%)', 'Augmenter d’un pourcentage (%)'],
            'BULKUI.changeMode.decrease_percent' => ['Diminuisci di una percentuale (%)', 'Decrease by a percentage (%)', 'Um einen Prozentsatz verringern (%)', 'Diminuer d’un pourcentage (%)'],
            'BULKUI.changeMode.increase_amount' => ['Aumenta di un importo', 'Increase by an amount', 'Um einen Betrag erhöhen', 'Augmenter d’un montant'],
            'BULKUI.changeMode.decrease_amount' => ['Diminuisci di un importo', 'Decrease by an amount', 'Um einen Betrag verringern', 'Diminuer d’un montant'],
            'BULKUI.severity.error' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'BULKUI.severity.warning' => ['Avviso', 'Warning', 'Warnung', 'Avertissement'],
            'BULKUI.severity.info' => ['Informazione', 'Information', 'Information', 'Information'],
            'BULKUI.rowStatus.valid' => ['Valide', 'Valid', 'Gültig', 'Valides'],
            'BULKUI.rowStatus.warning' => ['Con avvisi', 'Warnings', 'Mit Warnungen', 'Avec avertissements'],
            'BULKUI.rowStatus.error' => ['Con errori', 'Errors', 'Mit Fehlern', 'Avec erreurs'],
            'BULKUI.rowStatus.duplicate' => ['Duplicate', 'Duplicates', 'Duplikate', 'Doublons'],
            'BULKUI.ruleType.normalization' => ['Normalizzazione', 'Normalization', 'Normalisierung', 'Normalisation'],
            'BULKUI.ruleType.integrity' => ['Integrità', 'Integrity', 'Integrität', 'Intégrité'],
            'BULKUI.ruleType.deduplication' => ['Deduplicazione', 'Deduplication', 'Deduplizierung', 'Dédoublonnage'],
            'BULKUI.reviewStatus.pending' => ['Da revisionare', 'Pending', 'Ausstehend', 'En attente'],
            'BULKUI.reviewStatus.merged' => ['Unito', 'Merged', 'Zusammengeführt', 'Fusionné'],
            'BULKUI.reviewStatus.kept' => ['Mantenuti entrambi', 'Both kept', 'Beide behalten', 'Les deux conservés'],
            'BULKUI.reviewStatus.dismissed' => ['Scartato', 'Dismissed', 'Verworfen', 'Écarté'],
            'BULKUI.reviewAction.merge' => ['Unisci', 'Merge', 'Zusammenführen', 'Fusionner'],
            'BULKUI.reviewAction.keep_both' => ['Mantieni entrambi', 'Keep both', 'Beide behalten', 'Garder les deux'],
            'BULKUI.reviewAction.dismiss' => ['Scarta', 'Dismiss', 'Verwerfen', 'Écarter'],
            'BULKUI.summary.created' => ['Creati', 'Created', 'Erstellt', 'Créés'],
            'BULKUI.summary.updated' => ['Aggiornati', 'Updated', 'Aktualisiert', 'Mis à jour'],
            'BULKUI.summary.skipped' => ['Saltati', 'Skipped', 'Übersprungen', 'Ignorés'],
            'BULKUI.summary.flagged' => ['Segnalati per revisione', 'Flagged for review', 'Zur Prüfung markiert', 'Signalés pour révision'],
            'BULKUI.summary.merged' => ['Uniti', 'Merged', 'Zusammengeführt', 'Fusionnés'],
            'BULKUI.summary.deleted' => ['Eliminati', 'Deleted', 'Gelöscht', 'Supprimés'],
            'BULKUI.summary.exported' => ['Esportati', 'Exported', 'Exportiert', 'Exportés'],
            'BULKUI.summary.affected' => ['Interessati', 'Affected', 'Betroffen', 'Concernés'],
            'BULKUI.summary.unchanged' => ['Invariati', 'Unchanged', 'Unverändert', 'Inchangés'],
            'BULKUI.summary.warnings' => ['Con avvisi', 'With warnings', 'Mit Warnungen', 'Avec avertissements'],
            'BULKUI.summary.failed' => ['Falliti', 'Failed', 'Fehlgeschlagen', 'Échoués'],
            'BULKUI.counter.total' => ['Righe totali', 'Total rows', 'Zeilen gesamt', 'Lignes au total'],
            'BULKUI.counter.processed' => ['Elaborate', 'Processed', 'Verarbeitet', 'Traitées'],
            'BULKUI.counter.success' => ['Riuscite', 'Succeeded', 'Erfolgreich', 'Réussies'],
            'BULKUI.counter.duplicates' => ['Duplicati', 'Duplicates', 'Duplikate', 'Doublons'],
            'BULKUI.counter.errors' => ['Errori', 'Errors', 'Fehler', 'Erreurs'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function history(): array
    {
        return [
            'BULKUI.history.title' => ['Strumenti dati: storico operazioni', 'Data tools: operation history', 'Datenwerkzeuge: Operationsverlauf', 'Outils de données : historique des opérations'],
            'BULKUI.history.subtitle' => ['Importazioni, esportazioni, aggiornamenti massivi e unioni di duplicati, con report errori e annullamento.', 'Imports, exports, bulk updates and duplicate merges, with error reports and rollback.', 'Importe, Exporte, Massenaktualisierungen und Duplikat-Zusammenführungen mit Fehlerberichten und Rückgängigmachen.', 'Imports, exports, mises à jour en masse et fusions de doublons, avec rapports d’erreurs et annulation.'],
            'BULKUI.history.openImport' => ['Importazione guidata', 'Guided import', 'Geführter Import', 'Import guidé'],
            'BULKUI.history.openExport' => ['Esporta dati', 'Export data', 'Daten exportieren', 'Exporter les données'],
            'BULKUI.history.openUpdate' => ['Aggiornamento massivo', 'Bulk update', 'Massenaktualisierung', 'Mise à jour en masse'],
            'BULKUI.history.openQuality' => ['Qualità dei dati e duplicati', 'Data quality and duplicates', 'Datenqualität und Duplikate', 'Qualité des données et doublons'],
            'BULKUI.history.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'BULKUI.history.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'BULKUI.history.entity' => ['Entità', 'Entity', 'Entität', 'Entité'],
            'BULKUI.history.counters' => ['Contatori', 'Counters', 'Zähler', 'Compteurs'],
            'BULKUI.history.started' => ['Avviata il', 'Started', 'Gestartet', 'Démarrée le'],
            'BULKUI.history.finished' => ['Terminata il', 'Finished', 'Beendet', 'Terminée le'],
            'BULKUI.history.user' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'BULKUI.history.empty' => ['Nessuna operazione trovata.', 'No operations found.', 'Keine Operationen gefunden.', 'Aucune opération trouvée.'],
            'BULKUI.history.details' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'BULKUI.history.errorReport' => ['Report errori', 'Error report', 'Fehlerbericht', 'Rapport d’erreurs'],
            'BULKUI.history.downloadFile' => ['Scarica file', 'Download file', 'Datei herunterladen', 'Télécharger le fichier'],
            'BULKUI.history.rollback' => ['Annulla operazione', 'Roll back', 'Rückgängig machen', 'Annuler l’opération'],
            'BULKUI.history.rollbackConfirm' => ['Annullare l’operazione? I record creati o modificati verranno ripristinati.', 'Roll back this operation? The records it created or changed will be restored.', 'Operation rückgängig machen? Die erstellten oder geänderten Datensätze werden wiederhergestellt.', 'Annuler l’opération ? Les enregistrements créés ou modifiés seront restaurés.'],
            'BULKUI.feedback.rolledBack' => ['Operazione annullata.', 'The operation was rolled back.', 'Die Operation wurde rückgängig gemacht.', 'L’opération a été annulée.'],
            'BULKUI.detail.title' => ['Dettaglio operazione', 'Operation details', 'Operationsdetails', 'Détail de l’opération'],
            'BULKUI.detail.file' => ['File', 'File', 'Datei', 'Fichier'],
            'BULKUI.detail.summary' => ['Riepilogo', 'Summary', 'Zusammenfassung', 'Récapitulatif'],
            'BULKUI.review.title' => ['Righe segnalate per revisione', 'Rows flagged for review', 'Zur Prüfung markierte Zeilen', 'Lignes signalées pour révision'],
            'BULKUI.review.hint' => ['Per ogni riga scegli se unirla al record esistente, mantenere entrambi o scartarla.', 'For each row choose whether to merge it into the existing record, keep both or dismiss it.', 'Wähle für jede Zeile, ob sie mit dem bestehenden Datensatz zusammengeführt, beide behalten oder verworfen werden.', 'Pour chaque ligne, choisissez de la fusionner avec l’enregistrement existant, de garder les deux ou de l’écarter.'],
            'BULKUI.review.row' => ['Riga', 'Row', 'Zeile', 'Ligne'],
            'BULKUI.review.matchKey' => ['Chiave di confronto', 'Match key', 'Abgleichschlüssel', 'Clé de correspondance'],
            'BULKUI.review.payload' => ['Dati del file', 'File data', 'Dateidaten', 'Données du fichier'],
            'BULKUI.review.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'BULKUI.review.resolved' => ['Decisione registrata.', 'The decision was saved.', 'Die Entscheidung wurde gespeichert.', 'La décision a été enregistrée.'],
            'BULKUI.actionBar.label' => ['Azioni sulla selezione', 'Actions on the selection', 'Aktionen für die Auswahl', 'Actions sur la sélection'],
            'BULKUI.actionBar.selected' => ['{count} righe selezionate', '{count} rows selected', '{count} Zeilen ausgewählt', '{count} lignes sélectionnées'],
            'BULKUI.actionBar.update' => ['Aggiorna selezione', 'Update selection', 'Auswahl aktualisieren', 'Mettre à jour la sélection'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function wizard(): array
    {
        return [
            'BULKUI.wizard.title' => ['Importazione guidata', 'Guided import', 'Geführter Import', 'Import guidé'],
            'BULKUI.wizard.subtitle' => ['Carica un file CSV o XLSX, mappa le colonne, controlla l’anteprima e avvia l’importazione.', 'Upload a CSV or XLSX file, map the columns, check the preview and start the import.', 'Lade eine CSV- oder XLSX-Datei hoch, ordne die Spalten zu, prüfe die Vorschau und starte den Import.', 'Téléversez un fichier CSV ou XLSX, associez les colonnes, vérifiez l’aperçu et lancez l’import.'],
            'BULKUI.wizard.history' => ['Storico operazioni', 'Operation history', 'Operationsverlauf', 'Historique des opérations'],
            'BULKUI.wizard.step1' => ['Entità e file', 'Entity and file', 'Entität und Datei', 'Entité et fichier'],
            'BULKUI.wizard.step2' => ['Mappatura e duplicati', 'Mapping and duplicates', 'Zuordnung und Duplikate', 'Mappage et doublons'],
            'BULKUI.wizard.step3' => ['Anteprima e controlli', 'Preview and checks', 'Vorschau und Prüfungen', 'Aperçu et contrôles'],
            'BULKUI.wizard.step4' => ['Esecuzione', 'Execution', 'Ausführung', 'Exécution'],
            'BULKUI.upload.templateTitle' => ['Modello del file', 'File template', 'Dateivorlage', 'Modèle de fichier'],
            'BULKUI.upload.templateHint' => ['Scarica un modello con le colonne attese, i campi obbligatori e un esempio per ciascuno.', 'Download a template with the expected columns, the required fields and an example for each.', 'Lade eine Vorlage mit den erwarteten Spalten, den Pflichtfeldern und je einem Beispiel herunter.', 'Téléchargez un modèle avec les colonnes attendues, les champs obligatoires et un exemple pour chacun.'],
            'BULKUI.upload.downloadTemplate' => ['Scarica il modello', 'Download the template', 'Vorlage herunterladen', 'Télécharger le modèle'],
            'BULKUI.upload.fileTitle' => ['File da importare', 'File to import', 'Zu importierende Datei', 'Fichier à importer'],
            'BULKUI.upload.dropText' => ['Trascina qui il file oppure fai clic per sceglierlo', 'Drag the file here or click to choose it', 'Datei hierher ziehen oder zum Auswählen klicken', 'Glissez le fichier ici ou cliquez pour le choisir'],
            'BULKUI.upload.dropHint' => ['Un solo file .csv, .xlsx o .txt, fino a 50 MB.', 'A single .csv, .xlsx or .txt file, up to 50 MB.', 'Eine einzelne .csv-, .xlsx- oder .txt-Datei, bis 50 MB.', 'Un seul fichier .csv, .xlsx ou .txt, jusqu’à 50 Mo.'],
            'BULKUI.upload.uploading' => ['Caricamento e analisi del file in corso…', 'Uploading and analysing the file…', 'Datei wird hochgeladen und analysiert …', 'Téléversement et analyse du fichier en cours…'],
            'BULKUI.mapping.title' => ['Mappatura delle colonne', 'Column mapping', 'Spaltenzuordnung', 'Mappage des colonnes'],
            'BULKUI.mapping.fileInfo' => ['File {name}: {rows} righe di dati.', 'File {name}: {rows} data rows.', 'Datei {name}: {rows} Datenzeilen.', 'Fichier {name} : {rows} lignes de données.'],
            'BULKUI.mapping.column' => ['Colonna del file', 'File column', 'Dateispalte', 'Colonne du fichier'],
            'BULKUI.mapping.field' => ['Campo di destinazione', 'Target field', 'Zielfeld', 'Champ cible'],
            'BULKUI.mapping.ignore' => ['Ignora questa colonna', 'Ignore this column', 'Diese Spalte ignorieren', 'Ignorer cette colonne'],
            'BULKUI.mapping.duplicated' => ['Campo già mappato', 'Field already mapped', 'Feld bereits zugeordnet', 'Champ déjà associé'],
            'BULKUI.mapping.missingRequired' => ['Campi obbligatori non mappati', 'Required fields not mapped', 'Nicht zugeordnete Pflichtfelder', 'Champs obligatoires non associés'],
            'BULKUI.mapping.fileSettings' => ['Impostazioni del file', 'File settings', 'Dateieinstellungen', 'Paramètres du fichier'],
            'BULKUI.mapping.next' => ['Controlla anteprima', 'Check preview', 'Vorschau prüfen', 'Vérifier l’aperçu'],
            'BULKUI.dedupe.title' => ['Gestione dei duplicati', 'Duplicate handling', 'Umgang mit Duplikaten', 'Gestion des doublons'],
            'BULKUI.dedupe.key' => ['Chiave di deduplicazione', 'Deduplication key', 'Deduplizierungsschlüssel', 'Clé de dédoublonnage'],
            'BULKUI.dedupe.none' => ['Nessuna (non cercare duplicati)', 'None (do not look for duplicates)', 'Keiner (keine Duplikate suchen)', 'Aucune (ne pas chercher de doublons)'],
            'BULKUI.dedupe.strategy' => ['Se esiste già un record uguale', 'If a matching record already exists', 'Wenn bereits ein passender Datensatz existiert', 'Si un enregistrement correspondant existe déjà'],
            'BULKUI.dedupe.updateMode' => ['Modalità di aggiornamento', 'Update mode', 'Aktualisierungsmodus', 'Mode de mise à jour'],
            'BULKUI.norm.title' => ['Qualità dei dati in importazione', 'Data quality on import', 'Datenqualität beim Import', 'Qualité des données à l’import'],
            'BULKUI.norm.hint' => ['Le normalizzazioni attive correggono i valori prima del controllo e del salvataggio.', 'The active normalizations fix the values before they are checked and saved.', 'Aktive Normalisierungen korrigieren die Werte vor der Prüfung und dem Speichern.', 'Les normalisations actives corrigent les valeurs avant le contrôle et l’enregistrement.'],
            'BULKUI.preview.checked' => ['Righe controllate', 'Rows checked', 'Geprüfte Zeilen', 'Lignes contrôlées'],
            'BULKUI.preview.row' => ['Riga', 'Row', 'Zeile', 'Ligne'],
            'BULKUI.preview.status' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'BULKUI.preview.issues' => ['Segnalazioni', 'Issues', 'Hinweise', 'Signalements'],
            'BULKUI.preview.duplicateOf' => ['Duplicato del record {id}', 'Duplicate of record {id}', 'Duplikat von Datensatz {id}', 'Doublon de l’enregistrement {id}'],
            'BULKUI.preview.dryRunTitle' => ['Verifica dell’intero file', 'Check of the whole file', 'Prüfung der gesamten Datei', 'Contrôle du fichier entier'],
            'BULKUI.preview.dryRunHint' => ['L’anteprima mostra solo un campione di righe: esegui la prova completa per controllare tutto il file senza salvare nulla.', 'The preview shows only a sample of rows: run the full dry-run to check the whole file without saving anything.', 'Die Vorschau zeigt nur eine Stichprobe: Starte den vollständigen Testlauf, um die ganze Datei ohne Speichern zu prüfen.', 'L’aperçu n’affiche qu’un échantillon : lancez l’essai complet pour contrôler tout le fichier sans rien enregistrer.'],
            'BULKUI.preview.dryRunning' => ['Verifica del file in corso…', 'Checking the file…', 'Datei wird geprüft …', 'Contrôle du fichier en cours…'],
            'BULKUI.preview.dryRunDone' => ['Verifica completa terminata.', 'The full check is complete.', 'Die vollständige Prüfung ist abgeschlossen.', 'Le contrôle complet est terminé.'],
            'BULKUI.preview.backToMapping' => ['Correggi la mappatura', 'Fix the mapping', 'Zuordnung korrigieren', 'Corriger le mappage'],
            'BULKUI.preview.fullDryRun' => ['Prova completa (senza salvare)', 'Full dry-run (nothing is saved)', 'Vollständiger Testlauf (ohne Speichern)', 'Essai complet (rien n’est enregistré)'],
            'BULKUI.preview.start' => ['Avvia importazione', 'Start import', 'Import starten', 'Lancer l’import'],
            'BULKUI.run.another' => ['Nuova importazione', 'Start another import', 'Weiteren Import starten', 'Nouvel import'],
            'BULKUI.run.history' => ['Vai allo storico', 'Go to the history', 'Zum Verlauf', 'Aller à l’historique'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function exports(): array
    {
        return [
            'BULKUI.export.title' => ['Esporta dati', 'Export data', 'Daten exportieren', 'Exporter les données'],
            'BULKUI.export.columns' => ['Colonne da esportare', 'Columns to export', 'Zu exportierende Spalten', 'Colonnes à exporter'],
            'BULKUI.export.filters' => ['Filtri', 'Filters', 'Filter', 'Filtres'],
            'BULKUI.export.start' => ['Avvia esportazione', 'Start export', 'Export starten', 'Lancer l’export'],
            'BULKUI.export.download' => ['Scarica il file', 'Download the file', 'Datei herunterladen', 'Télécharger le fichier'],
            'BULKUI.filters.field' => ['Campo', 'Field', 'Feld', 'Champ'],
            'BULKUI.filters.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'BULKUI.filters.add' => ['Aggiungi filtro', 'Add filter', 'Filter hinzufügen', 'Ajouter un filtre'],
            'BULKUI.filters.remove' => ['Rimuovi filtro', 'Remove filter', 'Filter entfernen', 'Supprimer le filtre'],
            'BULKUI.filters.search' => ['Ricerca testuale', 'Text search', 'Textsuche', 'Recherche textuelle'],
            'BULKUI.filters.searchPlaceholder' => ['Cerca nei record (facoltativo)', 'Search the records (optional)', 'In den Datensätzen suchen (optional)', 'Rechercher dans les enregistrements (facultatif)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function update(): array
    {
        return [
            'BULKUI.update.title' => ['Aggiornamento massivo', 'Bulk update', 'Massenaktualisierung', 'Mise à jour en masse'],
            'BULKUI.update.subtitle' => ['Modifica più record insieme: vedi l’anteprima prima di applicare e annulla l’operazione dallo storico se serve.', 'Change many records at once: see a preview before applying, and roll the operation back from the history if needed.', 'Ändere mehrere Datensätze gleichzeitig: Vorschau vor dem Anwenden, bei Bedarf Rückgängigmachen im Verlauf.', 'Modifiez plusieurs enregistrements à la fois : aperçu avant d’appliquer, et annulation depuis l’historique si besoin.'],
            'BULKUI.update.selection' => ['Selezione dei record', 'Record selection', 'Auswahl der Datensätze', 'Sélection des enregistrements'],
            'BULKUI.update.byFilters' => ['Per filtri', 'By filters', 'Nach Filtern', 'Par filtres'],
            'BULKUI.update.byIds' => ['Per elenco di ID', 'By list of IDs', 'Nach ID-Liste', 'Par liste d’ID'],
            'BULKUI.update.idsLabel' => ['ID dei record (uno per riga o separati da virgola)', 'Record IDs (one per line or comma separated)', 'Datensatz-IDs (eine pro Zeile oder durch Komma getrennt)', 'ID des enregistrements (un par ligne ou séparés par une virgule)'],
            'BULKUI.update.idsPlaceholder' => ['Incolla qui gli ID', 'Paste the IDs here', 'IDs hier einfügen', 'Collez les ID ici'],
            'BULKUI.update.idsCount' => ['{count} ID distinti', '{count} distinct IDs', '{count} verschiedene IDs', '{count} ID distincts'],
            'BULKUI.update.needFilter' => ['Aggiungi almeno un filtro o un testo di ricerca: una selezione vuota non è ammessa.', 'Add at least one filter or a search text: an empty selection is not allowed.', 'Füge mindestens einen Filter oder einen Suchtext hinzu: eine leere Auswahl ist nicht zulässig.', 'Ajoutez au moins un filtre ou un texte de recherche : une sélection vide n’est pas autorisée.'],
            'BULKUI.update.changes' => ['Modifiche da applicare', 'Changes to apply', 'Anzuwendende Änderungen', 'Modifications à appliquer'],
            'BULKUI.update.field' => ['Campo', 'Field', 'Feld', 'Champ'],
            'BULKUI.update.mode' => ['Modalità', 'Mode', 'Modus', 'Mode'],
            'BULKUI.update.value' => ['Valore', 'Value', 'Wert', 'Valeur'],
            'BULKUI.update.noValue' => ['Nessun valore necessario', 'No value needed', 'Kein Wert erforderlich', 'Aucune valeur nécessaire'],
            'BULKUI.update.addChange' => ['Aggiungi modifica', 'Add change', 'Änderung hinzufügen', 'Ajouter une modification'],
            'BULKUI.update.removeChange' => ['Rimuovi modifica', 'Remove change', 'Änderung entfernen', 'Supprimer la modification'],
            'BULKUI.update.preview' => ['Anteprima dei record interessati', 'Preview affected records', 'Vorschau der betroffenen Datensätze', 'Aperçu des enregistrements concernés'],
            'BULKUI.update.previewTitle' => ['Anteprima', 'Preview', 'Vorschau', 'Aperçu'],
            'BULKUI.update.affected' => ['Record interessati', 'Affected records', 'Betroffene Datensätze', 'Enregistrements concernés'],
            'BULKUI.update.record' => ['Record', 'Record', 'Datensatz', 'Enregistrement'],
            'BULKUI.update.execute' => ['Applica le modifiche', 'Apply the changes', 'Änderungen anwenden', 'Appliquer les modifications'],
            'BULKUI.update.confirm' => ['Applicare le modifiche a {count} record?', 'Apply the changes to {count} records?', 'Änderungen auf {count} Datensätze anwenden?', 'Appliquer les modifications à {count} enregistrements ?'],
            'BULKUI.update.result' => ['{success} aggiornati, {errors} errori su {total} record.', '{success} updated, {errors} errors out of {total} records.', '{success} aktualisiert, {errors} Fehler bei {total} Datensätzen.', '{success} mis à jour, {errors} erreurs sur {total} enregistrements.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function quality(): array
    {
        return [
            'BULKUI.quality.title' => ['Qualità dei dati e deduplicazione', 'Data quality and deduplication', 'Datenqualität und Deduplizierung', 'Qualité des données et dédoublonnage'],
            'BULKUI.quality.subtitle' => ['Controlla la qualità di un’anagrafica, trova i duplicati e uniscili scegliendo il record da mantenere.', 'Check the quality of a master data set, find the duplicates and merge them by choosing the record to keep.', 'Prüfe die Qualität eines Stammdatenbestands, finde Duplikate und führe sie zusammen, indem du den zu behaltenden Datensatz wählst.', 'Contrôlez la qualité d’un référentiel, trouvez les doublons et fusionnez-les en choisissant l’enregistrement à conserver.'],
            'BULKUI.quality.runAudit' => ['Avvia verifica', 'Run audit', 'Prüfung starten', 'Lancer l’audit'],
            'BULKUI.quality.configureRules' => ['Configura regole', 'Configure rules', 'Regeln konfigurieren', 'Configurer les règles'],
            'BULKUI.quality.score' => ['Punteggio di qualità', 'Quality score', 'Qualitätswert', 'Score de qualité'],
            'BULKUI.quality.totalRecords' => ['Record totali', 'Total records', 'Datensätze gesamt', 'Enregistrements au total'],
            'BULKUI.quality.scannedRecords' => ['Record analizzati', 'Records scanned', 'Geprüfte Datensätze', 'Enregistrements analysés'],
            'BULKUI.quality.issues' => ['Problemi rilevati per regola', 'Issues found per rule', 'Gefundene Probleme je Regel', 'Problèmes détectés par règle'],
            'BULKUI.quality.noIssues' => ['Nessun problema rilevato.', 'No issues found.', 'Keine Probleme gefunden.', 'Aucun problème détecté.'],
            'BULKUI.quality.affected' => ['Record interessati', 'Affected records', 'Betroffene Datensätze', 'Enregistrements concernés'],
            'BULKUI.quality.samples' => ['Esempi (ID)', 'Samples (IDs)', 'Beispiele (IDs)', 'Exemples (ID)'],
            'BULKUI.quality.duplicates' => ['Gruppi di duplicati', 'Duplicate groups', 'Duplikatgruppen', 'Groupes de doublons'],
            'BULKUI.quality.noDuplicateKeys' => ['Per questa entità non sono definite chiavi di deduplicazione.', 'No deduplication keys are defined for this entity.', 'Für diese Entität sind keine Deduplizierungsschlüssel definiert.', 'Aucune clé de dédoublonnage n’est définie pour cette entité.'],
            'BULKUI.quality.groupsCount' => ['{groups} gruppi, {records} record', '{groups} groups, {records} records', '{groups} Gruppen, {records} Datensätze', '{groups} groupes, {records} enregistrements'],
            'BULKUI.quality.noGroups' => ['Nessun gruppo di duplicati.', 'No duplicate groups.', 'Keine Duplikatgruppen.', 'Aucun groupe de doublons.'],
            'BULKUI.quality.keyValue' => ['Valore della chiave', 'Key value', 'Schlüsselwert', 'Valeur de la clé'],
            'BULKUI.quality.recordsCount' => ['Record nel gruppo', 'Records in the group', 'Datensätze in der Gruppe', 'Enregistrements du groupe'],
            'BULKUI.quality.compare' => ['Confronta', 'Compare', 'Vergleichen', 'Comparer'],
            'BULKUI.quality.compareTitle' => ['Confronto dei record', 'Record comparison', 'Datensatzvergleich', 'Comparaison des enregistrements'],
            'BULKUI.quality.compareHint' => ['Scegli il record da mantenere. I campi evidenziati sono diversi: puoi scegliere da quale record prendere ciascun valore.', 'Choose the record to keep. The highlighted fields differ: you can choose which record each value comes from.', 'Wähle den zu behaltenden Datensatz. Die markierten Felder unterscheiden sich: du kannst wählen, von welchem Datensatz jeder Wert stammt.', 'Choisissez l’enregistrement à conserver. Les champs surlignés diffèrent : vous pouvez choisir de quel enregistrement vient chaque valeur.'],
            'BULKUI.quality.field' => ['Campo', 'Field', 'Feld', 'Champ'],
            'BULKUI.quality.survivor' => ['Mantieni questo', 'Keep this one', 'Diesen behalten', 'Garder celui-ci'],
            'BULKUI.quality.survivorTag' => ['Record finale', 'Surviving record', 'Verbleibender Datensatz', 'Enregistrement final'],
            'BULKUI.quality.useValue' => ['Usa questo valore', 'Use this value', 'Diesen Wert verwenden', 'Utiliser cette valeur'],
            'BULKUI.quality.merge' => ['Unisci i record', 'Merge the records', 'Datensätze zusammenführen', 'Fusionner les enregistrements'],
            'BULKUI.quality.mergeConfirm' => ['Unire il gruppo? {count} record verranno assorbiti dal record scelto.', 'Merge the group? {count} records will be absorbed into the chosen record.', 'Gruppe zusammenführen? {count} Datensätze werden in den gewählten Datensatz übernommen.', 'Fusionner le groupe ? {count} enregistrements seront absorbés par l’enregistrement choisi.'],
            'BULKUI.quality.merged' => ['I record sono stati uniti.', 'The records were merged.', 'Die Datensätze wurden zusammengeführt.', 'Les enregistrements ont été fusionnés.'],
            'BULKUI.quality.rulesSaved' => ['Regole salvate.', 'The rules were saved.', 'Die Regeln wurden gespeichert.', 'Les règles ont été enregistrées.'],
            'BULKUI.rules.title' => ['Regole di qualità dei dati', 'Data quality rules', 'Datenqualitätsregeln', 'Règles de qualité des données'],
            'BULKUI.rules.hint' => ['Attiva o disattiva le regole usate dalla verifica e dall’importazione per questa entità.', 'Turn on or off the rules used by the audit and the import for this entity.', 'Aktiviere oder deaktiviere die Regeln, die Prüfung und Import für diese Entität verwenden.', 'Activez ou désactivez les règles utilisées par l’audit et l’import pour cette entité.'],
            'BULKUI.rules.empty' => ['Nessuna regola disponibile.', 'No rules available.', 'Keine Regeln verfügbar.', 'Aucune règle disponible.'],
            'BULKUI.rules.rule' => ['Regola', 'Rule', 'Regel', 'Règle'],
            'BULKUI.rules.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'BULKUI.rules.severity' => ['Gravità', 'Severity', 'Schweregrad', 'Gravité'],
            'BULKUI.rules.enabled' => ['Attiva', 'Enabled', 'Aktiv', 'Activée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'BULKUI.error.generic' => ['Operazione non riuscita.', 'The operation failed.', 'Die Operation ist fehlgeschlagen.', 'L’opération a échoué.'],
            'BULKUI.error.list' => ['Impossibile caricare lo storico delle operazioni.', 'Could not load the operation history.', 'Der Operationsverlauf konnte nicht geladen werden.', 'Impossible de charger l’historique des opérations.'],
            'BULKUI.error.download' => ['Impossibile scaricare il file.', 'Could not download the file.', 'Die Datei konnte nicht heruntergeladen werden.', 'Impossible de télécharger le fichier.'],
            'BULKUI.error.upload' => ['Impossibile caricare il file.', 'Could not upload the file.', 'Die Datei konnte nicht hochgeladen werden.', 'Impossible de téléverser le fichier.'],
            'BULKUI.error.fileType' => ['Formato non supportato: usa un file .csv, .xlsx o .txt.', 'Unsupported format: use a .csv, .xlsx or .txt file.', 'Nicht unterstütztes Format: verwende eine .csv-, .xlsx- oder .txt-Datei.', 'Format non pris en charge : utilisez un fichier .csv, .xlsx ou .txt.'],
            'BULKUI.error.fileSize' => ['Il file supera il limite di 50 MB.', 'The file is larger than the 50 MB limit.', 'Die Datei überschreitet das Limit von 50 MB.', 'Le fichier dépasse la limite de 50 Mo.'],
            'BULKUI.error.preview' => ['Impossibile generare l’anteprima.', 'Could not build the preview.', 'Die Vorschau konnte nicht erstellt werden.', 'Impossible de générer l’aperçu.'],
            'BULKUI.error.dryRun' => ['La verifica completa del file non è riuscita.', 'The full check of the file failed.', 'Die vollständige Prüfung der Datei ist fehlgeschlagen.', 'Le contrôle complet du fichier a échoué.'],
            'BULKUI.error.start' => ['Impossibile avviare l’importazione.', 'Could not start the import.', 'Der Import konnte nicht gestartet werden.', 'Impossible de lancer l’import.'],
            'BULKUI.error.poll' => ['Impossibile leggere l’avanzamento dell’operazione.', 'Could not read the progress of the operation.', 'Der Fortschritt der Operation konnte nicht gelesen werden.', 'Impossible de lire l’avancement de l’opération.'],
            'BULKUI.error.rollback' => ['Impossibile annullare l’operazione.', 'Could not roll the operation back.', 'Die Operation konnte nicht rückgängig gemacht werden.', 'Impossible d’annuler l’opération.'],
            'BULKUI.error.export' => ['Impossibile avviare l’esportazione.', 'Could not start the export.', 'Der Export konnte nicht gestartet werden.', 'Impossible de lancer l’export.'],
            'BULKUI.error.update' => ['Impossibile applicare le modifiche.', 'Could not apply the changes.', 'Die Änderungen konnten nicht angewendet werden.', 'Impossible d’appliquer les modifications.'],
            'BULKUI.error.audit' => ['Impossibile eseguire la verifica della qualità.', 'Could not run the quality audit.', 'Die Qualitätsprüfung konnte nicht ausgeführt werden.', 'Impossible d’exécuter l’audit de qualité.'],
            'BULKUI.error.duplicates' => ['Impossibile caricare i gruppi di duplicati.', 'Could not load the duplicate groups.', 'Die Duplikatgruppen konnten nicht geladen werden.', 'Impossible de charger les groupes de doublons.'],
            'BULKUI.error.merge' => ['Impossibile unire i record.', 'Could not merge the records.', 'Die Datensätze konnten nicht zusammengeführt werden.', 'Impossible de fusionner les enregistrements.'],
            'BULKUI.error.rules' => ['Impossibile leggere o salvare le regole.', 'Could not read or save the rules.', 'Die Regeln konnten nicht gelesen oder gespeichert werden.', 'Impossible de lire ou d’enregistrer les règles.'],
            'BULKUI.error.reviews' => ['Impossibile caricare le righe da revisionare.', 'Could not load the rows to review.', 'Die zu prüfenden Zeilen konnten nicht geladen werden.', 'Impossible de charger les lignes à réviser.'],
            'BULKUI.error.review' => ['Impossibile registrare la decisione.', 'Could not save the decision.', 'Die Entscheidung konnte nicht gespeichert werden.', 'Impossible d’enregistrer la décision.'],
        ];
    }
}
