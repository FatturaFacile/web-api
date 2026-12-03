<?php

declare(strict_types=1);

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

require_once __DIR__.'/OmnichannelSupport.php';

beforeEach(function (): void {
    omniSetUp($this);
});

test('an administrator connects a WhatsApp account, secrets are encrypted and never returned, and the standard templates are provisioned', function (): void {
    $response = $this->postJson(OMNI_API.'/accounts', [
        'channel_type' => 'whatsapp_cloud_api_meta', 'display_name' => 'WhatsApp Alfa', 'waba_phone_number_id' => '1099887766', 'waba_business_account_id' => '2099887766',
        'credentials' => ['access_token' => 'EAAG-secret-token'], 'verify_token' => 'verify-token-123', 'webhook_secret' => 'app-secret-123',
        'fallback_delay_minutes' => 10, 'opt_out_keywords' => ['stop', 'basta'],
    ])->assertCreated()
        ->assertJsonPath('data.channel_type', 'whatsapp_cloud_api_meta')
        ->assertJsonPath('data.has_credentials', true)
        ->assertJsonPath('data.fallback_delay_minutes', 10)
        ->assertJsonPath('data.opt_out_keywords', ['STOP', 'BASTA']);

    expect($response->json('data'))->not->toHaveKeys(['api_credentials_encrypted', 'webhook_secret', 'credentials'])
        ->and($response->json('data.webhook_url'))->toContain('/api/webhooks/omnichannel/whatsapp/'.$response->json('data.id'));
    expect(json_encode($response->json()))->not->toContain('EAAG-secret-token')->not->toContain('app-secret-123');

    $stored = DB::table('omni_messaging_accounts')->where('id', $response->json('data.id'))->first();
    expect($stored->api_credentials_encrypted)->not->toContain('EAAG-secret-token')->and($stored->webhook_secret)->not->toBe('app-secret-123');

    $templates = ApprovedMessageTemplate::query()->where('account_id', $response->json('data.id'))->get();
    expect($templates)->toHaveCount(20)
        ->and($templates->pluck('locale_code')->unique()->sort()->values()->all())->toBe(['de-CH', 'en', 'fr-CH', 'it-CH', 'it-IT'])
        ->and($templates->pluck('template_code')->unique()->sort()->values()->all())->toBe(['appointment_reminder', 'invoice_qr_bill_dispatch', 'order_ready_pickup', 'otp_verification']);
});

test('the standard templates are written in the language of each locale with their interactive buttons', function (): void {
    $id = $this->postJson(OMNI_API.'/accounts', ['channel_type' => 'telegram_bot', 'display_name' => 'Bot', 'credentials' => ['bot_token' => '123:ABC']])->assertCreated()->json('data.id');

    $german = ApprovedMessageTemplate::query()->where('account_id', $id)->where('template_code', 'appointment_reminder')->where('locale_code', 'de-CH')->firstOrFail();
    $english = ApprovedMessageTemplate::query()->where('account_id', $id)->where('template_code', 'appointment_reminder')->where('locale_code', 'en')->firstOrFail();

    expect($german->body_text)->toContain('Erinnerung')->and($english->body_text)->toContain('reminder')
        ->and(collect($german->interactive_buttons)->pluck('id')->all())->toBe(['CONFIRM_APPOINTMENT', 'RESCHEDULE_APPOINTMENT'])
        ->and($german->approval_status->value)->toBe('approved');
});

test('the account is validated: channel, alphanumeric sender length and fallback delay', function (): void {
    $this->postJson(OMNI_API.'/accounts', ['channel_type' => 'carrier_pigeon', 'display_name' => 'X'])->assertUnprocessable()->assertJsonValidationErrors(['channel_type']);
    $this->postJson(OMNI_API.'/accounts', ['channel_type' => 'sms_twilio', 'display_name' => 'SMS', 'alphanumeric_sender_id' => 'WAYTOOLONGSENDER'])->assertUnprocessable()->assertJsonValidationErrors(['alphanumeric_sender_id']);
    $this->postJson(OMNI_API.'/accounts', ['channel_type' => 'sms_twilio', 'display_name' => 'SMS', 'fallback_delay_minutes' => 0])->assertUnprocessable()->assertJsonValidationErrors(['fallback_delay_minutes']);
});

test('an update keeps the stored secret when the credential is empty and replaces it otherwise', function (): void {
    $account = omniAccount($this->tenant);

    $this->putJson(OMNI_API.'/accounts/'.$account->id, ['display_name' => 'Renamed', 'credentials' => ['access_token' => '']])->assertOk()->assertJsonPath('data.display_name', 'Renamed');
    expect(OmnichannelMessagingAccount::query()->find($account->id)->credential('access_token'))->toBe('EAAG-token');

    $this->putJson(OMNI_API.'/accounts/'.$account->id, ['credentials' => ['access_token' => 'EAAG-new']])->assertOk();
    expect(OmnichannelMessagingAccount::query()->find($account->id)->credential('access_token'))->toBe('EAAG-new');
});

test('the channel of an account cannot be changed', function (): void {
    $account = omniAccount($this->tenant);

    $this->putJson(OMNI_API.'/accounts/'.$account->id, ['channel_type' => 'telegram_bot'])->assertOk();

    expect(OmnichannelMessagingAccount::query()->find($account->id)->channel_type->value)->toBe('whatsapp_cloud_api_meta');
});

test('only one account per channel family is the default', function (): void {
    $first = omniAccount($this->tenant, ['channel_type' => 'sms_twilio', 'is_default_for_channel' => true]);
    $second = $this->postJson(OMNI_API.'/accounts', ['channel_type' => 'sms_skebby', 'display_name' => 'Skebby', 'is_default_for_channel' => true, 'credentials' => ['user_key' => 'uk', 'access_token' => 'at']])->assertCreated()->json('data.id');

    expect(OmnichannelMessagingAccount::query()->find($first->id)->is_default_for_channel)->toBeFalse()
        ->and(OmnichannelMessagingAccount::query()->find($second)->is_default_for_channel)->toBeTrue();
});

test('accounts are listed, shown and removed inside the company only', function (): void {
    $mine = omniAccount($this->tenant, ['display_name' => 'Mine']);
    $theirs = omniAccount($this->otherTenant, ['display_name' => 'Theirs']);

    $this->getJson(OMNI_API.'/accounts')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.display_name', 'Mine');
    $this->getJson(OMNI_API.'/accounts/'.$theirs->id)->assertNotFound();
    $this->putJson(OMNI_API.'/accounts/'.$theirs->id, ['display_name' => 'Hacked'])->assertNotFound();
    $this->deleteJson(OMNI_API.'/accounts/'.$theirs->id)->assertNotFound();

    $this->deleteJson(OMNI_API.'/accounts/'.$mine->id)->assertOk();
    $this->getJson(OMNI_API.'/accounts')->assertOk()->assertJsonPath('meta.total', 0);
});

test('accounts can be filtered by channel type and activity', function (): void {
    omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    omniAccount($this->tenant, ['channel_type' => 'telegram_bot', 'is_active' => false]);

    $this->getJson(OMNI_API.'/accounts?channel_type=sms_twilio')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(OMNI_API.'/accounts?is_active=false')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.channel_type', 'telegram_bot');
});

test('people who are not managers cannot read or change the accounts', function (): void {
    $account = omniAccount($this->tenant);
    treasuryActor($this, 'member');

    $this->getJson(OMNI_API.'/accounts')->assertForbidden();
    $this->postJson(OMNI_API.'/accounts', ['channel_type' => 'telegram_bot', 'display_name' => 'Bot'])->assertForbidden();
    $this->deleteJson(OMNI_API.'/accounts/'.$account->id)->assertForbidden();
});

test('the connection test reports success and failure of the provider', function (): void {
    $account = omniAccount($this->tenant);

    Http::fake(['graph.facebook.com/*' => Http::sequence()->push(['id' => '1099887766', 'display_phone_number' => '+41 79 123 45 67'], 200)->push(['error' => ['message' => 'Invalid OAuth access token.']], 401)]);

    $this->postJson(OMNI_API.'/accounts/'.$account->id.'/test-connection')->assertOk()->assertJsonPath('data.ok', true);
    $this->postJson(OMNI_API.'/accounts/'.$account->id.'/test-connection')->assertOk()->assertJsonPath('data.ok', false)->assertJsonPath('data.message', fn (string $message): bool => str_contains($message, 'Invalid OAuth access token'));
});

test('the connection test can point the Telegram bot at the webhook of the account', function (): void {
    $account = omniAccount($this->tenant, ['channel_type' => 'telegram_bot', 'webhook_secret' => 'telegram-secret-1']);

    Http::fake([
        'api.telegram.org/bot123:ABC/getMe' => Http::response(['ok' => true, 'result' => ['username' => 'acme_real_bot']], 200),
        'api.telegram.org/bot123:ABC/setWebhook' => Http::response(['ok' => true, 'result' => true], 200),
    ]);

    $this->postJson(OMNI_API.'/accounts/'.$account->id.'/test-connection', ['register_webhook' => true])->assertOk()->assertJsonPath('data.ok', true);

    Http::assertSent(fn ($request): bool => str_ends_with($request->url(), '/setWebhook')
        && $request['secret_token'] === 'telegram-secret-1'
        && str_contains((string) $request['url'], '/api/webhooks/omnichannel/telegram/'.$account->id));
    expect(OmnichannelMessagingAccount::query()->find($account->id)->telegram_bot_username)->toBe('acme_real_bot');
});
