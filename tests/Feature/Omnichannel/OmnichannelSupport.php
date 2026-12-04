<?php

declare(strict_types=1);

use App\Models\Appointment;
use App\Models\Contact;
use App\Models\Invoice;
use App\Models\LookupItem;
use App\Models\Tenant;
use Database\Seeders\AppointmentLookupSeeder;
use Illuminate\Support\Facades\Storage;
use Illuminate\Testing\TestResponse;
use Modules\OmnichannelMessaging\Domain\Enums\ChannelType;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const OMNI_API = '/api/v1/omnichannel';

const OMNI_SECRET = 'webhook-secret-for-tests';

/**
 * Two Swiss companies, an administrator of the first one signed in, and a fake attachment disk, so the PDFs of one test never leak into another.
 */
function omniSetUp(object $test, string $role = 'admin', string $country = 'CH'): void
{
    config(['omnichannel.attachments.disk' => 'omni-attachments', 'omnichannel.sms.certified_numeric_sender' => '']);
    Storage::fake('omni-attachments');
    $test->tenant = Tenant::create(['name' => 'Omni Alfa', 'legal_name' => 'Omni Alfa SA', 'country' => $country, 'default_currency' => 'CHF']);
    $test->otherTenant = Tenant::create(['name' => 'Omni Beta', 'legal_name' => 'Omni Beta SA', 'country' => $country, 'default_currency' => 'CHF']);
    $test->actor = treasuryActor($test, $role);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function omniAccount(Tenant $tenant, array $overrides = []): OmnichannelMessagingAccount
{
    $channel = $overrides['channel_type'] ?? ChannelType::WhatsAppCloudApiMeta->value;
    $defaults = match ($channel) {
        ChannelType::TelegramBot->value => ['telegram_bot_username' => 'acme_bot', 'api_credentials_encrypted' => ['bot_token' => '123:ABC']],
        ChannelType::SmsTwilio->value => ['alphanumeric_sender_id' => 'ACME', 'api_credentials_encrypted' => ['account_sid' => 'AC123', 'auth_token' => 'twilio-token']],
        ChannelType::SmsSkebby->value => ['alphanumeric_sender_id' => 'ACME', 'api_credentials_encrypted' => ['user_key' => 'uk', 'access_token' => 'at']],
        ChannelType::SmsSwisscom->value => ['alphanumeric_sender_id' => 'ACME', 'api_credentials_encrypted' => ['api_key' => 'client', 'api_secret' => 'secret']],
        default => ['waba_phone_number_id' => '1099887766', 'waba_business_account_id' => '2099887766', 'api_credentials_encrypted' => ['access_token' => 'EAAG-token', 'verify_token' => 'verify-token-123']],
    };

    return treasuryInTenant($tenant, fn (): OmnichannelMessagingAccount => OmnichannelMessagingAccount::query()->create(array_merge([
        'channel_type' => $channel,
        'display_name' => 'Account '.bin2hex(random_bytes(2)),
        'webhook_secret' => OMNI_SECRET,
        'opt_out_keywords' => ['STOP', 'STOPP', 'ARRET'],
        'fallback_delay_minutes' => 5,
        'is_active' => true,
        'is_default_for_channel' => false,
    ], $defaults, $overrides)));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function omniTemplate(Tenant $tenant, OmnichannelMessagingAccount $account, array $overrides = []): ApprovedMessageTemplate
{
    return treasuryInTenant($tenant, fn (): ApprovedMessageTemplate => ApprovedMessageTemplate::query()->create(array_merge([
        'account_id' => $account->id,
        'template_code' => 'invoice_dispatch_'.bin2hex(random_bytes(2)),
        'external_template_name' => 'invoice_dispatch',
        'category' => 'utility',
        'locale_code' => 'it-CH',
        'header_media_type' => 'none',
        'body_text' => 'Buongiorno {{1}}, fattura {{2}} di {{3}}.',
        'body_placeholders_schema' => [
            ['index' => 1, 'key' => 'customer', 'label' => 'Customer', 'source' => 'contact.name'],
            ['index' => 2, 'key' => 'number', 'label' => 'Number', 'source' => 'entity.number'],
            ['index' => 3, 'key' => 'amount', 'label' => 'Amount', 'source' => 'entity.total'],
        ],
        'interactive_buttons' => [['id' => 'PAY_NOW_TWINT_STRIPE', 'type' => 'quick_reply', 'label' => 'Paga ora']],
        'approval_status' => 'approved',
        'is_active' => true,
    ], $overrides)));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function omniContact(Tenant $tenant, array $overrides = []): Contact
{
    return treasuryInTenant($tenant, fn (): Contact => Contact::query()->create(array_merge([
        'tenant_id' => $tenant->id, 'type' => 'customer', 'legal_type' => 'company', 'country' => 'CH', 'company_name' => 'Cliente '.bin2hex(random_bytes(3)),
        'email' => bin2hex(random_bytes(4)).'@example.test', 'phone' => '079 123 45 67',
    ], $overrides)));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function omniInvoice(Tenant $tenant, Contact $contact, array $overrides = []): Invoice
{
    return treasuryInTenant($tenant, fn (): Invoice => Invoice::query()->create(array_merge([
        'tenant_id' => $tenant->id, 'contact_id' => $contact->id, 'invoice_number' => 'FT-'.random_int(1000, 9999), 'date' => '2026-09-30', 'due_date' => '2026-10-30',
        'currency' => 'CHF', 'total_net' => 100, 'total_tax' => 8.1, 'total_gross' => 108.1, 'payment_status' => 'unpaid', 'invoice_type' => 'standard',
    ], $overrides)));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function omniAppointment(Tenant $tenant, Contact $contact, array $overrides = []): Appointment
{
    (new AppointmentLookupSeeder)->run();
    $status = LookupItem::whereHas('category', fn ($query) => $query->where('code', 'appointment_status'))->where('code', 'scheduled')->first();

    return treasuryInTenant($tenant, fn (): Appointment => Appointment::query()->create(array_merge([
        'tenant_id' => $tenant->id, 'status_id' => $status?->id, 'contact_id' => $contact->id, 'appointment_number' => 'APP-'.random_int(100, 999),
        'title' => 'Manutenzione', 'address' => 'Via Roma 1, Lugano', 'starts_at' => now()->addDays(2), 'ends_at' => now()->addDays(2)->addHour(),
    ], $overrides)));
}

/**
 * @param  array<string, mixed>  $overrides
 */
function omniThread(Tenant $tenant, OmnichannelMessagingAccount $account, array $overrides = []): ConversationThread
{
    return treasuryInTenant($tenant, fn (): ConversationThread => ConversationThread::query()->create(array_merge([
        'account_id' => $account->id,
        'recipient_phone_e164' => '+41791234567',
        'preferred_channel' => $account->channel_type->value,
        'status' => 'open',
        'unread_count' => 0,
        'last_message_at' => now(),
    ], $overrides)));
}

/**
 * Posts a signed provider callback with the exact body that was signed.
 *
 * @param  array<string, mixed>  $payload
 * @param  array<string, string>  $headers
 */
function omniWebhook(object $test, string $uri, array $payload, array $headers = []): TestResponse
{
    $server = ['CONTENT_TYPE' => 'application/json', 'HTTP_ACCEPT' => 'application/json'];

    foreach ($headers as $name => $value) {
        $server['HTTP_'.strtoupper(str_replace('-', '_', $name))] = $value;
    }

    return $test->call('POST', $uri, [], [], [], $server, (string) json_encode($payload));
}

/**
 * The X-Hub-Signature-256 header of Meta for a payload.
 *
 * @param  array<string, mixed>  $payload
 * @return array<string, string>
 */
function omniMetaSignature(array $payload, string $secret = OMNI_SECRET): array
{
    return ['X-Hub-Signature-256' => 'sha256='.hash_hmac('sha256', (string) json_encode($payload), $secret)];
}

/**
 * A Meta webhook payload with one inbound text, button reply or status.
 *
 * @param  array<string, mixed>  $value
 * @return array<string, mixed>
 */
function omniMetaPayload(array $value): array
{
    return ['object' => 'whatsapp_business_account', 'entry' => [['id' => '2099887766', 'changes' => [['field' => 'messages', 'value' => $value + ['messaging_product' => 'whatsapp']]]]]];
}
