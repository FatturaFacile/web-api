<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the collaboration workspace (Mod 120): the page "Integrations → Collaboration & Calendars" with the workspace hub of the administrators
 * (Microsoft Teams, Slack, Google Workspace), the personal accounts and the Outlook / Google calendar bindings with their privacy notice, the delivery log of
 * the approval cards and the OAuth callback page. Keys live in the group COLLAB_WS_UI so they never collide with the API texts of COLLAB_WS.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Product names and acronyms (Microsoft Teams, Entra ID, Slack, Google Workspace, Outlook, Copilot, GDPR, nLPD) stay untranslated.
 */
final class CollaborationWorkspaceUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::page(),
            self::hub(),
            self::accounts(),
            self::calendar(),
            self::log(),
            self::common(),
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
            'NAV.COLLABORATION_WORKSPACE' => ['Collaborazione e calendari', 'Collaboration & Calendars', 'Zusammenarbeit und Kalender', 'Collaboration et calendriers'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function page(): array
    {
        return [
            'COLLAB_WS_UI.PAGE.TITLE' => ['Collaborazione e calendari', 'Collaboration & Calendars', 'Zusammenarbeit und Kalender', 'Collaboration et calendriers'],
            'COLLAB_WS_UI.PAGE.SUBTITLE' => ['Approva dalle chat di Microsoft Teams e Slack, chiedi al Copilot e sincronizza i calendari Outlook e Google.', 'Approve from Microsoft Teams and Slack chats, ask the Copilot and synchronise your Outlook and Google calendars.', 'Genehmigen Sie in Microsoft Teams und Slack, fragen Sie den Copilot und synchronisieren Sie Ihre Outlook- und Google-Kalender.', 'Approuvez depuis Microsoft Teams et Slack, interrogez le Copilot et synchronisez vos calendriers Outlook et Google.'],
            'COLLAB_WS_UI.PAGE.TAB_WORKSPACES' => ['Workspace aziendali', 'Company workspaces', 'Firmen-Workspaces', 'Espaces de travail de l\'entreprise'],
            'COLLAB_WS_UI.PAGE.TAB_PERSONAL' => ['Account e calendari personali', 'Personal accounts & calendars', 'Persönliche Konten und Kalender', 'Comptes et calendriers personnels'],
            'COLLAB_WS_UI.PAGE.TAB_LOG' => ['Registro schede di approvazione', 'Approval card log', 'Protokoll der Genehmigungskarten', 'Journal des cartes d\'approbation'],
            'COLLAB_WS_UI.CALLBACK.FAILED' => ['Collegamento non riuscito', 'The connection failed', 'Verbindung fehlgeschlagen', 'La connexion a échoué'],
            'COLLAB_WS_UI.CALLBACK.BACK' => ['Torna alle integrazioni', 'Back to integrations', 'Zurück zu den Integrationen', 'Retour aux intégrations'],
            'COLLAB_WS_UI.CALLBACK.WORKING' => ['Completo il collegamento…', 'Completing the connection…', 'Verbindung wird abgeschlossen…', 'Finalisation de la connexion…'],
            'COLLAB_WS_UI.CALLBACK.INVALID' => ['Il collegamento è scaduto o non è valido. Riprova dall\'inizio.', 'The connection expired or is not valid. Start again.', 'Die Verbindung ist abgelaufen oder ungültig. Beginnen Sie von vorn.', 'La connexion a expiré ou n\'est pas valide. Recommencez.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function hub(): array
    {
        return [
            'COLLAB_WS_UI.PLATFORM.MICROSOFT_TEAMS_ENTRA_GRAPH' => ['Microsoft Teams (Entra ID / Graph)', 'Microsoft Teams (Entra ID / Graph)', 'Microsoft Teams (Entra ID / Graph)', 'Microsoft Teams (Entra ID / Graph)'],
            'COLLAB_WS_UI.PLATFORM.SLACK_APP' => ['Slack', 'Slack', 'Slack', 'Slack'],
            'COLLAB_WS_UI.PLATFORM.GOOGLE_WORKSPACE' => ['Google Workspace', 'Google Workspace', 'Google Workspace', 'Google Workspace'],
            'COLLAB_WS_UI.PLATFORM_DESC.MICROSOFT_TEAMS_ENTRA_GRAPH' => ['Schede di approvazione, anteprime dei link e Copilot in Teams, più il calendario Outlook 365.', 'Approval cards, link previews and the Copilot in Teams, plus the Outlook 365 calendar.', 'Genehmigungskarten, Link-Vorschauen und Copilot in Teams sowie der Outlook-365-Kalender.', 'Cartes d\'approbation, aperçus de liens et Copilot dans Teams, plus le calendrier Outlook 365.'],
            'COLLAB_WS_UI.PLATFORM_DESC.SLACK_APP' => ['Messaggi di approvazione con pulsanti, anteprime dei link e Copilot in Slack.', 'Approval messages with buttons, link previews and the Copilot in Slack.', 'Genehmigungsnachrichten mit Schaltflächen, Link-Vorschauen und Copilot in Slack.', 'Messages d\'approbation avec boutons, aperçus de liens et Copilot dans Slack.'],
            'COLLAB_WS_UI.PLATFORM_DESC.GOOGLE_WORKSPACE' => ['Sincronizzazione di Google Calendar con appuntamenti, interventi, assenze e scadenze fiscali.', 'Google Calendar sync with meetings, site visits, absences and tax deadlines.', 'Google-Kalender-Synchronisierung mit Terminen, Einsätzen, Abwesenheiten und Steuerfristen.', 'Synchronisation de Google Agenda avec rendez-vous, interventions, absences et échéances fiscales.'],
            'COLLAB_WS_UI.STATUS.CONNECTED' => ['Collegato', 'Connected', 'Verbunden', 'Connecté'],
            'COLLAB_WS_UI.STATUS.FAILING' => ['Connessione con errori', 'Connection failing', 'Verbindung fehlerhaft', 'Connexion en erreur'],
            'COLLAB_WS_UI.STATUS.NOT_CONNECTED' => ['Non collegato', 'Not connected', 'Nicht verbunden', 'Non connecté'],
            'COLLAB_WS_UI.HUB.NOT_CONFIGURED' => ['Questa piattaforma non è ancora disponibile su questa installazione.', 'This platform is not available on this installation yet.', 'Diese Plattform ist auf dieser Installation noch nicht verfügbar.', 'Cette plateforme n\'est pas encore disponible sur cette installation.'],
            'COLLAB_WS_UI.HUB.WORKSPACE' => ['Workspace', 'Workspace', 'Workspace', 'Espace de travail'],
            'COLLAB_WS_UI.HUB.EXTERNAL_ID' => ['ID tenant / workspace', 'Tenant / workspace ID', 'Tenant-/Workspace-ID', 'ID du tenant / espace de travail'],
            'COLLAB_WS_UI.HUB.LAST_CHECK' => ['Ultima verifica', 'Last health check', 'Letzte Prüfung', 'Dernière vérification'],
            'COLLAB_WS_UI.HUB.NEVER' => ['Mai', 'Never', 'Nie', 'Jamais'],
            'COLLAB_WS_UI.HUB.ALERTS_CHANNEL' => ['Canale per le notifiche', 'Notifications channel', 'Kanal für Benachrichtigungen', 'Canal de notifications'],
            'COLLAB_WS_UI.HUB.ALERTS_CHANNEL_PLACEHOLDER' => ['Scegli un canale', 'Choose a channel', 'Kanal wählen', 'Choisissez un canal'],
            'COLLAB_WS_UI.HUB.CHECK_HEALTH' => ['Verifica connessione', 'Check connection', 'Verbindung prüfen', 'Vérifier la connexion'],
            'COLLAB_WS_UI.HUB.CONNECT' => ['Collega', 'Connect', 'Verbinden', 'Connecter'],
            'COLLAB_WS_UI.HUB.DISCONNECT' => ['Scollega', 'Disconnect', 'Trennen', 'Déconnecter'],
            'COLLAB_WS_UI.HUB.DISCONNECT_TITLE' => ['Scollegare il workspace?', 'Disconnect the workspace?', 'Workspace trennen?', 'Déconnecter l\'espace de travail ?'],
            'COLLAB_WS_UI.HUB.DISCONNECT_WARNING' => ['I token vengono cancellati, i collegamenti personali e i calendari di questa piattaforma vengono rimossi e le schede in attesa si chiudono. Le approvazioni restano aperte in FatturaFacile.', 'The tokens are erased, the personal links and calendars of this platform are removed and the pending cards are closed. The approvals stay open in FatturaFacile.', 'Die Tokens werden gelöscht, die persönlichen Verknüpfungen und Kalender dieser Plattform entfernt und offene Karten geschlossen. Die Genehmigungen bleiben in FatturaFacile offen.', 'Les jetons sont effacés, les liens personnels et calendriers de cette plateforme sont supprimés et les cartes en attente sont fermées. Les approbations restent ouvertes dans FatturaFacile.'],
            'COLLAB_WS_UI.HUB.CONNECT_FAILED' => ['Impossibile avviare il collegamento.', 'The connection could not be started.', 'Die Verbindung konnte nicht gestartet werden.', 'La connexion n\'a pas pu être démarrée.'],
            'COLLAB_WS_UI.HUB.DISCONNECTED' => ['Workspace scollegato.', 'Workspace disconnected.', 'Workspace getrennt.', 'Espace de travail déconnecté.'],
            'COLLAB_WS_UI.HUB.HEALTH_OK' => ['La connessione funziona.', 'The connection works.', 'Die Verbindung funktioniert.', 'La connexion fonctionne.'],
            'COLLAB_WS_UI.HUB.HEALTH_FAILING' => ['La connessione presenta errori: ricollega il workspace.', 'The connection has errors: connect the workspace again.', 'Die Verbindung hat Fehler: Verbinden Sie den Workspace erneut.', 'La connexion présente des erreurs : reconnectez l\'espace de travail.'],
            'COLLAB_WS_UI.HUB.CHANNELS_FAILED' => ['Impossibile caricare i canali.', 'The channels could not be loaded.', 'Die Kanäle konnten nicht geladen werden.', 'Les canaux n\'ont pas pu être chargés.'],
            'COLLAB_WS_UI.HUB.CHANNEL_SAVED' => ['Canale salvato.', 'Channel saved.', 'Kanal gespeichert.', 'Canal enregistré.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function accounts(): array
    {
        return [
            'COLLAB_WS_UI.ACCOUNTS.TITLE' => ['I miei account', 'My accounts', 'Meine Konten', 'Mes comptes'],
            'COLLAB_WS_UI.ACCOUNTS.PLATFORM' => ['Piattaforma', 'Platform', 'Plattform', 'Plateforme'],
            'COLLAB_WS_UI.ACCOUNTS.ACCOUNT' => ['Account', 'Account', 'Konto', 'Compte'],
            'COLLAB_WS_UI.ACCOUNTS.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'COLLAB_WS_UI.ACCOUNTS.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'COLLAB_WS_UI.ACCOUNTS.LINKED' => ['Collegato', 'Linked', 'Verknüpft', 'Associé'],
            'COLLAB_WS_UI.ACCOUNTS.NOT_LINKED' => ['Non collegato', 'Not linked', 'Nicht verknüpft', 'Non associé'],
            'COLLAB_WS_UI.ACCOUNTS.WORKSPACE_MISSING' => ['Il workspace non è collegato dall\'azienda', 'The company has not connected the workspace', 'Der Workspace ist vom Unternehmen nicht verbunden', 'L\'entreprise n\'a pas connecté l\'espace de travail'],
            'COLLAB_WS_UI.ACCOUNTS.LINK' => ['Collega il mio account', 'Link my account', 'Mein Konto verknüpfen', 'Associer mon compte'],
            'COLLAB_WS_UI.ACCOUNTS.UNLINK' => ['Scollega', 'Unlink', 'Trennen', 'Dissocier'],
            'COLLAB_WS_UI.ACCOUNTS.CONFIRM_UNLINK' => ['Scollegare l\'account? Smetterai di ricevere le schede di approvazione e il calendario collegato verrà rimosso.', 'Unlink the account? You will stop receiving approval cards and the calendar bound to it is removed.', 'Konto trennen? Sie erhalten keine Genehmigungskarten mehr und der verbundene Kalender wird entfernt.', 'Dissocier le compte ? Vous ne recevrez plus de cartes d\'approbation et le calendrier associé sera supprimé.'],
            'COLLAB_WS_UI.ACCOUNTS.LINK_FAILED' => ['Impossibile avviare il collegamento dell\'account.', 'The account link could not be started.', 'Die Kontoverknüpfung konnte nicht gestartet werden.', 'L\'association du compte n\'a pas pu être démarrée.'],
            'COLLAB_WS_UI.ACCOUNTS.UNLINKED' => ['Account scollegato.', 'Account unlinked.', 'Konto getrennt.', 'Compte dissocié.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function calendar(): array
    {
        return [
            'COLLAB_WS_UI.CALENDAR.TITLE' => ['Sincronizzazione calendari', 'Calendar sync', 'Kalendersynchronisierung', 'Synchronisation des calendriers'],
            'COLLAB_WS_UI.CALENDAR.ADD' => ['Collega un calendario', 'Bind a calendar', 'Kalender verbinden', 'Associer un calendrier'],
            'COLLAB_WS_UI.CALENDAR.LINK_FIRST' => ['Collega prima il tuo account Microsoft o Google.', 'Link your Microsoft or Google account first.', 'Verknüpfen Sie zuerst Ihr Microsoft- oder Google-Konto.', 'Associez d\'abord votre compte Microsoft ou Google.'],
            'COLLAB_WS_UI.CALENDAR.EMPTY' => ['Nessun calendario collegato', 'No calendar bound yet', 'Noch kein Kalender verbunden', 'Aucun calendrier associé'],
            'COLLAB_WS_UI.CALENDAR.ERROR' => ['Errore', 'Error', 'Fehler', 'Erreur'],
            'COLLAB_WS_UI.CALENDAR.SYNCED' => ['Sincronizzato', 'Synced', 'Synchronisiert', 'Synchronisé'],
            'COLLAB_WS_UI.CALENDAR.NEVER_SYNCED' => ['Mai sincronizzato', 'Never synced', 'Nie synchronisiert', 'Jamais synchronisé'],
            'COLLAB_WS_UI.CALENDAR.DIRECTION' => ['Direzione', 'Direction', 'Richtung', 'Sens'],
            'COLLAB_WS_UI.CALENDAR.LAST_SYNCED' => ['Ultima sincronizzazione', 'Last synced', 'Zuletzt synchronisiert', 'Dernière synchronisation'],
            'COLLAB_WS_UI.CALENDAR.SYNC_NOW' => ['Sincronizza ora', 'Sync now', 'Jetzt synchronisieren', 'Synchroniser maintenant'],
            'COLLAB_WS_UI.CALENDAR.CONFIRM_REMOVE' => ['Rimuovere il collegamento? Gli eventi già presenti nel calendario restano.', 'Remove the binding? The events already in the calendar stay.', 'Verbindung entfernen? Die bereits im Kalender vorhandenen Termine bleiben.', 'Supprimer l\'association ? Les événements déjà présents dans le calendrier restent.'],
            'COLLAB_WS_UI.CALENDAR.REMOVE' => ['Rimuovi', 'Remove', 'Entfernen', 'Supprimer'],
            'COLLAB_WS_UI.CALENDAR.PROVIDER' => ['Provider', 'Provider', 'Anbieter', 'Fournisseur'],
            'COLLAB_WS_UI.CALENDAR.TARGET' => ['Calendario di destinazione', 'Target calendar', 'Zielkalender', 'Calendrier cible'],
            'COLLAB_WS_UI.CALENDAR.CREATED' => ['Calendario collegato.', 'Calendar bound.', 'Kalender verbunden.', 'Calendrier associé.'],
            'COLLAB_WS_UI.CALENDAR.SYNC_DONE' => ['Sincronizzazione eseguita.', 'Synchronisation finished.', 'Synchronisierung abgeschlossen.', 'Synchronisation terminée.'],
            'COLLAB_WS_UI.CALENDAR.REMOVED' => ['Collegamento rimosso.', 'Binding removed.', 'Verbindung entfernt.', 'Association supprimée.'],
            'COLLAB_WS_UI.CALENDAR.UPDATED' => ['Impostazioni salvate.', 'Settings saved.', 'Einstellungen gespeichert.', 'Paramètres enregistrés.'],
            'COLLAB_WS_UI.CALENDAR.LOAD_FAILED' => ['Impossibile caricare i calendari dell\'account.', 'The calendars of the account could not be loaded.', 'Die Kalender des Kontos konnten nicht geladen werden.', 'Les calendriers du compte n\'ont pas pu être chargés.'],
            'COLLAB_WS_UI.PROVIDER.MICROSOFT_GRAPH_OUTLOOK' => ['Outlook 365', 'Outlook 365', 'Outlook 365', 'Outlook 365'],
            'COLLAB_WS_UI.PROVIDER.GOOGLE_CALENDAR' => ['Google Calendar', 'Google Calendar', 'Google Calendar', 'Google Agenda'],
            'COLLAB_WS_UI.DIRECTION.BI_DIRECTIONAL' => ['Bidirezionale', 'Bi-directional', 'Bidirektional', 'Bidirectionnel'],
            'COLLAB_WS_UI.DIRECTION.ERP_TO_CALENDAR_ONLY' => ['Solo da ERP al calendario', 'ERP to calendar only', 'Nur ERP zum Kalender', 'De l\'ERP vers le calendrier uniquement'],
            'COLLAB_WS_UI.SYNC.CRM_MEETINGS' => ['Appuntamenti CRM', 'CRM meetings', 'CRM-Termine', 'Rendez-vous CRM'],
            'COLLAB_WS_UI.SYNC.FIELD_SERVICE_VISITS' => ['Interventi di assistenza sul campo', 'Field service visits', 'Serviceeinsätze vor Ort', 'Interventions de service sur site'],
            'COLLAB_WS_UI.SYNC.APPROVED_LEAVES' => ['Assenze approvate', 'Approved leaves', 'Genehmigte Abwesenheiten', 'Absences approuvées'],
            'COLLAB_WS_UI.SYNC.TAX_DEADLINES' => ['Scadenze fiscali', 'Tax deadlines', 'Steuerfristen', 'Échéances fiscales'],
            'COLLAB_WS_UI.PRIVACY.TITLE' => ['Informativa privacy (GDPR / nLPD)', 'Privacy notice (GDPR / nLPD)', 'Datenschutzhinweis (DSGVO / nDSG)', 'Avis de confidentialité (RGPD / nLPD)'],
            'COLLAB_WS_UI.PRIVACY.BODY' => ['Le assenze approvate vengono pubblicate nei calendari esterni solo come blocco anonimo «Assente / Out of Office», sempre come occupato. Il tipo di assenza (malattia, infortunio, maternità…), i motivi, le note e i riferimenti medici o assicurativi non lasciano mai FatturaFacile.', 'Approved absences are published to external calendars only as an anonymous "Out of Office" block, always shown as busy. The kind of absence (sickness, accident, maternity…), the reasons, the notes and the medical or insurance references never leave FatturaFacile.', 'Genehmigte Abwesenheiten werden in externen Kalendern nur als anonymer Block «Abwesend / Out of Office» veröffentlicht und immer als beschäftigt angezeigt. Art der Abwesenheit (Krankheit, Unfall, Mutterschaft…), Gründe, Notizen sowie medizinische oder Versicherungsangaben verlassen FatturaFacile nie.', 'Les absences approuvées ne sont publiées dans les calendriers externes que sous la forme d\'un bloc anonyme « Absent(e) / Out of Office », toujours affiché comme occupé. Le type d\'absence (maladie, accident, maternité…), les motifs, les notes et les références médicales ou d\'assurance ne quittent jamais FatturaFacile.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function log(): array
    {
        return [
            'COLLAB_WS_UI.LOG.PLATFORM' => ['Piattaforma', 'Platform', 'Plattform', 'Plateforme'],
            'COLLAB_WS_UI.LOG.STATE' => ['Stato della scheda', 'Card state', 'Kartenstatus', 'État de la carte'],
            'COLLAB_WS_UI.LOG.SENT' => ['Inviata il', 'Sent', 'Gesendet', 'Envoyée le'],
            'COLLAB_WS_UI.LOG.RECIPIENT' => ['Destinatario', 'Recipient', 'Empfänger', 'Destinataire'],
            'COLLAB_WS_UI.LOG.ACTIONED' => ['Azione del', 'Actioned', 'Bearbeitet', 'Traitée le'],
            'COLLAB_WS_UI.LOG.COMMENT' => ['Commento', 'Comment', 'Kommentar', 'Commentaire'],
            'COLLAB_WS_UI.CARD_STATE.PENDING_ACTION' => ['In attesa', 'Pending action', 'Ausstehend', 'En attente'],
            'COLLAB_WS_UI.CARD_STATE.APPROVED_IN_CHAT' => ['Approvata in chat', 'Approved in chat', 'Im Chat genehmigt', 'Approuvée dans le chat'],
            'COLLAB_WS_UI.CARD_STATE.REJECTED_IN_CHAT' => ['Rifiutata in chat', 'Rejected in chat', 'Im Chat abgelehnt', 'Refusée dans le chat'],
            'COLLAB_WS_UI.CARD_STATE.EXPIRED' => ['Scaduta', 'Expired', 'Abgelaufen', 'Expirée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function common(): array
    {
        return [
            'COLLAB_WS_UI.COMMON.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'COLLAB_WS_UI.COMMON.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'COLLAB_WS_UI.COMMON.ERROR' => ['Operazione non riuscita. Riprova.', 'The operation failed. Try again.', 'Der Vorgang ist fehlgeschlagen. Versuchen Sie es erneut.', 'L\'opération a échoué. Réessayez.'],
            'COLLAB_WS_UI.COMMON.REFRESH' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
        ];
    }
}
