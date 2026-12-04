<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the webhooks management page (WEBHOOKS.UI.*): endpoint table, create/edit drawer with the event checkbox
 * groups, one-time signing secret with copy, and the delivery log with expandable request / response inspection and retry.
 * The older WEBHOOKS.* keys (title, subtitle, statuses, tab names) stay where they are.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Protocol and product names (HTTP, HTTPS, URL, JSON, HMAC) stay untranslated.
 */
final class WebhooksUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return [
            'WEBHOOKS.UI.NEW_ENDPOINT' => ['Nuovo endpoint', 'New endpoint', 'Neuer Endpunkt', 'Nouveau point d’accès'],
            'WEBHOOKS.UI.EDIT_ENDPOINT' => ['Modifica endpoint', 'Edit endpoint', 'Endpunkt bearbeiten', 'Modifier le point d’accès'],
            'WEBHOOKS.UI.TAB_CATALOG' => ['Catalogo eventi', 'Event catalog', 'Ereigniskatalog', 'Catalogue d’événements'],
            'WEBHOOKS.UI.LOAD_ERROR' => ['Impossibile caricare i dati dei webhook.', 'Could not load the webhook data.', 'Die Webhook-Daten konnten nicht geladen werden.', 'Impossible de charger les données des webhooks.'],

            'WEBHOOKS.UI.COL_NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'WEBHOOKS.UI.COL_URL' => ['URL', 'URL', 'URL', 'URL'],
            'WEBHOOKS.UI.COL_EVENTS' => ['Eventi', 'Events', 'Ereignisse', 'Événements'],
            'WEBHOOKS.UI.COL_STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'WEBHOOKS.UI.COL_SECRET' => ['Segreto', 'Secret', 'Geheimnis', 'Secret'],
            'WEBHOOKS.UI.COL_FAILURES' => ['Errori consecutivi', 'Consecutive failures', 'Aufeinanderfolgende Fehler', 'Échecs consécutifs'],
            'WEBHOOKS.UI.COL_LAST_SUCCESS' => ['Ultimo successo', 'Last success', 'Letzter Erfolg', 'Dernier succès'],
            'WEBHOOKS.UI.COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'WEBHOOKS.UI.NEVER' => ['Mai', 'Never', 'Nie', 'Jamais'],
            'WEBHOOKS.UI.ENDPOINTS_EMPTY' => ['Nessun endpoint. Creane uno per ricevere gli eventi.', 'No endpoints yet. Create one to receive events.', 'Noch keine Endpunkte. Erstellen Sie einen, um Ereignisse zu empfangen.', 'Aucun point d’accès. Créez-en un pour recevoir les événements.'],
            'WEBHOOKS.UI.STATUS_ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'WEBHOOKS.UI.STATUS_DISABLED' => ['Disattivato', 'Disabled', 'Deaktiviert', 'Désactivé'],
            'WEBHOOKS.UI.DISABLED_REASON' => ['Motivo', 'Reason', 'Grund', 'Motif'],

            'WEBHOOKS.UI.FIELD_NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'WEBHOOKS.UI.FIELD_URL' => ['URL HTTPS di destinazione', 'Target HTTPS URL', 'HTTPS-Ziel-URL', 'URL HTTPS de destination'],
            'WEBHOOKS.UI.FIELD_URL_HINT' => ['Solo HTTPS. Gli indirizzi interni o privati non sono ammessi.', 'HTTPS only. Internal or private addresses are not allowed.', 'Nur HTTPS. Interne oder private Adressen sind nicht erlaubt.', 'HTTPS uniquement. Les adresses internes ou privées ne sont pas autorisées.'],
            'WEBHOOKS.UI.FIELD_DESCRIPTION' => ['Descrizione (facoltativa)', 'Description (optional)', 'Beschreibung (optional)', 'Description (facultative)'],
            'WEBHOOKS.UI.FIELD_EVENTS' => ['Eventi sottoscritti', 'Subscribed events', 'Abonnierte Ereignisse', 'Événements souscrits'],
            'WEBHOOKS.UI.EVENTS_HELP' => ['Scegli gli eventi da inviare a questo endpoint.', 'Choose the events to send to this endpoint.', 'Wählen Sie die Ereignisse, die an diesen Endpunkt gesendet werden.', 'Choisissez les événements à envoyer à ce point d’accès.'],
            'WEBHOOKS.UI.SELECT_ALL' => ['Seleziona tutti', 'Select all', 'Alle auswählen', 'Tout sélectionner'],
            'WEBHOOKS.UI.CLEAR_ALL' => ['Deseleziona tutti', 'Clear all', 'Alle abwählen', 'Tout désélectionner'],
            'WEBHOOKS.UI.EVENTS_SELECTED' => ['{count} eventi selezionati', '{count} events selected', '{count} Ereignisse ausgewählt', '{count} événements sélectionnés'],

            'WEBHOOKS.UI.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'WEBHOOKS.UI.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'WEBHOOKS.UI.CLOSE' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'WEBHOOKS.UI.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'WEBHOOKS.UI.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'WEBHOOKS.UI.DELETE_CONFIRM' => ['Eliminare l’endpoint? Lo storico delle consegne viene conservato secondo la retention.', 'Delete the endpoint? The delivery history is kept according to the retention policy.', 'Den Endpunkt löschen? Der Zustellverlauf wird gemäss Aufbewahrungsfrist behalten.', 'Supprimer le point d’accès ? L’historique des envois est conservé selon la politique de rétention.'],
            'WEBHOOKS.UI.ROTATE_CONFIRM' => ['Generare un nuovo segreto? Il precedente resta valido per un breve periodo di sovrapposizione.', 'Generate a new secret? The previous one stays valid for a short overlap period.', 'Ein neues Geheimnis erzeugen? Das bisherige bleibt für eine kurze Überlappungszeit gültig.', 'Générer un nouveau secret ? L’ancien reste valable pendant une courte période de chevauchement.'],

            'WEBHOOKS.UI.SECRET_TITLE' => ['Segreto di firma', 'Signing secret', 'Signaturgeheimnis', 'Secret de signature'],
            'WEBHOOKS.UI.SECRET_WARNING' => ['Copia ora il segreto: per sicurezza non verrà più mostrato. Serve a verificare la firma HMAC di ogni consegna.', 'Copy the secret now: for security it will not be shown again. It verifies the HMAC signature of every delivery.', 'Kopieren Sie das Geheimnis jetzt: Aus Sicherheitsgründen wird es nicht mehr angezeigt. Es dient zur Prüfung der HMAC-Signatur jeder Zustellung.', 'Copiez le secret maintenant : pour des raisons de sécurité il ne sera plus affiché. Il sert à vérifier la signature HMAC de chaque envoi.'],
            'WEBHOOKS.UI.SECRET_LABEL' => ['Segreto', 'Secret', 'Geheimnis', 'Secret'],
            'WEBHOOKS.UI.SHOW' => ['Mostra', 'Show', 'Anzeigen', 'Afficher'],
            'WEBHOOKS.UI.HIDE' => ['Nascondi', 'Hide', 'Verbergen', 'Masquer'],
            'WEBHOOKS.UI.COPY' => ['Copia', 'Copy', 'Kopieren', 'Copier'],
            'WEBHOOKS.UI.COPIED' => ['Copiato negli appunti', 'Copied to clipboard', 'In die Zwischenablage kopiert', 'Copié dans le presse-papiers'],

            'WEBHOOKS.UI.CREATED' => ['Endpoint creato', 'Endpoint created', 'Endpunkt erstellt', 'Point d’accès créé'],
            'WEBHOOKS.UI.SAVED' => ['Endpoint aggiornato', 'Endpoint updated', 'Endpunkt aktualisiert', 'Point d’accès mis à jour'],
            'WEBHOOKS.UI.DELETED' => ['Endpoint eliminato', 'Endpoint deleted', 'Endpunkt gelöscht', 'Point d’accès supprimé'],
            'WEBHOOKS.UI.ROTATED' => ['Segreto rigenerato', 'Secret rotated', 'Geheimnis erneuert', 'Secret renouvelé'],
            'WEBHOOKS.UI.TOGGLED' => ['Stato aggiornato', 'Status updated', 'Status aktualisiert', 'Statut mis à jour'],
            'WEBHOOKS.UI.TEST_QUEUED' => ['Evento di prova inviato: controlla l’esito nello storico consegne.', 'Test event sent: check the outcome in the delivery log.', 'Testereignis gesendet: Prüfen Sie das Ergebnis im Zustellprotokoll.', 'Événement de test envoyé : consultez le résultat dans le journal des envois.'],
            'WEBHOOKS.UI.REDELIVERED' => ['Consegna rimessa in coda', 'Delivery queued again', 'Zustellung erneut eingereiht', 'Envoi remis en file'],

            'WEBHOOKS.UI.DEL_COL_TIME' => ['Data e ora', 'Date and time', 'Datum und Zeit', 'Date et heure'],
            'WEBHOOKS.UI.DEL_COL_EVENT' => ['Evento', 'Event', 'Ereignis', 'Événement'],
            'WEBHOOKS.UI.DEL_COL_ENDPOINT' => ['Endpoint', 'Endpoint', 'Endpunkt', 'Point d’accès'],
            'WEBHOOKS.UI.DEL_COL_STATUS' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'WEBHOOKS.UI.DEL_COL_ATTEMPTS' => ['Tentativi', 'Attempts', 'Versuche', 'Tentatives'],
            'WEBHOOKS.UI.DEL_COL_HTTP' => ['HTTP', 'HTTP', 'HTTP', 'HTTP'],
            'WEBHOOKS.UI.DEL_COL_DURATION' => ['Latenza', 'Latency', 'Latenz', 'Latence'],
            'WEBHOOKS.UI.DEL_COL_ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'WEBHOOKS.UI.FILTER_ENDPOINT' => ['Filtra per endpoint', 'Filter by endpoint', 'Nach Endpunkt filtern', 'Filtrer par point d’accès'],
            'WEBHOOKS.UI.FILTER_STATUS' => ['Filtra per esito', 'Filter by outcome', 'Nach Ergebnis filtern', 'Filtrer par résultat'],
            'WEBHOOKS.UI.FILTER_EVENT' => ['Filtra per evento', 'Filter by event', 'Nach Ereignis filtern', 'Filtrer par événement'],
            'WEBHOOKS.UI.DELIVERIES_EMPTY' => ['Nessuna consegna registrata.', 'No deliveries recorded yet.', 'Noch keine Zustellungen protokolliert.', 'Aucun envoi enregistré.'],
            'WEBHOOKS.UI.TEST_BADGE' => ['Prova', 'Test', 'Test', 'Test'],
            'WEBHOOKS.UI.RETRY' => ['Riprova', 'Retry', 'Erneut senden', 'Réessayer'],
            'WEBHOOKS.UI.RETRY_CONFIRM' => ['Rimettere in coda questa consegna?', 'Queue this delivery again?', 'Diese Zustellung erneut einreihen?', 'Remettre cet envoi en file ?'],
            'WEBHOOKS.UI.REQUEST_PAYLOAD' => ['Richiesta inviata (JSON)', 'Request sent (JSON)', 'Gesendete Anfrage (JSON)', 'Requête envoyée (JSON)'],
            'WEBHOOKS.UI.ATTEMPTS_LOG' => ['Tentativi e risposte', 'Attempts and responses', 'Versuche und Antworten', 'Tentatives et réponses'],
            'WEBHOOKS.UI.ATT_COL_NUMBER' => ['N.', 'No.', 'Nr.', 'N°'],
            'WEBHOOKS.UI.ATT_COL_RESULT' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'WEBHOOKS.UI.ATT_COL_CODE' => ['Codice HTTP', 'HTTP code', 'HTTP-Code', 'Code HTTP'],
            'WEBHOOKS.UI.ATT_COL_DURATION' => ['Durata', 'Duration', 'Dauer', 'Durée'],
            'WEBHOOKS.UI.ATT_COL_ERROR' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'WEBHOOKS.UI.ATT_COL_RESPONSE' => ['Risposta (estratto)', 'Response (excerpt)', 'Antwort (Auszug)', 'Réponse (extrait)'],
            'WEBHOOKS.UI.ATT_OK' => ['Riuscito', 'Succeeded', 'Erfolgreich', 'Réussi'],
            'WEBHOOKS.UI.ATT_FAILED' => ['Fallito', 'Failed', 'Fehlgeschlagen', 'Échoué'],
            'WEBHOOKS.UI.NO_ATTEMPTS' => ['Nessun tentativo ancora.', 'No attempt yet.', 'Noch kein Versuch.', 'Aucune tentative pour l’instant.'],

            'WEBHOOKS.UI.CATALOG_HINT' => ['Eventi che l’applicazione genera e i campi del loro payload.', 'Events the application raises and the fields of their payload.', 'Ereignisse, die die Anwendung auslöst, und die Felder ihrer Nutzdaten.', 'Événements émis par l’application et champs de leur charge utile.'],
            'WEBHOOKS.UI.CATALOG_FIELDS' => ['Campi del payload', 'Payload fields', 'Felder der Nutzdaten', 'Champs de la charge utile'],
            'WEBHOOKS.UI.SIGNATURE_TITLE' => ['Verifica della firma', 'Signature verification', 'Signaturprüfung', 'Vérification de la signature'],
            'WEBHOOKS.UI.SIGNATURE_HINT' => ['Ogni consegna è firmata con HMAC-SHA256 e il segreto dell’endpoint. Intestazioni:', 'Every delivery is signed with HMAC-SHA256 and the secret of the endpoint. Headers:', 'Jede Zustellung wird mit HMAC-SHA256 und dem Geheimnis des Endpunkts signiert. Header:', 'Chaque envoi est signé en HMAC-SHA256 avec le secret du point d’accès. En-têtes :'],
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
