<?php

declare(strict_types=1);

namespace Database\Seeders\SandboxProvisioning;

/**
 * Localized texts of the demo and sandbox screens (Mod 105 / Issue #351): login launcher, provisioning progress, persona switcher banner, reset dialog,
 * sink-hole drawer and sandbox administration. They are stored in demo_ui_contents and served by the API; the frontend keeps none of them.
 * Each entry is [it, en, de, fr]. Placeholders are written {name}. The key prefix is the content group.
 * Legal and regulatory acronyms (SDI, PEC, eBill, QR-Bill, PII) stay untranslated.
 */
final class DemoUiContentCatalog
{
    public const array LOCALES = ['it', 'en', 'de', 'fr'];

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    public static function definitions(): array
    {
        return array_merge(
            self::launcher(),
            self::progress(),
            self::banner(),
            self::reset(),
            self::sinkhole(),
            self::admin(),
        );
    }

    /**
     * @return array<string, string> key => text for one locale
     */
    public static function forLocale(string $locale): array
    {
        $index = (int) array_search($locale, self::LOCALES, true);

        return array_map(static fn (array $texts): string => $texts[$index], self::definitions());
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function launcher(): array
    {
        return [
            'launcher.title' => ['Prova la Demo Live (CH / IT)', 'Try the Live Demo (CH / IT)', 'Live-Demo testen (CH / IT)', 'Essayez la démo en direct (CH / IT)'],
            'launcher.subtitle' => ['Un ambiente completo, già popolato con 12 mesi di dati, pronto in pochi secondi. Nessuna registrazione.', 'A complete environment, already filled with 12 months of data, ready in seconds. No sign-up.', 'Eine vollständige Umgebung mit 12 Monaten Daten, in wenigen Sekunden bereit. Ohne Registrierung.', 'Un environnement complet, déjà rempli de 12 mois de données, prêt en quelques secondes. Sans inscription.'],
            'launcher.open_button' => ['Prova la Demo Live', 'Try the Live Demo', 'Live-Demo testen', 'Essayer la démo'],
            'launcher.card_cta' => ['Avvia questa demo', 'Launch this demo', 'Diese Demo starten', 'Lancer cette démo'],
            'launcher.disclaimer' => ['I dati sono fittizi. Nessuna e-mail, fattura SDI o transazione bancaria lascia mai la demo. L\'ambiente scade automaticamente.', 'All data is fictitious. No e-mail, SDI invoice or bank transaction ever leaves the demo. The environment expires automatically.', 'Alle Daten sind fiktiv. Keine E-Mail, keine SDI-Rechnung und keine Banktransaktion verlässt die Demo. Die Umgebung läuft automatisch ab.', 'Toutes les données sont fictives. Aucun e-mail, aucune facture SDI ni transaction bancaire ne quitte la démo. L\'environnement expire automatiquement.'],
            'launcher.loading_title' => ['Stiamo preparando la tua demo', 'We are preparing your demo', 'Ihre Demo wird vorbereitet', 'Nous préparons votre démo'],
            'launcher.ready_redirecting' => ['Demo pronta: accesso in corso…', 'Demo ready: signing you in…', 'Demo bereit: Anmeldung läuft…', 'Démo prête : connexion en cours…'],
            'launcher.error_title' => ['Impossibile avviare la demo', 'The demo could not be started', 'Die Demo konnte nicht gestartet werden', 'Impossible de démarrer la démo'],
            'launcher.error_retry' => ['Riprova', 'Try again', 'Erneut versuchen', 'Réessayer'],
            'launcher.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'launcher.loading_catalog' => ['Caricamento delle demo disponibili…', 'Loading the available demos…', 'Verfügbare Demos werden geladen…', 'Chargement des démos disponibles…'],
            'launcher.catalog_error' => ['Le demo non sono al momento disponibili.', 'The demos are not available at the moment.', 'Die Demos sind derzeit nicht verfügbar.', 'Les démos ne sont pas disponibles pour le moment.'],
            'launcher.persona_hint' => ['Entrerai come {persona} e potrai cambiare ruolo in qualsiasi momento.', 'You will enter as {persona} and can switch role at any time.', 'Sie treten als {persona} ein und können jederzeit die Rolle wechseln.', 'Vous entrerez en tant que {persona} et pourrez changer de rôle à tout moment.'],
            'launcher.duration_hint' => ['Valida {hours} ore', 'Valid for {hours} hours', 'Gültig für {hours} Stunden', 'Valable {hours} heures'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function progress(): array
    {
        return [
            'progress.queued' => ['In coda…', 'Queued…', 'In Warteschlange…', 'En file d\'attente…'],
            'progress.allocating_tenant' => ['Creazione dell\'ambiente isolato', 'Creating the isolated environment', 'Isolierte Umgebung wird erstellt', 'Création de l\'environnement isolé'],
            'progress.cloning_snapshot' => ['Copia dei dati di 12 mesi', 'Copying 12 months of data', '12 Monate Daten werden kopiert', 'Copie de 12 mois de données'],
            'progress.masking_pii' => ['Anonimizzazione dei dati personali', 'Anonymising personal data', 'Personendaten werden anonymisiert', 'Anonymisation des données personnelles'],
            'progress.creating_personas' => ['Preparazione dei ruoli di prova', 'Preparing the demo roles', 'Demo-Rollen werden vorbereitet', 'Préparation des rôles de démonstration'],
            'progress.linking_holding' => ['Collegamento della holding bipaesana', 'Linking the two-country holding', 'Zwei-Länder-Holding wird verknüpft', 'Liaison de la holding bipays'],
            'progress.finalizing' => ['Ultimi controlli', 'Final checks', 'Letzte Prüfungen', 'Derniers contrôles'],
            'progress.ready' => ['Pronta', 'Ready', 'Bereit', 'Prête'],
            'progress.failed' => ['Preparazione non riuscita', 'Preparation failed', 'Vorbereitung fehlgeschlagen', 'Préparation échouée'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function banner(): array
    {
        return [
            'banner.title' => ['Ambiente di prova', 'Demo environment', 'Demo-Umgebung', 'Environnement de démonstration'],
            'banner.badge.DEMO_CH' => ['DEMO CH', 'DEMO CH', 'DEMO CH', 'DÉMO CH'],
            'banner.badge.DEMO_IT' => ['DEMO IT', 'DEMO IT', 'DEMO IT', 'DÉMO IT'],
            'banner.badge.HOLDING_CH_IT' => ['HOLDING CH+IT', 'HOLDING CH+IT', 'HOLDING CH+IT', 'HOLDING CH+IT'],
            'banner.badge.STAGING_SANDBOX_PII_MASKED' => ['SANDBOX DI COLLAUDO (DATI PERSONALI MASCHERATI)', 'STAGING SANDBOX (PII MASKED)', 'STAGING-SANDBOX (PII MASKIERT)', 'SANDBOX DE TEST (PII MASQUÉES)'],
            'banner.badge.STAGING_SANDBOX' => ['SANDBOX DI COLLAUDO', 'STAGING SANDBOX', 'STAGING-SANDBOX', 'SANDBOX DE TEST'],
            'banner.message.demo' => ['Stai usando dati fittizi. Nessuna comunicazione esce da questo ambiente.', 'You are using fictitious data. No communication leaves this environment.', 'Sie arbeiten mit fiktiven Daten. Keine Kommunikation verlässt diese Umgebung.', 'Vous utilisez des données fictives. Aucune communication ne quitte cet environnement.'],
            'banner.message.staging' => ['Copia di collaudo del tenant di produzione. Nessuna comunicazione esce da questo ambiente.', 'Staging copy of the production tenant. No communication leaves this environment.', 'Test-Kopie des Produktiv-Mandanten. Keine Kommunikation verlässt diese Umgebung.', 'Copie de test du tenant de production. Aucune communication ne quitte cet environnement.'],
            'banner.persona_label' => ['Ruolo', 'Role', 'Rolle', 'Rôle'],
            'banner.persona_switching' => ['Cambio ruolo in corso…', 'Switching role…', 'Rolle wird gewechselt…', 'Changement de rôle en cours…'],
            'banner.persona_switched' => ['Ora stai usando il ruolo {persona}.', 'You are now using the {persona} role.', 'Sie verwenden jetzt die Rolle {persona}.', 'Vous utilisez maintenant le rôle {persona}.'],
            'banner.persona_error' => ['Impossibile cambiare ruolo.', 'The role could not be switched.', 'Die Rolle konnte nicht gewechselt werden.', 'Impossible de changer de rôle.'],
            'banner.ttl_label' => ['Scade tra', 'Expires in', 'Läuft ab in', 'Expire dans'],
            'banner.expired' => ['Ambiente scaduto', 'Environment expired', 'Umgebung abgelaufen', 'Environnement expiré'],
            'banner.sinkhole_active' => ['Sink-hole attivo', 'Sink-hole active', 'Sink-hole aktiv', 'Sink-hole actif'],
            'banner.sinkhole_tooltip' => ['E-mail, SMS, SDI, eBill, QR-Bill, banche e webhook sono intercettati. Clicca per vedere cosa sarebbe partito ({count} intercettati).', 'E-mail, SMS, SDI, eBill, QR-Bill, banking and webhooks are intercepted. Click to see what would have been sent ({count} intercepted).', 'E-Mail, SMS, SDI, eBill, QR-Bill, Bank und Webhooks werden abgefangen. Klicken Sie, um zu sehen, was versendet worden wäre ({count} abgefangen).', 'E-mails, SMS, SDI, eBill, QR-Bill, banques et webhooks sont interceptés. Cliquez pour voir ce qui aurait été envoyé ({count} interceptés).'],
            'banner.reset_button' => ['Reimposta Dati Demo', 'Reset Demo Data', 'Demo-Daten zurücksetzen', 'Réinitialiser les données de démo'],
            'banner.collapse' => ['Comprimi', 'Collapse', 'Einklappen', 'Réduire'],
            'banner.expand' => ['Espandi', 'Expand', 'Ausklappen', 'Développer'],
            'banner.companies_label' => ['Società', 'Companies', 'Gesellschaften', 'Sociétés'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function reset(): array
    {
        return [
            'reset.title' => ['Reimpostare i dati demo?', 'Reset the demo data?', 'Demo-Daten zurücksetzen?', 'Réinitialiser les données de démo ?'],
            'reset.body' => ['Tutte le modifiche fatte in questo ambiente verranno cancellate e i dati torneranno allo stato iniziale. Resterai collegato e potrai continuare subito.', 'Every change made in this environment will be deleted and the data will return to its initial state. You stay signed in and can continue right away.', 'Alle in dieser Umgebung vorgenommenen Änderungen werden gelöscht und die Daten kehren in den Ausgangszustand zurück. Sie bleiben angemeldet und können sofort weiterarbeiten.', 'Toutes les modifications faites dans cet environnement seront supprimées et les données reviendront à leur état initial. Vous restez connecté et pouvez continuer immédiatement.'],
            'reset.confirm' => ['Sì, reimposta', 'Yes, reset', 'Ja, zurücksetzen', 'Oui, réinitialiser'],
            'reset.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'reset.in_progress' => ['Ripristino dei dati in corso…', 'Restoring the data…', 'Daten werden wiederhergestellt…', 'Restauration des données en cours…'],
            'reset.success' => ['Dati demo reimpostati.', 'Demo data reset.', 'Demo-Daten zurückgesetzt.', 'Données de démo réinitialisées.'],
            'reset.error' => ['Impossibile reimpostare i dati demo.', 'The demo data could not be reset.', 'Die Demo-Daten konnten nicht zurückgesetzt werden.', 'Impossible de réinitialiser les données de démo.'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function sinkhole(): array
    {
        return [
            'sinkhole.title' => ['Comunicazioni intercettate', 'Intercepted communications', 'Abgefangene Kommunikation', 'Communications interceptées'],
            'sinkhole.description' => ['Ecco cosa sarebbe uscito da questo ambiente. Nulla è stato realmente inviato.', 'This is what would have left this environment. Nothing was actually sent.', 'Das hätte diese Umgebung verlassen. Es wurde nichts tatsächlich versendet.', 'Voici ce qui aurait quitté cet environnement. Rien n\'a réellement été envoyé.'],
            'sinkhole.empty' => ['Nessuna comunicazione intercettata finora.', 'No communication intercepted so far.', 'Bisher wurde keine Kommunikation abgefangen.', 'Aucune communication interceptée jusqu\'à présent.'],
            'sinkhole.close' => ['Chiudi', 'Close', 'Schliessen', 'Fermer'],
            'sinkhole.refresh' => ['Aggiorna', 'Refresh', 'Aktualisieren', 'Actualiser'],
            'sinkhole.filter_all' => ['Tutti i canali', 'All channels', 'Alle Kanäle', 'Tous les canaux'],
            'sinkhole.col.channel' => ['Canale', 'Channel', 'Kanal', 'Canal'],
            'sinkhole.col.destination' => ['Destinazione', 'Destination', 'Ziel', 'Destination'],
            'sinkhole.col.subject' => ['Oggetto', 'Subject', 'Betreff', 'Objet'],
            'sinkhole.col.time' => ['Quando', 'When', 'Zeitpunkt', 'Quand'],
            'sinkhole.payload' => ['Contenuto', 'Content', 'Inhalt', 'Contenu'],
            'sinkhole.channel.email' => ['E-mail', 'E-mail', 'E-Mail', 'E-mail'],
            'sinkhole.channel.sms' => ['SMS', 'SMS', 'SMS', 'SMS'],
            'sinkhole.channel.notification' => ['Notifica', 'Notification', 'Benachrichtigung', 'Notification'],
            'sinkhole.channel.sdi' => ['SDI', 'SDI', 'SDI', 'SDI'],
            'sinkhole.channel.ebill' => ['eBill', 'eBill', 'eBill', 'eBill'],
            'sinkhole.channel.qr_bill' => ['QR-Bill', 'QR-Bill', 'QR-Rechnung', 'QR-facture'],
            'sinkhole.channel.banking' => ['Banca', 'Banking', 'Bank', 'Banque'],
            'sinkhole.channel.webhook' => ['Webhook', 'Webhook', 'Webhook', 'Webhook'],
            'sinkhole.channel.http' => ['Chiamata esterna', 'External call', 'Externer Aufruf', 'Appel externe'],
        ];
    }

    /**
     * @return array<string, array{0: string, 1: string, 2: string, 3: string}>
     */
    private static function admin(): array
    {
        return [
            'admin.title' => ['Sandbox di collaudo', 'Staging sandboxes', 'Test-Sandboxes', 'Sandbox de test'],
            'admin.description' => ['Clona il tenant in un ambiente isolato per collaudi e formazione. I dati personali sono mascherati e nessuna comunicazione esce dalla sandbox.', 'Clone the tenant into an isolated environment for testing and training. Personal data is masked and no communication leaves the sandbox.', 'Klonen Sie den Mandanten in eine isolierte Umgebung für Tests und Schulungen. Personendaten werden maskiert und keine Kommunikation verlässt die Sandbox.', 'Clonez le tenant dans un environnement isolé pour les tests et la formation. Les données personnelles sont masquées et aucune communication ne quitte la sandbox.'],
            'admin.clone_button' => ['Crea Sandbox di Collaudo (Clona Tenant)', 'Create Staging Sandbox (Clone Tenant)', 'Test-Sandbox erstellen (Mandant klonen)', 'Créer une sandbox de test (cloner le tenant)'],
            'admin.clone_modal_title' => ['Crea una sandbox di collaudo', 'Create a staging sandbox', 'Test-Sandbox erstellen', 'Créer une sandbox de test'],
            'admin.mask_pii_label' => ['Maschera i dati personali (PII)', 'Mask personal data (PII)', 'Personendaten maskieren (PII)', 'Masquer les données personnelles (PII)'],
            'admin.mask_pii_hint' => ['Clienti, fornitori, dipendenti, contatti, IBAN, codici fiscali e AVS, e-mail, telefoni e indirizzi vengono sostituiti in modo deterministico; i totali contabili restano invariati.', 'Customers, suppliers, employees, contacts, IBANs, tax and AHV/AVS numbers, e-mails, phones and addresses are replaced deterministically; accounting totals stay unchanged.', 'Kunden, Lieferanten, Mitarbeitende, Kontakte, IBAN, Steuer- und AHV-Nummern, E-Mails, Telefone und Adressen werden deterministisch ersetzt; die Buchhaltungssummen bleiben unverändert.', 'Clients, fournisseurs, employés, contacts, IBAN, numéros fiscaux et AVS, e-mails, téléphones et adresses sont remplacés de manière déterministe ; les totaux comptables restent inchangés.'],
            'admin.ttl_label' => ['Durata (ore)', 'Lifetime (hours)', 'Lebensdauer (Stunden)', 'Durée de vie (heures)'],
            'admin.confirm_clone' => ['Crea sandbox', 'Create sandbox', 'Sandbox erstellen', 'Créer la sandbox'],
            'admin.cancel' => ['Annulla', 'Cancel', 'Abbrechen', 'Annuler'],
            'admin.cloned_success' => ['Sandbox creata.', 'Sandbox created.', 'Sandbox erstellt.', 'Sandbox créée.'],
            'admin.clone_error' => ['Impossibile creare la sandbox.', 'The sandbox could not be created.', 'Die Sandbox konnte nicht erstellt werden.', 'Impossible de créer la sandbox.'],
            'admin.empty' => ['Nessuna sandbox attiva.', 'No active sandbox.', 'Keine aktive Sandbox.', 'Aucune sandbox active.'],
            'admin.col.type' => ['Tipo', 'Type', 'Typ', 'Type'],
            'admin.col.status' => ['Stato', 'Status', 'Status', 'Statut'],
            'admin.col.created' => ['Creata il', 'Created', 'Erstellt', 'Créée le'],
            'admin.col.expires' => ['Scade il', 'Expires', 'Läuft ab', 'Expire le'],
            'admin.col.pii' => ['Dati personali', 'Personal data', 'Personendaten', 'Données personnelles'],
            'admin.col.sinkhole' => ['Intercettati', 'Intercepted', 'Abgefangen', 'Interceptés'],
            'admin.col.actions' => ['Azioni', 'Actions', 'Aktionen', 'Actions'],
            'admin.pii_masked' => ['Mascherati', 'Masked', 'Maskiert', 'Masquées'],
            'admin.pii_clear' => ['In chiaro', 'Unmasked', 'Unmaskiert', 'En clair'],
            'admin.open' => ['Apri', 'Open', 'Öffnen', 'Ouvrir'],
            'admin.sinkhole_logs' => ['Comunicazioni intercettate', 'Intercepted communications', 'Abgefangene Kommunikation', 'Communications interceptées'],
            'admin.reset' => ['Reimposta', 'Reset', 'Zurücksetzen', 'Réinitialiser'],
            'admin.purge' => ['Elimina', 'Delete', 'Löschen', 'Supprimer'],
            'admin.purge_confirm' => ['Eliminare definitivamente questa sandbox e tutti i suoi dati? L\'operazione non è reversibile.', 'Permanently delete this sandbox and all its data? This cannot be undone.', 'Diese Sandbox und alle ihre Daten endgültig löschen? Dies kann nicht rückgängig gemacht werden.', 'Supprimer définitivement cette sandbox et toutes ses données ? Cette opération est irréversible.'],
            'admin.purged_success' => ['Sandbox eliminata.', 'Sandbox deleted.', 'Sandbox gelöscht.', 'Sandbox supprimée.'],
            'admin.reset_success' => ['Sandbox reimpostata.', 'Sandbox reset.', 'Sandbox zurückgesetzt.', 'Sandbox réinitialisée.'],
            'admin.status.provisioning' => ['In preparazione', 'Provisioning', 'In Vorbereitung', 'En préparation'],
            'admin.status.ready' => ['Pronta', 'Ready', 'Bereit', 'Prête'],
            'admin.status.expired_purged' => ['Scaduta ed eliminata', 'Expired and purged', 'Abgelaufen und gelöscht', 'Expirée et supprimée'],
            'admin.status.failed' => ['Non riuscita', 'Failed', 'Fehlgeschlagen', 'Échouée'],
        ];
    }
}
