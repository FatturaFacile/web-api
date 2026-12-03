<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the platform scalability features (Mod 264): the background task center (drawer, progress, downloads, notifications), the server side
 * data tables (search, pagination, sorting, export) and the plan limits panel.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (CSV, JSON, NDJSON, XML) stay untranslated. Placeholders are written {name}. The texts of the API (errors, task titles) come from the
 * lang/scalability.php files of the API.
 */
final class PlatformScalabilityFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(self::navigation(), self::center(), self::status(), self::table(), self::limits());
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
            'NAV.PLATFORM_DATA_EXPLORER' => ['Esplora i dati', 'Data explorer', 'Datenexplorer', 'Explorateur de données'],
            'PAGE_TITLE.PLATFORM_DATA_EXPLORER' => ['Esplora i dati', 'Data explorer', 'Datenexplorer', 'Explorateur de données'],
            'PLATFORM_SCALE.TYPE.export' => ['Esportazione', 'Export', 'Export', 'Export'],
            'PLATFORM_SCALE.TYPE.import.contacts' => ['Importazione contatti', 'Contacts import', 'Kontaktimport', 'Import de contacts'],
            'PLATFORM_SCALE.TYPE.import.products' => ['Importazione prodotti', 'Products import', 'Produktimport', 'Import de produits'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function center(): array
    {
        return [
            'PLATFORM_SCALE.CENTER.TITLE' => ['Attività in background', 'Background tasks', 'Hintergrundaufgaben', 'Tâches en arrière-plan'],
            'PLATFORM_SCALE.CENTER.OPEN' => ['Apri le attività in background', 'Open background tasks', 'Hintergrundaufgaben öffnen', 'Ouvrir les tâches en arrière-plan'],
            'PLATFORM_SCALE.CENTER.EMPTY' => ['Nessuna attività in background.', 'No background tasks.', 'Keine Hintergrundaufgaben.', 'Aucune tâche en arrière-plan.'],
            'PLATFORM_SCALE.CENTER.ACTIVE' => ['{count} in corso', '{count} running', '{count} laufend', '{count} en cours'],
            'PLATFORM_SCALE.CENTER.PARALLEL' => ['Al massimo {limit} attività pesanti in parallelo per la tua organizzazione.', 'At most {limit} heavy tasks run at once for your organization.', 'Höchstens {limit} schwere Aufgaben laufen gleichzeitig für Ihre Organisation.', 'Au plus {limit} tâches lourdes s\'exécutent en parallèle pour votre organisation.'],
            'PLATFORM_SCALE.CENTER.LOAD_MORE' => ['Mostra altre', 'Show more', 'Mehr anzeigen', 'Afficher plus'],
            'PLATFORM_SCALE.CENTER.LOAD_ERROR' => ['Impossibile caricare le attività.', 'The tasks could not be loaded.', 'Die Aufgaben konnten nicht geladen werden.', 'Impossible de charger les tâches.'],
            'PLATFORM_SCALE.CENTER.ROWS' => ['{processed} di {total} righe', '{processed} of {total} rows', '{processed} von {total} Zeilen', '{processed} sur {total} lignes'],
            'PLATFORM_SCALE.CENTER.ROWS_UNKNOWN' => ['{processed} righe elaborate', '{processed} rows processed', '{processed} Zeilen verarbeitet', '{processed} lignes traitées'],
            'PLATFORM_SCALE.CENTER.REJECTED' => ['{count} righe scartate', '{count} rows rejected', '{count} Zeilen abgelehnt', '{count} lignes rejetées'],
            'PLATFORM_SCALE.CENTER.IMPORTED' => ['{imported} righe importate', '{imported} rows imported', '{imported} Zeilen importiert', '{imported} lignes importées'],
            'PLATFORM_SCALE.CENTER.EXPORTED' => ['{rows} righe esportate', '{rows} rows exported', '{rows} Zeilen exportiert', '{rows} lignes exportées'],
            'PLATFORM_SCALE.CENTER.EXPIRES' => ['Disponibile fino al {date}', 'Available until {date}', 'Verfügbar bis {date}', 'Disponible jusqu\'au {date}'],
            'PLATFORM_SCALE.ACTION.DOWNLOAD' => ['Scarica il file', 'Download the file', 'Datei herunterladen', 'Télécharger le fichier'],
            'PLATFORM_SCALE.ACTION.ERRORS' => ['Scarica il rapporto errori', 'Download the error report', 'Fehlerbericht herunterladen', 'Télécharger le rapport d\'erreurs'],
            'PLATFORM_SCALE.ACTION.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'PLATFORM_SCALE.ACTION.REFRESH' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'PLATFORM_SCALE.NOTIFY.STARTED' => ['Operazione avviata in background: puoi continuare a lavorare.', 'The operation runs in the background: you can keep working.', 'Der Vorgang läuft im Hintergrund: Sie können weiterarbeiten.', 'L\'opération s\'exécute en arrière-plan : vous pouvez continuer à travailler.'],
            'PLATFORM_SCALE.NOTIFY.COMPLETED' => ['{title}: completata', '{title}: completed', '{title}: abgeschlossen', '{title} : terminée'],
            'PLATFORM_SCALE.NOTIFY.FAILED' => ['{title}: non riuscita', '{title}: failed', '{title}: fehlgeschlagen', '{title} : échec'],
            'PLATFORM_SCALE.NOTIFY.CANCELLED' => ['{title}: annullata', '{title}: cancelled', '{title}: abgebrochen', '{title} : annulée'],
            'PLATFORM_SCALE.NOTIFY.DOWNLOAD_READY' => ['Il file è pronto da scaricare.', 'The file is ready to download.', 'Die Datei steht zum Download bereit.', 'Le fichier est prêt à être téléchargé.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function status(): array
    {
        return [
            'PLATFORM_SCALE.STATUS.pending' => ['In coda', 'Queued', 'In Warteschlange', 'En file d\'attente'],
            'PLATFORM_SCALE.STATUS.processing' => ['In elaborazione', 'Processing', 'In Bearbeitung', 'En cours de traitement'],
            'PLATFORM_SCALE.STATUS.completed' => ['Completata', 'Completed', 'Abgeschlossen', 'Terminée'],
            'PLATFORM_SCALE.STATUS.failed' => ['Non riuscita', 'Failed', 'Fehlgeschlagen', 'Échec'],
            'PLATFORM_SCALE.STATUS.cancelled' => ['Annullata', 'Cancelled', 'Abgebrochen', 'Annulée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function table(): array
    {
        return [
            'PLATFORM_SCALE.TABLE.TITLE' => ['Esplora i dati', 'Data explorer', 'Datenexplorer', 'Explorateur de données'],
            'PLATFORM_SCALE.TABLE.RESOURCE' => ['Dati', 'Data', 'Daten', 'Données'],
            'PLATFORM_SCALE.TABLE.SEARCH' => ['Cerca…', 'Search…', 'Suchen…', 'Rechercher…'],
            'PLATFORM_SCALE.TABLE.TOTAL' => ['{total} elementi', '{total} items', '{total} Einträge', '{total} éléments'],
            'PLATFORM_SCALE.TABLE.LOAD_ERROR' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'PLATFORM_SCALE.TABLE.EMPTY' => ['Nessun risultato.', 'No results.', 'Keine Ergebnisse.', 'Aucun résultat.'],
            'PLATFORM_SCALE.TABLE.EXPORT' => ['Esporta in background', 'Export in the background', 'Im Hintergrund exportieren', 'Exporter en arrière-plan'],
            'PLATFORM_SCALE.TABLE.DOWNLOAD_NOW' => ['Scarica ora', 'Download now', 'Jetzt herunterladen', 'Télécharger maintenant'],
            'PLATFORM_SCALE.TABLE.DOWNLOADING' => ['Download in corso…', 'Downloading…', 'Download läuft…', 'Téléchargement en cours…'],
            'PLATFORM_SCALE.TABLE.DOWNLOAD_ERROR' => ['Il download non è riuscito. Per grandi volumi usa l\'esportazione in background.', 'The download failed. For large volumes use the background export.', 'Der Download ist fehlgeschlagen. Für große Mengen den Hintergrundexport verwenden.', 'Le téléchargement a échoué. Pour de grands volumes, utilisez l\'export en arrière-plan.'],
            'PLATFORM_SCALE.TABLE.IMPORT' => ['Importa CSV', 'Import CSV', 'CSV importieren', 'Importer un CSV'],
            'PLATFORM_SCALE.TABLE.IMPORT_ERROR' => ['Il file non è stato accettato.', 'The file was not accepted.', 'Die Datei wurde nicht akzeptiert.', 'Le fichier n\'a pas été accepté.'],
            'PLATFORM_SCALE.TABLE.FORMAT' => ['Formato', 'Format', 'Format', 'Format'],
            'PLATFORM_SCALE.TABLE.COLUMN.id' => ['ID', 'ID', 'ID', 'ID'],
            'PLATFORM_SCALE.TABLE.COLUMN.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'PLATFORM_SCALE.TABLE.COLUMN.company_name' => ['Ragione sociale', 'Company name', 'Firma', 'Raison sociale'],
            'PLATFORM_SCALE.TABLE.COLUMN.first_name' => ['Nome', 'First name', 'Vorname', 'Prénom'],
            'PLATFORM_SCALE.TABLE.COLUMN.last_name' => ['Cognome', 'Last name', 'Nachname', 'Nom'],
            'PLATFORM_SCALE.TABLE.COLUMN.email' => ['E-mail', 'Email', 'E-Mail', 'E-mail'],
            'PLATFORM_SCALE.TABLE.COLUMN.phone' => ['Telefono', 'Phone', 'Telefon', 'Téléphone'],
            'PLATFORM_SCALE.TABLE.COLUMN.vat_number' => ['P.IVA', 'VAT number', 'MWST-Nummer', 'N° de TVA'],
            'PLATFORM_SCALE.TABLE.COLUMN.fiscal_code' => ['Codice fiscale', 'Tax code', 'Steuernummer', 'Code fiscal'],
            'PLATFORM_SCALE.TABLE.COLUMN.country' => ['Paese', 'Country', 'Land', 'Pays'],
            'PLATFORM_SCALE.TABLE.COLUMN.created_at' => ['Creato il', 'Created at', 'Erstellt am', 'Créé le'],
            'PLATFORM_SCALE.TABLE.COLUMN.sku' => ['SKU', 'SKU', 'SKU', 'SKU'],
            'PLATFORM_SCALE.TABLE.COLUMN.barcode' => ['Codice a barre', 'Barcode', 'Barcode', 'Code-barres'],
            'PLATFORM_SCALE.TABLE.COLUMN.name' => ['Nome', 'Name', 'Name', 'Nom'],
            'PLATFORM_SCALE.TABLE.COLUMN.unit_measure' => ['Unità', 'Unit', 'Einheit', 'Unité'],
            'PLATFORM_SCALE.TABLE.COLUMN.cost_price' => ['Costo', 'Cost', 'Kosten', 'Coût'],
            'PLATFORM_SCALE.TABLE.COLUMN.sale_price' => ['Prezzo', 'Price', 'Preis', 'Prix'],
            'PLATFORM_SCALE.TABLE.COLUMN.tax_rate' => ['IVA %', 'VAT %', 'MWST %', 'TVA %'],
            'PLATFORM_SCALE.TABLE.COLUMN.is_active' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'PLATFORM_SCALE.TABLE.COLUMN.invoice_number' => ['Numero', 'Number', 'Nummer', 'Numéro'],
            'PLATFORM_SCALE.TABLE.COLUMN.date' => ['Data', 'Date', 'Datum', 'Date'],
            'PLATFORM_SCALE.TABLE.COLUMN.due_date' => ['Scadenza', 'Due date', 'Fälligkeit', 'Échéance'],
            'PLATFORM_SCALE.TABLE.COLUMN.contact_id' => ['Cliente', 'Customer', 'Kunde', 'Client'],
            'PLATFORM_SCALE.TABLE.COLUMN.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'PLATFORM_SCALE.TABLE.COLUMN.payment_status' => ['Pagamento', 'Payment', 'Zahlung', 'Paiement'],
            'PLATFORM_SCALE.TABLE.COLUMN.currency' => ['Valuta', 'Currency', 'Währung', 'Devise'],
            'PLATFORM_SCALE.TABLE.COLUMN.total_net' => ['Imponibile', 'Net total', 'Nettobetrag', 'Total net'],
            'PLATFORM_SCALE.TABLE.COLUMN.total_tax' => ['Imposta', 'Tax', 'Steuer', 'Taxe'],
            'PLATFORM_SCALE.TABLE.COLUMN.total_gross' => ['Totale', 'Total', 'Gesamt', 'Total'],
            'PLATFORM_SCALE.TABLE.SOURCE.contacts' => ['Contatti', 'Contacts', 'Kontakte', 'Contacts'],
            'PLATFORM_SCALE.TABLE.SOURCE.products' => ['Prodotti', 'Products', 'Produkte', 'Produits'],
            'PLATFORM_SCALE.TABLE.SOURCE.invoices' => ['Fatture', 'Invoices', 'Rechnungen', 'Factures'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function limits(): array
    {
        return [
            'PLATFORM_SCALE.LIMITS.TITLE' => ['Limiti del piano', 'Plan limits', 'Planlimits', 'Limites du forfait'],
            'PLATFORM_SCALE.LIMITS.API_RATE' => ['Richieste API al minuto', 'API requests per minute', 'API-Anfragen pro Minute', 'Requêtes API par minute'],
            'PLATFORM_SCALE.LIMITS.CONCURRENT' => ['Attività pesanti in parallelo', 'Concurrent heavy tasks', 'Parallele schwere Aufgaben', 'Tâches lourdes en parallèle'],
            'PLATFORM_SCALE.LIMITS.BATCH_ROWS' => ['Righe massime per importazione', 'Maximum rows per import', 'Maximale Zeilen pro Import', 'Lignes maximales par import'],
            'PLATFORM_SCALE.LIMITS.EXPORT_ROWS' => ['Righe massime per esportazione', 'Maximum rows per export', 'Maximale Zeilen pro Export', 'Lignes maximales par export'],
            'PLATFORM_SCALE.LIMITS.RUNNING' => ['In esecuzione', 'Running', 'Laufend', 'En cours'],
            'PLATFORM_SCALE.LIMITS.QUEUED' => ['In coda', 'Queued', 'In Warteschlange', 'En attente'],
        ];
    }
}
