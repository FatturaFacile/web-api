<?php

declare(strict_types=1);

use App\Models\User;
use Illuminate\Support\Str;
use Modules\OmnichannelMessaging\Application\Services\ConsentService;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;
use Modules\OmnichannelMessaging\Models\OmnichannelContactConsent;

require_once __DIR__.'/OmnichannelSupport.php';

beforeEach(function (): void {
    omniSetUp($this);
    $this->account = omniAccount($this->tenant);
    $this->contact = omniContact($this->tenant, ['company_name' => 'Rossi SA']);
});

/**
 * @param  array<string, mixed>  $overrides
 */
function omniMessage(object $test, ConversationThread $thread, array $overrides = []): MessageDeliveryLog
{
    $createdAt = $overrides['created_at'] ?? null;
    unset($overrides['created_at']);

    return treasuryInTenant($test->tenant, function () use ($thread, $overrides, $createdAt): MessageDeliveryLog {
        $log = MessageDeliveryLog::query()->create(array_merge([
            'thread_id' => $thread->id, 'account_id' => $thread->account_id, 'channel_type' => $thread->preferred_channel->value, 'direction' => 'outbound',
            'message_body' => 'Messaggio', 'delivery_status' => 'delivered', 'queued_at' => now(), 'sent_at' => now(), 'delivered_at' => now(),
        ], $overrides));

        // created_at is not mass assignable: the timeline order of a test is set explicitly.
        $createdAt === null || $log->forceFill(['created_at' => $createdAt])->save();

        return $log;
    });
}

test('the inbox lists the threads of the company, newest activity first, with the contact, the last message and the linked record', function (): void {
    $invoice = omniInvoice($this->tenant, $this->contact, ['invoice_number' => 'FT-55']);
    $old = omniThread($this->tenant, $this->account, ['last_message_at' => now()->subDay(), 'recipient_phone_e164' => '+41781111111']);
    $new = omniThread($this->tenant, $this->account, ['contact_id' => $this->contact->id, 'linked_entity_type' => 'invoice', 'linked_entity_id' => $invoice->id, 'unread_count' => 3]);
    omniMessage($this, $new, ['message_body' => 'Ultimo messaggio del cliente', 'direction' => 'inbound']);
    omniThread($this->otherTenant, omniAccount($this->otherTenant));

    $response = $this->getJson(OMNI_API.'/threads')->assertOk()->assertJsonPath('meta.total', 2)
        ->assertJsonPath('data.0.id', $new->id)
        ->assertJsonPath('data.0.contact_name', 'Rossi SA')
        ->assertJsonPath('data.0.unread_count', 3)
        ->assertJsonPath('data.0.last_message_preview', 'Ultimo messaggio del cliente')
        ->assertJsonPath('data.0.last_message_status', 'delivered')
        ->assertJsonPath('data.0.linked_entity_type', 'invoice')
        ->assertJsonPath('data.0.linked_entity_label', 'FT-55')
        ->assertJsonPath('data.1.id', $old->id);

    expect($response->json('data.1.contact_name'))->toBeNull();
});

test('the threads are filtered by status, channel, operator, linked record and search term', function (): void {
    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    $mine = omniThread($this->tenant, $this->account, ['assigned_user_id' => $this->actor->id, 'recipient_phone_e164' => '+41791110001', 'contact_id' => $this->contact->id]);
    $unassigned = omniThread($this->tenant, $this->account, ['status' => 'resolved', 'recipient_phone_e164' => '+41791110002']);
    $viaSms = omniThread($this->tenant, $sms, ['recipient_phone_e164' => '+41791110003']);
    $other = User::create(['name' => 'Collega', 'email' => Str::uuid().'@example.com', 'password' => 'secret123']);
    $other->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'member', 'permissions' => json_encode([])]);
    $theirs = omniThread($this->tenant, $this->account, ['assigned_user_id' => $other->id, 'recipient_phone_e164' => '+41791110004']);
    $ids = fn (string $query): array => collect($this->getJson(OMNI_API.'/threads?'.$query)->assertOk()->json('data'))->pluck('id')->sort()->values()->all();

    expect($ids('assigned=mine'))->toBe([$mine->id])
        ->and($ids('assigned=unassigned'))->toBe(collect([$unassigned->id, $viaSms->id])->sort()->values()->all())
        ->and($ids('assigned='.$other->id))->toBe([$theirs->id])
        ->and($ids('status=resolved'))->toBe([$unassigned->id])
        ->and($ids('channel_type=sms_twilio'))->toBe([$viaSms->id])
        ->and($ids('channel_type=sms'))->toBe([$viaSms->id])
        ->and($ids('channel_type=whatsapp'))->toHaveCount(3)
        ->and($ids('search=0003'))->toBe([$viaSms->id])
        ->and($ids('search=rossi'))->toBe([$mine->id])
        ->and($ids('search=zzz'))->toBe([])
        ->and($ids('contact_id='.$this->contact->id))->toBe([$mine->id]);

    $invoice = omniInvoice($this->tenant, $this->contact);
    $linked = omniThread($this->tenant, $this->account, ['linked_entity_type' => 'invoice', 'linked_entity_id' => $invoice->id]);
    expect($ids('linked_entity_type=invoice&linked_entity_id='.$invoice->id))->toBe([$linked->id]);
});

test('the search term is not a wildcard', function (): void {
    omniThread($this->tenant, $this->account, ['recipient_phone_e164' => '+41791110001']);

    $this->getJson(OMNI_API.'/threads?search='.urlencode('%'))->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(OMNI_API.'/threads?search='.urlencode('_'))->assertOk()->assertJsonPath('meta.total', 0);
});

test('a thread and its timeline are returned oldest message first', function (): void {
    $thread = omniThread($this->tenant, $this->account);
    $first = omniMessage($this, $thread, ['message_body' => 'Primo', 'created_at' => now()->subMinutes(3)]);
    $second = omniMessage($this, $thread, ['message_body' => 'Secondo', 'direction' => 'inbound', 'created_at' => now()->subMinutes(2)]);
    $system = omniMessage($this, $thread, ['message_body' => 'Audit', 'is_system' => true, 'created_at' => now()->subMinute()]);

    $this->getJson(OMNI_API.'/threads/'.$thread->id)->assertOk()->assertJsonPath('data.id', $thread->id)->assertJsonPath('data.recipient_phone_e164', '+41791234567');
    $this->getJson(OMNI_API.'/threads/'.$thread->id.'/messages')->assertOk()
        ->assertJsonPath('meta.total', 3)
        ->assertJsonPath('data.0.id', $first->id)
        ->assertJsonPath('data.1.direction', 'inbound')
        ->assertJsonPath('data.2.id', $system->id)
        ->assertJsonPath('data.2.is_system', true);
});

test('a thread of another company is not found', function (): void {
    $foreign = omniThread($this->otherTenant, omniAccount($this->otherTenant));

    foreach (['', '/messages', '/compliance'] as $suffix) {
        $this->getJson(OMNI_API.'/threads/'.$foreign->id.$suffix)->assertNotFound();
    }

    $this->postJson(OMNI_API.'/threads/'.$foreign->id.'/assign', ['user_id' => null])->assertNotFound();
    $this->postJson(OMNI_API.'/threads/'.$foreign->id.'/status', ['status' => 'resolved'])->assertNotFound();
    $this->postJson(OMNI_API.'/threads/'.$foreign->id.'/read')->assertNotFound();
});

test('a thread is assigned to an operator of the company and released', function (): void {
    $thread = omniThread($this->tenant, $this->account);

    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/assign', ['user_id' => $this->actor->id])->assertOk()
        ->assertJsonPath('data.assigned_user_id', $this->actor->id)->assertJsonPath('data.assigned_user_name', $this->actor->name);
    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/assign', ['user_id' => null])->assertOk()->assertJsonPath('data.assigned_user_id', null);
});

test('a thread cannot be assigned to a stranger or to nobody-in-particular', function (): void {
    $thread = omniThread($this->tenant, $this->account);
    $stranger = User::create(['name' => 'Estraneo', 'email' => Str::uuid().'@example.com', 'password' => 'secret123']);
    $stranger->tenants()->attach($this->otherTenant->id, ['id' => (string) Str::uuid(), 'role' => 'admin', 'permissions' => json_encode([])]);

    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/assign', ['user_id' => $stranger->id])->assertUnprocessable()->assertJsonValidationErrors(['user_id']);
    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/assign', [])->assertUnprocessable()->assertJsonValidationErrors(['user_id']);
});

test('the operators of the company are listed for the assignment', function (): void {
    $names = collect($this->getJson(OMNI_API.'/assignees')->assertOk()->json('data'));

    expect($names->pluck('id')->all())->toContain($this->actor->id)->and($names->first())->toHaveKeys(['id', 'name']);
});

test('a thread is resolved, reopened, archived and read', function (): void {
    $thread = omniThread($this->tenant, $this->account, ['unread_count' => 4]);

    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/status', ['status' => 'resolved'])->assertOk()->assertJsonPath('data.status', 'resolved');
    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/status', ['status' => 'archived'])->assertOk()->assertJsonPath('data.status', 'archived');
    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/status', ['status' => 'open'])->assertOk()->assertJsonPath('data.status', 'open');
    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/status', ['status' => 'frozen'])->assertUnprocessable()->assertJsonValidationErrors(['status']);

    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/read')->assertOk()->assertJsonPath('data.unread_count', 0);
    expect($thread->refresh()->unread_count)->toBe(0);
});

test('the compliance panel shows the Swiss rules: marketing blocked until the opt-in, transactional allowed', function (): void {
    $thread = omniThread($this->tenant, $this->account, ['contact_id' => $this->contact->id]);

    $this->getJson(OMNI_API.'/threads/'.$thread->id.'/compliance')->assertOk()
        ->assertJsonPath('data.jurisdiction', 'CH')
        ->assertJsonPath('data.strategy', 'ch_ufcom_lcsl')
        ->assertJsonPath('data.utility_allowed', false)
        ->assertJsonPath('data.marketing_allowed', false)
        ->assertJsonPath('data.opted_out', false)
        ->assertJsonPath('data.alias_status', 'not_applicable')
        ->assertJsonPath('data.warnings', ['omnichannel.compliance.no_customer_relationship']);

    $thread->forceFill(['last_inbound_at' => now()])->save();
    app(ConsentService::class)->record('+41791234567', 'whatsapp', true, false, 'web_form');

    $this->getJson(OMNI_API.'/threads/'.$thread->id.'/compliance')->assertOk()
        ->assertJsonPath('data.utility_allowed', true)
        ->assertJsonPath('data.marketing_allowed', false)
        ->assertJsonPath('data.warnings', [])
        ->assertJsonPath('data.consents.0.utility_opt_in', true)
        ->assertJsonPath('data.consents.0.channel_type', 'whatsapp');
});

test('the compliance panel shows the opt-out and the Italian alias status', function (): void {
    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_skebby', 'alphanumeric_sender_id' => 'ACMESRL']);
    $thread = omniThread($this->tenant, $sms, ['recipient_phone_e164' => '+393331234567', 'last_inbound_at' => now(), 'preferred_channel' => 'sms_skebby']);

    $unregistered = $this->getJson(OMNI_API.'/threads/'.$thread->id.'/compliance')->assertOk();
    expect($unregistered->json('data.jurisdiction'))->toBe('IT')
        ->and($unregistered->json('data.strategy'))->toBe('it_agcom')
        ->and($unregistered->json('data.alias_status'))->toBe('unregistered')
        ->and($unregistered->json('data.utility_allowed'))->toBeFalse()
        ->and($unregistered->json('data.warnings'))->toContain('omnichannel.compliance.alias_not_registered');

    $sms->forceFill(['agcom_alias_registration_code' => 'AGCOM-2026-000123'])->save();
    $this->getJson(OMNI_API.'/threads/'.$thread->id.'/compliance')->assertOk()->assertJsonPath('data.alias_status', 'registered')->assertJsonPath('data.utility_allowed', true);

    app(ConsentService::class)->optOut('+393331234567', 'sms', 'STOP', 'inbound_keyword');
    $this->getJson(OMNI_API.'/threads/'.$thread->id.'/compliance')->assertOk()->assertJsonPath('data.opted_out', true)->assertJsonPath('data.utility_allowed', false)
        ->assertJsonPath('data.warnings', fn (array $warnings): bool => in_array('omnichannel.compliance.opted_out_blocked', $warnings, true));
});

test('consents are recorded in E.164, listed and opted out, and a new opt-in lifts the opt-out', function (): void {
    $id = $this->postJson(OMNI_API.'/consents', ['phone_e164' => '+41 79 123 45 67', 'channel_type' => 'sms', 'contact_id' => $this->contact->id, 'utility_opt_in' => true, 'marketing_opt_in' => false, 'consent_source' => 'contract'])->assertOk()
        ->assertJsonPath('data.phone_e164', '+41791234567')->assertJsonPath('data.utility_opt_in', true)->assertJsonPath('data.opted_out_at', null)->json('data.id');

    $this->getJson(OMNI_API.'/consents?phone_e164='.urlencode('079 123 45 67'))->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.consent_source', 'contract');
    $this->getJson(OMNI_API.'/consents?contact_id='.$this->contact->id)->assertOk()->assertJsonPath('meta.total', 1);

    $this->postJson(OMNI_API.'/consents/'.$id.'/opt-out', ['reason' => 'Customer called'])->assertOk()
        ->assertJsonPath('data.utility_opt_in', false)->assertJsonPath('data.opt_out_reason', 'Customer called')->assertJsonPath('data.opted_out_at', fn (?string $at): bool => $at !== null);

    $this->postJson(OMNI_API.'/consents', ['phone_e164' => '0791234567', 'channel_type' => 'sms', 'utility_opt_in' => true, 'marketing_opt_in' => true, 'consent_source' => 'web_form'])->assertOk()
        ->assertJsonPath('data.id', $id)->assertJsonPath('data.opted_out_at', null)->assertJsonPath('data.marketing_opt_in', true);
    expect(OmnichannelContactConsent::query()->count())->toBe(1);
});

test('a consent is validated and cannot be reached from another company', function (): void {
    $this->postJson(OMNI_API.'/consents', ['phone_e164' => 'not a phone', 'channel_type' => 'sms', 'utility_opt_in' => true, 'marketing_opt_in' => false, 'consent_source' => 'x'])->assertUnprocessable();
    $this->postJson(OMNI_API.'/consents', ['phone_e164' => '+41791234567', 'channel_type' => 'fax', 'utility_opt_in' => true, 'marketing_opt_in' => false, 'consent_source' => 'x'])->assertUnprocessable()->assertJsonValidationErrors(['channel_type']);

    $foreign = treasuryInTenant($this->otherTenant, fn () => OmnichannelContactConsent::query()->create(['phone_e164' => '+41791234567', 'channel_type' => 'sms', 'utility_opt_in' => true, 'consent_source' => 'x', 'recorded_at' => now()]));

    $this->postJson(OMNI_API.'/consents/'.$foreign->id.'/opt-out')->assertNotFound();
    $this->getJson(OMNI_API.'/consents')->assertOk()->assertJsonPath('meta.total', 0);
});

test('the analytics count sent, delivered, read, failed and replied messages per channel, the fallbacks and the credits', function (): void {
    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    $thread = omniThread($this->tenant, $this->account, ['unread_count' => 2]);
    $smsThread = omniThread($this->tenant, $sms, ['status' => 'resolved']);

    omniMessage($this, $thread, ['delivery_status' => 'read', 'read_at' => now()]);
    omniMessage($this, $thread, ['delivery_status' => 'replied', 'replied_at' => now(), 'read_at' => now()]);
    omniMessage($this, $thread, ['delivery_status' => 'delivered']);
    omniMessage($this, $thread, ['delivery_status' => 'failed', 'delivered_at' => null, 'failure_reason' => 'x']);
    omniMessage($this, $thread, ['delivery_status' => 'queued', 'delivered_at' => null, 'sent_at' => null]);
    omniMessage($this, $thread, ['direction' => 'inbound']);
    omniMessage($this, $thread, ['is_system' => true, 'channel_type' => 'whatsapp_cloud_api_meta']);
    omniMessage($this, $smsThread, ['channel_type' => 'sms_twilio', 'account_id' => $sms->id, 'delivery_status' => 'delivered', 'is_fallback_attempt' => true, 'cost_credits_used' => '2.0000']);
    treasuryInTenant($this->otherTenant, fn () => MessageDeliveryLog::query()->create(['thread_id' => omniThread($this->otherTenant, omniAccount($this->otherTenant))->id, 'channel_type' => 'sms_twilio', 'direction' => 'outbound', 'message_body' => 'x', 'delivery_status' => 'delivered', 'delivered_at' => now()]));

    $data = $this->getJson(OMNI_API.'/analytics')->assertOk()->json('data');

    expect($data['totals'])->toMatchArray(['sent' => 5, 'delivered' => 4, 'read' => 2, 'replied' => 1, 'failed' => 1, 'inbound' => 1, 'fallbacks' => 1])
        ->and((float) $data['totals']['credits'])->toBe(2.0)
        ->and($data['delivery_rate'])->toBe(80.0)
        ->and($data['read_rate'])->toBe(50.0)
        ->and($data['unread_threads'])->toBe(1)
        ->and($data['open_threads'])->toBe(1);

    $byChannel = collect($data['by_channel'])->keyBy('channel_type');
    expect($byChannel['whatsapp_cloud_api_meta'])->toMatchArray(['sent' => 4, 'delivered' => 3, 'read' => 2, 'failed' => 1])
        ->and($byChannel['sms_twilio'])->toMatchArray(['sent' => 1, 'delivered' => 1, 'read' => 0, 'failed' => 0]);
});

test('the analytics have no figures to divide by in an empty company', function (): void {
    $response = $this->getJson(OMNI_API.'/analytics?from=2026-01-01&to=2026-01-31')->assertOk()->assertJsonPath('data.totals.sent', 0);

    expect($response->json('data.delivery_rate'))->toEqual(0)->and($response->json('data.read_rate'))->toEqual(0);
});

test('the inbox is closed to people without a seat in the company', function (): void {
    $thread = omniThread($this->tenant, $this->account);
    treasuryActor($this, 'accountant_readonly');

    $this->getJson(OMNI_API.'/threads')->assertOk();
    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/reply', ['body' => 'Hi'])->assertForbidden();
    $this->postJson(OMNI_API.'/messages/dispatch', [])->assertForbidden();
});
