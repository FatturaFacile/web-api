<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the MCP (Model Context Protocol) connections page: connections of AI clients (Claude Desktop, Claude Code,
 * Cursor, custom agents), one-time token with ready-to-paste configuration, per-tool permissions and the call audit log.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Product and protocol names (MCP, Claude, Cursor, SDI, F24, JSON) stay untranslated.
 */
final class McpServerFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.MCP_CONNECTIONS' => ['Connessioni MCP', 'MCP connections', 'MCP-Verbindungen', 'Connexions MCP'],
            'PAGE_TITLE.MCP_CONNECTIONS' => ['Connessioni MCP e agenti AI', 'MCP connections and AI agents', 'MCP-Verbindungen und KI-Agenten', 'Connexions MCP et agents IA'],
            'BREADCRUMB.MCP_CONNECTIONS' => ['Connessioni MCP', 'MCP connections', 'MCP-Verbindungen', 'Connexions MCP'],

            'MCP.TITLE' => ['Connessioni MCP', 'MCP connections', 'MCP-Verbindungen', 'Connexions MCP'],
            'MCP.SUBTITLE' => ['Collega agenti AI come Claude Desktop, Claude Code e Cursor ai dati della tua azienda tramite il Model Context Protocol.', 'Connect AI agents such as Claude Desktop, Claude Code and Cursor to your company data through the Model Context Protocol.', 'Verbinden Sie KI-Agenten wie Claude Desktop, Claude Code und Cursor über das Model Context Protocol mit den Daten Ihres Unternehmens.', 'Connectez des agents IA comme Claude Desktop, Claude Code et Cursor aux données de votre entreprise via le Model Context Protocol.'],
            'MCP.SECURITY_NOTE' => ['Ogni connessione vede solo i dati della tua azienda. Gli strumenti di scrittura creano solo bozze e non inviano mai nulla allo SDI.', 'Each connection only sees your own company data. Write tools only create drafts and never send anything to SDI.', 'Jede Verbindung sieht nur die Daten Ihres Unternehmens. Schreibende Werkzeuge erstellen nur Entwürfe und senden nie etwas an das SDI.', 'Chaque connexion ne voit que les données de votre entreprise. Les outils d’écriture ne créent que des brouillons et n’envoient jamais rien au SDI.'],
            'MCP.TAB_CONNECTIONS' => ['Connessioni', 'Connections', 'Verbindungen', 'Connexions'],
            'MCP.TAB_TOOLS' => ['Strumenti e risorse', 'Tools and resources', 'Werkzeuge und Ressourcen', 'Outils et ressources'],
            'MCP.TAB_AUDIT' => ['Registro chiamate', 'Call log', 'Aufrufprotokoll', 'Journal des appels'],
            'MCP.ENDPOINT' => ['Endpoint MCP', 'MCP endpoint', 'MCP-Endpunkt', 'Point d’accès MCP'],
            'MCP.NEW_CONNECTION' => ['Nuova connessione', 'New connection', 'Neue Verbindung', 'Nouvelle connexion'],
            'MCP.EDIT_CONNECTION' => ['Modifica connessione', 'Edit connection', 'Verbindung bearbeiten', 'Modifier la connexion'],
            'MCP.EMPTY' => ['Nessuna connessione MCP. Creane una per collegare un agente AI.', 'No MCP connections yet. Create one to connect an AI agent.', 'Noch keine MCP-Verbindungen. Erstellen Sie eine, um einen KI-Agenten zu verbinden.', 'Aucune connexion MCP. Créez-en une pour connecter un agent IA.'],
            'MCP.LOAD_ERROR' => ['Impossibile caricare i dati MCP.', 'Could not load the MCP data.', 'Die MCP-Daten konnten nicht geladen werden.', 'Impossible de charger les données MCP.'],

            'MCP.COL_NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'MCP.COL_CLIENT' => ['Client', 'Client', 'Client', 'Client'],
            'MCP.COL_SCOPES' => ['Permessi', 'Permissions', 'Berechtigungen', 'Autorisations'],
            'MCP.COL_TOOLS' => ['Strumenti', 'Tools', 'Werkzeuge', 'Outils'],
            'MCP.COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'MCP.COL_LAST_CONNECTED' => ['Ultima connessione', 'Last connection', 'Letzte Verbindung', 'Dernière connexion'],
            'MCP.COL_EXPIRES' => ['Scadenza', 'Expires', 'Läuft ab', 'Expiration'],
            'MCP.COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'MCP.NEVER' => ['Mai', 'Never', 'Nie', 'Jamais'],
            'MCP.NO_EXPIRY' => ['Nessuna scadenza', 'No expiry', 'Kein Ablauf', 'Sans expiration'],

            'MCP.CLIENT_CLAUDE_DESKTOP' => ['Claude Desktop', 'Claude Desktop', 'Claude Desktop', 'Claude Desktop'],
            'MCP.CLIENT_CLAUDE_CODE' => ['Claude Code', 'Claude Code', 'Claude Code', 'Claude Code'],
            'MCP.CLIENT_CURSOR' => ['Cursor', 'Cursor', 'Cursor', 'Cursor'],
            'MCP.CLIENT_CUSTOM' => ['Agente personalizzato', 'Custom agent', 'Eigener Agent', 'Agent personnalisé'],

            'MCP.SCOPE_READ' => ['Lettura', 'Read', 'Lesen', 'Lecture'],
            'MCP.SCOPE_WRITE' => ['Scrittura (bozze)', 'Write (drafts)', 'Schreiben (Entwürfe)', 'Écriture (brouillons)'],
            'MCP.STATUS_ACTIVE' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'MCP.STATUS_REVOKED' => ['Revocata', 'Revoked', 'Widerrufen', 'Révoquée'],
            'MCP.STATUS_EXPIRED' => ['Scaduta', 'Expired', 'Abgelaufen', 'Expirée'],

            'MCP.FIELD_NAME' => ['Nome della connessione', 'Connection name', 'Name der Verbindung', 'Nom de la connexion'],
            'MCP.FIELD_NAME_PLACEHOLDER' => ['Es. Claude Desktop di Mario', 'E.g. Mario’s Claude Desktop', 'Z. B. Claude Desktop von Mario', 'Ex. Claude Desktop de Mario'],
            'MCP.FIELD_CLIENT' => ['Tipo di client', 'Client type', 'Client-Typ', 'Type de client'],
            'MCP.FIELD_SCOPES' => ['Permessi', 'Permissions', 'Berechtigungen', 'Autorisations'],
            'MCP.FIELD_EXPIRES' => ['Scadenza (facoltativa)', 'Expiry (optional)', 'Ablaufdatum (optional)', 'Expiration (facultative)'],
            'MCP.FIELD_TOOLS' => ['Strumenti consentiti', 'Allowed tools', 'Erlaubte Werkzeuge', 'Outils autorisés'],
            'MCP.TOOLS_HELP' => ['Attiva solo gli strumenti che l’agente deve usare. Quelli di scrittura richiedono il permesso di scrittura.', 'Enable only the tools the agent needs. Write tools require the write permission.', 'Aktivieren Sie nur die Werkzeuge, die der Agent benötigt. Schreibende Werkzeuge erfordern die Schreibberechtigung.', 'Activez uniquement les outils dont l’agent a besoin. Les outils d’écriture exigent l’autorisation d’écriture.'],
            'MCP.TOOL_READ' => ['Lettura', 'Read', 'Lesen', 'Lecture'],
            'MCP.TOOL_WRITE' => ['Scrittura', 'Write', 'Schreiben', 'Écriture'],
            'MCP.RESOURCES' => ['Risorse', 'Resources', 'Ressourcen', 'Ressources'],
            'MCP.TOOLS' => ['Strumenti', 'Tools', 'Werkzeuge', 'Outils'],

            'MCP.CREATE' => ['Crea connessione', 'Create connection', 'Verbindung erstellen', 'Créer la connexion'],
            'MCP.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'MCP.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'MCP.CLOSE' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'MCP.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'MCP.ROTATE' => ['Rigenera token', 'Rotate token', 'Token erneuern', 'Renouveler le jeton'],
            'MCP.REVOKE' => ['Revoca', 'Revoke', 'Widerrufen', 'Révoquer'],
            'MCP.ROTATE_CONFIRM' => ['Rigenerare il token? Quello attuale smette di funzionare subito.', 'Rotate the token? The current one stops working immediately.', 'Das Token erneuern? Das aktuelle Token funktioniert sofort nicht mehr.', 'Renouveler le jeton ? L’actuel cesse de fonctionner immédiatement.'],
            'MCP.REVOKE_CONFIRM' => ['Revocare questa connessione? L’agente perde subito l’accesso.', 'Revoke this connection? The agent loses access immediately.', 'Diese Verbindung widerrufen? Der Agent verliert sofort den Zugriff.', 'Révoquer cette connexion ? L’agent perd immédiatement l’accès.'],

            'MCP.TOKEN_TITLE' => ['Token e configurazione', 'Token and configuration', 'Token und Konfiguration', 'Jeton et configuration'],
            'MCP.TOKEN_WARNING' => ['Copia ora il token: per sicurezza non verrà più mostrato. Se lo perdi, rigeneralo.', 'Copy the token now: for security it will not be shown again. If you lose it, rotate it.', 'Kopieren Sie das Token jetzt: Aus Sicherheitsgründen wird es nicht mehr angezeigt. Bei Verlust erneuern Sie es.', 'Copiez le jeton maintenant : pour des raisons de sécurité il ne sera plus affiché. En cas de perte, renouvelez-le.'],
            'MCP.TOKEN_LABEL' => ['Token MCP', 'MCP token', 'MCP-Token', 'Jeton MCP'],
            'MCP.SNIPPET_HINT' => ['Incolla la configurazione nel tuo client, poi riavvialo.', 'Paste the configuration into your client, then restart it.', 'Fügen Sie die Konfiguration in Ihren Client ein und starten Sie ihn neu.', 'Collez la configuration dans votre client, puis redémarrez-le.'],
            'MCP.SNIPPET_FILE' => ['File', 'File', 'Datei', 'Fichier'],
            'MCP.COPY' => ['Copia', 'Copy', 'Kopieren', 'Copier'],
            'MCP.COPIED' => ['Copiato negli appunti', 'Copied to clipboard', 'In die Zwischenablage kopiert', 'Copié dans le presse-papiers'],

            'MCP.CREATED' => ['Connessione creata', 'Connection created', 'Verbindung erstellt', 'Connexion créée'],
            'MCP.SAVED' => ['Connessione aggiornata', 'Connection updated', 'Verbindung aktualisiert', 'Connexion mise à jour'],
            'MCP.ROTATED' => ['Token rigenerato', 'Token rotated', 'Token erneuert', 'Jeton renouvelé'],
            'MCP.REVOKED' => ['Connessione revocata', 'Connection revoked', 'Verbindung widerrufen', 'Connexion révoquée'],

            'MCP.AUDIT_COL_TIME' => ['Data e ora', 'Date and time', 'Datum und Zeit', 'Date et heure'],
            'MCP.AUDIT_COL_CONNECTION' => ['Connessione', 'Connection', 'Verbindung', 'Connexion'],
            'MCP.AUDIT_COL_METHOD' => ['Metodo', 'Method', 'Methode', 'Méthode'],
            'MCP.AUDIT_COL_TOOL' => ['Strumento', 'Tool', 'Werkzeug', 'Outil'],
            'MCP.AUDIT_COL_STATUS' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'MCP.AUDIT_COL_DURATION' => ['Durata', 'Duration', 'Dauer', 'Durée'],
            'MCP.AUDIT_COL_DETAIL' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'MCP.AUDIT_STATUS_OK' => ['Riuscita', 'Succeeded', 'Erfolgreich', 'Réussie'],
            'MCP.AUDIT_STATUS_ERROR' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'MCP.AUDIT_STATUS_DENIED' => ['Negata', 'Denied', 'Verweigert', 'Refusée'],
            'MCP.AUDIT_ARGUMENTS' => ['Argomenti', 'Arguments', 'Argumente', 'Arguments'],
            'MCP.AUDIT_EMPTY' => ['Nessuna chiamata registrata.', 'No calls recorded yet.', 'Noch keine Aufrufe protokolliert.', 'Aucun appel enregistré.'],
            'MCP.FILTER_STATUS' => ['Filtra per esito', 'Filter by outcome', 'Nach Ergebnis filtern', 'Filtrer par résultat'],
            'MCP.FILTER_CONNECTION' => ['Filtra per connessione', 'Filter by connection', 'Nach Verbindung filtern', 'Filtrer par connexion'],

            'MCP.TOOL.SEARCH_INVOICES.TITLE' => ['Cerca fatture', 'Search invoices', 'Rechnungen suchen', 'Rechercher des factures'],
            'MCP.TOOL.SEARCH_INVOICES.DESC' => ['Cerca documenti di vendita per stato, tipo, periodo, cliente e importo.', 'Searches sales documents by status, type, period, client and amount.', 'Sucht Verkaufsdokumente nach Status, Typ, Zeitraum, Kunde und Betrag.', 'Recherche les documents de vente par statut, type, période, client et montant.'],
            'MCP.TOOL.GET_INVOICE_DETAILS.TITLE' => ['Dettaglio fattura', 'Get invoice details', 'Rechnungsdetails', 'Détail de la facture'],
            'MCP.TOOL.GET_INVOICE_DETAILS.DESC' => ['Righe, scadenze, incassi e stato SDI di un documento.', 'Lines, instalments, payments and SDI status of a document.', 'Positionen, Raten, Zahlungen und SDI-Status eines Dokuments.', 'Lignes, échéances, encaissements et statut SDI d’un document.'],
            'MCP.TOOL.CREATE_DRAFT_INVOICE.TITLE' => ['Crea bozza di fattura', 'Create draft invoice', 'Rechnungsentwurf erstellen', 'Créer un brouillon de facture'],
            'MCP.TOOL.CREATE_DRAFT_INVOICE.DESC' => ['Crea solo una bozza: nessuna numerazione, nessun invio allo SDI.', 'Creates a draft only: no numbering, nothing sent to SDI.', 'Erstellt nur einen Entwurf: keine Nummerierung, keine Übermittlung an das SDI.', 'Crée uniquement un brouillon : pas de numérotation, rien n’est envoyé au SDI.'],
            'MCP.TOOL.CREATE_PROFORMA.TITLE' => ['Crea proforma', 'Create proforma', 'Proforma erstellen', 'Créer une proforma'],
            'MCP.TOOL.CREATE_PROFORMA.DESC' => ['Crea una proforma senza valore fiscale.', 'Creates a proforma with no fiscal value.', 'Erstellt eine Proforma ohne steuerliche Wirkung.', 'Crée une proforma sans valeur fiscale.'],
            'MCP.TOOL.LIST_UPCOMING_F24_DEADLINES.TITLE' => ['Scadenze F24', 'Upcoming F24 deadlines', 'Anstehende F24-Fristen', 'Échéances F24 à venir'],
            'MCP.TOOL.LIST_UPCOMING_F24_DEADLINES.DESC' => ['Modelli F24 non ancora pagati con data e importo dovuto.', 'Unpaid F24 forms with payment date and amount due.', 'Noch nicht bezahlte F24-Formulare mit Zahlungsdatum und Betrag.', 'Formulaires F24 non payés avec date et montant dû.'],
            'MCP.TOOL.GET_CASHFLOW_SUMMARY.TITLE' => ['Riepilogo flussi di cassa', 'Cash-flow summary', 'Liquiditätsübersicht', 'Synthèse de trésorerie'],
            'MCP.TOOL.GET_CASHFLOW_SUMMARY.DESC' => ['Crediti e debiti aperti, scaduti e a scadere.', 'Open receivables and payables, overdue and not yet due.', 'Offene Forderungen und Verbindlichkeiten, überfällig und noch nicht fällig.', 'Créances et dettes ouvertes, échues et à échoir.'],
            'MCP.TOOL.SEARCH_CLIENTS_SUPPLIERS.TITLE' => ['Cerca clienti e fornitori', 'Search clients and suppliers', 'Kunden und Lieferanten suchen', 'Rechercher clients et fournisseurs'],
            'MCP.TOOL.SEARCH_CLIENTS_SUPPLIERS.DESC' => ['Cerca per nome, P.IVA, codice fiscale o email.', 'Searches by name, VAT number, fiscal code or email.', 'Sucht nach Name, MwSt-Nr., Steuernummer oder E-Mail.', 'Recherche par nom, numéro de TVA, code fiscal ou e-mail.'],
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
