<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the universal bank statement import engine (Mod 210): navigation and page titles, the four step import wizard (source, reader
 * settings and column mapper, rules with the live regex tester, preview and confirmation), the management page (profiles, rules, history) and the
 * forms, tables, hints, tags and confirmations they use.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and technical acronyms (SDI, IBAN, MT940, MT942, BAI2, OFX, QIF, CSV, XLSX, QR-Reference, SCOR, GL) stay untranslated.
 * Placeholders are written {name}; counts use the ICU plural form. The enumeration labels (BANK_IMPORT.V.*), the descriptions of the system
 * presets (BANK_IMPORT.PRESET.*), the names of the system rules (BANK_IMPORT.RULE.*), the API messages (BANK_IMPORT.MSG.*), the refusal and line
 * error codes (BANK_IMPORT.ERR.*) and the preview warnings (BANK_IMPORT.WARN.*) are defined by the backend catalog and are not repeated here.
 */
final class BankStatementImportUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::steps(),
            self::buttons(),
            self::columns(),
            self::confirmations(),
            self::empty(),
            self::fields(),
            self::hints(),
            self::placeholders(),
            self::tabs(),
            self::tags(),
            self::titles(),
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
            'NAV.BANK_IMPORT' => ['Importazione estratti conto', 'Bank statement import', 'Kontoauszug-Import', 'Import des relevés bancaires'],
            'NAV.BANK_IMPORT_PROFILES' => ['Profili e regole di importazione', 'Import profiles and rules', 'Import-Profile und -Regeln', 'Profils et règles d’import'],
            'PAGE_TITLE.BANK_IMPORT' => ['Importazione estratti conto bancari', 'Bank statement import', 'Import von Kontoauszügen', 'Import des relevés bancaires'],
            'PAGE_TITLE.BANK_IMPORT_PROFILES' => ['Profili, regole e storico delle importazioni', 'Import profiles, rules and history', 'Import-Profile, Regeln und Verlauf', 'Profils, règles et historique des imports'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function steps(): array
    {
        return [
            'BANK_IMPORT.STEP.SOURCE' => ['Origine', 'Source', 'Quelle', 'Source'],
            'BANK_IMPORT.STEP.MAPPER' => ['Impostazioni di lettura e colonne', 'Reader settings & column mapper', 'Leseeinstellungen und Spalten', 'Paramètres de lecture et colonnes'],
            'BANK_IMPORT.STEP.RULES' => ['Regole', 'Rules', 'Regeln', 'Règles'],
            'BANK_IMPORT.STEP.PREVIEW' => ['Anteprima e conferma', 'Preview & confirm', 'Vorschau und Bestätigung', 'Aperçu et confirmation'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function buttons(): array
    {
        return [
            'BANK_IMPORT.BTN.APPLY' => ['Applica', 'Apply', 'Anwenden', 'Appliquer'],
            'BANK_IMPORT.BTN.AUTO_MAP' => ['Mappa automaticamente', 'Auto-map', 'Automatisch zuordnen', 'Mapper automatiquement'],
            'BANK_IMPORT.BTN.BACK' => ['Indietro', 'Back', 'Zurück', 'Retour'],
            'BANK_IMPORT.BTN.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'BANK_IMPORT.BTN.CLEAR_OVERRIDES' => ['Annulla le modifiche manuali ({count})', 'Discard manual changes ({count})', 'Manuelle Änderungen verwerfen ({count})', 'Annuler les modifications manuelles ({count})'],
            'BANK_IMPORT.BTN.CLONE' => ['Clona', 'Clone', 'Klonen', 'Cloner'],
            'BANK_IMPORT.BTN.CLONE_PROFILE' => ['Clona il profilo', 'Clone profile', 'Profil klonen', 'Cloner le profil'],
            'BANK_IMPORT.BTN.CONFIRM_IMPORT' => ['Conferma e invia alla riconciliazione (Mod 012)', 'Confirm & send to reconciliation (Mod 012)', 'Bestätigen und an die Abstimmung senden (Mod 012)', 'Confirmer et envoyer au rapprochement (Mod 012)'],
            'BANK_IMPORT.BTN.CREATE_RULE_FROM_LINE' => ['Crea una regola da questa riga', 'Create rule from this line', 'Regel aus dieser Zeile erstellen', 'Créer une règle à partir de cette ligne'],
            'BANK_IMPORT.BTN.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'BANK_IMPORT.BTN.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'BANK_IMPORT.BTN.EXPORT' => ['Esporta', 'Export', 'Exportieren', 'Exporter'],
            'BANK_IMPORT.BTN.GO_RECONCILIATION' => ['Vai alla riconciliazione bancaria', 'Go to bank reconciliation', 'Zur Bankabstimmung', 'Aller au rapprochement bancaire'],
            'BANK_IMPORT.BTN.IMPORT_ANYWAY' => ['Importa comunque', 'Import anyway', 'Trotzdem importieren', 'Importer quand même'],
            'BANK_IMPORT.BTN.IMPORT_PROFILE' => ['Importa profilo da file', 'Import profile from file', 'Profil aus Datei importieren', 'Importer un profil depuis un fichier'],
            'BANK_IMPORT.BTN.MANAGE' => ['Profili, regole e storico', 'Profiles, rules and history', 'Profile, Regeln und Verlauf', 'Profils, règles et historique'],
            'BANK_IMPORT.BTN.MOVE_DOWN' => ['Sposta in basso', 'Move down', 'Nach unten', 'Descendre'],
            'BANK_IMPORT.BTN.MOVE_UP' => ['Sposta in alto', 'Move up', 'Nach oben', 'Monter'],
            'BANK_IMPORT.BTN.NEW_IMPORT' => ['Nuova importazione', 'New import', 'Neuer Import', 'Nouvel import'],
            'BANK_IMPORT.BTN.NEW_PROFILE' => ['Nuovo profilo', 'New profile', 'Neues Profil', 'Nouveau profil'],
            'BANK_IMPORT.BTN.NEW_RULE' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'BANK_IMPORT.BTN.NEXT' => ['Avanti', 'Next', 'Weiter', 'Suivant'],
            'BANK_IMPORT.BTN.NO_HEADER' => ['Nessuna intestazione', 'No header row', 'Keine Kopfzeile', 'Pas d’en-tête'],
            'BANK_IMPORT.BTN.OPEN_RECONCILIATION_LINE' => ['Apri nella riconciliazione', 'Open in reconciliation', 'In der Abstimmung öffnen', 'Ouvrir dans le rapprochement'],
            'BANK_IMPORT.BTN.REFRESH_PREVIEW' => ['Aggiorna l’anteprima', 'Refresh preview', 'Vorschau aktualisieren', 'Actualiser l’aperçu'],
            'BANK_IMPORT.BTN.REMOVE_FILE' => ['Rimuovi il file', 'Remove file', 'Datei entfernen', 'Retirer le fichier'],
            'BANK_IMPORT.BTN.REREAD' => ['Rileggi il file', 'Read the file again', 'Datei erneut lesen', 'Relire le fichier'],
            'BANK_IMPORT.BTN.RESET_OVERRIDE' => ['Ripristina il valore calcolato', 'Restore calculated value', 'Berechneten Wert wiederherstellen', 'Rétablir la valeur calculée'],
            'BANK_IMPORT.BTN.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'BANK_IMPORT.BTN.SAVE_AS_PROFILE' => ['Salva come profilo', 'Save as profile', 'Als Profil speichern', 'Enregistrer comme profil'],
            'BANK_IMPORT.BTN.UPDATE_PROFILE' => ['Aggiorna il profilo', 'Update profile', 'Profil aktualisieren', 'Mettre à jour le profil'],
            'BANK_IMPORT.BTN.USE_AS_HEADER' => ['Usa questa riga come intestazione', 'Use this row as header', 'Diese Zeile als Kopfzeile verwenden', 'Utiliser cette ligne comme en-tête'],
            'BANK_IMPORT.BTN.VIEW' => ['Visualizza', 'View', 'Anzeigen', 'Afficher'],
            'BANK_IMPORT.BTN.VIEW_BATCH' => ['Vedi il dettaglio del lotto', 'View batch details', 'Stapeldetails anzeigen', 'Voir le détail du lot'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function columns(): array
    {
        return [
            'BANK_IMPORT.COL.ACTION' => ['Azione', 'Action', 'Aktion', 'Action'],
            'BANK_IMPORT.COL.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'BANK_IMPORT.COL.ACTIVE' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'BANK_IMPORT.COL.AMOUNT' => ['Importo', 'Amount', 'Betrag', 'Montant'],
            'BANK_IMPORT.COL.BALANCE' => ['Quadratura saldo', 'Balance check', 'Saldoprüfung', 'Contrôle du solde'],
            'BANK_IMPORT.COL.BOOKING_DATE' => ['Data contabile', 'Booking date', 'Buchungsdatum', 'Date comptable'],
            'BANK_IMPORT.COL.CALCULATED_BALANCE' => ['Saldo finale calcolato', 'Calculated closing balance', 'Berechneter Schlusssaldo', 'Solde final calculé'],
            'BANK_IMPORT.COL.CLOSING_BALANCE' => ['Saldo finale', 'Closing balance', 'Schlusssaldo', 'Solde final'],
            'BANK_IMPORT.COL.CODE' => ['Codice', 'Code', 'Code', 'Code'],
            'BANK_IMPORT.COL.COUNTERPARTY' => ['Controparte', 'Counterparty', 'Gegenpartei', 'Contrepartie'],
            'BANK_IMPORT.COL.CURRENCY' => ['Divisa', 'Currency', 'Währung', 'Devise'],
            'BANK_IMPORT.COL.DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'BANK_IMPORT.COL.DUPLICATES' => ['Duplicati', 'Duplicates', 'Duplikate', 'Doublons'],
            'BANK_IMPORT.COL.ERRORS' => ['Errori', 'Errors', 'Fehler', 'Erreurs'],
            'BANK_IMPORT.COL.EXTRACTED' => ['Riferimenti estratti', 'Extracted references', 'Extrahierte Referenzen', 'Références extraites'],
            'BANK_IMPORT.COL.FEE' => ['Commissioni', 'Fee', 'Gebühr', 'Frais'],
            'BANK_IMPORT.COL.FIELD' => ['Campo', 'Field', 'Feld', 'Champ'],
            'BANK_IMPORT.COL.FILE' => ['File', 'File', 'Datei', 'Fichier'],
            'BANK_IMPORT.COL.FORMAT' => ['Formato', 'Format', 'Format', 'Format'],
            'BANK_IMPORT.COL.GL' => ['Conto contabile', 'GL account', 'Sachkonto', 'Compte comptable'],
            'BANK_IMPORT.COL.IMPORTED' => ['Importate', 'Imported', 'Importiert', 'Importées'],
            'BANK_IMPORT.COL.IMPORTED_AT' => ['Importato il', 'Imported on', 'Importiert am', 'Importé le'],
            'BANK_IMPORT.COL.LEARNED' => ['Apprendimento', 'Learned', 'Gelernt', 'Apprentissage'],
            'BANK_IMPORT.COL.LINE' => ['N. riga', 'Line no.', 'Zeilennr.', 'N° de ligne'],
            'BANK_IMPORT.COL.NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'BANK_IMPORT.COL.OPENING_BALANCE' => ['Saldo iniziale', 'Opening balance', 'Anfangssaldo', 'Solde initial'],
            'BANK_IMPORT.COL.ORDER' => ['Ordine', 'Order', 'Reihenfolge', 'Ordre'],
            'BANK_IMPORT.COL.PATTERN' => ['Espressione', 'Pattern', 'Muster', 'Expression'],
            'BANK_IMPORT.COL.PERIOD' => ['Periodo', 'Period', 'Zeitraum', 'Période'],
            'BANK_IMPORT.COL.POSTING_ERROR' => ['Errore di registrazione', 'Posting error', 'Buchungsfehler', 'Erreur de comptabilisation'],
            'BANK_IMPORT.COL.POSTING_MODE' => ['Registrazione', 'Posting mode', 'Buchungsmodus', 'Mode de comptabilisation'],
            'BANK_IMPORT.COL.PRIORITY' => ['Priorità', 'Priority', 'Priorität', 'Priorité'],
            'BANK_IMPORT.COL.PROVIDER' => ['Tipo di fornitore', 'Provider type', 'Anbietertyp', 'Type de prestataire'],
            'BANK_IMPORT.COL.RECON_STATUS' => ['Stato riconciliazione', 'Reconciliation status', 'Abstimmungsstatus', 'Statut de rapprochement'],
            'BANK_IMPORT.COL.ROW' => ['Riga', 'Row', 'Zeile', 'Ligne'],
            'BANK_IMPORT.COL.RULE' => ['Regola applicata', 'Matched rule', 'Angewandte Regel', 'Règle appliquée'],
            'BANK_IMPORT.COL.RULES_COUNT' => ['Regole', 'Rules', 'Regeln', 'Règles'],
            'BANK_IMPORT.COL.STATEMENT_NUMBER' => ['N. estratto conto', 'Statement no.', 'Auszugsnummer', 'N° de relevé'],
            'BANK_IMPORT.COL.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'BANK_IMPORT.COL.TOTAL_LINES' => ['Righe totali', 'Total lines', 'Zeilen insgesamt', 'Lignes au total'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function confirmations(): array
    {
        return [
            'BANK_IMPORT.CONFIRM.ACCOUNT_MISMATCH' => [
                'Il file non corrisponde al conto bancario selezionato (IBAN nel file: {iban}, divisa nel file: {currency}). Importandolo, i movimenti finirebbero nel conto sbagliato. Vuoi importarlo comunque?',
                'The file does not match the selected bank account (IBAN in the file: {iban}, currency in the file: {currency}). Importing it would put the transactions into the wrong account. Do you want to import it anyway?',
                'Die Datei passt nicht zum gewählten Bankkonto (IBAN in der Datei: {iban}, Währung in der Datei: {currency}). Beim Import würden die Bewegungen auf dem falschen Konto landen. Möchten Sie trotzdem importieren?',
                'Le fichier ne correspond pas au compte bancaire sélectionné (IBAN dans le fichier : {iban}, devise dans le fichier : {currency}). L’import placerait les mouvements sur le mauvais compte. Voulez-vous quand même l’importer ?',
            ],
            'BANK_IMPORT.CONFIRM.ALLOW_DISCREPANCY' => [
                'Consento l’importazione nonostante la differenza di saldo ({discrepancy})',
                'Allow the import despite the balance discrepancy ({discrepancy})',
                'Import trotz der Saldodifferenz ({discrepancy}) erlauben',
                'Autoriser l’import malgré l’écart de solde ({discrepancy})',
            ],
            'BANK_IMPORT.CONFIRM.DELETE_PROFILE' => ['Eliminare questo profilo e le sue regole?', 'Delete this profile and its rules?', 'Dieses Profil und seine Regeln löschen?', 'Supprimer ce profil et ses règles ?'],
            'BANK_IMPORT.CONFIRM.DELETE_RULE' => ['Eliminare questa regola?', 'Delete this rule?', 'Diese Regel löschen?', 'Supprimer cette règle ?'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function empty(): array
    {
        return [
            'BANK_IMPORT.EMPTY.BATCHES' => ['Nessuna importazione trovata con questi filtri.', 'No imports found with these filters.', 'Mit diesen Filtern wurden keine Importe gefunden.', 'Aucun import trouvé avec ces filtres.'],
            'BANK_IMPORT.EMPTY.LINES' => ['Nessuna riga in questa vista.', 'No lines in this view.', 'Keine Zeilen in dieser Ansicht.', 'Aucune ligne dans cette vue.'],
            'BANK_IMPORT.EMPTY.PREVIEW' => ['Nessuna anteprima disponibile. Torna indietro e controlla il file e le impostazioni.', 'No preview available. Go back and check the file and the settings.', 'Keine Vorschau verfügbar. Gehen Sie zurück und prüfen Sie Datei und Einstellungen.', 'Aucun aperçu disponible. Revenez en arrière et vérifiez le fichier et les paramètres.'],
            'BANK_IMPORT.EMPTY.PROFILES' => ['Nessun profilo trovato.', 'No profiles found.', 'Keine Profile gefunden.', 'Aucun profil trouvé.'],
            'BANK_IMPORT.EMPTY.RULES' => ['Nessuna regola per questo profilo. Crea la prima regola.', 'No rules for this profile. Create the first rule.', 'Keine Regeln für dieses Profil. Erstellen Sie die erste Regel.', 'Aucune règle pour ce profil. Créez la première règle.'],
            'BANK_IMPORT.EMPTY.SAMPLE' => ['Il file non è ancora stato letto. Usa “Rileggi il file” per vedere le prime righe.', 'The file has not been read yet. Use “Read the file again” to see the first rows.', 'Die Datei wurde noch nicht gelesen. Mit «Datei erneut lesen» sehen Sie die ersten Zeilen.', 'Le fichier n’a pas encore été lu. Utilisez « Relire le fichier » pour voir les premières lignes.'],
            'BANK_IMPORT.EMPTY.TESTER_NO_MATCHES' => ['Nessuna riga corrisponde a questa regola.', 'No line matches this rule.', 'Keine Zeile passt zu dieser Regel.', 'Aucune ligne ne correspond à cette règle.'],
            'BANK_IMPORT.EMPTY.TESTER_NO_SAMPLES' => ['Non ci sono righe su cui provare la regola. Leggi prima un file nell’anteprima oppure inserisci dei testi di esempio.', 'There are no lines to try the rule on. Read a file in the preview first or enter some sample texts.', 'Es gibt keine Zeilen zum Testen der Regel. Lesen Sie zuerst eine Datei in der Vorschau ein oder geben Sie Beispieltexte ein.', 'Il n’y a aucune ligne sur laquelle tester la règle. Lisez d’abord un fichier dans l’aperçu ou saisissez des textes d’exemple.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function fields(): array
    {
        return [
            'BANK_IMPORT.F.ACTION_TYPE' => ['Azione', 'Action', 'Aktion', 'Action'],
            'BANK_IMPORT.F.ACTIVE' => ['Attiva', 'Active', 'Aktiv', 'Actif'],
            'BANK_IMPORT.F.AMOUNT_MODE' => ['Modalità degli importi', 'Amount mode', 'Betragsmodus', 'Mode des montants'],
            'BANK_IMPORT.F.BALANCE_TOLERANCE' => ['Tolleranza sul saldo', 'Balance tolerance', 'Saldotoleranz', 'Tolérance sur le solde'],
            'BANK_IMPORT.F.BANK_ACCOUNT' => ['Conto bancario', 'Bank account', 'Bankkonto', 'Compte bancaire'],
            'BANK_IMPORT.F.BANK_EXPENSE' => ['Registra come spesa bancaria', 'Book as bank expense', 'Als Bankspesen buchen', 'Comptabiliser comme frais bancaires'],
            'BANK_IMPORT.F.CLOSING_BALANCE_CELL' => ['Cella del saldo finale', 'Closing balance cell', 'Zelle des Schlusssaldos', 'Cellule du solde final'],
            'BANK_IMPORT.F.COLUMN_FIELD' => ['Campo per la colonna {column}', 'Field for column {column}', 'Feld für Spalte {column}', 'Champ pour la colonne {column}'],
            'BANK_IMPORT.F.CURRENCY' => ['Divisa', 'Currency', 'Währung', 'Devise'],
            'BANK_IMPORT.F.DATE_FORMAT' => ['Formato della data', 'Date format', 'Datumsformat', 'Format de date'],
            'BANK_IMPORT.F.DELIMITER' => ['Separatore di campo', 'Field delimiter', 'Feldtrenner', 'Séparateur de champs'],
            'BANK_IMPORT.F.DESCRIPTION' => ['Descrizione', 'Description', 'Beschreibung', 'Description'],
            'BANK_IMPORT.F.DIRECTION' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'BANK_IMPORT.F.ENCLOSURE' => ['Carattere di delimitazione del testo', 'Text enclosure character', 'Texterkennungszeichen', 'Caractère d’encadrement du texte'],
            'BANK_IMPORT.F.ENCODING' => ['Codifica dei caratteri', 'Character encoding', 'Zeichencodierung', 'Encodage des caractères'],
            'BANK_IMPORT.F.ESCAPE' => ['Carattere di escape', 'Escape character', 'Escape-Zeichen', 'Caractère d’échappement'],
            'BANK_IMPORT.F.EXTRACTION_GROUP' => ['Gruppo da estrarre', 'Group to extract', 'Zu extrahierende Gruppe', 'Groupe à extraire'],
            'BANK_IMPORT.F.FEE_MODE' => ['Commissioni nell’importo', 'Fees in the amount', 'Gebühren im Betrag', 'Frais dans le montant'],
            'BANK_IMPORT.F.FILE_FORMAT' => ['Formato del file', 'File format', 'Dateiformat', 'Format du fichier'],
            'BANK_IMPORT.F.HEADER_ROW_INDEX' => ['Riga di intestazione', 'Header row', 'Kopfzeile', 'Ligne d’en-tête'],
            'BANK_IMPORT.F.INVERT_SIGN' => ['Inverti il segno degli importi', 'Invert the sign of the amounts', 'Vorzeichen der Beträge umkehren', 'Inverser le signe des montants'],
            'BANK_IMPORT.F.MATCH_FIELD' => ['Campo da analizzare', 'Field to match', 'Zu prüfendes Feld', 'Champ à analyser'],
            'BANK_IMPORT.F.MAX_AMOUNT' => ['Importo massimo', 'Maximum amount', 'Höchstbetrag', 'Montant maximum'],
            'BANK_IMPORT.F.MIN_AMOUNT' => ['Importo minimo', 'Minimum amount', 'Mindestbetrag', 'Montant minimum'],
            'BANK_IMPORT.F.NUMBER_FORMAT' => ['Formato dei numeri', 'Number format', 'Zahlenformat', 'Format des nombres'],
            'BANK_IMPORT.F.NUMBER_FORMAT_CUSTOM' => ['Personalizzato', 'Custom', 'Benutzerdefiniert', 'Personnalisé'],
            'BANK_IMPORT.F.ONLY_MATCHES' => ['Mostra solo le righe che corrispondono', 'Show only matching lines', 'Nur passende Zeilen anzeigen', 'Afficher uniquement les lignes correspondantes'],
            'BANK_IMPORT.F.OPENING_BALANCE_CELL' => ['Cella del saldo iniziale', 'Opening balance cell', 'Zelle des Anfangssaldos', 'Cellule du solde initial'],
            'BANK_IMPORT.F.PATTERN' => ['Espressione regolare', 'Regular expression', 'Regulärer Ausdruck', 'Expression régulière'],
            'BANK_IMPORT.F.POSTING_MODE' => ['Modalità di registrazione', 'Posting mode', 'Buchungsmodus', 'Mode de comptabilisation'],
            'BANK_IMPORT.F.PROFILE' => ['Profilo di importazione', 'Import profile', 'Import-Profil', 'Profil d’import'],
            'BANK_IMPORT.F.PROFILE_AUTO' => ['Rilevamento automatico / personalizzato', 'Auto-detect / custom', 'Automatische Erkennung / benutzerdefiniert', 'Détection automatique / personnalisé'],
            'BANK_IMPORT.F.PROFILE_CODE' => ['Codice del profilo', 'Profile code', 'Profilcode', 'Code du profil'],
            'BANK_IMPORT.F.PROFILE_GROUP_OWN' => ['I tuoi profili', 'Your profiles', 'Ihre Profile', 'Vos profils'],
            'BANK_IMPORT.F.PROFILE_GROUP_PRESETS' => ['Preset di sistema', 'System presets', 'Systemvorlagen', 'Modèles système'],
            'BANK_IMPORT.F.PROFILE_NAME' => ['Nome del profilo', 'Profile name', 'Profilname', 'Nom du profil'],
            'BANK_IMPORT.F.PROVIDER_TYPE' => ['Tipo di fornitore', 'Provider type', 'Anbietertyp', 'Type de prestataire'],
            'BANK_IMPORT.F.REMEMBER_RULE' => ['Ricorda la scelta per questa banca', 'Remember this rule for this bank', 'Auswahl für diese Bank merken', 'Mémoriser ce choix pour cette banque'],
            'BANK_IMPORT.F.RULE_NAME' => ['Nome della regola', 'Rule name', 'Name der Regel', 'Nom de la règle'],
            'BANK_IMPORT.F.RULES_WITHOUT_PROFILE' => ['Regole senza profilo', 'Rules without a profile', 'Regeln ohne Profil', 'Règles sans profil'],
            'BANK_IMPORT.F.SEARCH' => ['Cerca', 'Search', 'Suchen', 'Rechercher'],
            'BANK_IMPORT.F.SHEET_INDEX' => ['Foglio (0 = primo)', 'Sheet (0 = first)', 'Tabellenblatt (0 = erstes)', 'Feuille (0 = première)'],
            'BANK_IMPORT.F.SIGN_VALUES_CREDIT' => ['Valori della colonna segno per gli accrediti', 'Sign column values for credits', 'Werte der Vorzeichenspalte für Gutschriften', 'Valeurs de la colonne signe pour les crédits'],
            'BANK_IMPORT.F.SIGN_VALUES_DEBIT' => ['Valori della colonna segno per gli addebiti', 'Sign column values for debits', 'Werte der Vorzeichenspalte für Belastungen', 'Valeurs de la colonne signe pour les débits'],
            'BANK_IMPORT.F.SKIP_FOOTER_ROWS' => ['Righe finali da ignorare', 'Footer rows to skip', 'Zu überspringende Fusszeilen', 'Lignes de pied de page à ignorer'],
            'BANK_IMPORT.F.SKIP_ROW_PATTERN' => ['Ignora le righe che corrispondono a', 'Skip rows matching', 'Zeilen überspringen, die passen zu', 'Ignorer les lignes correspondant à'],
            'BANK_IMPORT.F.STOP_ON_MATCH' => ['Interrompi alla prima corrispondenza', 'Stop on match', 'Bei Treffer anhalten', 'Arrêter à la première correspondance'],
            'BANK_IMPORT.F.TARGET_GL' => ['Conto contabile di destinazione', 'Target GL account', 'Ziel-Sachkonto', 'Compte comptable de destination'],
            'BANK_IMPORT.F.TEST_SAMPLES' => ['Righe di esempio per il test', 'Sample lines for the test', 'Beispielzeilen für den Test', 'Lignes d’exemple pour le test'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function hints(): array
    {
        return [
            'BANK_IMPORT.HINT.ACCOUNT_MISMATCH' => [
                'L’IBAN nel file ({iban}) non corrisponde al conto bancario selezionato.',
                'The IBAN in the file ({iban}) does not match the selected bank account.',
                'Die IBAN in der Datei ({iban}) stimmt nicht mit dem gewählten Bankkonto überein.',
                'L’IBAN du fichier ({iban}) ne correspond pas au compte bancaire sélectionné.',
            ],
            'BANK_IMPORT.HINT.ACCOUNT_REQUIRED' => ['Scegli il conto bancario su cui importare l’estratto conto.', 'Choose the bank account to import the statement into.', 'Wählen Sie das Bankkonto, auf das der Kontoauszug importiert wird.', 'Choisissez le compte bancaire sur lequel importer le relevé.'],
            'BANK_IMPORT.HINT.BALANCE_CELL' => ['Cella del foglio che contiene il saldo, ad esempio B3 (facoltativa).', 'Sheet cell that holds the balance, for example B3 (optional).', 'Zelle des Blatts mit dem Saldo, zum Beispiel B3 (optional).', 'Cellule de la feuille contenant le solde, par exemple B3 (facultative).'],
            'BANK_IMPORT.HINT.BALANCE_MISMATCH' => [
                'Saldo iniziale {opening} + movimenti = {calculated}, ma il saldo finale del file è {closing} (differenza {discrepancy}).',
                'Opening balance {opening} + movements = {calculated}, but the closing balance in the file is {closing} (difference {discrepancy}).',
                'Anfangssaldo {opening} + Bewegungen = {calculated}, aber der Schlusssaldo in der Datei beträgt {closing} (Differenz {discrepancy}).',
                'Solde initial {opening} + mouvements = {calculated}, mais le solde final du fichier est {closing} (écart {discrepancy}).',
            ],
            'BANK_IMPORT.HINT.BALANCE_NOT_VERIFIABLE' => ['Il file non contiene i saldi: la quadratura non può essere verificata.', 'The file does not contain the balances: the balance check cannot be performed.', 'Die Datei enthält keine Salden: Die Saldoprüfung ist nicht möglich.', 'Le fichier ne contient pas les soldes : le contrôle du solde est impossible.'],
            'BANK_IMPORT.HINT.BALANCE_VERIFIED' => [
                'Saldo iniziale {opening} + movimenti = saldo finale {closing}.',
                'Opening balance {opening} + movements = closing balance {closing}.',
                'Anfangssaldo {opening} + Bewegungen = Schlusssaldo {closing}.',
                'Solde initial {opening} + mouvements = solde final {closing}.',
            ],
            'BANK_IMPORT.HINT.BALANCE_VERIFIED_BADGE' => ['Saldo iniziale + movimenti = saldo finale', 'Opening + movements = closing', 'Anfangssaldo + Bewegungen = Schlusssaldo', 'Solde initial + mouvements = solde final'],
            'BANK_IMPORT.HINT.BANK_EXPENSE' => ['Le commissioni bancarie vengono registrate come spese bancarie, senza scegliere un conto.', 'Bank fees are booked as bank expenses without choosing an account.', 'Bankgebühren werden als Bankspesen gebucht, ohne ein Konto zu wählen.', 'Les frais bancaires sont comptabilisés comme frais bancaires, sans choisir de compte.'],
            'BANK_IMPORT.HINT.CURRENCY_DEFAULT' => ['Divisa dei movimenti se il file non ha una colonna divisa (ad esempio CHF).', 'Currency of the transactions when the file has no currency column (for example CHF).', 'Währung der Bewegungen, wenn die Datei keine Währungsspalte hat (zum Beispiel CHF).', 'Devise des mouvements si le fichier n’a pas de colonne devise (par exemple CHF).'],
            'BANK_IMPORT.HINT.CURRENCY_MISMATCH' => ['La divisa del file ({currency}) non corrisponde a quella del conto bancario selezionato.', 'The currency of the file ({currency}) does not match the one of the selected bank account.', 'Die Währung der Datei ({currency}) stimmt nicht mit der des gewählten Bankkontos überein.', 'La devise du fichier ({currency}) ne correspond pas à celle du compte bancaire sélectionné.'],
            'BANK_IMPORT.HINT.DETECTED' => ['Rilevato: {value}', 'Detected: {value}', 'Erkannt: {value}', 'Détecté : {value}'],
            'BANK_IMPORT.HINT.EXTRACTION_GROUP' => ['Numero o nome del gruppo di cattura da estrarre; se vuoto si usa tutta la corrispondenza.', 'Number or name of the capture group to extract; empty uses the whole match.', 'Nummer oder Name der zu extrahierenden Erfassungsgruppe; leer verwendet den gesamten Treffer.', 'Numéro ou nom du groupe de capture à extraire ; vide = toute la correspondance.'],
            'BANK_IMPORT.HINT.FILE_EMPTY' => ['Il file è vuoto.', 'The file is empty.', 'Die Datei ist leer.', 'Le fichier est vide.'],
            'BANK_IMPORT.HINT.FILE_EXTENSION' => [
                'Formato di file non supportato. Estensioni ammesse: .mt940, .sta, .940, .swi, .mt942, .bai, .bai2, .ofx, .qfx, .qif, .csv, .tsv, .txt, .xlsx, .xls, .ods.',
                'Unsupported file format. Allowed extensions: .mt940, .sta, .940, .swi, .mt942, .bai, .bai2, .ofx, .qfx, .qif, .csv, .tsv, .txt, .xlsx, .xls, .ods.',
                'Nicht unterstütztes Dateiformat. Zulässige Endungen: .mt940, .sta, .940, .swi, .mt942, .bai, .bai2, .ofx, .qfx, .qif, .csv, .tsv, .txt, .xlsx, .xls, .ods.',
                'Format de fichier non pris en charge. Extensions autorisées : .mt940, .sta, .940, .swi, .mt942, .bai, .bai2, .ofx, .qfx, .qif, .csv, .tsv, .txt, .xlsx, .xls, .ods.',
            ],
            'BANK_IMPORT.HINT.FILE_SIZE' => ['Il file supera la dimensione massima di {size} MB.', 'The file exceeds the maximum size of {size} MB.', 'Die Datei überschreitet die maximale Grösse von {size} MB.', 'Le fichier dépasse la taille maximale de {size} Mo.'],
            'BANK_IMPORT.HINT.FILE_SIZE_KB' => ['{size} KB', '{size} KB', '{size} KB', '{size} Ko'],
            'BANK_IMPORT.HINT.HEADER_ROW' => ['Indice della riga di intestazione: 0 = prima riga, -1 = nessuna intestazione.', 'Index of the header row: 0 = first row, -1 = no header.', 'Index der Kopfzeile: 0 = erste Zeile, -1 = keine Kopfzeile.', 'Indice de la ligne d’en-tête : 0 = première ligne, -1 = pas d’en-tête.'],
            'BANK_IMPORT.HINT.IMPORTABLE' => [
                '{count, plural, =0 {Nessuna riga da importare} one {# riga da importare} other {# righe da importare}}',
                '{count, plural, =0 {No lines to import} one {# line to import} other {# lines to import}}',
                '{count, plural, =0 {Keine Zeilen zu importieren} one {# Zeile zu importieren} other {# Zeilen zu importieren}}',
                '{count, plural, =0 {Aucune ligne à importer} one {# ligne à importer} other {# lignes à importer}}',
            ],
            'BANK_IMPORT.HINT.MAPPER_NOT_NEEDED' => [
                'Questo formato ha una struttura fissa: non servono impostazioni di lettura né la mappatura delle colonne. Prosegui con il passo successivo.',
                'This format has a fixed layout: no reader settings or column mapping are needed. Continue with the next step.',
                'Dieses Format hat einen festen Aufbau: Leseeinstellungen und Spaltenzuordnung sind nicht nötig. Fahren Sie mit dem nächsten Schritt fort.',
                'Ce format a une structure fixe : aucun paramètre de lecture ni mappage des colonnes n’est nécessaire. Passez à l’étape suivante.',
            ],
            'BANK_IMPORT.HINT.MAPPING_MISSING' => ['Completa la mappatura: mancano dei campi obbligatori', 'Complete the mapping: required fields are missing', 'Zuordnung vervollständigen: Pflichtfelder fehlen', 'Complétez le mappage : des champs obligatoires manquent'],
            'BANK_IMPORT.HINT.MAPPING_TEXT' => [
                'Per ogni campo indica il titolo della colonna (anche più titoli alternativi separati da |) oppure l’indice della colonna (0 = prima colonna).',
                'For each field enter the column title (several alternative titles can be separated by |) or the column index (0 = first column).',
                'Geben Sie für jedes Feld den Spaltentitel (mehrere alternative Titel durch | getrennt) oder den Spaltenindex (0 = erste Spalte) an.',
                'Pour chaque champ, indiquez le titre de la colonne (plusieurs titres alternatifs séparés par |) ou l’indice de la colonne (0 = première colonne).',
            ],
            'BANK_IMPORT.HINT.PATTERN' => [
                'Espressione regolare PCRE senza delimitatori; non distingue maiuscole e minuscole e supporta Unicode.',
                'PCRE regular expression without delimiters; it is case-insensitive and Unicode-aware.',
                'PCRE-Ausdruck ohne Begrenzer; unabhängig von Gross- und Kleinschreibung und mit Unicode-Unterstützung.',
                'Expression régulière PCRE sans délimiteurs ; insensible à la casse et compatible Unicode.',
            ],
            'BANK_IMPORT.HINT.PRESET_READONLY' => ['I preset di sistema sono in sola lettura: clonali per modificarli.', 'System presets are read only: clone them to change them.', 'Systemvorlagen sind schreibgeschützt: Klonen Sie sie, um sie zu ändern.', 'Les modèles système sont en lecture seule : clonez-les pour les modifier.'],
            'BANK_IMPORT.HINT.PRESET_RULES_READONLY' => ['Le regole di un preset di sistema sono in sola lettura. Clona il profilo per personalizzarle.', 'The rules of a system preset are read only. Clone the profile to customise them.', 'Die Regeln einer Systemvorlage sind schreibgeschützt. Klonen Sie das Profil, um sie anzupassen.', 'Les règles d’un modèle système sont en lecture seule. Clonez le profil pour les personnaliser.'],
            'BANK_IMPORT.HINT.PREVIEW_STALE' => ['Hai modificato regole, impostazioni o righe: aggiorna l’anteprima per vedere l’effetto.', 'Rules, settings or lines have changed: refresh the preview to see the effect.', 'Regeln, Einstellungen oder Zeilen wurden geändert: Aktualisieren Sie die Vorschau, um die Wirkung zu sehen.', 'Des règles, des paramètres ou des lignes ont changé : actualisez l’aperçu pour voir l’effet.'],
            'BANK_IMPORT.HINT.PROFILE_AUTO' => ['Senza profilo il formato e le colonne vengono rilevati automaticamente.', 'Without a profile the format and the columns are detected automatically.', 'Ohne Profil werden Format und Spalten automatisch erkannt.', 'Sans profil, le format et les colonnes sont détectés automatiquement.'],
            'BANK_IMPORT.HINT.REMEMBER_RULE' => ['Alle prossime importazioni di questa banca la scelta verrà applicata in automatico alle righe simili.', 'In the next imports of this bank the choice is applied automatically to similar lines.', 'Bei den nächsten Importen dieser Bank wird die Auswahl automatisch auf ähnliche Zeilen angewendet.', 'Lors des prochains imports de cette banque, le choix sera appliqué automatiquement aux lignes similaires.'],
            'BANK_IMPORT.HINT.RULE_SYSTEM_READONLY' => ['Questa è una regola di sistema, in sola lettura. Clona il profilo per ottenere una copia modificabile.', 'This is a system rule and it is read only. Clone the profile to get an editable copy.', 'Dies ist eine Systemregel und schreibgeschützt. Klonen Sie das Profil, um eine bearbeitbare Kopie zu erhalten.', 'Il s’agit d’une règle système, en lecture seule. Clonez le profil pour obtenir une copie modifiable.'],
            'BANK_IMPORT.HINT.SAMPLE_ROWS' => ['Prime {shown} righe su {total}', 'First {shown} of {total} rows', 'Die ersten {shown} von {total} Zeilen', 'Les {shown} premières lignes sur {total}'],
            'BANK_IMPORT.HINT.SIGN_VALUES' => ['Valori separati da virgola, ad esempio CR, C per gli accrediti e DR, D per gli addebiti.', 'Comma-separated values, for example CR, C for credits and DR, D for debits.', 'Durch Kommas getrennte Werte, zum Beispiel CR, C für Gutschriften und DR, D für Belastungen.', 'Valeurs séparées par des virgules, par exemple CR, C pour les crédits et DR, D pour les débits.'],
            'BANK_IMPORT.HINT.TEST_SAMPLES' => ['Scrivi un testo per riga: la regola viene provata su queste righe (massimo 500).', 'Write one text per line: the rule is tried on these lines (maximum 500).', 'Schreiben Sie pro Zeile einen Text: Die Regel wird an diesen Zeilen getestet (maximal 500).', 'Saisissez un texte par ligne : la règle est testée sur ces lignes (500 au maximum).'],
            'BANK_IMPORT.HINT.TESTER_SAMPLES' => [
                '{count, plural, =0 {Nessuna riga di esempio disponibile} one {Test su # riga dell’anteprima} other {Test su # righe dell’anteprima}}',
                '{count, plural, =0 {No sample lines available} one {Testing on # line of the preview} other {Testing on # lines of the preview}}',
                '{count, plural, =0 {Keine Beispielzeilen verfügbar} one {Test an # Zeile der Vorschau} other {Test an # Zeilen der Vorschau}}',
                '{count, plural, =0 {Aucune ligne d’exemple disponible} one {Test sur # ligne de l’aperçu} other {Test sur # lignes de l’aperçu}}',
            ],
            'BANK_IMPORT.HINT.TESTER_SUMMARY' => ['{matched} corrispondenze su {total} righe', '{matched} of {total} lines match', '{matched} von {total} Zeilen passen', '{matched} lignes sur {total} correspondent'],
            'BANK_IMPORT.HINT.TESTER_TYPE_PATTERN' => ['Scrivi un’espressione per vedere subito su quali righe corrisponde.', 'Type a pattern to see at once which lines it matches.', 'Geben Sie einen Ausdruck ein, um sofort zu sehen, auf welche Zeilen er passt.', 'Saisissez une expression pour voir immédiatement les lignes qui correspondent.'],
            'BANK_IMPORT.HINT.UNKNOWN_ERROR' => ['Operazione non riuscita. Riprova.', 'The operation failed. Please try again.', 'Der Vorgang ist fehlgeschlagen. Bitte versuchen Sie es erneut.', 'L’opération a échoué. Veuillez réessayer.'],
            'BANK_IMPORT.HINT.UPLOAD' => ['Trascina qui il file dell’estratto conto o clicca per sceglierlo', 'Drag the statement file here or click to choose it', 'Ziehen Sie die Kontoauszugsdatei hierher oder klicken Sie, um sie auszuwählen', 'Glissez le fichier du relevé ici ou cliquez pour le choisir'],
            'BANK_IMPORT.HINT.UPLOAD_LIMITS' => ['Massimo {size} MB. Formati: MT940, MT942, BAI2, OFX, QIF, CSV, XLSX.', 'Maximum {size} MB. Formats: MT940, MT942, BAI2, OFX, QIF, CSV, XLSX.', 'Höchstens {size} MB. Formate: MT940, MT942, BAI2, OFX, QIF, CSV, XLSX.', 'Maximum {size} Mo. Formats : MT940, MT942, BAI2, OFX, QIF, CSV, XLSX.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function placeholders(): array
    {
        return [
            'BANK_IMPORT.PLACEHOLDER.ANY_ACCOUNT' => ['Qualsiasi conto', 'Any account', 'Beliebiges Konto', 'Tout compte'],
            'BANK_IMPORT.PLACEHOLDER.BANK_ACCOUNT' => ['Seleziona il conto bancario', 'Select the bank account', 'Bankkonto auswählen', 'Sélectionner le compte bancaire'],
            'BANK_IMPORT.PLACEHOLDER.COLUMN_FIELD' => ['Non mappata', 'Not mapped', 'Nicht zugeordnet', 'Non mappée'],
            'BANK_IMPORT.PLACEHOLDER.GL_ACCOUNT' => ['Cerca un conto contabile', 'Search a GL account', 'Sachkonto suchen', 'Rechercher un compte comptable'],
            'BANK_IMPORT.PLACEHOLDER.SEARCH' => ['Nome o codice del profilo', 'Profile name or code', 'Profilname oder -code', 'Nom ou code du profil'],
            'BANK_IMPORT.PLACEHOLDER.TEST_SAMPLES' => ['Pagamento fattura INV-2028-001'."\n".'Commissioni di tenuta conto', 'Payment of invoice INV-2028-001'."\n".'Account maintenance fees', 'Zahlung Rechnung INV-2028-001'."\n".'Kontoführungsgebühren', 'Paiement facture INV-2028-001'."\n".'Frais de tenue de compte'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tabs(): array
    {
        return [
            'BANK_IMPORT.TAB.ALL' => ['Tutte', 'All', 'Alle', 'Toutes'],
            'BANK_IMPORT.TAB.DIRECT_GL' => ['In contabilità', 'Direct GL', 'Direkt ins Hauptbuch', 'Directes en comptabilité'],
            'BANK_IMPORT.TAB.DUPLICATES' => ['Duplicati', 'Duplicates', 'Duplikate', 'Doublons'],
            'BANK_IMPORT.TAB.ERRORS' => ['Errori', 'Errors', 'Fehler', 'Erreurs'],
            'BANK_IMPORT.TAB.HISTORY' => ['Storico', 'History', 'Verlauf', 'Historique'],
            'BANK_IMPORT.TAB.MATCHED_REFS' => ['Riferimenti trovati', 'Matched references', 'Gefundene Referenzen', 'Références trouvées'],
            'BANK_IMPORT.TAB.PROFILES' => ['Profili', 'Profiles', 'Profile', 'Profils'],
            'BANK_IMPORT.TAB.READY' => ['Pronte', 'Ready', 'Bereit', 'Prêtes'],
            'BANK_IMPORT.TAB.RULES' => ['Regole', 'Rules', 'Regeln', 'Règles'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function tags(): array
    {
        return [
            'BANK_IMPORT.TAG.ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'BANK_IMPORT.TAG.CUSTOMER_CODE' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'BANK_IMPORT.TAG.DUPLICATE' => ['Duplicato', 'Duplicate', 'Duplikat', 'Doublon'],
            'BANK_IMPORT.TAG.INACTIVE' => ['Non attivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'BANK_IMPORT.TAG.INVOICE_REF' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'BANK_IMPORT.TAG.LEARNED' => ['Appresa', 'Learned', 'Gelernt', 'Apprise'],
            'BANK_IMPORT.TAG.OVERRIDDEN' => ['Modificata a mano', 'Changed manually', 'Manuell geändert', 'Modifiée manuellement'],
            'BANK_IMPORT.TAG.QR_SCOR_REF' => ['QR-Reference / SCOR', 'QR-Reference / SCOR', 'QR-Reference / SCOR', 'QR-Reference / SCOR'],
            'BANK_IMPORT.TAG.SYSTEM' => ['Sistema', 'System', 'System', 'Système'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function titles(): array
    {
        return [
            'BANK_IMPORT.TITLE.BATCH_DETAILS' => ['Dettaglio dell’importazione', 'Import details', 'Importdetails', 'Détail de l’import'],
            'BANK_IMPORT.TITLE.CLONE_PROFILE' => ['Clona il profilo', 'Clone profile', 'Profil klonen', 'Cloner le profil'],
            'BANK_IMPORT.TITLE.COLUMN_MAPPINGS' => ['Mappatura delle colonne', 'Column mappings', 'Spaltenzuordnung', 'Mappage des colonnes'],
            'BANK_IMPORT.TITLE.CONFIRM_MISMATCH' => ['Il file non corrisponde al conto', 'The file does not match the account', 'Die Datei passt nicht zum Konto', 'Le fichier ne correspond pas au compte'],
            'BANK_IMPORT.TITLE.IMPORT_DONE' => ['Importazione completata', 'Import completed', 'Import abgeschlossen', 'Import terminé'],
            'BANK_IMPORT.TITLE.MAPPER_NOT_NEEDED' => ['Nessuna impostazione di lettura necessaria', 'No reader settings needed', 'Keine Leseeinstellungen nötig', 'Aucun paramètre de lecture nécessaire'],
            'BANK_IMPORT.TITLE.OVERRIDE_LINE' => ['Modifica la riga {line}', 'Change line {line}', 'Zeile {line} ändern', 'Modifier la ligne {line}'],
            'BANK_IMPORT.TITLE.PROFILE_EDIT' => ['Modifica profilo', 'Edit profile', 'Profil bearbeiten', 'Modifier le profil'],
            'BANK_IMPORT.TITLE.PROFILE_IDENTITY' => ['Dati del profilo', 'Profile details', 'Profildaten', 'Données du profil'],
            'BANK_IMPORT.TITLE.PROFILE_NEW' => ['Nuovo profilo', 'New profile', 'Neues Profil', 'Nouveau profil'],
            'BANK_IMPORT.TITLE.PROFILE_VIEW' => ['Preset di sistema', 'System preset', 'Systemvorlage', 'Modèle système'],
            'BANK_IMPORT.TITLE.READER_SETTINGS' => ['Impostazioni di lettura', 'Reader settings', 'Leseeinstellungen', 'Paramètres de lecture'],
            'BANK_IMPORT.TITLE.RULE_CONDITIONS' => ['Condizioni', 'Conditions', 'Bedingungen', 'Conditions'],
            'BANK_IMPORT.TITLE.RULE_EDIT' => ['Modifica regola', 'Edit rule', 'Regel bearbeiten', 'Modifier la règle'],
            'BANK_IMPORT.TITLE.RULE_NEW' => ['Nuova regola', 'New rule', 'Neue Regel', 'Nouvelle règle'],
            'BANK_IMPORT.TITLE.RULE_SYSTEM' => ['Regola di sistema', 'System rule', 'Systemregel', 'Règle système'],
            'BANK_IMPORT.TITLE.RULES' => ['Regole di riconoscimento', 'Recognition rules', 'Erkennungsregeln', 'Règles de reconnaissance'],
            'BANK_IMPORT.TITLE.SAMPLE' => ['Anteprima del file', 'File sample', 'Dateivorschau', 'Aperçu du fichier'],
            'BANK_IMPORT.TITLE.SAVE_PROFILE' => ['Salva come profilo', 'Save as profile', 'Als Profil speichern', 'Enregistrer comme profil'],
            'BANK_IMPORT.TITLE.TESTER' => ['Prova in tempo reale', 'Live tester', 'Live-Test', 'Test en direct'],
            'BANK_IMPORT.TITLE.UPLOAD' => ['File dell’estratto conto', 'Statement file', 'Kontoauszugsdatei', 'Fichier du relevé'],
        ];
    }
}
