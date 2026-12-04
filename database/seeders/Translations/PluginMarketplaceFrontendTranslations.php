<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * Texts of the plugin framework and marketplace (Mod 106 / Issue #256): navigation, catalog, detail drawer, permission review modal, dynamic configuration
 * form, health monitor with the execution audit, UI slot outlet, API messages (PLUGINS.MSG.*), domain errors (PLUGINS.ERR.*), validation texts
 * (PLUGINS.VAL.*) and field names (PLUGINS.FIELD.*). Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the
 * French text fr-CH. Technical names (SemVer, SHA-256, Ed25519, HTTPS, RBAC, OpenAPI) and the permission scope identifiers stay untranslated. Placeholders are
 * written {name}.
 */
final class PluginMarketplaceFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::catalog(),
            self::detail(),
            self::review(),
            self::configuration(),
            self::health(),
            self::installed(),
            self::enumerations(),
            self::messages(),
            self::errors(),
            self::validation(),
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
            default => throw new InvalidArgumentException('Unsupported locale '.$locale),
        };

        return array_map(static fn (array $texts): string => $texts[$index], self::definitions());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function navigation(): array
    {
        return [
            'NAV.PLUGINS' => ['Plugin ed estensioni', 'Plugins & extensions', 'Plugins & Erweiterungen', 'Plugins et extensions'],
            'NAV.PLUGINS_CATALOG' => ['Marketplace', 'Marketplace', 'Marktplatz', 'Marketplace'],
            'NAV.PLUGINS_INSTALLED' => ['Plugin installati', 'Installed plugins', 'Installierte Plugins', 'Plugins installés'],
            'PAGE_TITLE.PLUGINS_CATALOG' => ['Marketplace dei plugin', 'Plugin marketplace', 'Plugin-Marktplatz', 'Marketplace des plugins'],
            'PAGE_TITLE.PLUGINS_INSTALLED' => ['Plugin installati', 'Installed plugins', 'Installierte Plugins', 'Plugins installés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function catalog(): array
    {
        return [
            'PLUGINS.CAT.subtitle' => ['Estendi il gestionale con plugin firmati e isolati in un ambiente protetto.', 'Extend the ERP with signed plugins that run isolated in a protected sandbox.', 'Erweitern Sie das ERP mit signierten Plugins, die isoliert in einer geschützten Sandbox laufen.', 'Étendez l\'ERP avec des plugins signés exécutés de façon isolée dans un bac à sable protégé.'],
            'PLUGINS.CAT.search_placeholder' => ['Cerca per nome, autore o descrizione', 'Search by name, author or description', 'Nach Name, Autor oder Beschreibung suchen', 'Rechercher par nom, auteur ou description'],
            'PLUGINS.CAT.tab_all' => ['Tutte', 'All', 'Alle', 'Toutes'],
            'PLUGINS.CAT.filter_verified' => ['Solo verificati', 'Verified only', 'Nur verifizierte', 'Vérifiés uniquement'],
            'PLUGINS.CAT.filter_installed' => ['Stato installazione', 'Installation status', 'Installationsstatus', 'État d\'installation'],
            'PLUGINS.CAT.installed_any' => ['Tutti', 'Any', 'Alle', 'Tous'],
            'PLUGINS.CAT.installed_yes' => ['Installati', 'Installed', 'Installiert', 'Installés'],
            'PLUGINS.CAT.installed_no' => ['Non installati', 'Not installed', 'Nicht installiert', 'Non installés'],
            'PLUGINS.CAT.verified' => ['Verificato', 'Verified', 'Verifiziert', 'Vérifié'],
            'PLUGINS.CAT.community' => ['Community', 'Community', 'Community', 'Communauté'],
            'PLUGINS.CAT.installed' => ['Installato', 'Installed', 'Installiert', 'Installé'],
            'PLUGINS.CAT.update_available' => ['Aggiornamento disponibile', 'Update available', 'Update verfügbar', 'Mise à jour disponible'],
            'PLUGINS.CAT.version' => ['Versione {version}', 'Version {version}', 'Version {version}', 'Version {version}'],
            'PLUGINS.CAT.by_author' => ['di {author}', 'by {author}', 'von {author}', 'par {author}'],
            'PLUGINS.CAT.details' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'PLUGINS.CAT.install' => ['Installa', 'Install', 'Installieren', 'Installer'],
            'PLUGINS.CAT.upgrade' => ['Aggiorna', 'Upgrade', 'Aktualisieren', 'Mettre à jour'],
            'PLUGINS.CAT.empty' => ['Nessun plugin corrisponde ai filtri.', 'No plugin matches the filters.', 'Kein Plugin entspricht den Filtern.', 'Aucun plugin ne correspond aux filtres.'],
            'PLUGINS.CAT.load_error' => ['Impossibile caricare il catalogo.', 'The catalog could not be loaded.', 'Der Katalog konnte nicht geladen werden.', 'Le catalogue n\'a pas pu être chargé.'],
            'PLUGINS.CAT.retry' => ['Riprova', 'Retry', 'Erneut versuchen', 'Réessayer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function detail(): array
    {
        return [
            'PLUGINS.DETAIL.readme' => ['Descrizione', 'README', 'Beschreibung', 'Description'],
            'PLUGINS.DETAIL.no_readme' => ['Nessuna descrizione disponibile.', 'No README available.', 'Keine Beschreibung verfügbar.', 'Aucune description disponible.'],
            'PLUGINS.DETAIL.author' => ['Autore', 'Author', 'Autor', 'Auteur'],
            'PLUGINS.DETAIL.license' => ['Licenza', 'License', 'Lizenz', 'Licence'],
            'PLUGINS.DETAIL.core_range' => ['Versioni compatibili', 'Compatible core versions', 'Kompatible Kernversionen', 'Versions du noyau compatibles'],
            'PLUGINS.DETAIL.core_range_value' => ['da {min} a {max}', 'from {min} to {max}', 'von {min} bis {max}', 'de {min} à {max}'],
            'PLUGINS.DETAIL.checksum' => ['Impronta SHA-256', 'SHA-256 checksum', 'SHA-256-Prüfsumme', 'Empreinte SHA-256'],
            'PLUGINS.DETAIL.signing_key' => ['Chiave di firma Ed25519', 'Ed25519 signing key', 'Ed25519-Signaturschlüssel', 'Clé de signature Ed25519'],
            'PLUGINS.DETAIL.permissions' => ['Permessi richiesti', 'Requested permissions', 'Angeforderte Berechtigungen', 'Autorisations demandées'],
            'PLUGINS.DETAIL.domains' => ['Domini HTTPS raggiungibili', 'Allowed outbound HTTPS domains', 'Erlaubte ausgehende HTTPS-Domains', 'Domaines HTTPS sortants autorisés'],
            'PLUGINS.DETAIL.none' => ['Nessuno', 'None', 'Keine', 'Aucun'],
            'PLUGINS.DETAIL.extension_points' => ['Punti di estensione', 'Extension points', 'Erweiterungspunkte', 'Points d\'extension'],
            'PLUGINS.DETAIL.hooks' => ['Eventi ascoltati', 'Event hooks', 'Ereignis-Hooks', 'Événements écoutés'],
            'PLUGINS.DETAIL.ui_slots' => ['Aree dell\'interfaccia', 'UI slots', 'UI-Bereiche', 'Zones de l\'interface'],
            'PLUGINS.DETAIL.locales' => ['Lingue incluse', 'Included languages', 'Enthaltene Sprachen', 'Langues incluses'],
            'PLUGINS.DETAIL.migrations' => ['Crea proprie tabelle dati', 'Creates its own data tables', 'Legt eigene Datentabellen an', 'Crée ses propres tables de données'],
            'PLUGINS.DETAIL.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function review(): array
    {
        return [
            'PLUGINS.REVIEW.title_install' => ['Verifica sicurezza e permessi: {name}', 'Security and permission review: {name}', 'Sicherheits- und Berechtigungsprüfung: {name}', 'Contrôle de sécurité et des autorisations : {name}'],
            'PLUGINS.REVIEW.title_upgrade' => ['Aggiornamento a {version}: {name}', 'Upgrade to {version}: {name}', 'Update auf {version}: {name}', 'Mise à jour vers {version} : {name}'],
            'PLUGINS.REVIEW.intro' => ['Il plugin potrà usare solo i permessi e i domini elencati. Verifica che siano coerenti con ciò che deve fare.', 'The plugin can only use the permissions and domains listed here. Check that they match what it is supposed to do.', 'Das Plugin darf nur die hier aufgeführten Berechtigungen und Domains verwenden. Prüfen Sie, ob sie zu seiner Aufgabe passen.', 'Le plugin ne pourra utiliser que les autorisations et domaines listés. Vérifiez qu\'ils correspondent à sa fonction.'],
            'PLUGINS.REVIEW.scopes' => ['Permessi (RBAC)', 'Permissions (RBAC)', 'Berechtigungen (RBAC)', 'Autorisations (RBAC)'],
            'PLUGINS.REVIEW.domains' => ['Domini HTTPS di uscita consentiti', 'Allowed outbound HTTPS domains', 'Erlaubte ausgehende HTTPS-Domains', 'Domaines HTTPS sortants autorisés'],
            'PLUGINS.REVIEW.no_domains' => ['Il plugin non può effettuare chiamate verso Internet.', 'The plugin cannot make any call to the Internet.', 'Das Plugin kann keine Verbindungen ins Internet aufbauen.', 'Le plugin ne peut effectuer aucun appel vers Internet.'],
            'PLUGINS.REVIEW.risk' => ['Rischio {risk}', '{risk} risk', 'Risiko: {risk}', 'Risque {risk}'],
            'PLUGINS.REVIEW.unverified' => ['Plugin della community non verificato: firmato dall\'autore ma non controllato dal marketplace.', 'Unverified community plugin: signed by its author but not reviewed by the marketplace.', 'Nicht verifiziertes Community-Plugin: vom Autor signiert, aber nicht vom Marktplatz geprüft.', 'Plugin communautaire non vérifié : signé par son auteur mais non contrôlé par le marketplace.'],
            'PLUGINS.REVIEW.breaking' => ['Nuova versione principale: può contenere modifiche non compatibili.', 'New major version: it may contain breaking changes.', 'Neue Hauptversion: sie kann inkompatible Änderungen enthalten.', 'Nouvelle version majeure : elle peut contenir des changements incompatibles.'],
            'PLUGINS.REVIEW.accept_breaking' => ['Accetto le modifiche non compatibili', 'I accept the breaking changes', 'Ich akzeptiere die inkompatiblen Änderungen', 'J\'accepte les changements incompatibles'],
            'PLUGINS.REVIEW.consent' => ['Ho verificato permessi e domini e autorizzo il plugin a usarli per questa azienda.', 'I have reviewed the permissions and domains and authorize the plugin to use them for this company.', 'Ich habe Berechtigungen und Domains geprüft und erlaube dem Plugin deren Nutzung für dieses Unternehmen.', 'J\'ai vérifié les autorisations et les domaines et j\'autorise le plugin à les utiliser pour cette entreprise.'],
            'PLUGINS.REVIEW.confirm_install' => ['Conferma e installa', 'Confirm and install', 'Bestätigen und installieren', 'Confirmer et installer'],
            'PLUGINS.REVIEW.confirm_upgrade' => ['Conferma e aggiorna', 'Confirm and upgrade', 'Bestätigen und aktualisieren', 'Confirmer et mettre à jour'],
            'PLUGINS.REVIEW.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'PLUGINS.REVIEW.settings_title' => ['Configurazione iniziale', 'Initial configuration', 'Erstkonfiguration', 'Configuration initiale'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function configuration(): array
    {
        return [
            'PLUGINS.CONFIG.title' => ['Configurazione', 'Configuration', 'Konfiguration', 'Configuration'],
            'PLUGINS.CONFIG.save' => ['Salva configurazione', 'Save configuration', 'Konfiguration speichern', 'Enregistrer la configuration'],
            'PLUGINS.CONFIG.no_settings' => ['Questo plugin non ha impostazioni.', 'This plugin has no settings.', 'Dieses Plugin hat keine Einstellungen.', 'Ce plugin n\'a aucun paramètre.'],
            'PLUGINS.CONFIG.secret_kept' => ['Lascia i puntini per mantenere il valore salvato.', 'Leave the dots to keep the stored value.', 'Die Punkte stehen lassen, um den gespeicherten Wert zu behalten.', 'Laissez les points pour conserver la valeur enregistrée.'],
            'PLUGINS.CONFIG.err_required' => ['Campo obbligatorio.', 'This field is required.', 'Pflichtfeld.', 'Champ obligatoire.'],
            'PLUGINS.CONFIG.err_type' => ['Valore non valido.', 'Invalid value.', 'Ungültiger Wert.', 'Valeur non valide.'],
            'PLUGINS.CONFIG.err_enum' => ['Scegli uno dei valori consentiti.', 'Choose one of the allowed values.', 'Wählen Sie einen der erlaubten Werte.', 'Choisissez l\'une des valeurs autorisées.'],
            'PLUGINS.CONFIG.err_min_length' => ['Almeno {limit} caratteri.', 'At least {limit} characters.', 'Mindestens {limit} Zeichen.', 'Au moins {limit} caractères.'],
            'PLUGINS.CONFIG.err_max_length' => ['Al massimo {limit} caratteri.', 'At most {limit} characters.', 'Höchstens {limit} Zeichen.', 'Au plus {limit} caractères.'],
            'PLUGINS.CONFIG.err_pattern' => ['Formato non valido.', 'Invalid format.', 'Ungültiges Format.', 'Format non valide.'],
            'PLUGINS.CONFIG.err_email' => ['Indirizzo e-mail non valido.', 'Invalid e-mail address.', 'Ungültige E-Mail-Adresse.', 'Adresse e-mail non valide.'],
            'PLUGINS.CONFIG.err_uri' => ['Inserisci un indirizzo HTTPS valido.', 'Enter a valid HTTPS address.', 'Geben Sie eine gültige HTTPS-Adresse ein.', 'Saisissez une adresse HTTPS valide.'],
            'PLUGINS.CONFIG.err_minimum' => ['Valore minimo {limit}.', 'Minimum value {limit}.', 'Mindestwert {limit}.', 'Valeur minimale {limit}.'],
            'PLUGINS.CONFIG.err_maximum' => ['Valore massimo {limit}.', 'Maximum value {limit}.', 'Höchstwert {limit}.', 'Valeur maximale {limit}.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function health(): array
    {
        return [
            'PLUGINS.HEALTH.title' => ['Stato e registro di esecuzione', 'Health and execution log', 'Zustand und Ausführungsprotokoll', 'État et journal d\'exécution'],
            'PLUGINS.HEALTH.state_CLOSED' => ['Funzionante', 'Healthy', 'Gesund', 'Sain'],
            'PLUGINS.HEALTH.state_HALF_OPEN' => ['In recupero', 'Recovering', 'Erholt sich', 'En rétablissement'],
            'PLUGINS.HEALTH.state_OPEN' => ['Interrotto', 'Tripped', 'Ausgelöst', 'Déclenché'],
            'PLUGINS.HEALTH.state_help_CLOSED' => ['Il plugin è eseguito normalmente.', 'The plugin runs normally.', 'Das Plugin läuft normal.', 'Le plugin s\'exécute normalement.'],
            'PLUGINS.HEALTH.state_help_HALF_OPEN' => ['Una prova di esecuzione decide se riattivarlo.', 'One trial execution decides whether it is switched back on.', 'Ein Probelauf entscheidet über die Reaktivierung.', 'Une exécution d\'essai décidera de sa réactivation.'],
            'PLUGINS.HEALTH.state_help_OPEN' => ['Troppi errori consecutivi: il plugin è saltato, il gestionale continua a funzionare.', 'Too many consecutive failures: the plugin is skipped and the ERP keeps working.', 'Zu viele aufeinanderfolgende Fehler: das Plugin wird übersprungen, das ERP arbeitet weiter.', 'Trop d\'échecs consécutifs : le plugin est ignoré et l\'ERP continue de fonctionner.'],
            'PLUGINS.HEALTH.failures' => ['Errori consecutivi', 'Consecutive failures', 'Aufeinanderfolgende Fehler', 'Échecs consécutifs'],
            'PLUGINS.HEALTH.opened_at' => ['Interrotto il', 'Tripped at', 'Ausgelöst am', 'Déclenché le'],
            'PLUGINS.HEALTH.reset' => ['Ripristina circuito', 'Reset circuit breaker', 'Schutzschalter zurücksetzen', 'Réinitialiser le disjoncteur'],
            'PLUGINS.HEALTH.reset_confirm' => ['Riattivare il plugin azzerando gli errori?', 'Switch the plugin back on and clear the failures?', 'Das Plugin reaktivieren und die Fehler zurücksetzen?', 'Réactiver le plugin et effacer les échecs ?'],
            'PLUGINS.HEALTH.enabled' => ['Attivo', 'Enabled', 'Aktiv', 'Activé'],
            'PLUGINS.HEALTH.disabled' => ['Disattivato', 'Disabled', 'Deaktiviert', 'Désactivé'],
            'PLUGINS.HEALTH.log_time' => ['Data e ora', 'Time', 'Zeitpunkt', 'Date et heure'],
            'PLUGINS.HEALTH.log_hook' => ['Evento', 'Event', 'Ereignis', 'Événement'],
            'PLUGINS.HEALTH.log_point' => ['Punto di estensione', 'Extension point', 'Erweiterungspunkt', 'Point d\'extension'],
            'PLUGINS.HEALTH.log_duration' => ['Durata', 'Duration', 'Dauer', 'Durée'],
            'PLUGINS.HEALTH.log_result' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'PLUGINS.HEALTH.ms' => ['{value} ms', '{value} ms', '{value} ms', '{value} ms'],
            'PLUGINS.HEALTH.success' => ['Riuscita', 'Success', 'Erfolgreich', 'Réussie'],
            'PLUGINS.HEALTH.failure' => ['Fallita', 'Failed', 'Fehlgeschlagen', 'Échouée'],
            'PLUGINS.HEALTH.filter_all' => ['Tutte', 'All', 'Alle', 'Toutes'],
            'PLUGINS.HEALTH.error_details' => ['Dettaglio errore', 'Error details', 'Fehlerdetails', 'Détail de l\'erreur'],
            'PLUGINS.HEALTH.empty' => ['Nessuna esecuzione registrata.', 'No execution recorded yet.', 'Noch keine Ausführung protokolliert.', 'Aucune exécution enregistrée.'],
            'PLUGINS.HEALTH.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function installed(): array
    {
        return [
            'PLUGINS.INST.subtitle' => ['Configura, controlla e monitora i plugin attivi per questa azienda.', 'Configure, check and monitor the plugins active for this company.', 'Konfigurieren, prüfen und überwachen Sie die für dieses Unternehmen aktiven Plugins.', 'Configurez, contrôlez et surveillez les plugins actifs pour cette entreprise.'],
            'PLUGINS.INST.col_plugin' => ['Plugin', 'Plugin', 'Plugin', 'Plugin'],
            'PLUGINS.INST.col_version' => ['Versione', 'Version', 'Version', 'Version'],
            'PLUGINS.INST.col_health' => ['Stato', 'Health', 'Zustand', 'État'],
            'PLUGINS.INST.col_enabled' => ['Attivo', 'Enabled', 'Aktiv', 'Activé'],
            'PLUGINS.INST.col_actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'PLUGINS.INST.configure' => ['Configura', 'Configure', 'Konfigurieren', 'Configurer'],
            'PLUGINS.INST.monitor' => ['Monitoraggio', 'Monitor', 'Überwachung', 'Surveillance'],
            'PLUGINS.INST.upgrade' => ['Aggiorna a {version}', 'Upgrade to {version}', 'Auf {version} aktualisieren', 'Mettre à jour vers {version}'],
            'PLUGINS.INST.open_catalog' => ['Apri il marketplace', 'Open the marketplace', 'Marktplatz öffnen', 'Ouvrir le marketplace'],
            'PLUGINS.INST.empty' => ['Nessun plugin installato.', 'No plugin installed yet.', 'Noch kein Plugin installiert.', 'Aucun plugin installé.'],
            'PLUGINS.INST.load_error' => ['Impossibile caricare i plugin installati.', 'The installed plugins could not be loaded.', 'Die installierten Plugins konnten nicht geladen werden.', 'Les plugins installés n\'ont pas pu être chargés.'],
            'PLUGINS.SLOT.unavailable' => ['Questo componente del plugin {name} non è al momento disponibile.', 'This component of the plugin {name} is currently unavailable.', 'Diese Komponente des Plugins {name} ist derzeit nicht verfügbar.', 'Ce composant du plugin {name} est actuellement indisponible.'],
            'PLUGINS.SLOT.loading' => ['Caricamento dei componenti…', 'Loading components…', 'Komponenten werden geladen …', 'Chargement des composants…'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function enumerations(): array
    {
        return [
            'PLUGINS.CATEGORY.banking' => ['Banche', 'Banking', 'Bankwesen', 'Banque'],
            'PLUGINS.CATEGORY.logistics' => ['Logistica', 'Logistics', 'Logistik', 'Logistique'],
            'PLUGINS.CATEGORY.payroll' => ['Paghe', 'Payroll', 'Lohnbuchhaltung', 'Paie'],
            'PLUGINS.CATEGORY.fiscal' => ['Fiscale', 'Fiscal', 'Steuern', 'Fiscalité'],
            'PLUGINS.CATEGORY.pos' => ['Punto vendita', 'Point of sale', 'Verkaufsstelle', 'Point de vente'],
            'PLUGINS.CATEGORY.analytics' => ['Analisi', 'Analytics', 'Analysen', 'Analyses'],
            'PLUGINS.CATEGORY.productivity' => ['Produttività', 'Productivity', 'Produktivität', 'Productivité'],

            'PLUGINS.RISK.low' => ['basso', 'low', 'niedrig', 'faible'],
            'PLUGINS.RISK.medium' => ['medio', 'medium', 'mittel', 'moyen'],
            'PLUGINS.RISK.high' => ['alto', 'high', 'hoch', 'élevé'],

            'PLUGINS.PERM.ReadInvoices' => ['Lettura fatture', 'Read invoices', 'Rechnungen lesen', 'Lecture des factures'],
            'PLUGINS.PERM.WriteInvoices' => ['Scrittura fatture', 'Write invoices', 'Rechnungen schreiben', 'Écriture des factures'],
            'PLUGINS.PERM.ReadContacts' => ['Lettura anagrafiche', 'Read contacts', 'Kontakte lesen', 'Lecture des contacts'],
            'PLUGINS.PERM.ReadInventory' => ['Lettura magazzino', 'Read inventory', 'Lager lesen', 'Lecture du stock'],
            'PLUGINS.PERM.WriteInventory' => ['Scrittura magazzino', 'Write inventory', 'Lager schreiben', 'Écriture du stock'],
            'PLUGINS.PERM.ReadGlEntries' => ['Lettura scritture contabili', 'Read ledger entries', 'Buchungen lesen', 'Lecture des écritures comptables'],
            'PLUGINS.PERM.WriteGlEntries' => ['Scrittura scritture contabili', 'Write ledger entries', 'Buchungen schreiben', 'Écriture des écritures comptables'],
            'PLUGINS.PERM.ReadPayroll' => ['Lettura paghe', 'Read payroll', 'Lohndaten lesen', 'Lecture de la paie'],
            'PLUGINS.PERM.WritePayroll' => ['Scrittura paghe', 'Write payroll', 'Lohndaten schreiben', 'Écriture de la paie'],
            'PLUGINS.PERM.ReadBankTransactions' => ['Lettura movimenti bancari', 'Read bank transactions', 'Bankbewegungen lesen', 'Lecture des mouvements bancaires'],
            'PLUGINS.PERM.WriteBankTransactions' => ['Scrittura movimenti bancari', 'Write bank transactions', 'Bankbewegungen schreiben', 'Écriture des mouvements bancaires'],
            'PLUGINS.PERM.ReadShipments' => ['Lettura spedizioni', 'Read shipments', 'Sendungen lesen', 'Lecture des expéditions'],
            'PLUGINS.PERM.WriteShipments' => ['Scrittura spedizioni', 'Write shipments', 'Sendungen schreiben', 'Écriture des expéditions'],
            'PLUGINS.PERM.ReadSales' => ['Lettura vendite al banco', 'Read point-of-sale sales', 'Kassenverkäufe lesen', 'Lecture des ventes en caisse'],
            'PLUGINS.PERM.RenderDashboardWidgets' => ['Widget nel cruscotto', 'Dashboard widgets', 'Dashboard-Widgets', 'Widgets du tableau de bord'],
            'PLUGINS.PERM.OutboundHttpDomains' => ['Chiamate HTTPS verso domini esterni', 'Outbound HTTPS calls to external domains', 'Ausgehende HTTPS-Aufrufe an externe Domains', 'Appels HTTPS sortants vers des domaines externes'],

            'PLUGINS.PERM_DESC.ReadInvoices' => ['Vede le fatture emesse e ricevute.', 'Sees issued and received invoices.', 'Sieht ausgestellte und erhaltene Rechnungen.', 'Voit les factures émises et reçues.'],
            'PLUGINS.PERM_DESC.WriteInvoices' => ['Può creare o modificare fatture.', 'Can create or change invoices.', 'Kann Rechnungen erstellen oder ändern.', 'Peut créer ou modifier des factures.'],
            'PLUGINS.PERM_DESC.ReadContacts' => ['Vede clienti e fornitori.', 'Sees customers and suppliers.', 'Sieht Kunden und Lieferanten.', 'Voit les clients et fournisseurs.'],
            'PLUGINS.PERM_DESC.ReadInventory' => ['Vede articoli e giacenze.', 'Sees items and stock levels.', 'Sieht Artikel und Bestände.', 'Voit les articles et les stocks.'],
            'PLUGINS.PERM_DESC.WriteInventory' => ['Può registrare movimenti di magazzino.', 'Can post stock movements.', 'Kann Lagerbewegungen buchen.', 'Peut enregistrer des mouvements de stock.'],
            'PLUGINS.PERM_DESC.ReadGlEntries' => ['Vede la contabilità generale.', 'Sees the general ledger.', 'Sieht die Hauptbuchhaltung.', 'Voit la comptabilité générale.'],
            'PLUGINS.PERM_DESC.WriteGlEntries' => ['Può registrare scritture in contabilità.', 'Can post entries to the ledger.', 'Kann Buchungen im Hauptbuch erfassen.', 'Peut enregistrer des écritures comptables.'],
            'PLUGINS.PERM_DESC.ReadPayroll' => ['Vede dati sensibili di paghe e dipendenti.', 'Sees sensitive payroll and employee data.', 'Sieht sensible Lohn- und Mitarbeiterdaten.', 'Voit les données sensibles de paie et des employés.'],
            'PLUGINS.PERM_DESC.WritePayroll' => ['Può modificare le paghe.', 'Can change payroll.', 'Kann die Lohnabrechnung ändern.', 'Peut modifier la paie.'],
            'PLUGINS.PERM_DESC.ReadBankTransactions' => ['Vede conti e movimenti bancari.', 'Sees bank accounts and transactions.', 'Sieht Bankkonten und Bewegungen.', 'Voit les comptes et mouvements bancaires.'],
            'PLUGINS.PERM_DESC.WriteBankTransactions' => ['Può importare o registrare movimenti bancari.', 'Can import or post bank transactions.', 'Kann Bankbewegungen importieren oder buchen.', 'Peut importer ou enregistrer des mouvements bancaires.'],
            'PLUGINS.PERM_DESC.ReadShipments' => ['Vede spedizioni e destinatari.', 'Sees shipments and recipients.', 'Sieht Sendungen und Empfänger.', 'Voit les expéditions et les destinataires.'],
            'PLUGINS.PERM_DESC.WriteShipments' => ['Può creare spedizioni.', 'Can create shipments.', 'Kann Sendungen erstellen.', 'Peut créer des expéditions.'],
            'PLUGINS.PERM_DESC.ReadSales' => ['Vede le vendite dal punto vendita.', 'Sees sales from the point of sale.', 'Sieht Verkäufe der Verkaufsstelle.', 'Voit les ventes du point de vente.'],
            'PLUGINS.PERM_DESC.RenderDashboardWidgets' => ['Mostra schede informative nel cruscotto.', 'Shows information cards on the dashboard.', 'Zeigt Infokarten im Dashboard.', 'Affiche des cartes d\'information sur le tableau de bord.'],
            'PLUGINS.PERM_DESC.OutboundHttpDomains' => ['Invia dati ai soli domini elencati sotto.', 'Sends data to the domains listed below only.', 'Sendet Daten nur an die unten aufgeführten Domains.', 'Envoie des données aux seuls domaines listés ci-dessous.'],

            'PLUGINS.EXT.fiscal_regime' => ['Regime fiscale', 'Fiscal regime', 'Steuerregime', 'Régime fiscal'],
            'PLUGINS.EXT.bank_connector' => ['Connettore bancario', 'Bank connector', 'Bankanbindung', 'Connecteur bancaire'],
            'PLUGINS.EXT.carrier_adapter' => ['Adattatore corriere', 'Carrier adapter', 'Spediteur-Adapter', 'Adaptateur transporteur'],
            'PLUGINS.EXT.payroll_export' => ['Esportazione paghe', 'Payroll export', 'Lohnexport', 'Export de paie'],
            'PLUGINS.EXT.pos_hardware_driver' => ['Driver hardware punto vendita', 'POS hardware driver', 'Kassen-Hardwaretreiber', 'Pilote matériel de caisse'],
            'PLUGINS.EXT.dashboard_widget' => ['Widget del cruscotto', 'Dashboard widget', 'Dashboard-Widget', 'Widget du tableau de bord'],

            'PLUGINS.HOOK.invoice_issued' => ['Fattura emessa', 'Invoice issued', 'Rechnung ausgestellt', 'Facture émise'],
            'PLUGINS.HOOK.invoice_paid' => ['Fattura pagata', 'Invoice paid', 'Rechnung bezahlt', 'Facture payée'],
            'PLUGINS.HOOK.ledger_entry_posted' => ['Scrittura contabile registrata', 'Ledger entry posted', 'Buchung erfasst', 'Écriture comptable enregistrée'],
            'PLUGINS.HOOK.payroll_run_closed' => ['Paga chiusa', 'Payroll run closed', 'Lohnlauf abgeschlossen', 'Paie clôturée'],
            'PLUGINS.HOOK.bank_statement_imported' => ['Estratto conto importato', 'Bank statement imported', 'Kontoauszug importiert', 'Relevé bancaire importé'],
            'PLUGINS.HOOK.shipment_created' => ['Spedizione creata', 'Shipment created', 'Sendung erstellt', 'Expédition créée'],
            'PLUGINS.HOOK.pos_sale_completed' => ['Vendita al banco conclusa', 'POS sale completed', 'Kassenverkauf abgeschlossen', 'Vente en caisse terminée'],
            'PLUGINS.HOOK.inventory_stock_moved' => ['Movimento di magazzino', 'Stock moved', 'Lagerbewegung', 'Mouvement de stock'],

            'PLUGINS.SLOT_NAME.dashboard_widgets' => ['Cruscotto', 'Dashboard', 'Dashboard', 'Tableau de bord'],
            'PLUGINS.SLOT_NAME.invoice_detail_sidebar' => ['Dettaglio fattura', 'Invoice detail', 'Rechnungsdetail', 'Détail de la facture'],
            'PLUGINS.SLOT_NAME.settings_integrations' => ['Impostazioni integrazioni', 'Integration settings', 'Integrationseinstellungen', 'Paramètres d\'intégration'],
            'PLUGINS.SLOT_NAME.payroll_toolbar' => ['Barra strumenti paghe', 'Payroll toolbar', 'Lohn-Werkzeugleiste', 'Barre d\'outils de la paie'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'PLUGINS.MSG.listed' => ['Elenco caricato.', 'List loaded.', 'Liste geladen.', 'Liste chargée.'],
            'PLUGINS.MSG.loaded' => ['Dati caricati.', 'Data loaded.', 'Daten geladen.', 'Données chargées.'],
            'PLUGINS.MSG.installed' => ['Plugin installato.', 'Plugin installed.', 'Plugin installiert.', 'Plugin installé.'],
            'PLUGINS.MSG.upgraded' => ['Plugin aggiornato.', 'Plugin upgraded.', 'Plugin aktualisiert.', 'Plugin mis à jour.'],
            'PLUGINS.MSG.configured' => ['Configurazione salvata.', 'Configuration saved.', 'Konfiguration gespeichert.', 'Configuration enregistrée.'],
            'PLUGINS.MSG.enabled' => ['Plugin attivato.', 'Plugin enabled.', 'Plugin aktiviert.', 'Plugin activé.'],
            'PLUGINS.MSG.disabled' => ['Plugin disattivato.', 'Plugin disabled.', 'Plugin deaktiviert.', 'Plugin désactivé.'],
            'PLUGINS.MSG.circuit_reset' => ['Circuito ripristinato.', 'Circuit breaker reset.', 'Schutzschalter zurückgesetzt.', 'Disjoncteur réinitialisé.'],
            'PLUGINS.MSG.error' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L\'opération a échoué.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function errors(): array
    {
        return [
            'PLUGINS.ERR.plugin_not_found' => ['Il plugin {plugin_id} non esiste nel catalogo.', 'The plugin {plugin_id} is not in the catalog.', 'Das Plugin {plugin_id} ist nicht im Katalog.', 'Le plugin {plugin_id} n\'est pas dans le catalogue.'],
            'PLUGINS.ERR.already_installed' => ['Il plugin {plugin_id} è già installato.', 'The plugin {plugin_id} is already installed.', 'Das Plugin {plugin_id} ist bereits installiert.', 'Le plugin {plugin_id} est déjà installé.'],
            'PLUGINS.ERR.not_installed' => ['Il plugin non è installato per questa azienda.', 'The plugin is not installed for this company.', 'Das Plugin ist für dieses Unternehmen nicht installiert.', 'Le plugin n\'est pas installé pour cette entreprise.'],
            'PLUGINS.ERR.manifest_invalid' => ['Il manifesto del plugin non è valido ({count} errori).', 'The plugin manifest is not valid ({count} errors).', 'Das Plugin-Manifest ist ungültig ({count} Fehler).', 'Le manifeste du plugin n\'est pas valide ({count} erreurs).'],
            'PLUGINS.ERR.package_checksum_mismatch' => ['Il pacchetto di {plugin_id} è stato alterato: l\'impronta SHA-256 non corrisponde.', 'The package of {plugin_id} was tampered with: the SHA-256 checksum does not match.', 'Das Paket von {plugin_id} wurde verändert: Die SHA-256-Prüfsumme stimmt nicht überein.', 'Le paquet de {plugin_id} a été altéré : l\'empreinte SHA-256 ne correspond pas.'],
            'PLUGINS.ERR.package_unsigned' => ['Il pacchetto di {plugin_id} non è firmato.', 'The package of {plugin_id} is not signed.', 'Das Paket von {plugin_id} ist nicht signiert.', 'Le paquet de {plugin_id} n\'est pas signé.'],
            'PLUGINS.ERR.package_public_key_invalid' => ['La chiave pubblica di firma di {plugin_id} non è valida.', 'The signing public key of {plugin_id} is not valid.', 'Der öffentliche Signaturschlüssel von {plugin_id} ist ungültig.', 'La clé publique de signature de {plugin_id} n\'est pas valide.'],
            'PLUGINS.ERR.package_signature_invalid' => ['La firma del pacchetto di {plugin_id} non è valida.', 'The package signature of {plugin_id} is not valid.', 'Die Paketsignatur von {plugin_id} ist ungültig.', 'La signature du paquet de {plugin_id} n\'est pas valide.'],
            'PLUGINS.ERR.core_version_incompatible' => ['Il plugin richiede una versione del gestionale tra {min_core_version} e {max_core_version}; la versione attuale è {core_version}.', 'The plugin requires a core version between {min_core_version} and {max_core_version}; the current version is {core_version}.', 'Das Plugin benötigt eine Kernversion zwischen {min_core_version} und {max_core_version}; aktuell ist {core_version}.', 'Le plugin requiert une version du noyau entre {min_core_version} et {max_core_version} ; la version actuelle est {core_version}.'],
            'PLUGINS.ERR.upgrade_not_newer' => ['La versione {target_version} non è successiva alla versione installata {installed_version}.', 'Version {target_version} is not newer than the installed version {installed_version}.', 'Version {target_version} ist nicht neuer als die installierte Version {installed_version}.', 'La version {target_version} n\'est pas plus récente que la version installée {installed_version}.'],
            'PLUGINS.ERR.upgrade_breaking_not_accepted' => ['Il passaggio da {installed_version} a {target_version} cambia versione principale: conferma di accettare le modifiche non compatibili.', 'Going from {installed_version} to {target_version} changes the major version: confirm that you accept the breaking changes.', 'Der Wechsel von {installed_version} auf {target_version} ändert die Hauptversion: Bestätigen Sie die inkompatiblen Änderungen.', 'Le passage de {installed_version} à {target_version} change de version majeure : confirmez que vous acceptez les changements incompatibles.'],
            'PLUGINS.ERR.consent_permissions_mismatch' => ['Il consenso non coincide con i permessi richiesti da {plugin_id}.', 'The consent does not match the permissions requested by {plugin_id}.', 'Die Zustimmung entspricht nicht den von {plugin_id} angeforderten Berechtigungen.', 'Le consentement ne correspond pas aux autorisations demandées par {plugin_id}.'],
            'PLUGINS.ERR.consent_domains_mismatch' => ['Il consenso non coincide con i domini HTTPS dichiarati da {plugin_id}.', 'The consent does not match the HTTPS domains declared by {plugin_id}.', 'Die Zustimmung entspricht nicht den von {plugin_id} deklarierten HTTPS-Domains.', 'Le consentement ne correspond pas aux domaines HTTPS déclarés par {plugin_id}.'],
            'PLUGINS.ERR.settings_invalid' => ['Le impostazioni non sono valide ({count} errori).', 'The settings are not valid ({count} errors).', 'Die Einstellungen sind ungültig ({count} Fehler).', 'Les paramètres ne sont pas valides ({count} erreurs).'],
            'PLUGINS.ERR.settings_not_supported' => ['Il plugin {plugin_id} non ha impostazioni.', 'The plugin {plugin_id} has no settings.', 'Das Plugin {plugin_id} hat keine Einstellungen.', 'Le plugin {plugin_id} n\'a aucun paramètre.'],
            'PLUGINS.ERR.slot_unknown' => ['L\'area {slot} non esiste.', 'The slot {slot} does not exist.', 'Der Bereich {slot} existiert nicht.', 'La zone {slot} n\'existe pas.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function validation(): array
    {
        return [
            'PLUGINS.VAL.required' => [':attribute è obbligatorio.', 'The :attribute field is required.', ':attribute ist erforderlich.', 'Le champ :attribute est obligatoire.'],
            'PLUGINS.VAL.present' => [':attribute deve essere presente.', 'The :attribute field must be present.', ':attribute muss vorhanden sein.', 'Le champ :attribute doit être présent.'],
            'PLUGINS.VAL.string' => [':attribute deve essere un testo.', 'The :attribute must be text.', ':attribute muss ein Text sein.', ':attribute doit être un texte.'],
            'PLUGINS.VAL.array' => [':attribute deve essere un elenco.', 'The :attribute must be a list.', ':attribute muss eine Liste sein.', ':attribute doit être une liste.'],
            'PLUGINS.VAL.boolean' => [':attribute deve essere vero o falso.', 'The :attribute must be true or false.', ':attribute muss wahr oder falsch sein.', ':attribute doit être vrai ou faux.'],
            'PLUGINS.VAL.max' => [':attribute è troppo lungo.', 'The :attribute is too long.', ':attribute ist zu lang.', ':attribute est trop long.'],

            'PLUGINS.FIELD.plugin_id' => ['plugin', 'plugin', 'Plugin', 'plugin'],
            'PLUGINS.FIELD.accepted_permissions' => ['permessi accettati', 'accepted permissions', 'akzeptierte Berechtigungen', 'autorisations acceptées'],
            'PLUGINS.FIELD.accepted_domains' => ['domini accettati', 'accepted domains', 'akzeptierte Domains', 'domaines acceptés'],
            'PLUGINS.FIELD.settings' => ['impostazioni', 'settings', 'Einstellungen', 'paramètres'],
            'PLUGINS.FIELD.accept_breaking' => ['accettazione modifiche non compatibili', 'acceptance of breaking changes', 'Akzeptanz inkompatibler Änderungen', 'acceptation des changements incompatibles'],
            'PLUGINS.FIELD.enabled' => ['attivo', 'enabled', 'aktiv', 'activé'],
        ];
    }
}
