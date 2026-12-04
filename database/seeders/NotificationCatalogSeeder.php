<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Translation;
use Illuminate\Database\Seeder;
use Modules\Platform\Models\NotificationEmailTemplate;
use Modules\Platform\Models\NotificationEventDefinition;

/**
 * Idempotent seeder for Notification Center event definitions, localized email templates, and UI dictionary keys.
 */
final class NotificationCatalogSeeder extends Seeder
{
    public function run(): void
    {
        $events = [
            ['event_key' => 'security.login_alert', 'category' => 'security', 'priority' => 'critical', 'is_mandatory' => true, 'default_channels' => ['database', 'mail']],
            ['event_key' => 'system.maintenance', 'category' => 'system', 'priority' => 'high', 'is_mandatory' => true, 'default_channels' => ['database', 'mail']],
            ['event_key' => 'billing.invoice_issued', 'category' => 'billing', 'priority' => 'normal', 'is_mandatory' => false, 'default_channels' => ['database', 'mail', 'webhook']],
            ['event_key' => 'billing.payment_overdue', 'category' => 'billing', 'priority' => 'high', 'is_mandatory' => false, 'default_channels' => ['database', 'mail', 'push']],
            ['event_key' => 'workflow.approval_requested', 'category' => 'workflow', 'priority' => 'normal', 'is_mandatory' => false, 'default_channels' => ['database', 'mail', 'push']],
            ['event_key' => 'sdi.transmission_rejected', 'category' => 'sdi', 'priority' => 'high', 'is_mandatory' => false, 'default_channels' => ['database', 'mail', 'webhook']],
        ];

        foreach ($events as $event) {
            NotificationEventDefinition::query()->updateOrCreate(
                ['event_key' => $event['event_key']],
                $event + ['is_active' => true]
            );
        }

        $templates = [
            'security.login_alert' => [
                'it' => ['subject' => 'Avviso di sicurezza: nuovo accesso rilevato', 'body_html' => '<p>Ciao {{ user_name }},</p><p>È stato rilevato un nuovo accesso al tuo account.</p>'],
                'en' => ['subject' => 'Security alert: new sign-in detected', 'body_html' => '<p>Hello {{ user_name }},</p><p>A new sign-in to your account was detected.</p>'],
                'de' => ['subject' => 'Sicherheitswarnung: Neue Anmeldung erkannt', 'body_html' => '<p>Hallo {{ user_name }},</p><p>Eine neue Anmeldung bei Ihrem Konto wurde erkannt.</p>'],
                'fr' => ['subject' => 'Alerte de sécurité : nouvelle connexion détectée', 'body_html' => '<p>Bonjour {{ user_name }},</p><p>Une nouvelle connexion à votre compte a été détectée.</p>'],
            ],
            'billing.invoice_issued' => [
                'it' => ['subject' => 'Nuova fattura emessa: {{ title }}', 'body_html' => '<p>Ciao {{ user_name }},</p><p>{{ message }}</p>'],
                'en' => ['subject' => 'New invoice issued: {{ title }}', 'body_html' => '<p>Hello {{ user_name }},</p><p>{{ message }}</p>'],
                'de' => ['subject' => 'Neue Rechnung ausgestellt: {{ title }}', 'body_html' => '<p>Hallo {{ user_name }},</p><p>{{ message }}</p>'],
                'fr' => ['subject' => 'Nouvelle facture émise : {{ title }}', 'body_html' => '<p>Bonjour {{ user_name }},</p><p>{{ message }}</p>'],
            ],
            'workflow.approval_requested' => [
                'it' => ['subject' => 'Richiesta di approvazione: {{ title }}', 'body_html' => '<p>Ciao {{ user_name }},</p><p>{{ message }}</p>'],
                'en' => ['subject' => 'Approval requested: {{ title }}', 'body_html' => '<p>Hello {{ user_name }},</p><p>{{ message }}</p>'],
                'de' => ['subject' => 'Genehmigung angefordert: {{ title }}', 'body_html' => '<p>Hallo {{ user_name }},</p><p>{{ message }}</p>'],
                'fr' => ['subject' => 'Approbation demandée : {{ title }}', 'body_html' => '<p>Bonjour {{ user_name }},</p><p>{{ message }}</p>'],
            ],
        ];

        foreach ($templates as $eventKey => $locales) {
            foreach ($locales as $locale => $data) {
                NotificationEmailTemplate::query()->updateOrCreate(
                    ['tenant_id' => null, 'event_key' => $eventKey, 'locale' => $locale],
                    ['subject' => $data['subject'], 'body_html' => $data['body_html'], 'body_text' => strip_tags($data['body_html']), 'is_active' => true]
                );
            }
        }

        $dictionary = [
            'PLATFORM.NOTIFICATIONS' => ['it' => 'Notifiche', 'en' => 'Notifications', 'de' => 'Benachrichtigungen', 'fr' => 'Notifications'],
            'PLATFORM.NOTIFICATION_CENTER' => ['it' => 'Centro Notifiche', 'en' => 'Notification Center', 'de' => 'Benachrichtigungszentrum', 'fr' => 'Centre de notifications'],
            'PLATFORM.NOTIFICATION_PREFERENCES' => ['it' => 'Preferenze notifiche', 'en' => 'Notification preferences', 'de' => 'Benachrichtigungseinstellungen', 'fr' => 'Préférences de notification'],
            'PLATFORM.NOTIFICATION_PREFERENCES_SUBTITLE' => ['it' => 'Configura canali, frequenza digest e regole di consegna', 'en' => 'Configure channels, digest frequency and delivery rules', 'de' => 'Kanäle, Digest-Häufigkeit und Zustellregeln konfigurieren', 'fr' => 'Configurer les canaux, la fréquence et les règles'],
            'PLATFORM.MANDATORY_TOOLTIP' => ['it' => 'Categoria obbligatoria: non può essere disattivata', 'en' => 'Mandatory category: cannot be disabled', 'de' => 'Pflichtkategorie: kann nicht deaktiviert werden', 'fr' => 'Catégorie obligatoire : ne peut pas être désactivée'],
            'PLATFORM.FREQUENCY_DAILY_DIGEST' => ['it' => 'Digest giornaliero', 'en' => 'Daily digest', 'de' => 'Täglicher Digest', 'fr' => 'Résumé quotidien'],
            'PLATFORM.FREQUENCY_WEEKLY_DIGEST' => ['it' => 'Digest settimanale', 'en' => 'Weekly digest', 'de' => 'Wöchentlicher Digest', 'fr' => 'Résumé hebdomadaire'],
            'PLATFORM.CHANNEL_WEBHOOK' => ['it' => 'Webhook', 'en' => 'Webhook', 'de' => 'Webhook', 'fr' => 'Webhook'],
            'PLATFORM.ARCHIVE' => ['it' => 'Archivia', 'en' => 'Archive', 'de' => 'Archivieren', 'fr' => 'Archiver'],
            'PLATFORM.EMAIL_TEMPLATES' => ['it' => 'Template Email & Branding', 'en' => 'Email Templates & Branding', 'de' => 'E-Mail-Vorlagen & Branding', 'fr' => 'Modèles d\'e-mail et image de marque'],
            'PLATFORM.BRANDING_SETTINGS' => ['it' => 'Branding Aziendale Email', 'en' => 'Company Email Branding', 'de' => 'Unternehmens-E-Mail-Branding', 'fr' => 'Image de marque des e-mails'],
            'PLATFORM.PREVIEW' => ['it' => 'Anteprima', 'en' => 'Preview', 'de' => 'Vorschau', 'fr' => 'Aperçu'],
            'PLATFORM.TEST_SEND' => ['it' => 'Invia Test', 'en' => 'Send Test', 'de' => 'Test senden', 'fr' => 'Envoyer un test'],
            'PLATFORM.RETRY' => ['it' => 'Riprova', 'en' => 'Retry', 'de' => 'Erneut versuchen', 'fr' => 'Réessayer'],
            'PLATFORM.RETRY_QUEUED' => ['it' => 'Invio accodato per nuovo tentativo', 'en' => 'Delivery re-queued for retry', 'de' => 'Zustellung erneut eingereiht', 'fr' => 'Livraison remise en file d\'attente'],
            'PLATFORM.DELIVERY_LOGS' => ['it' => 'Log di Consegna', 'en' => 'Delivery Logs', 'de' => 'Zustellprotokolle', 'fr' => 'Journaux de livraison'],
            'PLATFORM.ERROR_DETAILS' => ['it' => 'Dettagli Errore', 'en' => 'Error Details', 'de' => 'Fehlerdetails', 'fr' => 'Détails de l\'erreur'],
        ];

        foreach ($dictionary as $key => $locales) {
            foreach ($locales as $locale => $value) {
                Translation::query()->updateOrCreate(
                    ['key' => $key, 'locale' => $locale],
                    ['value' => $value, 'group' => 'platform']
                );
            }
        }
    }
}
