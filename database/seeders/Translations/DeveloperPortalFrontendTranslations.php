<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the developer portal: API keys of the company (create with scopes and expiry, one-time token, rotate,
 * revoke, request limits) and the endpoint explorer over the OpenAPI 3.1 document of the API.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Product and protocol names (API, OpenAPI, curl, SDI) stay untranslated.
 */
final class DeveloperPortalFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'NAV.DEVELOPER_PORTAL' => ['Portale sviluppatori', 'Developer portal', 'Entwicklerportal', 'Portail développeurs'],
            'PAGE_TITLE.DEVELOPER_PORTAL' => ['Portale sviluppatori: chiavi API e documentazione', 'Developer portal: API keys and documentation', 'Entwicklerportal: API-Schlüssel und Dokumentation', 'Portail développeurs : clés API et documentation'],
            'BREADCRUMB.DEVELOPER_PORTAL' => ['Portale sviluppatori', 'Developer portal', 'Entwicklerportal', 'Portail développeurs'],

            'DEV.TITLE' => ['Portale sviluppatori', 'Developer portal', 'Entwicklerportal', 'Portail développeurs'],
            'DEV.SUBTITLE' => ['Chiavi API per integrare i tuoi sistemi e documentazione interattiva dell’API OpenAPI.', 'API keys to integrate your systems and interactive documentation of the OpenAPI specification.', 'API-Schlüssel zur Anbindung Ihrer Systeme und interaktive Dokumentation der OpenAPI-Spezifikation.', 'Clés API pour intégrer vos systèmes et documentation interactive de la spécification OpenAPI.'],
            'DEV.TAB_KEYS' => ['Chiavi API', 'API keys', 'API-Schlüssel', 'Clés API'],
            'DEV.TAB_DOCS' => ['Documentazione API', 'API documentation', 'API-Dokumentation', 'Documentation de l’API'],
            'DEV.LOAD_ERROR' => ['Impossibile caricare i dati.', 'Could not load the data.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'DEV.DOC_LOAD_ERROR' => ['Impossibile caricare la specifica OpenAPI. Potrebbe non essere ancora stata generata.', 'Could not load the OpenAPI specification. It may not have been generated yet.', 'Die OpenAPI-Spezifikation konnte nicht geladen werden. Möglicherweise wurde sie noch nicht erzeugt.', 'Impossible de charger la spécification OpenAPI. Elle n’a peut-être pas encore été générée.'],

            'DEV.LIMITS' => ['Limite: {key} richieste al minuto per chiave e {tenant} per tutta l’azienda.', 'Limit: {key} requests per minute per key and {tenant} for the whole company.', 'Limit: {key} Anfragen pro Minute und Schlüssel und {tenant} für das ganze Unternehmen.', 'Limite : {key} requêtes par minute et par clé, et {tenant} pour toute l’entreprise.'],
            'DEV.AUTH_HINT' => ['Invia la chiave nell’intestazione Authorization: Bearer <chiave>. Oltre il limite l’API risponde 429 con l’intestazione Retry-After.', 'Send the key in the Authorization: Bearer <key> header. Over the limit the API answers 429 with a Retry-After header.', 'Senden Sie den Schlüssel im Header Authorization: Bearer <Schlüssel>. Über dem Limit antwortet die API mit 429 und dem Header Retry-After.', 'Envoyez la clé dans l’en-tête Authorization: Bearer <clé>. Au-delà de la limite, l’API répond 429 avec l’en-tête Retry-After.'],
            'DEV.NEW_KEY' => ['Nuova chiave API', 'New API key', 'Neuer API-Schlüssel', 'Nouvelle clé API'],
            'DEV.KEYS_EMPTY' => ['Nessuna chiave API. Creane una per collegare un sistema esterno.', 'No API keys yet. Create one to connect an external system.', 'Noch keine API-Schlüssel. Erstellen Sie einen, um ein externes System anzubinden.', 'Aucune clé API. Créez-en une pour connecter un système externe.'],

            'DEV.COL_NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'DEV.COL_PREFIX' => ['Prefisso', 'Prefix', 'Präfix', 'Préfixe'],
            'DEV.COL_SCOPES' => ['Ambiti', 'Scopes', 'Bereiche', 'Portées'],
            'DEV.COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'DEV.COL_LAST_USED' => ['Ultimo utilizzo', 'Last used', 'Zuletzt verwendet', 'Dernière utilisation'],
            'DEV.COL_EXPIRES' => ['Scadenza', 'Expires', 'Läuft ab', 'Expiration'],
            'DEV.COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'DEV.NEVER_USED' => ['Mai', 'Never', 'Nie', 'Jamais'],
            'DEV.NO_EXPIRY' => ['Nessuna scadenza', 'No expiry', 'Kein Ablauf', 'Sans expiration'],
            'DEV.STATUS_ACTIVE' => ['Attiva', 'Active', 'Aktiv', 'Active'],
            'DEV.STATUS_REVOKED' => ['Revocata', 'Revoked', 'Widerrufen', 'Révoquée'],
            'DEV.STATUS_EXPIRED' => ['Scaduta', 'Expired', 'Abgelaufen', 'Expirée'],

            'DEV.FIELD_NAME' => ['Nome della chiave', 'Key name', 'Name des Schlüssels', 'Nom de la clé'],
            'DEV.FIELD_SCOPES' => ['Ambiti consentiti', 'Allowed scopes', 'Erlaubte Bereiche', 'Portées autorisées'],
            'DEV.FIELD_EXPIRES' => ['Scadenza (facoltativa)', 'Expiry (optional)', 'Ablaufdatum (optional)', 'Expiration (facultative)'],
            'DEV.CREATE' => ['Crea chiave', 'Create key', 'Schlüssel erstellen', 'Créer la clé'],
            'DEV.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'DEV.CLOSE' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'DEV.ROTATE' => ['Rigenera', 'Rotate', 'Erneuern', 'Renouveler'],
            'DEV.REVOKE' => ['Revoca', 'Revoke', 'Widerrufen', 'Révoquer'],
            'DEV.ROTATE_CONFIRM' => ['Rigenerare la chiave? Quella attuale smette di funzionare subito.', 'Rotate the key? The current one stops working immediately.', 'Den Schlüssel erneuern? Der aktuelle funktioniert sofort nicht mehr.', 'Renouveler la clé ? L’actuelle cesse de fonctionner immédiatement.'],
            'DEV.REVOKE_CONFIRM' => ['Revocare la chiave? I sistemi che la usano perdono subito l’accesso.', 'Revoke the key? Systems using it lose access immediately.', 'Den Schlüssel widerrufen? Systeme, die ihn verwenden, verlieren sofort den Zugriff.', 'Révoquer la clé ? Les systèmes qui l’utilisent perdent immédiatement l’accès.'],

            'DEV.TOKEN_TITLE' => ['Chiave API creata', 'API key created', 'API-Schlüssel erstellt', 'Clé API créée'],
            'DEV.TOKEN_WARNING' => ['Copia ora la chiave: per sicurezza non verrà più mostrata. Se la perdi, rigeneralane una.', 'Copy the key now: for security it will not be shown again. If you lose it, rotate it.', 'Kopieren Sie den Schlüssel jetzt: Aus Sicherheitsgründen wird er nicht mehr angezeigt. Bei Verlust erneuern Sie ihn.', 'Copiez la clé maintenant : pour des raisons de sécurité elle ne sera plus affichée. En cas de perte, renouvelez-la.'],
            'DEV.TOKEN_LABEL' => ['Chiave API', 'API key', 'API-Schlüssel', 'Clé API'],
            'DEV.COPY' => ['Copia', 'Copy', 'Kopieren', 'Copier'],
            'DEV.COPIED' => ['Copiato negli appunti', 'Copied to clipboard', 'In die Zwischenablage kopiert', 'Copié dans le presse-papiers'],
            'DEV.CREATED' => ['Chiave API creata', 'API key created', 'API-Schlüssel erstellt', 'Clé API créée'],
            'DEV.ROTATED' => ['Chiave API rigenerata', 'API key rotated', 'API-Schlüssel erneuert', 'Clé API renouvelée'],
            'DEV.REVOKED' => ['Chiave API revocata', 'API key revoked', 'API-Schlüssel widerrufen', 'Clé API révoquée'],

            'DEV.SEARCH' => ['Cerca per percorso, metodo o descrizione', 'Search by path, method or description', 'Nach Pfad, Methode oder Beschreibung suchen', 'Rechercher par chemin, méthode ou description'],
            'DEV.FILTER_TAG' => ['Filtra per gruppo', 'Filter by group', 'Nach Gruppe filtern', 'Filtrer par groupe'],
            'DEV.RESULTS' => ['{count} endpoint', '{count} endpoints', '{count} Endpunkte', '{count} points d’accès'],
            'DEV.DOCS_EMPTY' => ['Nessun endpoint corrisponde alla ricerca.', 'No endpoint matches the search.', 'Kein Endpunkt entspricht der Suche.', 'Aucun point d’accès ne correspond à la recherche.'],
            'DEV.DEPRECATED' => ['Obsoleto', 'Deprecated', 'Veraltet', 'Obsolète'],
            'DEV.SECURITY' => ['Autenticazione', 'Authentication', 'Authentifizierung', 'Authentification'],
            'DEV.PARAMETERS' => ['Parametri', 'Parameters', 'Parameter', 'Paramètres'],
            'DEV.REQUIRED' => ['Obbligatorio', 'Required', 'Pflicht', 'Obligatoire'],
            'DEV.RESPONSES' => ['Risposte', 'Responses', 'Antworten', 'Réponses'],
            'DEV.CURL' => ['Esempio con curl', 'Example with curl', 'Beispiel mit curl', 'Exemple avec curl'],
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
