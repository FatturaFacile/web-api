<?php

declare(strict_types=1);

namespace Database\Seeders\Translations;

use InvalidArgumentException;

/**
 * UI strings of the Aruba Fatturazione Elettronica API v2 integration: navigation and page titles, the connection settings with the quota gauge and the
 * callback URLs, the sent invoices with the SDI timeline, the received invoices with the buyer outcome, the financial communications, the demo SDI
 * simulator, the states of the invoices, the SDI notifications, the checks of the files and the toasts.
 * Each entry is [it, en, de, fr]; the Italian text serves it-CH and it-IT, the German text de-CH and the French text fr-CH.
 * Legal and technical acronyms (SDI, PDD, XML, ZIP, P7M, LIPE, FatturaPA, PEC, IVA) stay untranslated. Placeholders are written {name}.
 * The API messages and errors (lang/<locale>/aruba.php) are not repeated here.
 */
final class ArubaUiFrontendTranslations
{
    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::navigation(),
            self::states(),
            self::notifications(),
            self::settings(),
            self::sent(),
            self::received(),
            self::financial(),
            self::simulator(),
            self::shared(),
            self::checks(),
            self::messages(),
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
            'NAV.ARUBA' => ['Aruba Fatturazione', 'Aruba e-invoicing', 'Aruba E-Rechnung', 'Aruba facturation'],
            'NAV.ARUBA_SENT' => ['Fatture inviate', 'Sent invoices', 'Gesendete Rechnungen', 'Factures envoyées'],
            'NAV.ARUBA_RECEIVED' => ['Fatture ricevute', 'Received invoices', 'Empfangene Rechnungen', 'Factures reçues'],
            'NAV.ARUBA_FINANCIAL' => ['Comunicazioni finanziarie', 'Financial communications', 'Finanzmitteilungen', 'Communications financières'],
            'NAV.ARUBA_SIMULATOR' => ['Simulatore SDI (demo)', 'SDI simulator (demo)', 'SDI-Simulator (Demo)', 'Simulateur SDI (démo)'],
            'NAV.ARUBA_SETTINGS' => ['Impostazioni Aruba', 'Aruba settings', 'Aruba-Einstellungen', 'Paramètres Aruba'],
            'PAGE_TITLE.ARUBA_SENT' => ['Fatture inviate allo SDI tramite Aruba', 'Invoices sent to the SDI through Aruba', 'Über Aruba an das SDI gesendete Rechnungen', 'Factures envoyées au SDI via Aruba'],
            'PAGE_TITLE.ARUBA_RECEIVED' => ['Fatture ricevute tramite Aruba', 'Invoices received through Aruba', 'Über Aruba empfangene Rechnungen', 'Factures reçues via Aruba'],
            'PAGE_TITLE.ARUBA_FINANCIAL' => ['Comunicazioni finanziarie (LIPE e dati fatture)', 'Financial communications (LIPE and invoice data)', 'Finanzmitteilungen (LIPE und Rechnungsdaten)', 'Communications financières (LIPE et données de factures)'],
            'PAGE_TITLE.ARUBA_SIMULATOR' => ['Simulatore SDI dell\'ambiente demo', 'SDI simulator of the demo environment', 'SDI-Simulator der Demoumgebung', 'Simulateur SDI de l\'environnement de démonstration'],
            'PAGE_TITLE.ARUBA_SETTINGS' => ['Impostazioni dell\'integrazione Aruba', 'Aruba integration settings', 'Einstellungen der Aruba-Integration', 'Paramètres de l\'intégration Aruba'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function states(): array
    {
        return [
            'ARUBA.STATUS.processing' => ['Presa in carico', 'Processing', 'In Bearbeitung', 'Prise en charge'],
            'ARUBA.STATUS.processing_error' => ['Errore elaborazione', 'Processing error', 'Verarbeitungsfehler', 'Erreur de traitement'],
            'ARUBA.STATUS.sent' => ['Inviata', 'Sent', 'Gesendet', 'Envoyée'],
            'ARUBA.STATUS.rejected' => ['Scartata', 'Rejected', 'Zurückgewiesen', 'Rejetée'],
            'ARUBA.STATUS.not_delivered' => ['Non consegnata', 'Not delivered', 'Nicht zugestellt', 'Non remise'],
            'ARUBA.STATUS.undeliverable_address' => ['Recapito impossibile', 'Undeliverable address', 'Zustellung unmöglich', 'Adresse injoignable'],
            'ARUBA.STATUS.delivered' => ['Consegnata', 'Delivered', 'Zugestellt', 'Remise'],
            'ARUBA.STATUS.accepted' => ['Accettata', 'Accepted', 'Akzeptiert', 'Acceptée'],
            'ARUBA.STATUS.refused' => ['Rifiutata', 'Refused', 'Abgelehnt', 'Refusée'],
            'ARUBA.STATUS.deadline_expired' => ['Decorrenza termini', 'Deadline expired', 'Frist abgelaufen', 'Délai expiré'],
            'ARUBA.STATUS.received' => ['Ricevuta', 'Received', 'Empfangen', 'Reçue'],
            'ARUBA.STATUS_HELP.processing' => ['Aruba ha preso in carico il file e lo sta controllando.', 'Aruba received the file and is checking it.', 'Aruba hat die Datei übernommen und prüft sie.', 'Aruba a pris le fichier en charge et le contrôle.'],
            'ARUBA.STATUS_HELP.processing_error' => ['Il file non ha superato l\'elaborazione di Aruba: leggi l\'errore e invia di nuovo.', 'The file failed the Aruba processing: read the error and send again.', 'Die Datei hat die Verarbeitung bei Aruba nicht bestanden: Fehler lesen und erneut senden.', 'Le fichier n\'a pas passé le traitement d\'Aruba : lisez l\'erreur et renvoyez.'],
            'ARUBA.STATUS_HELP.sent' => ['Aruba ha inviato il file allo SDI, che deve ancora rispondere.', 'Aruba sent the file to the SDI, which has not answered yet.', 'Aruba hat die Datei an das SDI gesendet, das noch nicht geantwortet hat.', 'Aruba a envoyé le fichier au SDI, qui n\'a pas encore répondu.'],
            'ARUBA.STATUS_HELP.rejected' => ['Lo SDI ha scartato il file (notifica NS): correggi gli errori e invia una nuova fattura.', 'The SDI rejected the file (NS notification): fix the errors and send a new invoice.', 'Das SDI hat die Datei zurückgewiesen (Meldung NS): Fehler beheben und eine neue Rechnung senden.', 'Le SDI a rejeté le fichier (notification NS) : corrigez les erreurs et envoyez une nouvelle facture.'],
            'ARUBA.STATUS_HELP.not_delivered' => ['Lo SDI non è riuscito a consegnare la fattura (notifica MC): resta valida e disponibile nel cassetto fiscale del cliente.', 'The SDI could not deliver the invoice (MC notification): it stays valid and available in the tax drawer of the customer.', 'Das SDI konnte die Rechnung nicht zustellen (Meldung MC): sie bleibt gültig und im Steuerfach des Kunden abrufbar.', 'Le SDI n\'a pas pu remettre la facture (notification MC) : elle reste valable et disponible dans le tiroir fiscal du client.'],
            'ARUBA.STATUS_HELP.undeliverable_address' => ['Il destinatario non è raggiungibile (attestazione AT): la fattura è valida, informa il cliente.', 'The recipient cannot be reached (AT attestation): the invoice is valid, inform the customer.', 'Der Empfänger ist nicht erreichbar (Bestätigung AT): Die Rechnung ist gültig, Kunden informieren.', 'Le destinataire est injoignable (attestation AT) : la facture est valable, informez le client.'],
            'ARUBA.STATUS_HELP.delivered' => ['Lo SDI ha consegnato la fattura al destinatario (ricevuta RC).', 'The SDI delivered the invoice to the recipient (RC receipt).', 'Das SDI hat die Rechnung dem Empfänger zugestellt (Quittung RC).', 'Le SDI a remis la facture au destinataire (accusé RC).'],
            'ARUBA.STATUS_HELP.accepted' => ['Il committente ha accettato la fattura (notifica di esito EC01).', 'The buyer accepted the invoice (EC01 outcome notification).', 'Der Auftraggeber hat die Rechnung akzeptiert (Ergebnismeldung EC01).', 'L\'acheteur a accepté la facture (notification de résultat EC01).'],
            'ARUBA.STATUS_HELP.refused' => ['Il committente ha rifiutato la fattura (notifica di esito EC02).', 'The buyer refused the invoice (EC02 outcome notification).', 'Der Auftraggeber hat die Rechnung abgelehnt (Ergebnismeldung EC02).', 'L\'acheteur a refusé la facture (notification de résultat EC02).'],
            'ARUBA.STATUS_HELP.deadline_expired' => ['Il committente non ha risposto nei termini: la fattura si considera consegnata (notifica DT).', 'The buyer did not answer in time: the invoice is considered delivered (DT notification).', 'Der Auftraggeber hat nicht fristgerecht geantwortet: Die Rechnung gilt als zugestellt (Meldung DT).', 'L\'acheteur n\'a pas répondu dans le délai : la facture est réputée remise (notification DT).'],
            'ARUBA.STATUS_HELP.received' => ['Fattura ricevuta dallo SDI tramite Aruba.', 'Invoice received from the SDI through Aruba.', 'Über Aruba vom SDI empfangene Rechnung.', 'Facture reçue du SDI via Aruba.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function notifications(): array
    {
        return [
            'ARUBA.NOTIFY.NS' => ['Notifica di scarto (NS)', 'Rejection notice (NS)', 'Zurückweisungsmeldung (NS)', 'Notification de rejet (NS)'],
            'ARUBA.NOTIFY.RC' => ['Ricevuta di consegna (RC)', 'Delivery receipt (RC)', 'Zustellquittung (RC)', 'Accusé de remise (RC)'],
            'ARUBA.NOTIFY.MC' => ['Mancata consegna (MC)', 'Failed delivery (MC)', 'Nicht erfolgte Zustellung (MC)', 'Non-remise (MC)'],
            'ARUBA.NOTIFY.NE' => ['Notifica di esito (NE)', 'Outcome notification (NE)', 'Ergebnismeldung (NE)', 'Notification de résultat (NE)'],
            'ARUBA.NOTIFY.NE_EC01' => ['Esito committente: accettazione (NE EC01)', 'Buyer outcome: acceptance (NE EC01)', 'Ergebnis des Auftraggebers: Annahme (NE EC01)', 'Résultat de l\'acheteur : acceptation (NE EC01)'],
            'ARUBA.NOTIFY.NE_EC02' => ['Esito committente: rifiuto (NE EC02)', 'Buyer outcome: refusal (NE EC02)', 'Ergebnis des Auftraggebers: Ablehnung (NE EC02)', 'Résultat de l\'acheteur : refus (NE EC02)'],
            'ARUBA.NOTIFY.DT' => ['Decorrenza termini (DT)', 'Deadline expired (DT)', 'Fristablauf (DT)', 'Expiration du délai (DT)'],
            'ARUBA.NOTIFY.AT' => ['Attestazione di avvenuta trasmissione con impossibilità di recapito (AT)', 'Attestation of transmission with impossible delivery (AT)', 'Bestätigung der Übermittlung bei unmöglicher Zustellung (AT)', 'Attestation de transmission avec remise impossible (AT)'],
            'ARUBA.NOTIFY.MT' => ['File dei metadati (MT)', 'Metadata file (MT)', 'Metadatendatei (MT)', 'Fichier de métadonnées (MT)'],
            'ARUBA.ESITO.EC01' => ['Accettazione (EC01)', 'Acceptance (EC01)', 'Annahme (EC01)', 'Acceptation (EC01)'],
            'ARUBA.ESITO.EC02' => ['Rifiuto (EC02)', 'Refusal (EC02)', 'Ablehnung (EC02)', 'Refus (EC02)'],
            'ARUBA.ESITO.title' => ['Esito committente', 'Buyer outcome', 'Ergebnis des Auftraggebers', 'Réponse de l\'acheteur'],
            'ARUBA.ESITO.modalTitle' => ['Invia esito committente', 'Send buyer outcome', 'Ergebnis des Auftraggebers senden', 'Envoyer la réponse de l\'acheteur'],
            'ARUBA.ESITO.intro' => ['Comunica allo SDI se accetti o rifiuti la fattura. Vale per le fatture in formato PA ricevute da meno di 15 giorni e non si può annullare.', 'Tell the SDI whether you accept or refuse the invoice. It applies to PA-format invoices received less than 15 days ago and cannot be undone.', 'Teilen Sie dem SDI mit, ob Sie die Rechnung annehmen oder ablehnen. Gilt für Rechnungen im PA-Format, die vor weniger als 15 Tagen empfangen wurden, und kann nicht rückgängig gemacht werden.', 'Indiquez au SDI si vous acceptez ou refusez la facture. Cela vaut pour les factures au format PA reçues depuis moins de 15 jours et ne peut pas être annulé.'],
            'ARUBA.ESITO.reason' => ['Motivo del rifiuto', 'Reason for the refusal', 'Grund der Ablehnung', 'Motif du refus'],
            'ARUBA.ESITO_STATUS.submitted' => ['Inviato', 'Submitted', 'Übermittelt', 'Soumis'],
            'ARUBA.ESITO_STATUS.processing' => ['In elaborazione', 'Processing', 'In Bearbeitung', 'En cours de traitement'],
            'ARUBA.ESITO_STATUS.ok' => ['Completato', 'Completed', 'Abgeschlossen', 'Terminé'],
            'ARUBA.ESITO_STATUS.failed' => ['Fallito', 'Failed', 'Fehlgeschlagen', 'Échoué'],
            'ARUBA.TIMELINE.created' => ['File caricato su Aruba', 'File uploaded to Aruba', 'Datei zu Aruba hochgeladen', 'Fichier envoyé à Aruba'],
            'ARUBA.TIMELINE.waiting' => ['In attesa delle notifiche dello SDI', 'Waiting for the SDI notifications', 'Warten auf die Meldungen des SDI', 'En attente des notifications du SDI'],
            'ARUBA.ERR.SYNC' => ['Controllo sincrono non superato (codice {code})', 'Synchronous check failed (code {code})', 'Synchrone Prüfung nicht bestanden (Code {code})', 'Contrôle synchrone non réussi (code {code})'],
            'ARUBA.ERR.ASYNC' => ['Controllo asincrono non superato (codice {code})', 'Asynchronous check failed (code {code})', 'Asynchrone Prüfung nicht bestanden (Code {code})', 'Contrôle asynchrone non réussi (code {code})'],
            'ARUBA.ERR.SDI' => ['Controllo dello SDI non superato (codice {code})', 'SDI check failed (code {code})', 'SDI-Prüfung nicht bestanden (Code {code})', 'Contrôle du SDI non réussi (code {code})'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function settings(): array
    {
        return [
            'ARUBA.SETTINGS.title' => ['Integrazione Aruba Fatturazione Elettronica', 'Aruba e-invoicing integration', 'Aruba E-Rechnungs-Integration', 'Intégration Aruba facturation électronique'],
            'ARUBA.SETTINGS.subtitle' => ['Collega l\'azienda ad Aruba (API v2) per inviare e ricevere fatture elettroniche tramite lo SDI.', 'Connect the company to Aruba (API v2) to send and receive e-invoices through the SDI.', 'Verbinden Sie das Unternehmen mit Aruba (API v2), um E-Rechnungen über das SDI zu senden und zu empfangen.', 'Connectez la société à Aruba (API v2) pour envoyer et recevoir des factures électroniques via le SDI.'],
            'ARUBA.SETTINGS.connection' => ['Connessione', 'Connection', 'Verbindung', 'Connexion'],
            'ARUBA.SETTINGS.environment' => ['Ambiente', 'Environment', 'Umgebung', 'Environnement'],
            'ARUBA.ENVIRONMENT.demo' => ['Demo', 'Demo', 'Demo', 'Démo'],
            'ARUBA.ENVIRONMENT.production' => ['Produzione', 'Production', 'Produktion', 'Production'],
            'ARUBA.SETTINGS.productionHint' => ['In produzione le fatture arrivano allo SDI reale: controlla le credenziali prima di salvare.', 'In production the invoices reach the real SDI: check the credentials before saving.', 'In der Produktion erreichen die Rechnungen das echte SDI: Zugangsdaten vor dem Speichern prüfen.', 'En production, les factures atteignent le vrai SDI : vérifiez les identifiants avant d\'enregistrer.'],
            'ARUBA.SETTINGS.username' => ['Nome utente Aruba', 'Aruba user name', 'Aruba-Benutzername', 'Nom d\'utilisateur Aruba'],
            'ARUBA.SETTINGS.password' => ['Password Aruba', 'Aruba password', 'Aruba-Passwort', 'Mot de passe Aruba'],
            'ARUBA.SETTINGS.passwordKeep' => ['Lascia vuoto per mantenere la password salvata', 'Leave blank to keep the stored password', 'Leer lassen, um das gespeicherte Passwort zu behalten', 'Laissez vide pour conserver le mot de passe enregistré'],
            'ARUBA.SETTINGS.recipientCode' => ['Codice destinatario Aruba', 'Aruba recipient code', 'Aruba-Empfängercode', 'Code destinataire Aruba'],
            'ARUBA.SETTINGS.recipientHint' => ['Codice di riferimento del canale Aruba: {code}', 'Reference code of the Aruba channel: {code}', 'Referenzcode des Aruba-Kanals: {code}', 'Code de référence du canal Aruba : {code}'],
            'ARUBA.SETTINGS.senderVat' => ['Partita IVA del cedente', 'Seller VAT number', 'MwSt-Nummer des Verkäufers', 'Numéro de TVA du vendeur'],
            'ARUBA.SETTINGS.senderVatHint' => ['Serve per gli account multicedente e per i filtri di ricerca di Aruba; lascia vuoto se l\'account ha una sola azienda.', 'Needed for multi-seller accounts and the Aruba search filters; leave blank if the account has a single company.', 'Nötig für Multi-Verkäufer-Konten und die Suchfilter von Aruba; leer lassen, wenn das Konto nur ein Unternehmen hat.', 'Nécessaire pour les comptes multi-cédants et les filtres de recherche d\'Aruba ; laissez vide si le compte n\'a qu\'une société.'],
            'ARUBA.SETTINGS.tier' => ['Livello (tier) dell\'account', 'Account tier', 'Stufe (Tier) des Kontos', 'Niveau (tier) du compte'],
            'ARUBA.SETTINGS.tierOption' => ['Tier {tier}: {hourly} richieste all\'ora', 'Tier {tier}: {hourly} requests per hour', 'Tier {tier}: {hourly} Anfragen pro Stunde', 'Tier {tier} : {hourly} requêtes par heure'],
            'ARUBA.SETTINGS.autoSign' => ['Firma automatica di Aruba', 'Automatic signature by Aruba', 'Automatische Signatur durch Aruba', 'Signature automatique par Aruba'],
            'ARUBA.SETTINGS.autoSignHint' => ['Aruba firma i file XML con il suo certificato qualificato prima dell\'invio.', 'Aruba signs the XML files with its qualified certificate before sending.', 'Aruba signiert die XML-Dateien vor dem Versand mit seinem qualifizierten Zertifikat.', 'Aruba signe les fichiers XML avec son certificat qualifié avant l\'envoi.'],
            'ARUBA.SETTINGS.enabled' => ['Integrazione attiva', 'Integration enabled', 'Integration aktiv', 'Intégration active'],
            'ARUBA.SETTINGS.activateChannel' => ['Usa Aruba come canale SDI dell\'azienda', 'Use Aruba as the SDI channel of the company', 'Aruba als SDI-Kanal des Unternehmens verwenden', 'Utiliser Aruba comme canal SDI de la société'],
            'ARUBA.SETTINGS.activateChannelHint' => ['Le fatture si inviano allo SDI da Aruba e le ricevute arrivano da Aruba.', 'Invoices go to the SDI through Aruba and the receipts come back through Aruba.', 'Rechnungen gehen über Aruba an das SDI, die Quittungen kommen über Aruba zurück.', 'Les factures partent vers le SDI via Aruba et les accusés reviennent par Aruba.'],
            'ARUBA.SETTINGS.testConnection' => ['Verifica la connessione', 'Test the connection', 'Verbindung testen', 'Tester la connexion'],
            'ARUBA.SETTINGS.account' => ['Account Aruba', 'Aruba account', 'Aruba-Konto', 'Compte Aruba'],
            'ARUBA.SETTINGS.token' => ['Accesso', 'Access', 'Zugang', 'Accès'],
            'ARUBA.SETTINGS.tokenValid' => ['Sessione attiva', 'Session active', 'Sitzung aktiv', 'Session active'],
            'ARUBA.SETTINGS.tokenExpired' => ['Sessione scaduta: si rinnova alla prossima richiesta', 'Session expired: it renews on the next request', 'Sitzung abgelaufen: sie wird bei der nächsten Anfrage erneuert', 'Session expirée : elle se renouvelle à la prochaine requête'],
            'ARUBA.SETTINGS.lastSignin' => ['Ultimo accesso', 'Last sign-in', 'Letzte Anmeldung', 'Dernière connexion'],
            'ARUBA.SETTINGS.lastSyncOut' => ['Ultima lettura fatture inviate', 'Last read of sent invoices', 'Letzter Abruf gesendeter Rechnungen', 'Dernière lecture des factures envoyées'],
            'ARUBA.SETTINGS.lastSyncIn' => ['Ultima lettura fatture ricevute', 'Last read of received invoices', 'Letzter Abruf empfangener Rechnungen', 'Dernière lecture des factures reçues'],
            'ARUBA.SETTINGS.annualLimit' => ['Richieste annue del tier', 'Yearly requests of the tier', 'Jahresanfragen der Stufe', 'Requêtes annuelles du tier'],
            'ARUBA.SETTINGS.lastError' => ['Ultimo errore di Aruba', 'Last Aruba error', 'Letzter Aruba-Fehler', 'Dernière erreur Aruba'],
            'ARUBA.SETTINGS.hourlyQuota' => ['Quota oraria di richieste', 'Hourly request quota', 'Stündliches Anfragekontingent', 'Quota horaire de requêtes'],
            'ARUBA.SETTINGS.quotaUsed' => ['{used} di {limit} richieste usate in quest\'ora', '{used} of {limit} requests used this hour', '{used} von {limit} Anfragen in dieser Stunde verbraucht', '{used} requêtes sur {limit} utilisées cette heure'],
            'ARUBA.SETTINGS.quotaResets' => ['si azzera tra {minutes} min', 'resets in {minutes} min', 'wird in {minutes} Min. zurückgesetzt', 'remise à zéro dans {minutes} min'],
            'ARUBA.SETTINGS.space' => ['Spazio di archiviazione', 'Storage space', 'Speicherplatz', 'Espace de stockage'],
            'ARUBA.SETTINGS.spaceUsed' => ['{used} KB usati su {max} KB', '{used} KB used of {max} KB', '{used} KB von {max} KB belegt', '{used} Ko utilisés sur {max} Ko'],
            'ARUBA.SETTINGS.webhooks' => ['Callback di Aruba (webhook)', 'Aruba callbacks (webhooks)', 'Aruba-Callbacks (Webhooks)', 'Callbacks Aruba (webhooks)'],
            'ARUBA.SETTINGS.webhooksIntro' => ['Registra questi indirizzi nel pannello Aruba e indica la chiave API qui sotto: Aruba la invia nell\'intestazione Authorization di ogni chiamata.', 'Register these addresses in the Aruba panel and give the API key below: Aruba sends it in the Authorization header of every call.', 'Hinterlegen Sie diese Adressen im Aruba-Panel und geben Sie den API-Schlüssel unten an: Aruba sendet ihn im Authorization-Header jedes Aufrufs.', 'Enregistrez ces adresses dans le panneau Aruba et indiquez la clé API ci-dessous : Aruba l\'envoie dans l\'en-tête Authorization de chaque appel.'],
            'ARUBA.WEBHOOK.createInvoice' => ['Nuova fattura ricevuta', 'New invoice received', 'Neue Rechnung empfangen', 'Nouvelle facture reçue'],
            'ARUBA.WEBHOOK.createNotification' => ['Nuova notifica SDI', 'New SDI notification', 'Neue SDI-Meldung', 'Nouvelle notification SDI'],
            'ARUBA.WEBHOOK.updateInvoiceStatus' => ['Cambio di stato di una fattura', 'Invoice status change', 'Statuswechsel einer Rechnung', 'Changement de statut d\'une facture'],
            'ARUBA.WEBHOOK.updateUsage' => ['Aggiornamento dell\'utilizzo', 'Usage update', 'Aktualisierung der Nutzung', 'Mise à jour de l\'utilisation'],
            'ARUBA.SETTINGS.webhookKey' => ['Chiave API dei callback', 'Callback API key', 'API-Schlüssel der Callbacks', 'Clé API des callbacks'],
            'ARUBA.SETTINGS.webhookKeyHint' => ['Se la cambi, la vecchia chiave smette di funzionare subito: aggiornala nel pannello Aruba.', 'If you change it, the old key stops working at once: update it in the Aruba panel.', 'Wenn Sie ihn ändern, funktioniert der alte Schlüssel sofort nicht mehr: im Aruba-Panel aktualisieren.', 'Si vous la changez, l\'ancienne clé cesse de fonctionner aussitôt : mettez-la à jour dans le panneau Aruba.'],
            'ARUBA.SETTINGS.rotate' => ['Genera nuova chiave', 'Generate a new key', 'Neuen Schlüssel erzeugen', 'Générer une nouvelle clé'],
            'ARUBA.SETTINGS.rotateConfirm' => ['Generare una nuova chiave? La vecchia smette di funzionare.', 'Generate a new key? The old one stops working.', 'Neuen Schlüssel erzeugen? Der alte funktioniert nicht mehr.', 'Générer une nouvelle clé ? L\'ancienne cesse de fonctionner.'],
            'ARUBA.SETTINGS.multicedenti' => ['Aziende collegate (multicedenti)', 'Linked companies (multi-seller)', 'Verknüpfte Unternehmen (Multi-Verkäufer)', 'Sociétés liées (multi-cédants)'],
            'ARUBA.SETTINGS.syncCompanies' => ['Sincronizza le aziende', 'Synchronise the companies', 'Unternehmen synchronisieren', 'Synchroniser les sociétés'],
            'ARUBA.SETTINGS.companiesReport' => ['Aggiorna il report di utilizzo', 'Update the usage report', 'Nutzungsbericht aktualisieren', 'Mettre à jour le rapport d\'utilisation'],
            'ARUBA.SETTINGS.noCompanies' => ['Nessuna azienda collegata: sincronizza per leggerle da Aruba.', 'No linked company: synchronise to read them from Aruba.', 'Kein verknüpftes Unternehmen: synchronisieren, um sie von Aruba zu lesen.', 'Aucune société liée : synchronisez pour les lire depuis Aruba.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sent(): array
    {
        return [
            'ARUBA.SENT.title' => ['Fatture inviate', 'Sent invoices', 'Gesendete Rechnungen', 'Factures envoyées'],
            'ARUBA.SENT.subtitle' => ['Stato di ogni fattura inviata allo SDI tramite Aruba, con notifiche, errori e file.', 'State of every invoice sent to the SDI through Aruba, with notifications, errors and files.', 'Status jeder über Aruba an das SDI gesendeten Rechnung, mit Meldungen, Fehlern und Dateien.', 'État de chaque facture envoyée au SDI via Aruba, avec notifications, erreurs et fichiers.'],
            'ARUBA.SENT.empty' => ['Nessuna fattura inviata tramite Aruba.', 'No invoice sent through Aruba.', 'Keine über Aruba gesendete Rechnung.', 'Aucune facture envoyée via Aruba.'],
            'ARUBA.SENT.timeline' => ['Cronologia SDI', 'SDI timeline', 'SDI-Verlauf', 'Chronologie SDI'],
            'ARUBA.SENT.upload' => ['Carica un file FatturaPA', 'Upload a FatturaPA file', 'FatturaPA-Datei hochladen', 'Envoyer un fichier FatturaPA'],
            'ARUBA.SENT.uploadIntro' => ['Scegli un file XML (firmato da Aruba) oppure un file già firmato .p7m o XAdES. Il file è controllato prima dell\'invio.', 'Choose an XML file (signed by Aruba) or an already signed .p7m or XAdES file. The file is checked before it is sent.', 'Wählen Sie eine XML-Datei (von Aruba signiert) oder eine bereits signierte .p7m- oder XAdES-Datei. Die Datei wird vor dem Versand geprüft.', 'Choisissez un fichier XML (signé par Aruba) ou un fichier déjà signé .p7m ou XAdES. Le fichier est contrôlé avant l\'envoi.'],
            'ARUBA.SENT.bulkDownload' => ['Scarica archivio ({count})', 'Download archive ({count})', 'Archiv herunterladen ({count})', 'Télécharger l\'archive ({count})'],
            'ARUBA.SENT.bulkTitle' => ['Archivio delle fatture selezionate', 'Archive of the selected invoices', 'Archiv der ausgewählten Rechnungen', 'Archive des factures sélectionnées'],
            'ARUBA.SENT.bulkHint' => ['Aruba prepara l\'archivio in background (al massimo 100 download e 50 MB al giorno): il download parte quando è pronto.', 'Aruba prepares the archive in the background (at most 100 downloads and 50 MB a day): the download starts when it is ready.', 'Aruba erstellt das Archiv im Hintergrund (höchstens 100 Downloads und 50 MB pro Tag): der Download startet, sobald es bereit ist.', 'Aruba prépare l\'archive en arrière-plan (au plus 100 téléchargements et 50 Mo par jour) : le téléchargement démarre dès qu\'elle est prête.'],
            'ARUBA.UPLOAD.unsigned' => ['XML da firmare con Aruba', 'XML to be signed by Aruba', 'Von Aruba zu signierendes XML', 'XML à signer par Aruba'],
            'ARUBA.UPLOAD.signed' => ['File già firmato (.p7m o XAdES)', 'Already signed file (.p7m or XAdES)', 'Bereits signierte Datei (.p7m oder XAdES)', 'Fichier déjà signé (.p7m ou XAdES)'],
            'ARUBA.UPLOAD.file' => ['File', 'File', 'Datei', 'Fichier'],
            'ARUBA.UPLOAD.fileHint' => ['Massimo 5 MB.', 'At most 5 MB.', 'Höchstens 5 MB.', '5 Mo au maximum.'],
            'ARUBA.UPLOAD.dryRun' => ['Prova senza inviare (Aruba controlla il file ma non lo trasmette)', 'Test run without sending (Aruba checks the file but does not transmit it)', 'Testlauf ohne Versand (Aruba prüft die Datei, übermittelt sie aber nicht)', 'Essai sans envoi (Aruba contrôle le fichier mais ne le transmet pas)'],
            'ARUBA.UPLOAD.skipExtraSchema' => ['Salta i controlli extra-schema di Aruba', 'Skip the extra-schema checks of Aruba', 'Extra-Schema-Prüfungen von Aruba überspringen', 'Ignorer les contrôles extra-schéma d\'Aruba'],
            'ARUBA.UPLOAD.check' => ['Controlla il file', 'Check the file', 'Datei prüfen', 'Contrôler le fichier'],
            'ARUBA.UPLOAD.checkOk' => ['Il file ha superato tutti i controlli.', 'The file passed every check.', 'Die Datei hat alle Prüfungen bestanden.', 'Le fichier a passé tous les contrôles.'],
            'ARUBA.DL_TYPE.DownloadXml' => ['Fatture XML', 'XML invoices', 'XML-Rechnungen', 'Factures XML'],
            'ARUBA.DL_TYPE.DownloadP7m' => ['Fatture firmate (P7M)', 'Signed invoices (P7M)', 'Signierte Rechnungen (P7M)', 'Factures signées (P7M)'],
            'ARUBA.DL_TYPE.DownloadPdf' => ['Copie PDF', 'PDF copies', 'PDF-Kopien', 'Copies PDF'],
            'ARUBA.DL_TYPE.DownloadNotifications' => ['Notifiche dello SDI', 'SDI notifications', 'SDI-Meldungen', 'Notifications du SDI'],
            'ARUBA.DL_TYPE.DownloadAchiving' => ['Pacchetto per la conservazione', 'Preservation package', 'Paket für die Aufbewahrung', 'Paquet de conservation'],
            'ARUBA.DL_TYPE.ReportExcel' => ['Report Excel', 'Excel report', 'Excel-Bericht', 'Rapport Excel'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function received(): array
    {
        return [
            'ARUBA.RECEIVED.title' => ['Fatture ricevute', 'Received invoices', 'Empfangene Rechnungen', 'Factures reçues'],
            'ARUBA.RECEIVED.subtitle' => ['Fatture dei fornitori arrivate dallo SDI tramite Aruba: leggile, importale e rispondi come committente.', 'Supplier invoices that came from the SDI through Aruba: read them, import them and answer as the buyer.', 'Lieferantenrechnungen, die über Aruba vom SDI kamen: lesen, importieren und als Auftraggeber antworten.', 'Factures de fournisseurs arrivées du SDI via Aruba : lisez-les, importez-les et répondez en tant qu\'acheteur.'],
            'ARUBA.RECEIVED.empty' => ['Nessuna fattura ricevuta tramite Aruba.', 'No invoice received through Aruba.', 'Keine über Aruba empfangene Rechnung.', 'Aucune facture reçue via Aruba.'],
            'ARUBA.IMPORT.done' => ['Importata', 'Imported', 'Importiert', 'Importée'],
            'ARUBA.IMPORT.failed' => ['Importazione non riuscita', 'Import failed', 'Import fehlgeschlagen', 'Import échoué'],
            'ARUBA.IMPORT.pending' => ['Da importare', 'To import', 'Zu importieren', 'À importer'],
            'ARUBA.FILTER.searchReceived' => ['Cerca per fornitore, numero o file', 'Search by supplier, number or file', 'Nach Lieferant, Nummer oder Datei suchen', 'Rechercher par fournisseur, numéro ou fichier'],
            'ARUBA.FILTER.allImports' => ['Tutte', 'All', 'Alle', 'Toutes'],
            'ARUBA.FILTER.imported' => ['Importazione', 'Import', 'Import', 'Import'],
            'ARUBA.FILTER.importedYes' => ['Già importate', 'Already imported', 'Bereits importiert', 'Déjà importées'],
            'ARUBA.FILTER.importedNo' => ['Da importare', 'To import', 'Zu importieren', 'À importer'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function financial(): array
    {
        return [
            'ARUBA.COMFIN.title' => ['Comunicazioni finanziarie', 'Financial communications', 'Finanzmitteilungen', 'Communications financières'],
            'ARUBA.COMFIN.subtitle' => ['Liquidazioni periodiche IVA (LIPE) e dati delle fatture inviati all\'Agenzia delle Entrate tramite Aruba.', 'Periodic VAT settlements (LIPE) and invoice data sent to the Italian Revenue Agency through Aruba.', 'Periodische MwSt-Abrechnungen (LIPE) und Rechnungsdaten, über Aruba an die italienische Steuerbehörde gesendet.', 'Liquidations périodiques de TVA (LIPE) et données de factures envoyées à l\'administration fiscale italienne via Aruba.'],
            'ARUBA.COMFIN.empty' => ['Nessuna comunicazione inviata.', 'No communication sent.', 'Keine Mitteilung gesendet.', 'Aucune communication envoyée.'],
            'ARUBA.COMFIN.submit' => ['Invia una comunicazione', 'Send a communication', 'Mitteilung senden', 'Envoyer une communication'],
            'ARUBA.COMFIN.intro' => ['Scegli il tipo e il file XML già firmato (CAdES, .p7m). Aruba lo inoltra e restituisce l\'esito.', 'Choose the type and the already signed XML file (CAdES, .p7m). Aruba forwards it and returns the outcome.', 'Wählen Sie den Typ und die bereits signierte XML-Datei (CAdES, .p7m). Aruba leitet sie weiter und liefert das Ergebnis.', 'Choisissez le type et le fichier XML déjà signé (CAdES, .p7m). Aruba le transmet et renvoie le résultat.'],
            'ARUBA.COMFIN.fileHint' => ['File firmato, massimo 5 MB.', 'Signed file, at most 5 MB.', 'Signierte Datei, höchstens 5 MB.', 'Fichier signé, 5 Mo au maximum.'],
            'ARUBA.COMFIN.arubaUser' => ['Utente Aruba (facoltativo)', 'Aruba user (optional)', 'Aruba-Benutzer (optional)', 'Utilisateur Aruba (facultatif)'],
            'ARUBA.COMFIN.arubaUserHint' => ['Per gli account multicedente indica l\'utente dell\'azienda; altrimenti si usa quello della connessione.', 'For multi-seller accounts give the user of the company; otherwise the one of the connection is used.', 'Bei Multi-Verkäufer-Konten den Benutzer des Unternehmens angeben; sonst wird der der Verbindung verwendet.', 'Pour les comptes multi-cédants, indiquez l\'utilisateur de la société ; sinon celui de la connexion est utilisé.'],
            'ARUBA.COMFIN.codes' => ['Codici di esito', 'Outcome codes', 'Ergebniscodes', 'Codes de résultat'],
            'ARUBA.COMFIN.result' => ['Esito', 'Result', 'Ergebnis', 'Résultat'],
            'ARUBA.COMFIN.notifyResult' => ['Esito notifica', 'Notification result', 'Ergebnis der Meldung', 'Résultat de la notification'],
            'ARUBA.COMFIN.elaboratedResult' => ['Esito elaborazione', 'Elaboration result', 'Ergebnis der Verarbeitung', 'Résultat du traitement'],
            'ARUBA.COMFIN.TYPE.LI' => ['Liquidazione periodica IVA (LIPE)', 'Periodic VAT settlement (LIPE)', 'Periodische MwSt-Abrechnung (LIPE)', 'Liquidation périodique de TVA (LIPE)'],
            'ARUBA.COMFIN.TYPE.DF' => ['Dati delle fatture', 'Invoice data', 'Rechnungsdaten', 'Données de factures'],
            'ARUBA.COMFIN.STATUS.submitted' => ['Inviata', 'Submitted', 'Übermittelt', 'Soumise'],
            'ARUBA.COMFIN.STATUS.completed' => ['Esito disponibile', 'Outcome available', 'Ergebnis verfügbar', 'Résultat disponible'],
            'ARUBA.COMFIN.STATUS.failed' => ['Fallita', 'Failed', 'Fehlgeschlagen', 'Échouée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function simulator(): array
    {
        return [
            'ARUBA.SIMULATOR.title' => ['Simulatore SDI', 'SDI simulator', 'SDI-Simulator', 'Simulateur SDI'],
            'ARUBA.SIMULATOR.subtitle' => ['Prova il ciclo completo nell\'ambiente demo di Aruba, senza lo SDI reale.', 'Try the whole cycle in the Aruba demo environment, without the real SDI.', 'Testen Sie den gesamten Ablauf in der Aruba-Demoumgebung, ohne das echte SDI.', 'Essayez le cycle complet dans l\'environnement de démonstration d\'Aruba, sans le vrai SDI.'],
            'ARUBA.SIMULATOR.demoOnly' => ['Il simulatore esiste solo nell\'ambiente demo: passa all\'ambiente demo nelle impostazioni Aruba per usarlo.', 'The simulator exists only in the demo environment: switch to the demo environment in the Aruba settings to use it.', 'Den Simulator gibt es nur in der Demoumgebung: Wechseln Sie in den Aruba-Einstellungen zur Demoumgebung, um ihn zu nutzen.', 'Le simulateur n\'existe que dans l\'environnement de démonstration : passez à l\'environnement démo dans les paramètres Aruba pour l\'utiliser.'],
            'ARUBA.SIMULATOR.receivedTitle' => ['Simula una fattura ricevuta', 'Simulate a received invoice', 'Empfangene Rechnung simulieren', 'Simuler une facture reçue'],
            'ARUBA.SIMULATOR.receivedIntro' => ['Aruba finge di ricevere dallo SDI una fattura per il tuo account: arriva poi tra le fatture ricevute.', 'Aruba pretends to receive an invoice from the SDI for your account: it then shows up among the received invoices.', 'Aruba tut so, als erhielte es vom SDI eine Rechnung für Ihr Konto: Sie erscheint dann unter den empfangenen Rechnungen.', 'Aruba fait comme s\'il recevait du SDI une facture pour votre compte : elle apparaît ensuite parmi les factures reçues.'],
            'ARUBA.SIMULATOR.country' => ['Paese del destinatario', 'Recipient country', 'Land des Empfängers', 'Pays du destinataire'],
            'ARUBA.SIMULATOR.vat' => ['Partita IVA del destinatario', 'Recipient VAT number', 'MwSt-Nummer des Empfängers', 'Numéro de TVA du destinataire'],
            'ARUBA.SIMULATOR.vatHint' => ['Se vuoto si usa la partita IVA del cedente o quella dell\'account.', 'If blank the seller VAT number or the one of the account is used.', 'Wenn leer, wird die MwSt-Nummer des Verkäufers oder des Kontos verwendet.', 'Si vide, le numéro de TVA du vendeur ou celui du compte est utilisé.'],
            'ARUBA.SIMULATOR.fiscalCode' => ['Codice fiscale del destinatario', 'Recipient fiscal code', 'Steuernummer des Empfängers', 'Code fiscal du destinataire'],
            'ARUBA.SIMULATOR.receivedAction' => ['Simula la ricezione', 'Simulate the receipt', 'Empfang simulieren', 'Simuler la réception'],
            'ARUBA.SIMULATOR.receivedDone' => ['Fattura simulata: {file}', 'Simulated invoice: {file}', 'Simulierte Rechnung: {file}', 'Facture simulée : {file}'],
            'ARUBA.SIMULATOR.notificationTitle' => ['Simula una notifica su una fattura inviata', 'Simulate a notification on a sent invoice', 'Meldung zu einer gesendeten Rechnung simulieren', 'Simuler une notification sur une facture envoyée'],
            'ARUBA.SIMULATOR.notificationIntro' => ['Scegli una fattura inviata e la risposta che lo SDI deve darle.', 'Choose a sent invoice and the answer the SDI must give it.', 'Wählen Sie eine gesendete Rechnung und die Antwort, die das SDI geben soll.', 'Choisissez une facture envoyée et la réponse que le SDI doit lui donner.'],
            'ARUBA.SIMULATOR.invoice' => ['Fattura inviata', 'Sent invoice', 'Gesendete Rechnung', 'Facture envoyée'],
            'ARUBA.SIMULATOR.chooseInvoice' => ['Scegli una fattura', 'Choose an invoice', 'Rechnung wählen', 'Choisir une facture'],
            'ARUBA.SIMULATOR.notification' => ['Notifica', 'Notification', 'Meldung', 'Notification'],
            'ARUBA.SIMULATOR.notificationAction' => ['Simula la notifica', 'Simulate the notification', 'Meldung simulieren', 'Simuler la notification'],
            'ARUBA.SIMULATOR.TYPE.RC' => ['Ricevuta di consegna (RC)', 'Delivery receipt (RC)', 'Zustellquittung (RC)', 'Accusé de remise (RC)'],
            'ARUBA.SIMULATOR.TYPE.NS' => ['Notifica di scarto (NS)', 'Rejection notice (NS)', 'Zurückweisungsmeldung (NS)', 'Notification de rejet (NS)'],
            'ARUBA.SIMULATOR.TYPE.MC' => ['Mancata consegna (MC)', 'Failed delivery (MC)', 'Nicht erfolgte Zustellung (MC)', 'Non-remise (MC)'],
            'ARUBA.SIMULATOR.TYPE.AT' => ['Impossibilità di recapito (AT)', 'Impossible delivery (AT)', 'Unmögliche Zustellung (AT)', 'Remise impossible (AT)'],
            'ARUBA.SIMULATOR.TYPE.NE_EC01' => ['Esito committente: accettazione (EC01)', 'Buyer outcome: acceptance (EC01)', 'Ergebnis des Auftraggebers: Annahme (EC01)', 'Résultat de l\'acheteur : acceptation (EC01)'],
            'ARUBA.SIMULATOR.TYPE.NE_EC02' => ['Esito committente: rifiuto (EC02)', 'Buyer outcome: refusal (EC02)', 'Ergebnis des Auftraggebers: Ablehnung (EC02)', 'Résultat de l\'acheteur : refus (EC02)'],
            'ARUBA.SIMULATOR.TYPE.DT' => ['Decorrenza termini (DT)', 'Deadline expired (DT)', 'Fristablauf (DT)', 'Expiration du délai (DT)'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function shared(): array
    {
        return [
            'ARUBA.ACTION.save' => ['Salva', 'Save', 'Speichern', 'Enregistrer'],
            'ARUBA.ACTION.copy' => ['Copia', 'Copy', 'Kopieren', 'Copier'],
            'ARUBA.ACTION.show' => ['Mostra', 'Show', 'Anzeigen', 'Afficher'],
            'ARUBA.ACTION.hide' => ['Nascondi', 'Hide', 'Verbergen', 'Masquer'],
            'ARUBA.ACTION.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'ARUBA.ACTION.sync' => ['Sincronizza con Aruba', 'Synchronise with Aruba', 'Mit Aruba synchronisieren', 'Synchroniser avec Aruba'],
            'ARUBA.ACTION.syncNotifications' => ['Leggi le notifiche', 'Read the notifications', 'Meldungen abrufen', 'Lire les notifications'],
            'ARUBA.ACTION.details' => ['Dettagli', 'Details', 'Details', 'Détails'],
            'ARUBA.ACTION.pdd' => ['PDD (conservazione)', 'PDD (preservation)', 'PDD (Aufbewahrung)', 'PDD (conservation)'],
            'ARUBA.ACTION.preview' => ['Anteprima leggibile', 'Readable preview', 'Lesbare Vorschau', 'Aperçu lisible'],
            'ARUBA.ACTION.import' => ['Importa tra le fatture fornitori', 'Import into supplier invoices', 'In Lieferantenrechnungen importieren', 'Importer dans les factures fournisseurs'],
            'ARUBA.ACTION.sendEsito' => ['Invia esito committente', 'Send buyer outcome', 'Ergebnis des Auftraggebers senden', 'Envoyer la réponse de l\'acheteur'],
            'ARUBA.ACTION.send' => ['Invia', 'Send', 'Senden', 'Envoyer'],
            'ARUBA.ACTION.select' => ['Seleziona', 'Select', 'Auswählen', 'Sélectionner'],
            'ARUBA.ACTION.requestArchive' => ['Richiedi l\'archivio', 'Request the archive', 'Archiv anfordern', 'Demander l\'archive'],
            'ARUBA.ACTION.sendToSdi' => ['Invia allo SDI tramite Aruba', 'Send to the SDI through Aruba', 'Über Aruba an das SDI senden', 'Envoyer au SDI via Aruba'],
            'ARUBA.COMMON.yes' => ['Sì', 'Yes', 'Ja', 'Oui'],
            'ARUBA.COMMON.no' => ['No', 'No', 'Nein', 'Non'],
            'ARUBA.COLUMN.invoice' => ['Fattura', 'Invoice', 'Rechnung', 'Facture'],
            'ARUBA.COLUMN.receiver' => ['Destinatario', 'Recipient', 'Empfänger', 'Destinataire'],
            'ARUBA.COLUMN.supplier' => ['Fornitore', 'Supplier', 'Lieferant', 'Fournisseur'],
            'ARUBA.COLUMN.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'ARUBA.COLUMN.sdiId' => ['Identificativo SDI', 'SDI identifier', 'SDI-Kennung', 'Identifiant SDI'],
            'ARUBA.COLUMN.date' => ['Data', 'Date', 'Datum', 'Date'],
            'ARUBA.COLUMN.total' => ['Totale', 'Total', 'Total', 'Total'],
            'ARUBA.COLUMN.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'ARUBA.COLUMN.import' => ['Importazione', 'Import', 'Import', 'Import'],
            'ARUBA.COLUMN.signed' => ['Firmata', 'Signed', 'Signiert', 'Signée'],
            'ARUBA.COLUMN.company' => ['Azienda', 'Company', 'Unternehmen', 'Société'],
            'ARUBA.COLUMN.vat' => ['Partita IVA', 'VAT number', 'MwSt-Nummer', 'Numéro de TVA'],
            'ARUBA.COLUMN.usage' => ['Spazio usato (KB)', 'Space used (KB)', 'Belegter Speicher (KB)', 'Espace utilisé (Ko)'],
            'ARUBA.COLUMN.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'ARUBA.COLUMN.file' => ['File', 'File', 'Datei', 'Fichier'],
            'ARUBA.COLUMN.submittedAt' => ['Inviata il', 'Sent on', 'Gesendet am', 'Envoyée le'],
            'ARUBA.FILTER.search' => ['Cerca per numero, destinatario o file', 'Search by number, recipient or file', 'Nach Nummer, Empfänger oder Datei suchen', 'Rechercher par numéro, destinataire ou fichier'],
            'ARUBA.FILTER.allStatuses' => ['Tutti gli stati', 'All statuses', 'Alle Status', 'Tous les statuts'],
            'ARUBA.SUMMARY.total' => ['Totale', 'Total', 'Total', 'Total'],
            'ARUBA.SUMMARY.pending' => ['In attesa dello SDI', 'Waiting for the SDI', 'Wartet auf das SDI', 'En attente du SDI'],
            'ARUBA.SUMMARY.failed' => ['Scartate o in errore', 'Rejected or in error', 'Zurückgewiesen oder fehlerhaft', 'Rejetées ou en erreur'],
            'ARUBA.SUMMARY.toImport' => ['Da importare', 'To import', 'Zu importieren', 'À importer'],
        ];
    }

    /**
     * Problems found by the checks that run before a file is sent to Aruba.
     *
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function checks(): array
    {
        return [
            'ARUBA.PREFLIGHT.empty_file' => ['Il file è vuoto.', 'The file is empty.', 'Die Datei ist leer.', 'Le fichier est vide.'],
            'ARUBA.PREFLIGHT.file_too_large' => ['Il file supera il limite di 5 MB di Aruba.', 'The file exceeds the 5 MB limit of Aruba.', 'Die Datei überschreitet das Aruba-Limit von 5 MB.', 'Le fichier dépasse la limite de 5 Mo d\'Aruba.'],
            'ARUBA.PREFLIGHT.invalid_file_name' => ['Il nome del file non rispetta il formato dello SDI (per esempio IT01234567890_00001.xml).', 'The file name does not follow the SDI format (for example IT01234567890_00001.xml).', 'Der Dateiname entspricht nicht dem SDI-Format (zum Beispiel IT01234567890_00001.xml).', 'Le nom du fichier ne respecte pas le format du SDI (par exemple IT01234567890_00001.xml).'],
            'ARUBA.PREFLIGHT.not_signed' => ['Il file scelto come firmato non sembra firmato.', 'The file chosen as signed does not look signed.', 'Die als signiert gewählte Datei scheint nicht signiert zu sein.', 'Le fichier choisi comme signé ne semble pas signé.'],
            'ARUBA.PREFLIGHT.signature_unreadable' => ['La busta di firma non si può leggere.', 'The signature envelope cannot be read.', 'Der Signaturumschlag kann nicht gelesen werden.', 'L\'enveloppe de signature est illisible.'],
            'ARUBA.PREFLIGHT.not_well_formed' => ['Il file non è un XML ben formato.', 'The file is not well-formed XML.', 'Die Datei ist kein wohlgeformtes XML.', 'Le fichier n\'est pas un XML bien formé.'],
            'ARUBA.PREFLIGHT.not_fatturapa' => ['Il file non è una FatturaPA (manca l\'elemento FatturaElettronica).', 'The file is not a FatturaPA (the FatturaElettronica element is missing).', 'Die Datei ist keine FatturaPA (das Element FatturaElettronica fehlt).', 'Le fichier n\'est pas une FatturaPA (l\'élément FatturaElettronica est absent).'],
            'ARUBA.PREFLIGHT.schema' => ['Il file non rispetta lo schema XSD della FatturaPA.', 'The file does not comply with the FatturaPA XSD schema.', 'Die Datei entspricht nicht dem FatturaPA-XSD-Schema.', 'Le fichier ne respecte pas le schéma XSD de la FatturaPA.'],
            'ARUBA.PREFLIGHT.missing_transmitter_id' => ['Mancano i dati del trasmittente (IdTrasmittente).', 'The transmitter data (IdTrasmittente) is missing.', 'Die Daten des Übermittlers (IdTrasmittente) fehlen.', 'Les données de l\'émetteur (IdTrasmittente) sont absentes.'],
            'ARUBA.PREFLIGHT.missing_progressive' => ['Manca il progressivo di invio.', 'The sending progressive number is missing.', 'Die fortlaufende Sendenummer fehlt.', 'Le numéro progressif d\'envoi est absent.'],
            'ARUBA.PREFLIGHT.missing_transmission_format' => ['Manca il formato di trasmissione.', 'The transmission format is missing.', 'Das Übermittlungsformat fehlt.', 'Le format de transmission est absent.'],
            'ARUBA.PREFLIGHT.self_invoice_buyer_vat' => ['L\'autofattura o l\'integrazione richiede la partita IVA del cessionario/committente.', 'The self-invoice or integration needs the VAT number of the buyer.', 'Die Eigenrechnung oder Ergänzung benötigt die MwSt-Nummer des Erwerbers.', 'L\'autofacture ou l\'intégration exige le numéro de TVA de l\'acquéreur.'],
            'ARUBA.PREFLIGHT.self_invoice_same_party' => ['Per questo tipo di autofattura cedente e cessionario devono avere la stessa partita IVA.', 'For this type of self-invoice the seller and the buyer must have the same VAT number.', 'Bei dieser Art von Eigenrechnung müssen Verkäufer und Erwerber dieselbe MwSt-Nummer haben.', 'Pour ce type d\'autofacture, le cédant et l\'acquéreur doivent avoir le même numéro de TVA.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function messages(): array
    {
        return [
            'ARUBA.MSG.saved' => ['Impostazioni Aruba salvate.', 'Aruba settings saved.', 'Aruba-Einstellungen gespeichert.', 'Paramètres Aruba enregistrés.'],
            'ARUBA.MSG.connectionOk' => ['Connessione ad Aruba verificata.', 'Connection to Aruba verified.', 'Verbindung zu Aruba geprüft.', 'Connexion à Aruba vérifiée.'],
            'ARUBA.MSG.connectionFailed' => ['Aruba ha rifiutato la connessione.', 'Aruba refused the connection.', 'Aruba hat die Verbindung abgelehnt.', 'Aruba a refusé la connexion.'],
            'ARUBA.MSG.keyRotated' => ['Nuova chiave generata: registrala di nuovo nel pannello Aruba.', 'New key generated: register it again in the Aruba panel.', 'Neuer Schlüssel erzeugt: im Aruba-Panel erneut hinterlegen.', 'Nouvelle clé générée : enregistrez-la à nouveau dans le panneau Aruba.'],
            'ARUBA.MSG.copied' => ['Copiato negli appunti.', 'Copied to the clipboard.', 'In die Zwischenablage kopiert.', 'Copié dans le presse-papiers.'],
            'ARUBA.MSG.copyFailed' => ['Impossibile copiare: copia il testo a mano.', 'Cannot copy: copy the text by hand.', 'Kopieren nicht möglich: Text von Hand kopieren.', 'Copie impossible : copiez le texte à la main.'],
            'ARUBA.MSG.companiesSynced' => ['Aziende collegate aggiornate.', 'Linked companies updated.', 'Verknüpfte Unternehmen aktualisiert.', 'Sociétés liées mises à jour.'],
            'ARUBA.MSG.reportReady' => ['Report di utilizzo aggiornato.', 'Usage report updated.', 'Nutzungsbericht aktualisiert.', 'Rapport d\'utilisation mis à jour.'],
            'ARUBA.MSG.reportPending' => ['Aruba sta preparando il report: riprova tra {seconds} secondi.', 'Aruba is preparing the report: try again in {seconds} seconds.', 'Aruba erstellt den Bericht: in {seconds} Sekunden erneut versuchen.', 'Aruba prépare le rapport : réessayez dans {seconds} secondes.'],
            'ARUBA.MSG.syncQueued' => ['Riconciliazione con Aruba messa in coda.', 'Reconciliation with Aruba queued.', 'Abgleich mit Aruba eingereiht.', 'Rapprochement avec Aruba mis en file d\'attente.'],
            'ARUBA.MSG.notificationsSynced' => ['Notifiche aggiornate: {count}.', 'Notifications updated: {count}.', 'Meldungen aktualisiert: {count}.', 'Notifications mises à jour : {count}.'],
            'ARUBA.MSG.pddNotReady' => ['Il pacchetto di conservazione non è ancora disponibile: Aruba lo prepara dopo la consegna.', 'The preservation package is not available yet: Aruba prepares it after the delivery.', 'Das Aufbewahrungspaket ist noch nicht verfügbar: Aruba erstellt es nach der Zustellung.', 'Le paquet de conservation n\'est pas encore disponible : Aruba le prépare après la remise.'],
            'ARUBA.MSG.fileNotReady' => ['Aruba non ha ancora questo file.', 'Aruba does not have this file yet.', 'Aruba hat diese Datei noch nicht.', 'Aruba n\'a pas encore ce fichier.'],
            'ARUBA.MSG.archiveRequested' => ['Archivio richiesto: il download parte quando Aruba lo ha preparato.', 'Archive requested: the download starts when Aruba has prepared it.', 'Archiv angefordert: Der Download startet, sobald Aruba es erstellt hat.', 'Archive demandée : le téléchargement démarre quand Aruba l\'a préparée.'],
            'ARUBA.MSG.archiveFailed' => ['Aruba non ha preparato l\'archivio: riprova.', 'Aruba did not prepare the archive: try again.', 'Aruba hat das Archiv nicht erstellt: erneut versuchen.', 'Aruba n\'a pas préparé l\'archive : réessayez.'],
            'ARUBA.MSG.dryRunOk' => ['Prova superata: Aruba ha accettato il file ma non è stato inviato nulla.', 'Test run passed: Aruba accepted the file but nothing was sent.', 'Testlauf bestanden: Aruba hat die Datei akzeptiert, aber nichts wurde gesendet.', 'Essai réussi : Aruba a accepté le fichier mais rien n\'a été envoyé.'],
            'ARUBA.MSG.uploaded' => ['File caricato su Aruba.', 'File uploaded to Aruba.', 'Datei zu Aruba hochgeladen.', 'Fichier envoyé à Aruba.'],
            'ARUBA.MSG.confirmSend' => ['Inviare la fattura allo SDI tramite Aruba?', 'Send the invoice to the SDI through Aruba?', 'Die Rechnung über Aruba an das SDI senden?', 'Envoyer la facture au SDI via Aruba ?'],
            'ARUBA.MSG.sent' => ['Fattura inviata allo SDI tramite Aruba.', 'Invoice sent to the SDI through Aruba.', 'Rechnung über Aruba an das SDI gesendet.', 'Facture envoyée au SDI via Aruba.'],
            'ARUBA.MSG.imported' => ['Fattura importata tra le fatture fornitori.', 'Invoice imported into the supplier invoices.', 'Rechnung in die Lieferantenrechnungen importiert.', 'Facture importée dans les factures fournisseurs.'],
            'ARUBA.MSG.alreadyImported' => ['La fattura era già stata importata.', 'The invoice had already been imported.', 'Die Rechnung wurde bereits importiert.', 'La facture avait déjà été importée.'],
            'ARUBA.MSG.importFailed' => ['Importazione non riuscita: controlla il file.', 'Import failed: check the file.', 'Import fehlgeschlagen: Datei prüfen.', 'Import échoué : vérifiez le fichier.'],
            'ARUBA.MSG.esitoSent' => ['Esito committente inviato.', 'Buyer outcome sent.', 'Ergebnis des Auftraggebers gesendet.', 'Réponse de l\'acheteur envoyée.'],
            'ARUBA.MSG.comfinSubmitted' => ['Comunicazione inviata ad Aruba.', 'Communication sent to Aruba.', 'Mitteilung an Aruba gesendet.', 'Communication envoyée à Aruba.'],
            'ARUBA.MSG.simulatedInvoice' => ['Fattura simulata richiesta: arriverà a breve.', 'Simulated invoice requested: it will arrive shortly.', 'Simulierte Rechnung angefordert: sie trifft in Kürze ein.', 'Facture simulée demandée : elle arrivera sous peu.'],
            'ARUBA.MSG.simulatedNotification' => ['Notifica SDI simulata richiesta.', 'Simulated SDI notification requested.', 'Simulierte SDI-Meldung angefordert.', 'Notification SDI simulée demandée.'],
        ];
    }
}
