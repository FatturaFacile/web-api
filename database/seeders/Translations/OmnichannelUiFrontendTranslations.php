<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the omnichannel messaging (Mod 143): the "send via WhatsApp / Telegram / SMS" quick action, the entity drawer, the unified multi operator
 * inbox with its compliance panel, and the settings of channel accounts and approved message templates.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Technical and legal acronyms (WhatsApp, Telegram, SMS, PDF, AGCOM, LCSl, nLPD, GDPR, TWINT, Meta, WABA, API) stay untranslated. No text contains double
 * curly braces: numbered placeholders are described in words so the ICU formatter of the client never sees them.
 */
final class OmnichannelUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::action(),
            self::drawer(),
            self::message(),
            self::status(),
            self::inbox(),
            self::compliance(),
            self::settings(),
            self::template(),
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
            'NAV.OMNICHANNEL' => ['Messaggistica omnicanale', 'Omnichannel messaging', 'Omnichannel-Messaging', 'Messagerie omnicanale'],
            'NAV.OMNICHANNEL_INBOX' => ['Inbox omnicanale', 'Omnichannel inbox', 'Omnichannel-Posteingang', 'Boîte de réception omnicanale'],
            'NAV.OMNICHANNEL_SETTINGS' => ['Canali e modelli messaggi', 'Channels and message templates', 'Kanäle und Nachrichtenvorlagen', 'Canaux et modèles de messages'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function action(): array
    {
        return [
            'OMNICHANNEL.ACTION.SEND_VIA' => ['Invia via WhatsApp / Telegram / SMS', 'Send via WhatsApp / Telegram / SMS', 'Per WhatsApp / Telegram / SMS senden', 'Envoyer par WhatsApp / Telegram / SMS'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function drawer(): array
    {
        return [
            'OMNICHANNEL.DRAWER.TITLE' => ['Conversazione con il cliente', 'Customer conversation', 'Kundenkonversation', 'Conversation avec le client'],
            'OMNICHANNEL.DRAWER.LOAD_ERROR' => ['Impossibile caricare la conversazione.', 'The conversation could not be loaded.', 'Die Konversation konnte nicht geladen werden.', 'Impossible de charger la conversation.'],
            'OMNICHANNEL.DRAWER.UNKNOWN_CONTACT' => ['Contatto sconosciuto', 'Unknown contact', 'Unbekannter Kontakt', 'Contact inconnu'],
            'OMNICHANNEL.DRAWER.RECIPIENT_PHONE' => ['Numero di telefono del destinatario', 'Recipient phone number', 'Telefonnummer des Empfängers', 'Numéro de téléphone du destinataire'],
            'OMNICHANNEL.DRAWER.THREAD' => ['Cronologia della conversazione', 'Conversation history', 'Konversationsverlauf', 'Historique de la conversation'],
            'OMNICHANNEL.DRAWER.NO_MESSAGES' => ['Nessun messaggio scambiato finora.', 'No messages exchanged yet.', 'Bisher wurden keine Nachrichten ausgetauscht.', 'Aucun message échangé pour le moment.'],
            'OMNICHANNEL.DRAWER.SEND_TEMPLATE' => ['Invia un messaggio da modello', 'Send a template message', 'Vorlagennachricht senden', 'Envoyer un message modèle'],
            'OMNICHANNEL.DRAWER.NO_TEMPLATES' => ['Nessun modello approvato e attivo per questo documento. Configurali nelle impostazioni omnicanale.', 'No approved and active template for this record. Configure them in the omnichannel settings.', 'Keine freigegebene und aktive Vorlage für diesen Datensatz. Konfigurieren Sie sie in den Omnichannel-Einstellungen.', 'Aucun modèle approuvé et actif pour cet enregistrement. Configurez-les dans les paramètres omnicanaux.'],
            'OMNICHANNEL.DRAWER.TEMPLATE' => ['Modello', 'Template', 'Vorlage', 'Modèle'],
            'OMNICHANNEL.DRAWER.PREVIEW' => ['Anteprima del messaggio', 'Message preview', 'Nachrichtenvorschau', 'Aperçu du message'],
            'OMNICHANNEL.DRAWER.ATTACH_PDF' => ['Allega il PDF del documento (con QR-bill o cortesia FatturaPA)', 'Attach the document PDF (with QR-bill or FatturaPA courtesy copy)', 'Dokument-PDF anhängen (mit QR-Rechnung oder FatturaPA-Kopie)', 'Joindre le PDF du document (avec QR-facture ou copie de courtoisie FatturaPA)'],
            'OMNICHANNEL.DRAWER.INCLUDE_PAYMENT_LINK' => ['Includi il link di pagamento (TWINT / Stripe)', 'Include the payment link (TWINT / Stripe)', 'Zahlungslink einfügen (TWINT / Stripe)', 'Inclure le lien de paiement (TWINT / Stripe)'],
            'OMNICHANNEL.DRAWER.SEND_TEMPLATE_ACTION' => ['Invia messaggio', 'Send message', 'Nachricht senden', 'Envoyer le message'],
            'OMNICHANNEL.DRAWER.SENT' => ['Messaggio messo in coda per l\'invio.', 'Message queued for delivery.', 'Nachricht zur Zustellung eingereiht.', 'Message mis en file pour envoi.'],
            'OMNICHANNEL.DRAWER.SEND_ERROR' => ['Invio non riuscito.', 'The message could not be sent.', 'Die Nachricht konnte nicht gesendet werden.', 'L\'envoi du message a échoué.'],
            'OMNICHANNEL.DRAWER.REPLY' => ['Rispondi al cliente', 'Reply to the customer', 'Dem Kunden antworten', 'Répondre au client'],
            'OMNICHANNEL.DRAWER.REPLY_PLACEHOLDER' => ['Scrivi una risposta libera (valida nella finestra di conversazione attiva)', 'Write a free-form reply (valid inside the active conversation window)', 'Freie Antwort schreiben (gültig im aktiven Konversationsfenster)', 'Rédigez une réponse libre (valable dans la fenêtre de conversation active)'],
            'OMNICHANNEL.DRAWER.SEND_REPLY' => ['Invia risposta', 'Send reply', 'Antwort senden', 'Envoyer la réponse'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function message(): array
    {
        return [
            'OMNICHANNEL.MESSAGE.FALLBACK' => ['Ripiego via SMS', 'SMS fallback', 'SMS-Ersatzzustellung', 'Repli par SMS'],
            'OMNICHANNEL.MESSAGE.ATTACHMENT' => ['Allegato', 'Attachment', 'Anhang', 'Pièce jointe'],
            'OMNICHANNEL.CHANNEL.WHATSAPP_CLOUD_API_META' => ['WhatsApp Business (Meta Cloud API)', 'WhatsApp Business (Meta Cloud API)', 'WhatsApp Business (Meta Cloud API)', 'WhatsApp Business (Meta Cloud API)'],
            'OMNICHANNEL.CHANNEL.TELEGRAM_BOT' => ['Bot Telegram', 'Telegram bot', 'Telegram-Bot', 'Bot Telegram'],
            'OMNICHANNEL.CHANNEL.SMS_SWISSCOM' => ['SMS (Swisscom)', 'SMS (Swisscom)', 'SMS (Swisscom)', 'SMS (Swisscom)'],
            'OMNICHANNEL.CHANNEL.SMS_SKEBBY' => ['SMS (Skebby)', 'SMS (Skebby)', 'SMS (Skebby)', 'SMS (Skebby)'],
            'OMNICHANNEL.CHANNEL.SMS_TWILIO' => ['SMS (Twilio)', 'SMS (Twilio)', 'SMS (Twilio)', 'SMS (Twilio)'],
            'OMNICHANNEL.ENTITY.INVOICE' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'OMNICHANNEL.ENTITY.QUOTE' => ['Preventivo', 'Quote', 'Offerte', 'Devis'],
            'OMNICHANNEL.ENTITY.APPOINTMENT' => ['Appuntamento', 'Appointment', 'Termin', 'Rendez-vous'],
            'OMNICHANNEL.ENTITY.SUPPORT_TICKET' => ['Ticket di assistenza', 'Support ticket', 'Support-Ticket', 'Ticket d\'assistance'],
            'OMNICHANNEL.ENTITY.SALES_ORDER' => ['Ordine di vendita', 'Sales order', 'Verkaufsauftrag', 'Commande client'],
            'OMNICHANNEL.ENTITY.CONTACT' => ['Contatto', 'Contact', 'Kontakt', 'Contact'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function status(): array
    {
        return [
            'OMNICHANNEL.STATUS.QUEUED' => ['In coda', 'Queued', 'In Warteschlange', 'En file d\'attente'],
            'OMNICHANNEL.STATUS.SENT' => ['Inviato', 'Sent', 'Gesendet', 'Envoyé'],
            'OMNICHANNEL.STATUS.DELIVERED' => ['Consegnato', 'Delivered', 'Zugestellt', 'Remis'],
            'OMNICHANNEL.STATUS.READ' => ['Letto', 'Read', 'Gelesen', 'Lu'],
            'OMNICHANNEL.STATUS.REPLIED' => ['Risposto', 'Replied', 'Beantwortet', 'Répondu'],
            'OMNICHANNEL.STATUS.FAILED' => ['Non riuscito', 'Failed', 'Fehlgeschlagen', 'Échec'],
            'OMNICHANNEL.STATUS.FALLBACK_TRIGGERED' => ['Ripiego SMS attivato', 'SMS fallback triggered', 'SMS-Ersatz ausgelöst', 'Repli SMS déclenché'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function inbox(): array
    {
        return [
            'OMNICHANNEL.INBOX.TITLE' => ['Inbox omnicanale', 'Omnichannel inbox', 'Omnichannel-Posteingang', 'Boîte de réception omnicanale'],
            'OMNICHANNEL.INBOX.SUBTITLE' => ['Conversazioni WhatsApp, Telegram e SMS con i clienti in un unico posto, per più operatori.', 'WhatsApp, Telegram and SMS conversations with customers in one place, for several operators.', 'WhatsApp-, Telegram- und SMS-Konversationen mit Kunden an einem Ort, für mehrere Bearbeiter.', 'Conversations WhatsApp, Telegram et SMS avec les clients en un seul endroit, pour plusieurs opérateurs.'],
            'OMNICHANNEL.INBOX.LIVE_ON' => ['In tempo reale', 'Live', 'Live', 'En direct'],
            'OMNICHANNEL.INBOX.LIVE_OFF' => ['Aggiornamento manuale', 'Manual refresh', 'Manuelle Aktualisierung', 'Actualisation manuelle'],
            'OMNICHANNEL.INBOX.FILTER_ALL' => ['Tutte', 'All', 'Alle', 'Toutes'],
            'OMNICHANNEL.INBOX.FILTER_UNASSIGNED' => ['Non assegnate', 'Unassigned', 'Nicht zugewiesen', 'Non assignées'],
            'OMNICHANNEL.INBOX.FILTER_MINE' => ['Mie', 'Mine', 'Meine', 'Les miennes'],
            'OMNICHANNEL.INBOX.FILTER_OPEN' => ['Aperte', 'Open', 'Offen', 'Ouvertes'],
            'OMNICHANNEL.INBOX.FILTER_RESOLVED' => ['Risolte', 'Resolved', 'Erledigt', 'Résolues'],
            'OMNICHANNEL.INBOX.ALL_CHANNELS' => ['Tutti i canali', 'All channels', 'Alle Kanäle', 'Tous les canaux'],
            'OMNICHANNEL.INBOX.SEARCH' => ['Cerca per nome, telefono o testo', 'Search by name, phone or text', 'Nach Name, Telefon oder Text suchen', 'Rechercher par nom, téléphone ou texte'],
            'OMNICHANNEL.INBOX.EMPTY' => ['Nessuna conversazione.', 'No conversations.', 'Keine Konversationen.', 'Aucune conversation.'],
            'OMNICHANNEL.INBOX.PICK_THREAD' => ['Seleziona una conversazione.', 'Select a conversation.', 'Wählen Sie eine Konversation aus.', 'Sélectionnez une conversation.'],
            'OMNICHANNEL.INBOX.ASSIGN' => ['Assegna a un operatore', 'Assign to an operator', 'Einem Bearbeiter zuweisen', 'Assigner à un opérateur'],
            'OMNICHANNEL.INBOX.ASSIGNED' => ['Assegnazione salvata.', 'Assignment saved.', 'Zuweisung gespeichert.', 'Assignation enregistrée.'],
            'OMNICHANNEL.INBOX.RESOLVE' => ['Segna come risolta', 'Mark as resolved', 'Als erledigt markieren', 'Marquer comme résolue'],
            'OMNICHANNEL.INBOX.REOPEN' => ['Riapri', 'Reopen', 'Wieder öffnen', 'Rouvrir'],
            'OMNICHANNEL.INBOX.LOAD_ERROR' => ['Impossibile caricare le conversazioni.', 'The conversations could not be loaded.', 'Die Konversationen konnten nicht geladen werden.', 'Impossible de charger les conversations.'],
            'OMNICHANNEL.INBOX.ACTION_ERROR' => ['Operazione non riuscita.', 'The action failed.', 'Die Aktion ist fehlgeschlagen.', 'L\'action a échoué.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function compliance(): array
    {
        return [
            'OMNICHANNEL.COMPLIANCE.TITLE' => ['Consensi e conformità', 'Consent and compliance', 'Einwilligungen und Compliance', 'Consentements et conformité'],
            'OMNICHANNEL.COMPLIANCE.JURISDICTION_CH' => ['Svizzera: LCSl / nLPD', 'Switzerland: LCSl / nLPD', 'Schweiz: UWG / nDSG', 'Suisse : LCSl / nLPD'],
            'OMNICHANNEL.COMPLIANCE.JURISDICTION_IT' => ['Italia: AGCOM / GDPR', 'Italy: AGCOM / GDPR', 'Italien: AGCOM / DSGVO', 'Italie : AGCOM / RGPD'],
            'OMNICHANNEL.COMPLIANCE.JURISDICTION_INTL' => ['Internazionale', 'International', 'International', 'International'],
            'OMNICHANNEL.COMPLIANCE.UTILITY' => ['Messaggi di servizio', 'Service messages', 'Servicenachrichten', 'Messages de service'],
            'OMNICHANNEL.COMPLIANCE.MARKETING' => ['Marketing', 'Marketing', 'Marketing', 'Marketing'],
            'OMNICHANNEL.COMPLIANCE.ALLOWED' => ['Consentito', 'Allowed', 'Erlaubt', 'Autorisé'],
            'OMNICHANNEL.COMPLIANCE.BLOCKED' => ['Bloccato', 'Blocked', 'Gesperrt', 'Bloqué'],
            'OMNICHANNEL.COMPLIANCE.ALIAS' => ['Alias SMS alfanumerico', 'Alphanumeric SMS alias', 'Alphanumerischer SMS-Alias', 'Alias SMS alphanumérique'],
            'OMNICHANNEL.COMPLIANCE.ALIAS_REGISTERED' => ['Registrato AGCOM', 'Registered with AGCOM', 'Bei AGCOM registriert', 'Enregistré auprès de l\'AGCOM'],
            'OMNICHANNEL.COMPLIANCE.ALIAS_UNREGISTERED' => ['Non registrato', 'Not registered', 'Nicht registriert', 'Non enregistré'],
            'OMNICHANNEL.COMPLIANCE.ALIAS_NOT_APPLICABLE' => ['Non applicabile', 'Not applicable', 'Nicht anwendbar', 'Sans objet'],
            'OMNICHANNEL.COMPLIANCE.OPTED_OUT' => ['Il cliente ha revocato il consenso (STOP): gli invii sono bloccati.', 'The customer opted out (STOP): sending is blocked.', 'Der Kunde hat sich abgemeldet (STOP): Das Senden ist gesperrt.', 'Le client s\'est désinscrit (STOP) : l\'envoi est bloqué.'],
            'OMNICHANNEL.COMPLIANCE.CONSENTS' => ['Consensi registrati', 'Recorded consents', 'Erfasste Einwilligungen', 'Consentements enregistrés'],
            'OMNICHANNEL.COMPLIANCE.MARKETING_OPT_IN_REQUIRED' => ['Per i messaggi di marketing serve il consenso esplicito del cliente.', 'Marketing messages require the explicit consent of the customer.', 'Für Marketingnachrichten ist die ausdrückliche Einwilligung des Kunden erforderlich.', 'Les messages marketing exigent le consentement explicite du client.'],
            'OMNICHANNEL.COMPLIANCE.NO_CUSTOMER_RELATIONSHIP' => ['Nessun rapporto con il cliente: i messaggi di servizio non sono giustificati.', 'No customer relationship: service messages are not justified.', 'Keine Kundenbeziehung: Servicenachrichten sind nicht gerechtfertigt.', 'Aucune relation client : les messages de service ne sont pas justifiés.'],
            'OMNICHANNEL.COMPLIANCE.INVALID_MOBILE_NUMBER' => ['Numero di cellulare non valido per il paese di destinazione.', 'Invalid mobile number for the destination country.', 'Ungültige Mobilnummer für das Zielland.', 'Numéro de mobile invalide pour le pays de destination.'],
            'OMNICHANNEL.COMPLIANCE.ALIAS_NOT_REGISTERED' => ['Alias non registrato presso AGCOM (Delibera 42/13/CIR): viene usato un mittente numerico certificato.', 'Alias not registered with AGCOM (Delibera 42/13/CIR): a certified numeric sender is used.', 'Alias nicht bei der AGCOM registriert (Delibera 42/13/CIR): Es wird ein zertifizierter numerischer Absender verwendet.', 'Alias non enregistré auprès de l\'AGCOM (Delibera 42/13/CIR) : un expéditeur numérique certifié est utilisé.'],
            'OMNICHANNEL.COMPLIANCE.OPTED_OUT_BLOCKED' => ['Invio bloccato: il destinatario ha revocato il consenso.', 'Sending blocked: the recipient opted out.', 'Senden gesperrt: Der Empfänger hat sich abgemeldet.', 'Envoi bloqué : le destinataire s\'est désinscrit.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function settings(): array
    {
        return [
            'OMNICHANNEL.SETTINGS.TITLE' => ['Canali e modelli omnicanale', 'Omnichannel channels and templates', 'Omnichannel-Kanäle und -Vorlagen', 'Canaux et modèles omnicanaux'],
            'OMNICHANNEL.SETTINGS.SUBTITLE' => ['Configura WhatsApp Business, il bot Telegram e i gateway SMS, e i modelli di messaggio approvati.', 'Configure WhatsApp Business, the Telegram bot and the SMS gateways, and the approved message templates.', 'Konfigurieren Sie WhatsApp Business, den Telegram-Bot, die SMS-Gateways und die freigegebenen Nachrichtenvorlagen.', 'Configurez WhatsApp Business, le bot Telegram, les passerelles SMS et les modèles de messages approuvés.'],
            'OMNICHANNEL.SETTINGS.TAB_ACCOUNTS' => ['Account dei canali', 'Channel accounts', 'Kanalkonten', 'Comptes de canaux'],
            'OMNICHANNEL.SETTINGS.TAB_TEMPLATES' => ['Modelli di messaggio', 'Message templates', 'Nachrichtenvorlagen', 'Modèles de messages'],
            'OMNICHANNEL.SETTINGS.ADD_ACCOUNT' => ['Aggiungi account', 'Add account', 'Konto hinzufügen', 'Ajouter un compte'],
            'OMNICHANNEL.SETTINGS.ACCOUNT_FORM' => ['Account del canale', 'Channel account', 'Kanalkonto', 'Compte de canal'],
            'OMNICHANNEL.SETTINGS.DISPLAY_NAME' => ['Nome visualizzato', 'Display name', 'Anzeigename', 'Nom affiché'],
            'OMNICHANNEL.SETTINGS.CHANNEL' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'OMNICHANNEL.SETTINGS.STATUS' => ['Stato', 'Status', 'Status', 'Statut'],
            'OMNICHANNEL.SETTINGS.WEBHOOK_URL' => ['URL del webhook', 'Webhook URL', 'Webhook-URL', 'URL du webhook'],
            'OMNICHANNEL.SETTINGS.ACTIONS' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'OMNICHANNEL.SETTINGS.ACTIVE' => ['Attivo', 'Active', 'Aktiv', 'Actif'],
            'OMNICHANNEL.SETTINGS.INACTIVE' => ['Disattivo', 'Inactive', 'Inaktiv', 'Inactif'],
            'OMNICHANNEL.SETTINGS.DEFAULT' => ['Predefinito per il canale', 'Default for the channel', 'Standard für den Kanal', 'Par défaut pour le canal'],
            'OMNICHANNEL.SETTINGS.NO_CREDENTIALS' => ['Credenziali mancanti', 'Credentials missing', 'Zugangsdaten fehlen', 'Identifiants manquants'],
            'OMNICHANNEL.SETTINGS.TEST_CONNECTION' => ['Verifica connessione', 'Test connection', 'Verbindung testen', 'Tester la connexion'],
            'OMNICHANNEL.SETTINGS.TEST_OK' => ['Connessione riuscita.', 'Connection successful.', 'Verbindung erfolgreich.', 'Connexion réussie.'],
            'OMNICHANNEL.SETTINGS.TEST_FAILED' => ['Connessione non riuscita.', 'Connection failed.', 'Verbindung fehlgeschlagen.', 'La connexion a échoué.'],
            'OMNICHANNEL.SETTINGS.EDIT' => ['Modifica', 'Edit', 'Bearbeiten', 'Modifier'],
            'OMNICHANNEL.SETTINGS.DELETE' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'OMNICHANNEL.SETTINGS.CONFIRM_DELETE' => ['Eliminare questo elemento?', 'Delete this item?', 'Dieses Element löschen?', 'Supprimer cet élément ?'],
            'OMNICHANNEL.SETTINGS.DELETED' => ['Elemento eliminato.', 'Item deleted.', 'Element gelöscht.', 'Élément supprimé.'],
            'OMNICHANNEL.SETTINGS.SAVE' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'OMNICHANNEL.SETTINGS.CANCEL' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'OMNICHANNEL.SETTINGS.SAVED' => ['Salvato.', 'Saved.', 'Gespeichert.', 'Enregistré.'],
            'OMNICHANNEL.SETTINGS.SAVE_ERROR' => ['Salvataggio non riuscito.', 'The changes could not be saved.', 'Die Änderungen konnten nicht gespeichert werden.', 'Les modifications n\'ont pas pu être enregistrées.'],
            'OMNICHANNEL.SETTINGS.LOAD_ERROR' => ['Impossibile caricare i dati.', 'The data could not be loaded.', 'Die Daten konnten nicht geladen werden.', 'Impossible de charger les données.'],
            'OMNICHANNEL.SETTINGS.WABA_PHONE_NUMBER_ID' => ['ID del numero di telefono WhatsApp (WABA)', 'WhatsApp phone number ID (WABA)', 'WhatsApp-Telefonnummern-ID (WABA)', 'ID du numéro de téléphone WhatsApp (WABA)'],
            'OMNICHANNEL.SETTINGS.WABA_BUSINESS_ACCOUNT_ID' => ['ID account WhatsApp Business (WABA)', 'WhatsApp Business account ID (WABA)', 'WhatsApp-Business-Konto-ID (WABA)', 'ID du compte WhatsApp Business (WABA)'],
            'OMNICHANNEL.SETTINGS.VERIFY_TOKEN' => ['Token di verifica del webhook Meta', 'Meta webhook verify token', 'Meta-Webhook-Verifizierungstoken', 'Jeton de vérification du webhook Meta'],
            'OMNICHANNEL.SETTINGS.TELEGRAM_BOT_USERNAME' => ['Nome utente del bot Telegram', 'Telegram bot username', 'Benutzername des Telegram-Bots', 'Nom d\'utilisateur du bot Telegram'],
            'OMNICHANNEL.SETTINGS.ALPHANUMERIC_SENDER_ID' => ['Mittente alfanumerico (max 11 caratteri)', 'Alphanumeric sender ID (max 11 characters)', 'Alphanumerische Absender-ID (max. 11 Zeichen)', 'Identifiant d\'expéditeur alphanumérique (11 caractères max.)'],
            'OMNICHANNEL.SETTINGS.AGCOM_ALIAS_CODE' => ['Codice di registrazione alias AGCOM', 'AGCOM alias registration code', 'AGCOM-Alias-Registrierungscode', 'Code d\'enregistrement de l\'alias AGCOM'],
            'OMNICHANNEL.SETTINGS.AGCOM_ALIAS_HINT' => ['Obbligatorio per usare l\'alias verso numeri +39 (Delibera 42/13/CIR); senza codice si usa un mittente numerico.', 'Required to use the alias towards +39 numbers (Delibera 42/13/CIR); without a code a numeric sender is used.', 'Erforderlich, um den Alias für +39-Nummern zu verwenden (Delibera 42/13/CIR); ohne Code wird ein numerischer Absender verwendet.', 'Obligatoire pour utiliser l\'alias vers les numéros +39 (Delibera 42/13/CIR) ; sans code, un expéditeur numérique est utilisé.'],
            'OMNICHANNEL.SETTINGS.CREDENTIAL_ACCESS_TOKEN' => ['Token di accesso', 'Access token', 'Zugriffstoken', 'Jeton d\'accès'],
            'OMNICHANNEL.SETTINGS.CREDENTIAL_BOT_TOKEN' => ['Token del bot', 'Bot token', 'Bot-Token', 'Jeton du bot'],
            'OMNICHANNEL.SETTINGS.CREDENTIAL_API_KEY' => ['Chiave API', 'API key', 'API-Schlüssel', 'Clé API'],
            'OMNICHANNEL.SETTINGS.CREDENTIAL_API_SECRET' => ['Segreto API', 'API secret', 'API-Geheimnis', 'Secret API'],
            'OMNICHANNEL.SETTINGS.CREDENTIAL_ACCOUNT_SID' => ['Account SID', 'Account SID', 'Account-SID', 'SID du compte'],
            'OMNICHANNEL.SETTINGS.CREDENTIAL_AUTH_TOKEN' => ['Token di autenticazione', 'Auth token', 'Authentifizierungstoken', 'Jeton d\'authentification'],
            'OMNICHANNEL.SETTINGS.CREDENTIAL_USERNAME' => ['Nome utente', 'Username', 'Benutzername', 'Nom d\'utilisateur'],
            'OMNICHANNEL.SETTINGS.CREDENTIAL_PASSWORD' => ['Password', 'Password', 'Passwort', 'Mot de passe'],
            'OMNICHANNEL.SETTINGS.CREDENTIAL_KEEP' => ['Lascia vuoto per mantenere il valore salvato.', 'Leave empty to keep the stored value.', 'Leer lassen, um den gespeicherten Wert zu behalten.', 'Laissez vide pour conserver la valeur enregistrée.'],
            'OMNICHANNEL.SETTINGS.WEBHOOK_SECRET' => ['Segreto del webhook', 'Webhook secret', 'Webhook-Geheimnis', 'Secret du webhook'],
            'OMNICHANNEL.SETTINGS.OPT_OUT_KEYWORDS' => ['Parole chiave di disiscrizione', 'Opt-out keywords', 'Abmelde-Schlüsselwörter', 'Mots-clés de désinscription'],
            'OMNICHANNEL.SETTINGS.FALLBACK_DELAY' => ['Ritardo del ripiego SMS (minuti)', 'SMS fallback delay (minutes)', 'Verzögerung des SMS-Ersatzes (Minuten)', 'Délai du repli SMS (minutes)'],
            'OMNICHANNEL.SETTINGS.FALLBACK_DELAY_HINT' => ['Se WhatsApp o Telegram non consegnano entro questo tempo, i messaggi di servizio partono via SMS.', 'If WhatsApp or Telegram do not deliver within this time, service messages are sent by SMS.', 'Stellen WhatsApp oder Telegram nicht innerhalb dieser Zeit zu, werden Servicenachrichten per SMS gesendet.', 'Si WhatsApp ou Telegram ne remettent pas dans ce délai, les messages de service partent par SMS.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function template(): array
    {
        return [
            'OMNICHANNEL.TEMPLATE.ADD' => ['Aggiungi modello', 'Add template', 'Vorlage hinzufügen', 'Ajouter un modèle'],
            'OMNICHANNEL.TEMPLATE.FORM' => ['Modello di messaggio', 'Message template', 'Nachrichtenvorlage', 'Modèle de message'],
            'OMNICHANNEL.TEMPLATE.ACCOUNT' => ['Account del canale', 'Channel account', 'Kanalkonto', 'Compte de canal'],
            'OMNICHANNEL.TEMPLATE.CODE' => ['Codice interno', 'Internal code', 'Interner Code', 'Code interne'],
            'OMNICHANNEL.TEMPLATE.EXTERNAL_NAME' => ['Nome del modello presso Meta', 'Template name at Meta', 'Vorlagenname bei Meta', 'Nom du modèle chez Meta'],
            'OMNICHANNEL.TEMPLATE.CATEGORY' => ['Categoria', 'Category', 'Kategorie', 'Catégorie'],
            'OMNICHANNEL.TEMPLATE.CATEGORY_UTILITY' => ['Servizio (utility)', 'Utility', 'Service (Utility)', 'Service (utility)'],
            'OMNICHANNEL.TEMPLATE.CATEGORY_AUTHENTICATION' => ['Autenticazione', 'Authentication', 'Authentifizierung', 'Authentification'],
            'OMNICHANNEL.TEMPLATE.CATEGORY_MARKETING' => ['Marketing', 'Marketing', 'Marketing', 'Marketing'],
            'OMNICHANNEL.TEMPLATE.LOCALE' => ['Lingua', 'Language', 'Sprache', 'Langue'],
            'OMNICHANNEL.TEMPLATE.HEADER_MEDIA' => ['Intestazione multimediale', 'Header media', 'Kopfzeilen-Medium', 'Média d\'en-tête'],
            'OMNICHANNEL.TEMPLATE.MEDIA_NONE' => ['Nessuna', 'None', 'Keine', 'Aucun'],
            'OMNICHANNEL.TEMPLATE.MEDIA_DOCUMENT_PDF' => ['Documento PDF', 'PDF document', 'PDF-Dokument', 'Document PDF'],
            'OMNICHANNEL.TEMPLATE.MEDIA_IMAGE' => ['Immagine', 'Image', 'Bild', 'Image'],
            'OMNICHANNEL.TEMPLATE.APPROVAL' => ['Approvazione', 'Approval', 'Freigabe', 'Approbation'],
            'OMNICHANNEL.TEMPLATE.APPROVAL_DRAFT' => ['Bozza', 'Draft', 'Entwurf', 'Brouillon'],
            'OMNICHANNEL.TEMPLATE.APPROVAL_PENDING_APPROVAL' => ['In attesa di approvazione', 'Pending approval', 'Freigabe ausstehend', 'En attente d\'approbation'],
            'OMNICHANNEL.TEMPLATE.APPROVAL_APPROVED' => ['Approvato', 'Approved', 'Freigegeben', 'Approuvé'],
            'OMNICHANNEL.TEMPLATE.APPROVAL_REJECTED' => ['Rifiutato', 'Rejected', 'Abgelehnt', 'Refusé'],
            'OMNICHANNEL.TEMPLATE.BODY' => ['Testo del messaggio', 'Message body', 'Nachrichtentext', 'Texte du message'],
            'OMNICHANNEL.TEMPLATE.BODY_HINT' => ['Usa segnaposto numerati tra doppie parentesi graffe (primo, secondo, ...) per i valori variabili.', 'Use numbered placeholders between double curly braces (first, second, ...) for the variable values.', 'Verwenden Sie nummerierte Platzhalter in doppelten geschweiften Klammern (erster, zweiter, ...) für variable Werte.', 'Utilisez des paramètres numérotés entre doubles accolades (premier, deuxième, ...) pour les valeurs variables.'],
            'OMNICHANNEL.TEMPLATE.PLACEHOLDER_MAPPING' => ['Mappatura dei segnaposto', 'Placeholder mapping', 'Platzhalter-Zuordnung', 'Correspondance des paramètres'],
            'OMNICHANNEL.TEMPLATE.PLACEHOLDER_LABEL' => ['Etichetta (es. numero fattura)', 'Label (e.g. invoice number)', 'Bezeichnung (z. B. Rechnungsnummer)', 'Libellé (p. ex. numéro de facture)'],
            'OMNICHANNEL.TEMPLATE.PLACEHOLDER_SOURCE' => ['Campo ERP di origine', 'Source ERP field', 'ERP-Quellfeld', 'Champ ERP source'],
            'OMNICHANNEL.TEMPLATE.BUTTONS' => ['Pulsanti interattivi', 'Interactive buttons', 'Interaktive Schaltflächen', 'Boutons interactifs'],
            'OMNICHANNEL.TEMPLATE.ADD_BUTTON' => ['Aggiungi pulsante', 'Add button', 'Schaltfläche hinzufügen', 'Ajouter un bouton'],
            'OMNICHANNEL.TEMPLATE.BUTTON_ID' => ['Azione (es. CONFIRM_APPOINTMENT)', 'Action (e.g. CONFIRM_APPOINTMENT)', 'Aktion (z. B. CONFIRM_APPOINTMENT)', 'Action (p. ex. CONFIRM_APPOINTMENT)'],
            'OMNICHANNEL.TEMPLATE.BUTTON_QUICK_REPLY' => ['Risposta rapida', 'Quick reply', 'Schnellantwort', 'Réponse rapide'],
            'OMNICHANNEL.TEMPLATE.BUTTON_URL' => ['Collegamento (URL)', 'Link (URL)', 'Link (URL)', 'Lien (URL)'],
            'OMNICHANNEL.TEMPLATE.BUTTON_LABEL' => ['Testo del pulsante', 'Button label', 'Beschriftung der Schaltfläche', 'Libellé du bouton'],
            'OMNICHANNEL.TEMPLATE.BUTTON_URL_PLACEHOLDER' => ['https://', 'https://', 'https://', 'https://'],
            'OMNICHANNEL.TEMPLATE.PREVIEW' => ['Anteprima sul telefono', 'Phone preview', 'Vorschau auf dem Telefon', 'Aperçu sur le téléphone'],
        ];
    }
}
