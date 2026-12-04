<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the hands-free voice assistants (Mod 121): the menu, the settings with the linked surfaces, the Voice PIN dialog, the intent permission
 * matrix, the account linking instructions and consent page, the audit viewer, and the browser console with the pick-by-voice mode.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical acronyms (PIN, OAuth, PKCE, SSML, Alexa, Google, Siri) stay untranslated. Placeholders are single curly braces (ICU style): {minutes}, {min}.
 */
final class VoiceAssistantUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::platforms(),
            self::intents(),
            self::settings(),
            self::linkings(),
            self::pin(),
            self::permissions(),
            self::setup(),
            self::logs(),
            self::console(),
            self::pick(),
            self::consent(),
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
            'NAV.VOICE_ASSISTANT' => ['Assistenti vocali', 'Voice assistants', 'Sprachassistenten', 'Assistants vocaux'],
            'NAV.VOICE_ASSISTANT_CONSOLE' => ['Console vocale', 'Voice console', 'Sprachkonsole', 'Console vocale'],
            'NAV.VOICE_ASSISTANT_PICK' => ['Pick-by-voice', 'Pick-by-voice', 'Pick-by-Voice', 'Pick-by-voice'],
            'NAV.VOICE_ASSISTANT_LOGS' => ['Registro comandi vocali', 'Voice command log', 'Sprachbefehl-Protokoll', 'Journal des commandes vocales'],
            'NAV.VOICE_ASSISTANT_SETTINGS' => ['Impostazioni assistenti vocali', 'Voice assistant settings', 'Einstellungen der Sprachassistenten', 'Paramètres des assistants vocaux'],
            'NAV.VOICE_ASSISTANT_LINK' => ['Collega account vocale', 'Link a voice account', 'Sprachkonto verknüpfen', 'Associer un compte vocal'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function platforms(): array
    {
        return [
            'VOICE.PLATFORM.AMAZON_ALEXA_SKILL' => ['Amazon Alexa', 'Amazon Alexa', 'Amazon Alexa', 'Amazon Alexa'],
            'VOICE.PLATFORM.GOOGLE_ASSISTANT_ACTION' => ['Google Assistant', 'Google Assistant', 'Google Assistant', 'Google Assistant'],
            'VOICE.PLATFORM.APPLE_SIRI_APP_SHORTCUTS' => ['Comandi Siri', 'Siri Shortcuts', 'Siri-Kurzbefehle', 'Raccourcis Siri'],
            'VOICE.PLATFORM.IN_APP_VOICE_WEBRTC' => ['Voce nell\'app e nel browser', 'In-app and browser voice', 'Sprache in App und Browser', 'Voix dans l\'app et le navigateur'],
            'VOICE.LOCALE.IT_IT' => ['Italiano (Italia)', 'Italian (Italy)', 'Italienisch (Italien)', 'Italien (Italie)'],
            'VOICE.LOCALE.IT_CH' => ['Italiano (Svizzera)', 'Italian (Switzerland)', 'Italienisch (Schweiz)', 'Italien (Suisse)'],
            'VOICE.LOCALE.DE_CH' => ['Tedesco (Svizzera)', 'German (Switzerland)', 'Deutsch (Schweiz)', 'Allemand (Suisse)'],
            'VOICE.LOCALE.FR_CH' => ['Francese (Svizzera)', 'French (Switzerland)', 'Französisch (Schweiz)', 'Français (Suisse)'],
            'VOICE.LOCALE.EN_US' => ['Inglese (Stati Uniti)', 'English (United States)', 'Englisch (USA)', 'Anglais (États-Unis)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function intents(): array
    {
        return [
            'VOICE.INTENT.EXECUTIVE_MORNING_BRIEFING' => ['Riepilogo del mattino', 'Morning briefing', 'Morgenbriefing', 'Point du matin'],
            'VOICE.INTENT.CHECK_CASH_LIQUIDITY' => ['Liquidità', 'Liquidity', 'Liquidität', 'Liquidité'],
            'VOICE.INTENT.CHECK_MONTHLY_REVENUE' => ['Fatturato del mese', 'Monthly revenue', 'Monatsumsatz', 'Chiffre d\'affaires du mois'],
            'VOICE.INTENT.CHECK_OVERDUE_INVOICES' => ['Fatture scadute', 'Overdue invoices', 'Überfällige Rechnungen', 'Factures échues'],
            'VOICE.INTENT.CLOCK_IN_OUT_ATTENDANCE' => ['Timbratura entrata e uscita', 'Clock in and out', 'Ein- und Ausstempeln', 'Pointage arrivée et départ'],
            'VOICE.INTENT.START_JOB_ORDER_TIMER' => ['Avvia timer commessa', 'Start job order timer', 'Auftragstimer starten', 'Démarrer le chronomètre de commande'],
            'VOICE.INTENT.STOP_JOB_ORDER_TIMER' => ['Ferma timer commessa', 'Stop job order timer', 'Auftragstimer stoppen', 'Arrêter le chronomètre de commande'],
            'VOICE.INTENT.LOG_JOB_ORDER_HOURS' => ['Registra ore su commessa', 'Log hours on a job order', 'Stunden auf Auftrag buchen', 'Saisir des heures sur une commande'],
            'VOICE.INTENT.CREATE_CRM_VISIT_NOTE' => ['Nota di visita CRM', 'CRM visit note', 'CRM-Besuchsnotiz', 'Note de visite CRM'],
            'VOICE.INTENT.CREATE_FIELD_SERVICE_REPORT_NOTE' => ['Nota di intervento (rapportino)', 'Service report note', 'Servicenotiz (Rapport)', 'Note d\'intervention (rapport)'],
            'VOICE.INTENT.CHECK_ITEM_STOCK_AVAILABILITY' => ['Disponibilità articolo', 'Item availability', 'Artikelverfügbarkeit', 'Disponibilité d\'un article'],
            'VOICE.INTENT.GET_NEXT_PICK_BY_VOICE_TASK' => ['Prossimo prelievo', 'Next pick', 'Nächste Kommission', 'Prochain prélèvement'],
            'VOICE.INTENT.CONFIRM_PICK_BY_VOICE_TASK' => ['Conferma prelievo', 'Confirm pick', 'Entnahme bestätigen', 'Confirmer le prélèvement'],
            'VOICE.INTENT.VERIFY_SPOKEN_SECURITY_PIN' => ['Verifica PIN vocale', 'Voice PIN check', 'Sprach-PIN prüfen', 'Vérification du code PIN vocal'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function settings(): array
    {
        return [
            'VOICE.SETTINGS.TITLE' => ['Assistenti vocali', 'Voice assistants', 'Sprachassistenten', 'Assistants vocaux'],
            'VOICE.SETTINGS.SUBTITLE' => ['Collega Alexa, Google Assistant, i comandi Siri e la console vocale, imposta il tuo PIN vocale e scegli quali comandi sono consentiti.', 'Link Alexa, Google Assistant, Siri Shortcuts and the voice console, set your voice PIN and choose which commands are allowed.', 'Verknüpfen Sie Alexa, Google Assistant, Siri-Kurzbefehle und die Sprachkonsole, legen Sie Ihre Sprach-PIN fest und wählen Sie die erlaubten Befehle.', 'Associez Alexa, Google Assistant, les raccourcis Siri et la console vocale, définissez votre code PIN vocal et choisissez les commandes autorisées.'],
            'VOICE.SETTINGS.TAB_DEVICES' => ['Dispositivi collegati', 'Linked devices', 'Verknüpfte Geräte', 'Appareils associés'],
            'VOICE.SETTINGS.TAB_SETUP' => ['Collegamento account', 'Account linking', 'Kontoverknüpfung', 'Association de compte'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function linkings(): array
    {
        return [
            'VOICE.LINKINGS.ADD' => ['Collega un dispositivo', 'Link a device', 'Gerät verknüpfen', 'Associer un appareil'],
            'VOICE.LINKINGS.PLATFORM' => ['Piattaforma', 'Platform', 'Plattform', 'Plateforme'],
            'VOICE.LINKINGS.NAME' => ['Nome', 'Name', 'Name', 'Nom'],
            'VOICE.LINKINGS.LOCALE' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'VOICE.LINKINGS.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'VOICE.LINKINGS.PIN' => ['PIN vocale', 'Voice PIN', 'Sprach-PIN', 'Code PIN vocal'],
            'VOICE.LINKINGS.LAST_USED' => ['Ultimo utilizzo', 'Last used', 'Zuletzt verwendet', 'Dernière utilisation'],
            'VOICE.LINKINGS.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'VOICE.LINKINGS.NEVER' => ['Mai', 'Never', 'Nie', 'Jamais'],
            'VOICE.LINKINGS.ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'VOICE.LINKINGS.REVOKED' => ['Scollegato', 'Unlinked', 'Getrennt', 'Dissocié'],
            'VOICE.LINKINGS.EMPTY' => ['Nessun dispositivo collegato.', 'No linked devices.', 'Keine verknüpften Geräte.', 'Aucun appareil associé.'],
            'VOICE.LINKINGS.PIN_SET' => ['Impostato', 'Set', 'Festgelegt', 'Défini'],
            'VOICE.LINKINGS.PIN_NOT_SET' => ['Non impostato', 'Not set', 'Nicht festgelegt', 'Non défini'],
            'VOICE.LINKINGS.PIN_LOCKED' => ['Bloccato ancora {minutes} min', 'Locked for {minutes} more min', 'Noch {minutes} Min. gesperrt', 'Bloqué encore {minutes} min'],
            'VOICE.LINKINGS.SET_PIN' => ['PIN', 'PIN', 'PIN', 'PIN'],
            'VOICE.LINKINGS.PERMISSIONS' => ['Comandi consentiti', 'Allowed commands', 'Erlaubte Befehle', 'Commandes autorisées'],
            'VOICE.LINKINGS.REVOKE' => ['Scollega', 'Unlink', 'Trennen', 'Dissocier'],
            'VOICE.LINKINGS.CONFIRM_REVOKE' => ['Scollegare questo dispositivo? I suoi accessi smettono di funzionare subito.', 'Unlink this device? Its access stops working at once.', 'Dieses Gerät trennen? Sein Zugang funktioniert sofort nicht mehr.', 'Dissocier cet appareil ? Son accès cesse de fonctionner immédiatement.'],
            'VOICE.LINKINGS.REVOKED_OK' => ['Dispositivo scollegato.', 'Device unlinked.', 'Gerät getrennt.', 'Appareil dissocié.'],
            'VOICE.LINKINGS.LINK_TITLE' => ['Collega un dispositivo vocale', 'Link a voice device', 'Sprachgerät verknüpfen', 'Associer un appareil vocal'],
            'VOICE.LINKINGS.LINK_CONTINUE' => ['Continua', 'Continue', 'Weiter', 'Continuer'],
            'VOICE.LINKINGS.LINK_DONE' => ['Fatto', 'Done', 'Fertig', 'Terminé'],
            'VOICE.LINKINGS.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'VOICE.LINKINGS.LINKED_OK' => ['Dispositivo collegato.', 'Device linked.', 'Gerät verknüpft.', 'Appareil associé.'],
            'VOICE.LINKINGS.LOAD_ERROR' => ['Impossibile caricare i dispositivi collegati.', 'The linked devices could not be loaded.', 'Die verknüpften Geräte konnten nicht geladen werden.', 'Impossible de charger les appareils associés.'],
            'VOICE.LINKINGS.SAVE_ERROR' => ['Operazione non riuscita.', 'The operation failed.', 'Der Vorgang ist fehlgeschlagen.', 'L\'opération a échoué.'],
            'VOICE.PAIRING.OAUTH_TITLE' => ['Collegamento tramite l\'app della piattaforma', 'Link through the platform app', 'Verknüpfung über die App der Plattform', 'Association via l\'application de la plateforme'],
            'VOICE.PAIRING.OAUTH_INFO' => ['Alexa e Google Assistant si collegano con OAuth 2.0 (PKCE): apri la skill o l\'azione nell\'app della piattaforma e scegli di collegare l\'account. Gli indirizzi da inserire nella console sono nella scheda Collegamento account.', 'Alexa and Google Assistant link with OAuth 2.0 (PKCE): open the skill or action in the platform app and choose to link the account. The addresses to enter in the console are on the Account linking tab.', 'Alexa und Google Assistant werden per OAuth 2.0 (PKCE) verknüpft: Öffnen Sie den Skill oder die Aktion in der App der Plattform und wählen Sie die Kontoverknüpfung. Die in der Konsole einzutragenden Adressen stehen auf dem Tab Kontoverknüpfung.', 'Alexa et Google Assistant s\'associent avec OAuth 2.0 (PKCE) : ouvrez le skill ou l\'action dans l\'application de la plateforme et choisissez d\'associer le compte. Les adresses à saisir dans la console figurent dans l\'onglet Association de compte.'],
            'VOICE.PAIRING.HINT' => ['Apri l\'app FatturaFacile sul telefono e inserisci questo codice, oppure apri il collegamento diretto.', 'Open the FatturaFacile app on the phone and enter this code, or open the deep link.', 'Öffnen Sie die FatturaFacile-App auf dem Telefon und geben Sie diesen Code ein, oder öffnen Sie den Direktlink.', 'Ouvrez l\'application FatturaFacile sur le téléphone et saisissez ce code, ou ouvrez le lien direct.'],
            'VOICE.PAIRING.DEEP_LINK' => ['Collegamento diretto', 'Deep link', 'Direktlink', 'Lien direct'],
            'VOICE.PAIRING.EXPIRES' => ['Valido fino alle {time}.', 'Valid until {time}.', 'Gültig bis {time}.', 'Valable jusqu\'à {time}.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function pin(): array
    {
        return [
            'VOICE.PIN.TITLE' => ['PIN vocale personale', 'Personal voice PIN', 'Persönliche Sprach-PIN', 'Code PIN vocal personnel'],
            'VOICE.PIN.STATE_SET' => ['PIN impostato', 'PIN set', 'PIN festgelegt', 'PIN défini'],
            'VOICE.PIN.STATE_NOT_SET' => ['PIN non impostato', 'PIN not set', 'PIN nicht festgelegt', 'PIN non défini'],
            'VOICE.PIN.STATE_LOCKED' => ['PIN bloccato', 'PIN locked', 'PIN gesperrt', 'PIN bloqué'],
            'VOICE.PIN.LOCKED_NOTICE' => ['Troppi tentativi errati: il PIN è bloccato ancora per {minutes} minuti. Impostane uno nuovo per sbloccarlo subito.', 'Too many wrong attempts: the PIN is locked for {minutes} more minutes. Set a new one to unlock it now.', 'Zu viele Fehlversuche: Die PIN ist noch {minutes} Minuten gesperrt. Legen Sie eine neue fest, um sie sofort zu entsperren.', 'Trop d\'essais incorrects : le PIN est bloqué encore {minutes} minutes. Définissez-en un nouveau pour le débloquer tout de suite.'],
            'VOICE.PIN.HINT' => ['Da {min} a {max} cifre. Lo dirai ad alta voce per i comandi sui dati finanziari e sugli smart speaker condivisi.', '{min} to {max} digits. You will say it aloud for commands on financial data and on shared smart speakers.', '{min} bis {max} Ziffern. Sie sagen sie laut bei Befehlen zu Finanzdaten und auf gemeinsam genutzten Smart Speakern.', 'De {min} à {max} chiffres. Vous le direz à voix haute pour les commandes sur les données financières et sur les enceintes partagées.'],
            'VOICE.PIN.NEW_PIN' => ['Nuovo PIN', 'New PIN', 'Neue PIN', 'Nouveau PIN'],
            'VOICE.PIN.CONFIRM_PIN' => ['Conferma il PIN', 'Confirm the PIN', 'PIN bestätigen', 'Confirmer le PIN'],
            'VOICE.PIN.INVALID' => ['Il PIN deve essere composto da {min} a {max} cifre.', 'The PIN must have {min} to {max} digits.', 'Die PIN muss aus {min} bis {max} Ziffern bestehen.', 'Le PIN doit comporter de {min} à {max} chiffres.'],
            'VOICE.PIN.MISMATCH' => ['I due PIN non coincidono.', 'The two PINs do not match.', 'Die beiden PINs stimmen nicht überein.', 'Les deux PIN ne correspondent pas.'],
            'VOICE.PIN.SECURITY_NOTE' => ['Il PIN è salvato solo in forma cifrata e non può essere letto da nessuno. Tre errori di fila lo bloccano per quindici minuti.', 'The PIN is stored only as a hash and nobody can read it. Three mistakes in a row lock it for fifteen minutes.', 'Die PIN wird nur als Hash gespeichert und kann von niemandem gelesen werden. Drei Fehler hintereinander sperren sie für fünfzehn Minuten.', 'Le PIN n\'est enregistré que sous forme de hash et personne ne peut le lire. Trois erreurs de suite le bloquent pendant quinze minutes.'],
            'VOICE.PIN.SAVE' => ['Salva PIN', 'Save PIN', 'PIN speichern', 'Enregistrer le PIN'],
            'VOICE.PIN.CANCEL' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'VOICE.PIN.SAVED' => ['PIN vocale salvato.', 'Voice PIN saved.', 'Sprach-PIN gespeichert.', 'Code PIN vocal enregistré.'],
            'VOICE.PIN.RESET' => ['Rimuovi il PIN', 'Remove the PIN', 'PIN entfernen', 'Supprimer le PIN'],
            'VOICE.PIN.CONFIRM_RESET' => ['Rimuovere il PIN? I comandi protetti restano bloccati finché non ne imposti uno nuovo.', 'Remove the PIN? Protected commands stay blocked until you set a new one.', 'PIN entfernen? Geschützte Befehle bleiben gesperrt, bis Sie eine neue festlegen.', 'Supprimer le PIN ? Les commandes protégées restent bloquées jusqu\'à ce que vous en définissiez un nouveau.'],
            'VOICE.PIN.RESET_OK' => ['PIN vocale rimosso.', 'Voice PIN removed.', 'Sprach-PIN entfernt.', 'Code PIN vocal supprimé.'],
            'VOICE.PIN.SAVE_ERROR' => ['Impossibile salvare il PIN.', 'The PIN could not be saved.', 'Die PIN konnte nicht gespeichert werden.', 'Impossible d\'enregistrer le PIN.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function permissions(): array
    {
        return [
            'VOICE.PERMISSIONS.TITLE' => ['Comandi consentiti', 'Allowed commands', 'Erlaubte Befehle', 'Commandes autorisées'],
            'VOICE.PERMISSIONS.HINT' => ['Scegli quali comandi può eseguire questo dispositivo. Il ruolo in azienda limita comunque ciò che puoi fare.', 'Choose which commands this device may run. Your role in the company still limits what you can do.', 'Wählen Sie, welche Befehle dieses Gerät ausführen darf. Ihre Rolle im Unternehmen begrenzt weiterhin, was Sie tun können.', 'Choisissez les commandes que cet appareil peut exécuter. Votre rôle dans l\'entreprise limite quand même ce que vous pouvez faire.'],
            'VOICE.PERMISSIONS.CATEGORY_EXECUTIVE_FINANCE' => ['Direzione e finanza', 'Executive finance', 'Geschäftsleitung und Finanzen', 'Direction et finance'],
            'VOICE.PERMISSIONS.CATEGORY_TIME_ATTENDANCE' => ['Tempi e presenze', 'Time and attendance', 'Zeiten und Anwesenheit', 'Temps et présence'],
            'VOICE.PERMISSIONS.CATEGORY_CRM_SERVICE' => ['CRM, assistenza e magazzino', 'CRM, service and stock', 'CRM, Service und Lager', 'CRM, service et stock'],
            'VOICE.PERMISSIONS.CATEGORY_WAREHOUSE_PICK' => ['Prelievo vocale magazzino e officina', 'Warehouse and shop-floor pick-by-voice', 'Pick-by-Voice für Lager und Werkstatt', 'Prélèvement vocal magasin et atelier'],
            'VOICE.PERMISSIONS.PIN_BADGE' => ['Richiede il PIN', 'Needs the PIN', 'Erfordert die PIN', 'Exige le PIN'],
            'VOICE.PERMISSIONS.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'VOICE.PERMISSIONS.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'VOICE.PERMISSIONS.SAVED' => ['Comandi consentiti salvati.', 'Allowed commands saved.', 'Erlaubte Befehle gespeichert.', 'Commandes autorisées enregistrées.'],
            'VOICE.PERMISSIONS.SAVE_ERROR' => ['Impossibile salvare i comandi consentiti.', 'The allowed commands could not be saved.', 'Die erlaubten Befehle konnten nicht gespeichert werden.', 'Impossible d\'enregistrer les commandes autorisées.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function setup(): array
    {
        return [
            'VOICE.SETUP.INTRO' => ['Inserisci questi valori nella console di Alexa o di Google per collegare gli account con OAuth 2.0 (codice di autorizzazione con PKCE).', 'Enter these values in the Alexa or Google console to link accounts with OAuth 2.0 (authorization code with PKCE).', 'Tragen Sie diese Werte in der Alexa- oder Google-Konsole ein, um Konten per OAuth 2.0 (Autorisierungscode mit PKCE) zu verknüpfen.', 'Saisissez ces valeurs dans la console Alexa ou Google pour associer les comptes avec OAuth 2.0 (code d\'autorisation avec PKCE).'],
            'VOICE.SETUP.CLIENT_ID' => ['ID client', 'Client ID', 'Client-ID', 'ID client'],
            'VOICE.SETUP.AUTH_URL' => ['URL di autorizzazione', 'Authorization URL', 'Autorisierungs-URL', 'URL d\'autorisation'],
            'VOICE.SETUP.TOKEN_URL' => ['URL del token', 'Token URL', 'Token-URL', 'URL du jeton'],
            'VOICE.SETUP.REDIRECT_URIS' => ['URI di reindirizzamento ammessi', 'Allowed redirect URIs', 'Erlaubte Weiterleitungs-URIs', 'URI de redirection autorisés'],
            'VOICE.SETUP.SCOPES' => ['Ambiti', 'Scopes', 'Bereiche', 'Portées'],
            'VOICE.SETUP.PKCE' => ['Metodo PKCE', 'PKCE method', 'PKCE-Methode', 'Méthode PKCE'],
            'VOICE.SETUP.ENDPOINTS' => ['Indirizzi dell\'API vocale', 'Voice API endpoints', 'Endpunkte der Sprach-API', 'Adresses de l\'API vocale'],
            'VOICE.SETUP.ALEXA_WEBHOOK' => ['Endpoint della skill Alexa', 'Alexa skill endpoint', 'Endpunkt des Alexa-Skills', 'Point de terminaison du skill Alexa'],
            'VOICE.SETUP.GOOGLE_WEBHOOK' => ['Webhook di Google Assistant', 'Google Assistant webhook', 'Google-Assistant-Webhook', 'Webhook de Google Assistant'],
            'VOICE.SETUP.EXECUTE_ENDPOINT' => ['Esecuzione intenti (Siri, App Actions, app)', 'Intent execution (Siri, App Actions, app)', 'Intent-Ausführung (Siri, App Actions, App)', 'Exécution des intentions (Siri, App Actions, app)'],
            'VOICE.SETUP.AUDIO_ENDPOINT' => ['Audio: trascrivi ed esegui', 'Audio: transcribe and execute', 'Audio: transkribieren und ausführen', 'Audio : transcrire et exécuter'],
            'VOICE.SETUP.MANIFESTS_ENDPOINT' => ['Manifest delle piattaforme', 'Platform manifests', 'Plattform-Manifeste', 'Manifestes des plateformes'],
            'VOICE.SETUP.COPY' => ['Copia', 'Copy', 'Kopieren', 'Copier'],
            'VOICE.SETUP.COPIED' => ['Copiato negli appunti.', 'Copied to the clipboard.', 'In die Zwischenablage kopiert.', 'Copié dans le presse-papiers.'],
            'VOICE.SETUP.LOAD_ERROR' => ['Impossibile caricare le istruzioni di collegamento.', 'The linking instructions could not be loaded.', 'Die Anleitung zur Verknüpfung konnte nicht geladen werden.', 'Impossible de charger les instructions d\'association.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function logs(): array
    {
        return [
            'VOICE.LOGS.TITLE' => ['Registro dei comandi vocali', 'Voice command log', 'Protokoll der Sprachbefehle', 'Journal des commandes vocales'],
            'VOICE.LOGS.SUBTITLE' => ['Ogni comando eseguito dagli assistenti vocali, con l\'esito e la verifica del PIN. Il registro non è modificabile.', 'Every command run by the voice assistants, with its outcome and PIN check. The log cannot be changed.', 'Jeder von den Sprachassistenten ausgeführte Befehl mit Ergebnis und PIN-Prüfung. Das Protokoll ist unveränderlich.', 'Chaque commande exécutée par les assistants vocaux, avec son résultat et la vérification du PIN. Le journal n\'est pas modifiable.'],
            'VOICE.LOGS.FILTER_PLATFORM' => ['Piattaforma', 'Platform', 'Plattform', 'Plateforme'],
            'VOICE.LOGS.FILTER_INTENT' => ['Comando', 'Command', 'Befehl', 'Commande'],
            'VOICE.LOGS.FILTER_STATUS' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'VOICE.LOGS.FILTER_SEARCH' => ['Cerca nella frase', 'Search the utterance', 'In der Äusserung suchen', 'Rechercher dans la phrase'],
            'VOICE.LOGS.APPLY' => ['Filtra', 'Filter', 'Filtern', 'Filtrer'],
            'VOICE.LOGS.CLEAR' => ['Azzera', 'Clear', 'Zurücksetzen', 'Réinitialiser'],
            'VOICE.LOGS.TIME' => ['Data e ora', 'Time', 'Zeitpunkt', 'Date et heure'],
            'VOICE.LOGS.USER' => ['Utente', 'User', 'Benutzer', 'Utilisateur'],
            'VOICE.LOGS.PLATFORM' => ['Piattaforma', 'Platform', 'Plattform', 'Plateforme'],
            'VOICE.LOGS.UTTERANCE' => ['Frase', 'Utterance', 'Äusserung', 'Phrase'],
            'VOICE.LOGS.INTENT' => ['Comando', 'Command', 'Befehl', 'Commande'],
            'VOICE.LOGS.PIN' => ['PIN', 'PIN', 'PIN', 'PIN'],
            'VOICE.LOGS.STATUS' => ['Esito', 'Outcome', 'Ergebnis', 'Résultat'],
            'VOICE.LOGS.DURATION' => ['Durata', 'Duration', 'Dauer', 'Durée'],
            'VOICE.LOGS.DURATION_MS' => ['{ms} ms', '{ms} ms', '{ms} ms', '{ms} ms'],
            'VOICE.LOGS.DETAILS' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'VOICE.LOGS.EMPTY' => ['Nessun comando vocale registrato.', 'No voice commands logged.', 'Keine Sprachbefehle protokolliert.', 'Aucune commande vocale enregistrée.'],
            'VOICE.LOGS.LOAD_ERROR' => ['Impossibile caricare il registro.', 'The log could not be loaded.', 'Das Protokoll konnte nicht geladen werden.', 'Impossible de charger le journal.'],
            'VOICE.LOGS.STATUS_SUCCESS' => ['Riuscito', 'Success', 'Erfolgreich', 'Réussi'],
            'VOICE.LOGS.STATUS_BLOCKED_PIN_REQUIRED' => ['Bloccato: serve il PIN', 'Blocked: PIN required', 'Blockiert: PIN erforderlich', 'Bloqué : PIN requis'],
            'VOICE.LOGS.STATUS_FAILED' => ['Non riuscito', 'Failed', 'Fehlgeschlagen', 'Échoué'],
            'VOICE.LOGS.PIN_NOT_REQUIRED' => ['Non richiesto', 'Not required', 'Nicht erforderlich', 'Non requis'],
            'VOICE.LOGS.PIN_VERIFIED' => ['Verificato', 'Verified', 'Geprüft', 'Vérifié'],
            'VOICE.LOGS.PIN_NOT_VERIFIED' => ['Non verificato', 'Not verified', 'Nicht geprüft', 'Non vérifié'],
            'VOICE.LOGS.DRAWER_TITLE' => ['Dettaglio del comando', 'Command detail', 'Details zum Befehl', 'Détail de la commande'],
            'VOICE.LOGS.COMMAND' => ['Servizio eseguito', 'Executed service', 'Ausgeführter Dienst', 'Service exécuté'],
            'VOICE.LOGS.ERROR_CODE' => ['Codice errore', 'Error code', 'Fehlercode', 'Code d\'erreur'],
            'VOICE.LOGS.SESSION' => ['Sessione', 'Session', 'Sitzung', 'Session'],
            'VOICE.LOGS.CORRELATION' => ['Correlazione', 'Correlation', 'Korrelation', 'Corrélation'],
            'VOICE.LOGS.SLOTS' => ['Parametri riconosciuti', 'Recognised parameters', 'Erkannte Parameter', 'Paramètres reconnus'],
            'VOICE.LOGS.SPOKEN_RESPONSE' => ['Risposta pronunciata', 'Spoken response', 'Gesprochene Antwort', 'Réponse prononcée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function console(): array
    {
        return [
            'VOICE.CONSOLE.TITLE' => ['Console vocale', 'Voice console', 'Sprachkonsole', 'Console vocale'],
            'VOICE.CONSOLE.SUBTITLE' => ['Prova i comandi vocali dal browser: scrivi o parla, e ascolta la risposta.', 'Try the voice commands from the browser: type or speak, and listen to the answer.', 'Testen Sie die Sprachbefehle im Browser: tippen oder sprechen Sie und hören Sie die Antwort.', 'Essayez les commandes vocales depuis le navigateur : écrivez ou parlez, et écoutez la réponse.'],
            'VOICE.CONSOLE.LOCALE' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'VOICE.CONSOLE.SPEAK_ANSWERS' => ['Leggi le risposte ad alta voce', 'Read the answers aloud', 'Antworten laut vorlesen', 'Lire les réponses à voix haute'],
            'VOICE.CONSOLE.MODE_CONSOLE' => ['Comandi', 'Commands', 'Befehle', 'Commandes'],
            'VOICE.CONSOLE.MODE_PICK' => ['Pick-by-voice a mani libere', 'Hands-free pick-by-voice', 'Pick-by-Voice freihändig', 'Pick-by-voice mains libres'],
            'VOICE.CONSOLE.YOU' => ['Tu', 'You', 'Sie', 'Vous'],
            'VOICE.CONSOLE.ASSISTANT' => ['Assistente', 'Assistant', 'Assistent', 'Assistant'],
            'VOICE.CONSOLE.EMPTY' => ['Scrivi un comando o usa il microfono per iniziare.', 'Type a command or use the microphone to start.', 'Tippen Sie einen Befehl oder nutzen Sie das Mikrofon, um zu beginnen.', 'Écrivez une commande ou utilisez le microphone pour commencer.'],
            'VOICE.CONSOLE.PLACEHOLDER' => ['Scrivi un comando, per esempio: fatture scadute', 'Type a command, for example: overdue invoices', 'Befehl eingeben, zum Beispiel: überfällige Rechnungen', 'Écrivez une commande, par exemple : factures échues'],
            'VOICE.CONSOLE.SEND' => ['Invia', 'Send', 'Senden', 'Envoyer'],
            'VOICE.CONSOLE.MIC_START' => ['Parla', 'Speak', 'Sprechen', 'Parler'],
            'VOICE.CONSOLE.MIC_STOP' => ['Ferma e invia', 'Stop and send', 'Stoppen und senden', 'Arrêter et envoyer'],
            'VOICE.CONSOLE.CLEAR' => ['Svuota', 'Clear', 'Leeren', 'Vider'],
            'VOICE.CONSOLE.NO_MIC' => ['Il microfono non è disponibile in questo browser: usa il campo di testo.', 'The microphone is not available in this browser: use the text field.', 'Das Mikrofon ist in diesem Browser nicht verfügbar: Nutzen Sie das Textfeld.', 'Le microphone n\'est pas disponible dans ce navigateur : utilisez le champ de texte.'],
            'VOICE.CONSOLE.PIN_CHALLENGE' => ['Questo comando è protetto: inserisci il tuo PIN vocale per proseguire.', 'This command is protected: enter your voice PIN to continue.', 'Dieser Befehl ist geschützt: Geben Sie Ihre Sprach-PIN ein, um fortzufahren.', 'Cette commande est protégée : saisissez votre code PIN vocal pour continuer.'],
            'VOICE.CONSOLE.PIN_PLACEHOLDER' => ['PIN vocale', 'Voice PIN', 'Sprach-PIN', 'Code PIN vocal'],
            'VOICE.CONSOLE.PIN_SUBMIT' => ['Conferma il PIN', 'Confirm the PIN', 'PIN bestätigen', 'Confirmer le PIN'],
            'VOICE.CONSOLE.ERROR' => ['Impossibile eseguire il comando.', 'The command could not be run.', 'Der Befehl konnte nicht ausgeführt werden.', 'Impossible d\'exécuter la commande.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function pick(): array
    {
        return [
            'VOICE.PICK.HINT' => ['Per operatori di magazzino e officina: ascolta l\'ubicazione, rispondi con le cifre di controllo e la quantità, poi passa al prelievo successivo.', 'For warehouse and shop-floor operators: listen to the location, answer with the check digits and the quantity, then go on to the next pick.', 'Für Lager- und Werkstattmitarbeitende: Hören Sie den Lagerplatz, antworten Sie mit Prüfziffern und Menge und gehen Sie zur nächsten Entnahme.', 'Pour les opérateurs de magasin et d\'atelier : écoutez l\'emplacement, répondez avec les chiffres de contrôle et la quantité, puis passez au prélèvement suivant.'],
            'VOICE.PICK.MODE_WAREHOUSE' => ['Magazzino', 'Warehouse', 'Lager', 'Magasin'],
            'VOICE.PICK.MODE_PRODUCTION' => ['Produzione', 'Production', 'Produktion', 'Production'],
            'VOICE.PICK.LOCATION' => ['Ubicazione', 'Location', 'Lagerplatz', 'Emplacement'],
            'VOICE.PICK.ITEM' => ['Articolo', 'Item', 'Artikel', 'Article'],
            'VOICE.PICK.ORDER' => ['Ordine di produzione', 'Production order', 'Fertigungsauftrag', 'Ordre de fabrication'],
            'VOICE.PICK.OPERATION' => ['Operazione', 'Operation', 'Arbeitsgang', 'Opération'],
            'VOICE.PICK.QUANTITY' => ['Quantità', 'Quantity', 'Menge', 'Quantité'],
            'VOICE.PICK.CHECK_DIGIT' => ['Cifre di controllo', 'Check digits', 'Prüfziffern', 'Chiffres de contrôle'],
            'VOICE.PICK.CHECK_DIGIT_SIM' => ['Simulatore: le cifre attese sono', 'Simulator: the expected digits are', 'Simulator: die erwarteten Ziffern sind', 'Simulateur : les chiffres attendus sont'],
            'VOICE.PICK.CONFIRM' => ['Conferma', 'Confirm', 'Bestätigen', 'Confirmer'],
            'VOICE.PICK.START' => ['Primo prelievo', 'First pick', 'Erste Entnahme', 'Premier prélèvement'],
            'VOICE.PICK.REPEAT' => ['Rileggi', 'Read again', 'Nochmals vorlesen', 'Relire'],
            'VOICE.PICK.IDLE' => ['Premi il pulsante per ascoltare il primo prelievo.', 'Press the button to hear the first pick.', 'Drücken Sie die Taste, um die erste Entnahme zu hören.', 'Appuyez sur le bouton pour entendre le premier prélèvement.'],
            'VOICE.PICK.ALL_DONE' => ['Tutti i prelievi sono completati.', 'All picks are complete.', 'Alle Entnahmen sind abgeschlossen.', 'Tous les prélèvements sont terminés.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function consent(): array
    {
        return [
            'VOICE.LINK.TITLE' => ['Collega il tuo account', 'Link your account', 'Konto verknüpfen', 'Associer votre compte'],
            'VOICE.LINK.INTRO' => ['{platform} chiede di collegarsi al tuo account FatturaFacile.', '{platform} asks to link to your FatturaFacile account.', '{platform} möchte sich mit Ihrem FatturaFacile-Konto verknüpfen.', '{platform} demande à s\'associer à votre compte FatturaFacile.'],
            'VOICE.LINK.SCOPE_NOTE' => ['Potrai dare comandi vocali con i tuoi permessi. I dati finanziari e le modifiche restano protetti dal tuo PIN vocale. Puoi scollegare il dispositivo in qualsiasi momento.', 'You will be able to give voice commands with your permissions. Financial data and changes stay protected by your voice PIN. You can unlink the device at any time.', 'Sie können Sprachbefehle mit Ihren Berechtigungen geben. Finanzdaten und Änderungen bleiben durch Ihre Sprach-PIN geschützt. Sie können das Gerät jederzeit trennen.', 'Vous pourrez donner des commandes vocales avec vos autorisations. Les données financières et les modifications restent protégées par votre code PIN vocal. Vous pouvez dissocier l\'appareil à tout moment.'],
            'VOICE.LINK.APPROVE' => ['Consenti il collegamento', 'Allow the link', 'Verknüpfung erlauben', 'Autoriser l\'association'],
            'VOICE.LINK.DENY' => ['Rifiuta', 'Deny', 'Ablehnen', 'Refuser'],
            'VOICE.LINK.INVALID_REQUEST' => ['La richiesta di collegamento non è valida: client o indirizzo di reindirizzamento non registrati.', 'The linking request is not valid: the client or the redirect address is not registered.', 'Die Verknüpfungsanfrage ist ungültig: Client oder Weiterleitungsadresse sind nicht registriert.', 'La demande d\'association n\'est pas valide : le client ou l\'adresse de redirection n\'est pas enregistré.'],
            'VOICE.LINK.ERROR' => ['Impossibile completare il collegamento.', 'The linking could not be completed.', 'Die Verknüpfung konnte nicht abgeschlossen werden.', 'Impossible de terminer l\'association.'],
        ];
    }
}
