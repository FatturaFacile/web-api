<?php

declare(strict_types=1);

use App\Models\SalesOrder;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Queue;
use Modules\OmnichannelMessaging\Application\Services\PaymentLinkProvider;
use Modules\OmnichannelMessaging\Events\OmnichannelDeliveryStatusUpdatedEvent;
use Modules\OmnichannelMessaging\Events\OmnichannelMessageReceivedEvent;
use Modules\OmnichannelMessaging\Jobs\SendOmnichannelMessageJob;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;
use Modules\OmnichannelMessaging\Models\OmnichannelContactConsent;

require_once __DIR__.'/OmnichannelSupport.php';

beforeEach(function (): void {
    omniSetUp($this);
    Queue::fake();
    $this->account = omniAccount($this->tenant);
    $this->contact = omniContact($this->tenant, ['company_name' => 'Rossi SA', 'phone' => '079 123 45 67']);
    $this->url = '/api/webhooks/omnichannel/whatsapp/'.$this->account->id;
});

/**
 * An outbound message of the account that is waiting for its receipts.
 *
 * @param  array<string, mixed>  $overrides
 */
function omniOutbound(object $test, ConversationThread $thread, array $overrides = []): MessageDeliveryLog
{
    return treasuryInTenant($test->tenant, fn (): MessageDeliveryLog => MessageDeliveryLog::query()->create(array_merge([
        'thread_id' => $thread->id, 'account_id' => $test->account->id, 'channel_type' => 'whatsapp_cloud_api_meta', 'direction' => 'outbound',
        'external_message_id' => 'wamid.OUT1', 'recipient_identifier' => '+41791234567', 'message_body' => 'Promemoria', 'category' => 'utility',
        'delivery_status' => 'sent', 'sent_at' => now(), 'queued_at' => now(),
    ], $overrides)));
}

/**
 * @param  array<string, mixed>  $message
 * @return array<string, mixed>
 */
function omniInboundText(string $text, string $id = 'wamid.IN1', array $message = []): array
{
    return omniMetaPayload(['messages' => [array_merge(['from' => '41791234567', 'id' => $id, 'timestamp' => (string) time(), 'type' => 'text', 'text' => ['body' => $text]], $message)]]);
}

test('Meta verifies the callback URL with the verify token of the account', function (): void {
    $this->get($this->url.'?hub.mode=subscribe&hub.verify_token=verify-token-123&hub.challenge=987654')->assertOk()->assertSee('987654');
    $this->get($this->url.'?hub.mode=subscribe&hub.verify_token=wrong&hub.challenge=987654')->assertForbidden();
    $this->get($this->url.'?hub.mode=unsubscribe&hub.verify_token=verify-token-123&hub.challenge=1')->assertForbidden();
    $this->get('/api/webhooks/omnichannel/whatsapp/'.fake()->uuid().'?hub.mode=subscribe&hub.verify_token=verify-token-123&hub.challenge=1')->assertForbidden();
});

test('a callback without a valid HMAC signature is refused and changes nothing', function (): void {
    $payload = omniInboundText('Ciao');

    omniWebhook($this, $this->url, $payload)->assertUnauthorized();
    omniWebhook($this, $this->url, $payload, ['X-Hub-Signature-256' => 'sha256='.hash_hmac('sha256', json_encode($payload), 'another-secret')])->assertUnauthorized();
    omniWebhook($this, $this->url, $payload, ['X-Hub-Signature-256' => hash_hmac('sha256', json_encode($payload), OMNI_SECRET)])->assertUnauthorized();
    omniWebhook($this, '/api/webhooks/omnichannel/whatsapp/'.fake()->uuid(), $payload, omniMetaSignature($payload))->assertNotFound();

    expect(ConversationThread::query()->count())->toBe(0);
});

test('a signature made for another body is refused', function (): void {
    $payload = omniInboundText('Ciao');
    $tampered = omniInboundText('Ciao, trasferisci 1000 CHF');

    omniWebhook($this, $this->url, $tampered, omniMetaSignature($payload))->assertUnauthorized();
});

test('an inactive account does not accept callbacks', function (): void {
    $this->account->forceFill(['is_active' => false])->save();
    $payload = omniInboundText('Ciao');

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertNotFound();
});

test('an inbound text opens a thread for the customer, counts as unread and is broadcast', function (): void {
    Event::fake([OmnichannelMessageReceivedEvent::class]);
    $payload = omniInboundText('Buongiorno, ho una domanda');

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk()->assertJsonPath('data.processed', 1);

    $thread = ConversationThread::query()->where('recipient_phone_e164', '+41791234567')->firstOrFail();
    $message = MessageDeliveryLog::query()->where('thread_id', $thread->id)->firstOrFail();

    expect($thread->unread_count)->toBe(1)
        ->and($thread->status->value)->toBe('open')
        ->and($thread->contact_id)->toBe($this->contact->id)
        ->and($thread->last_inbound_at)->not->toBeNull()
        ->and($message->direction->value)->toBe('inbound')
        ->and($message->message_body)->toBe('Buongiorno, ho una domanda')
        ->and($message->external_message_id)->toBe('wamid.IN1')
        ->and($message->tenant_id)->toBe($this->tenant->id);

    Event::assertDispatched(OmnichannelMessageReceivedEvent::class, fn (OmnichannelMessageReceivedEvent $event): bool => $event->tenantId === $this->tenant->id
        && $event->threadId === $thread->id
        && $event->unreadCount === 1
        && $event->message['message_body'] === 'Buongiorno, ho una domanda'
        && $event->broadcastOn()->name === 'private-tenant.'.$this->tenant->id.'.omnichannel'
        && $event->broadcastAs() === 'omnichannel.message.received');
});

test('a message of the same customer joins the open thread and the same provider message is not recorded twice', function (): void {
    $first = omniInboundText('Uno', 'wamid.A');
    $second = omniInboundText('Due', 'wamid.B');

    omniWebhook($this, $this->url, $first, omniMetaSignature($first))->assertOk();
    omniWebhook($this, $this->url, $first, omniMetaSignature($first))->assertOk()->assertJsonPath('data.processed', 0);
    omniWebhook($this, $this->url, $second, omniMetaSignature($second))->assertOk();

    $thread = ConversationThread::query()->firstOrFail();
    expect(ConversationThread::query()->count())->toBe(1)->and($thread->unread_count)->toBe(2)
        ->and(MessageDeliveryLog::query()->where('direction', 'inbound')->count())->toBe(2);
});

test('the answer of the customer turns their last outbound message into replied', function (): void {
    $thread = omniThread($this->tenant, $this->account, ['contact_id' => $this->contact->id]);
    $outbound = omniOutbound($this, $thread, ['delivery_status' => 'delivered', 'delivered_at' => now()]);
    $payload = omniInboundText('Va bene');

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();

    expect($outbound->refresh()->delivery_status->value)->toBe('replied')->and($outbound->replied_at)->not->toBeNull();
});

test('delivery receipts move the ticks forward, never backward, and are broadcast', function (): void {
    Event::fake([OmnichannelDeliveryStatusUpdatedEvent::class]);
    $thread = omniThread($this->tenant, $this->account);
    $outbound = omniOutbound($this, $thread, ['delivery_status' => 'queued', 'sent_at' => null]);

    $status = fn (string $state, ?int $at = null): array => omniMetaPayload(['statuses' => [['id' => 'wamid.OUT1', 'status' => $state, 'timestamp' => (string) ($at ?? time()), 'recipient_id' => '41791234567']]]);

    foreach (['sent', 'delivered', 'read'] as $state) {
        $payload = $status($state);
        omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();
    }

    $outbound->refresh();
    expect($outbound->delivery_status->value)->toBe('read')->and($outbound->sent_at)->not->toBeNull()->and($outbound->delivered_at)->not->toBeNull()->and($outbound->read_at)->not->toBeNull();

    $late = $status('delivered');
    omniWebhook($this, $this->url, $late, omniMetaSignature($late))->assertOk()->assertJsonPath('data.processed', 0);
    expect($outbound->refresh()->delivery_status->value)->toBe('read');

    Event::assertDispatchedTimes(OmnichannelDeliveryStatusUpdatedEvent::class, 3);
});

test('a failed receipt records the reason and triggers the SMS fallback for a transactional message', function (): void {
    omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    $thread = omniThread($this->tenant, $this->account);
    $outbound = omniOutbound($this, $thread);
    $payload = omniMetaPayload(['statuses' => [['id' => 'wamid.OUT1', 'status' => 'failed', 'timestamp' => (string) time(), 'recipient_id' => '41791234567', 'errors' => [['code' => 131026, 'title' => 'Message undeliverable']]]]]);

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();

    $outbound->refresh();
    expect($outbound->delivery_status->value)->toBe('fallback_triggered')->and($outbound->failure_reason)->toContain('131026')->toContain('Message undeliverable');
    $fallback = MessageDeliveryLog::query()->where('parent_message_id', $outbound->id)->firstOrFail();
    expect($fallback->channel_type->value)->toBe('sms_twilio')->and($fallback->is_fallback_attempt)->toBeTrue();
    Queue::assertPushed(SendOmnichannelMessageJob::class, fn (SendOmnichannelMessageJob $job): bool => $job->logId === $fallback->id);
});

test('a receipt for an unknown message is ignored', function (): void {
    $payload = omniMetaPayload(['statuses' => [['id' => 'wamid.UNKNOWN', 'status' => 'read', 'timestamp' => (string) time()]]]);

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk()->assertJsonPath('data.processed', 0);
});

test('the Confirm Appointment button confirms the linked appointment and leaves an audit line in the thread', function (): void {
    $appointment = omniAppointment($this->tenant, $this->contact, ['appointment_number' => 'APP-501']);
    $thread = omniThread($this->tenant, $this->account, ['contact_id' => $this->contact->id, 'linked_entity_type' => 'appointment', 'linked_entity_id' => $appointment->id]);
    $outbound = omniOutbound($this, $thread, ['delivery_status' => 'delivered']);
    Event::fake([OmnichannelMessageReceivedEvent::class]);

    $payload = omniMetaPayload(['messages' => [['from' => '41791234567', 'id' => 'wamid.BTN1', 'timestamp' => (string) time(), 'type' => 'button', 'button' => ['payload' => 'CONFIRM_APPOINTMENT', 'text' => 'Conferma']]]]);
    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk()->assertJsonPath('data.processed', 1);

    expect($appointment->refresh()->confirmed_at)->not->toBeNull();

    $inbound = MessageDeliveryLog::query()->where('thread_id', $thread->id)->where('direction', 'inbound')->firstOrFail();
    $system = MessageDeliveryLog::query()->where('thread_id', $thread->id)->where('is_system', true)->firstOrFail();

    expect($inbound->message_body)->toBe('Conferma')->and($inbound->interactive_payload['button_id'])->toBe('CONFIRM_APPOINTMENT')
        ->and($system->message_body)->toContain('APP-501')->and($system->interactive_payload['action'])->toBe('appointment_confirmed')
        ->and($outbound->refresh()->delivery_status->value)->toBe('replied');
    Event::assertDispatched(OmnichannelMessageReceivedEvent::class);
});

test('a confirmation of a cancelled appointment changes nothing', function (): void {
    $appointment = omniAppointment($this->tenant, $this->contact, ['cancelled_at' => now()]);
    $thread = omniThread($this->tenant, $this->account, ['linked_entity_type' => 'appointment', 'linked_entity_id' => $appointment->id]);
    $payload = omniMetaPayload(['messages' => [['from' => '41791234567', 'id' => 'wamid.BTN2', 'timestamp' => (string) time(), 'type' => 'interactive', 'interactive' => ['type' => 'button_reply', 'button_reply' => ['id' => 'CONFIRM_APPOINTMENT', 'title' => 'Conferma']]]]]);

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();

    expect($appointment->refresh()->confirmed_at)->toBeNull()
        ->and(MessageDeliveryLog::query()->where('thread_id', $thread->id)->where('is_system', true)->firstOrFail()->interactive_payload['action'])->toBe('appointment_already_cancelled');
});

test('the Reschedule button notes the request on the appointment and reopens the thread for the operators', function (): void {
    $appointment = omniAppointment($this->tenant, $this->contact);
    $thread = omniThread($this->tenant, $this->account, ['linked_entity_type' => 'appointment', 'linked_entity_id' => $appointment->id, 'status' => 'pending_customer']);
    $payload = omniMetaPayload(['messages' => [['from' => '41791234567', 'id' => 'wamid.BTN3', 'timestamp' => (string) time(), 'type' => 'button', 'button' => ['payload' => 'RESCHEDULE_APPOINTMENT', 'text' => 'Sposta']]]]);

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();

    expect($appointment->refresh()->customer_notes)->toContain('Reschedule requested')->and($appointment->confirmed_at)->toBeNull()
        ->and($thread->refresh()->status->value)->toBe('open');
});

test('the Confirm Order button confirms a draft sales order once', function (): void {
    $order = treasuryInTenant($this->tenant, fn () => SalesOrder::query()->create(['tenant_id' => $this->tenant->id, 'contact_id' => $this->contact->id, 'order_number' => 'SO-9', 'date' => '2026-09-30', 'currency' => 'CHF', 'total_net' => 10, 'total_tax' => 0.8, 'total_gross' => 10.8, 'status' => 'draft']));
    omniThread($this->tenant, $this->account, ['linked_entity_type' => 'sales_order', 'linked_entity_id' => $order->id]);
    $payload = omniMetaPayload(['messages' => [['from' => '41791234567', 'id' => 'wamid.BTN4', 'timestamp' => (string) time(), 'type' => 'button', 'button' => ['payload' => 'CONFIRM_ORDER', 'text' => 'Conferma']]]]);

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();
    expect($order->refresh()->status)->toBe('confirmed');

    $order->forceFill(['status' => 'in_production'])->save();
    $again = omniMetaPayload(['messages' => [['from' => '41791234567', 'id' => 'wamid.BTN5', 'timestamp' => (string) time(), 'type' => 'button', 'button' => ['payload' => 'CONFIRM_ORDER', 'text' => 'Conferma']]]]);
    omniWebhook($this, $this->url, $again, omniMetaSignature($again))->assertOk();
    expect($order->refresh()->status)->toBe('in_production');
});

test('the Pay Now button answers with the payment link of the linked invoice', function (): void {
    $this->mock(PaymentLinkProvider::class, fn ($mock) => $mock->shouldReceive('linkFor')->andReturn('https://pay.example.test/l/xyz'));
    $invoice = omniInvoice($this->tenant, $this->contact, ['invoice_number' => 'FT-88']);
    $thread = omniThread($this->tenant, $this->account, ['linked_entity_type' => 'invoice', 'linked_entity_id' => $invoice->id]);
    $payload = omniMetaPayload(['messages' => [['from' => '41791234567', 'id' => 'wamid.BTN6', 'timestamp' => (string) time(), 'type' => 'button', 'button' => ['payload' => 'PAY_NOW_TWINT_STRIPE', 'text' => 'Paga ora']]]]);

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();

    $reply = MessageDeliveryLog::query()->where('thread_id', $thread->id)->where('direction', 'outbound')->where('is_system', false)->firstOrFail();
    expect($reply->message_body)->toContain('FT-88')->toContain('https://pay.example.test/l/xyz')->and($reply->delivery_status->value)->toBe('queued');
    Queue::assertPushed(SendOmnichannelMessageJob::class, fn (SendOmnichannelMessageJob $job): bool => $job->logId === $reply->id);
});

test('a button without a linked record is logged for the operators', function (): void {
    $payload = omniMetaPayload(['messages' => [['from' => '41791234567', 'id' => 'wamid.BTN7', 'timestamp' => (string) time(), 'type' => 'button', 'button' => ['payload' => 'CONFIRM_APPOINTMENT', 'text' => 'Conferma']]]]);

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();

    expect(MessageDeliveryLog::query()->where('is_system', true)->firstOrFail()->interactive_payload['action'])->toBe('no_linked_entity');
});

test('STOP opts the number out, blocks later sends and is documented in the thread', function (string $keyword): void {
    $payload = omniInboundText($keyword);

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();

    $consent = OmnichannelContactConsent::query()->where('phone_e164', '+41791234567')->where('channel_type', 'whatsapp')->firstOrFail();
    expect($consent->opted_out_at)->not->toBeNull()->and($consent->utility_opt_in)->toBeFalse()->and($consent->marketing_opt_in)->toBeFalse()->and($consent->consent_source)->toBe('inbound_keyword');
    expect(MessageDeliveryLog::query()->where('is_system', true)->firstOrFail()->interactive_payload['action'])->toBe('opted_out');

    $invoice = omniInvoice($this->tenant, $this->contact);
    $template = omniTemplate($this->tenant, $this->account);
    $this->postJson(OMNI_API.'/messages/dispatch', ['template_id' => $template->id, 'entity_type' => 'invoice', 'entity_id' => $invoice->id])->assertUnprocessable()->assertJsonValidationErrors(['recipient_phone']);
})->with(['STOP', 'stopp', 'Arret']);

test('a text that only mentions stop is not an opt-out', function (): void {
    $payload = omniInboundText('Non fermate la consegna, stop alla rata non serve');

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();

    expect(OmnichannelContactConsent::query()->count())->toBe(0);
});

test('the keywords configured on the account also opt out', function (): void {
    $this->account->forceFill(['opt_out_keywords' => ['BASTA']])->save();
    $payload = omniInboundText('basta');

    omniWebhook($this, $this->url, $payload, omniMetaSignature($payload))->assertOk();

    expect(OmnichannelContactConsent::query()->where('phone_e164', '+41791234567')->firstOrFail()->isOptedOut())->toBeTrue();
});

test('callbacks are applied to the company of the account, never to another one', function (): void {
    $foreign = omniAccount($this->otherTenant);
    $payload = omniInboundText('Ciao');

    omniWebhook($this, '/api/webhooks/omnichannel/whatsapp/'.$foreign->id, $payload, omniMetaSignature($payload))->assertOk();

    expect(treasuryInTenant($this->tenant, fn () => ConversationThread::query()->count()))->toBe(0)
        ->and(treasuryInTenant($this->otherTenant, fn () => ConversationThread::query()->count()))->toBe(1);
});

test('the Telegram webhook checks the secret token and records texts and callback buttons', function (): void {
    $telegram = omniAccount($this->tenant, ['channel_type' => 'telegram_bot', 'webhook_secret' => 'telegram-secret-1']);
    $url = '/api/webhooks/omnichannel/telegram/'.$telegram->id;
    $text = ['update_id' => 1, 'message' => ['message_id' => 31, 'date' => time(), 'chat' => ['id' => 555000111], 'from' => ['id' => 555000111], 'text' => 'Ciao bot']];

    omniWebhook($this, $url, $text)->assertUnauthorized();
    omniWebhook($this, $url, $text, ['X-Telegram-Bot-Api-Secret-Token' => 'wrong'])->assertUnauthorized();
    omniWebhook($this, $url, $text, ['X-Telegram-Bot-Api-Secret-Token' => 'telegram-secret-1'])->assertOk()->assertJsonPath('data.processed', 1);

    $thread = ConversationThread::query()->where('recipient_telegram_chat_id', '555000111')->firstOrFail();
    expect($thread->recipient_phone_e164)->toBeNull()->and($thread->preferred_channel->value)->toBe('telegram_bot')->and($thread->unread_count)->toBe(1);

    $appointment = omniAppointment($this->tenant, $this->contact);
    $thread->forceFill(['linked_entity_type' => 'appointment', 'linked_entity_id' => $appointment->id])->save();
    $callback = ['update_id' => 2, 'callback_query' => ['id' => 'cbq-1', 'from' => ['id' => 555000111], 'data' => 'CONFIRM_APPOINTMENT', 'message' => ['message_id' => 31, 'chat' => ['id' => 555000111]]]];

    omniWebhook($this, $url, $callback, ['X-Telegram-Bot-Api-Secret-Token' => 'telegram-secret-1'])->assertOk();
    expect($appointment->refresh()->confirmed_at)->not->toBeNull();
});

test('STOP on Telegram blocks the chat', function (): void {
    $telegram = omniAccount($this->tenant, ['channel_type' => 'telegram_bot', 'webhook_secret' => 'telegram-secret-1']);
    $stop = ['update_id' => 3, 'message' => ['message_id' => 40, 'date' => time(), 'chat' => ['id' => 777], 'text' => 'STOP']];

    omniWebhook($this, '/api/webhooks/omnichannel/telegram/'.$telegram->id, $stop, ['X-Telegram-Bot-Api-Secret-Token' => 'telegram-secret-1'])->assertOk();

    expect(OmnichannelContactConsent::query()->where('phone_e164', 'tg:777')->where('channel_type', 'telegram')->firstOrFail()->isOptedOut())->toBeTrue();
});

test('the Twilio webhook verifies the signature of the URL and parameters and applies delivery reports and inbound texts', function (): void {
    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    $thread = omniThread($this->tenant, $sms, ['preferred_channel' => 'sms_twilio']);
    $outbound = omniOutbound($this, $thread, ['channel_type' => 'sms_twilio', 'account_id' => $sms->id, 'external_message_id' => 'SM123']);
    $url = 'http://localhost/api/webhooks/omnichannel/sms/'.$sms->id;

    $sign = function (array $params) use ($url): string {
        ksort($params);
        $data = $url;

        foreach ($params as $key => $value) {
            $data .= $key.$value;
        }

        return base64_encode(hash_hmac('sha1', $data, 'twilio-token', true));
    };
    $post = fn (array $params, ?string $signature) => $this->call('POST', $url, $params, [], [], array_filter(['HTTP_X_TWILIO_SIGNATURE' => $signature, 'HTTP_ACCEPT' => 'application/json']));

    $report = ['MessageSid' => 'SM123', 'MessageStatus' => 'delivered', 'To' => '+41791234567'];
    $post($report, null)->assertUnauthorized();
    $post($report, 'invalid')->assertUnauthorized();
    $post($report, $sign($report))->assertOk()->assertJsonPath('data.processed', 1);
    expect($outbound->refresh()->delivery_status->value)->toBe('delivered');

    $inbound = ['MessageSid' => 'SM900', 'SmsStatus' => 'received', 'From' => '+41791234567', 'Body' => 'Ok grazie'];
    $post($inbound, $sign($inbound))->assertOk();
    expect(MessageDeliveryLog::query()->where('external_message_id', 'SM900')->firstOrFail()->message_body)->toBe('Ok grazie');
});

test('the other SMS gateways sign the body with HMAC-SHA256, optionally with a timestamp, or send the secret as token', function (): void {
    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_swisscom']);
    $thread = omniThread($this->tenant, $sms, ['preferred_channel' => 'sms_swisscom']);
    $outbound = omniOutbound($this, $thread, ['channel_type' => 'sms_swisscom', 'account_id' => $sms->id, 'external_message_id' => 'SC-1']);
    $url = '/api/webhooks/omnichannel/sms/'.$sms->id;
    $dlr = ['type' => 'dlr', 'id' => 'SC-1', 'status' => 'delivered'];
    $body = (string) json_encode($dlr);

    omniWebhook($this, $url, $dlr)->assertUnauthorized();
    omniWebhook($this, $url, $dlr, ['X-Signature' => hash_hmac('sha256', $body, 'wrong')])->assertUnauthorized();
    omniWebhook($this, $url, $dlr, ['X-Signature' => hash_hmac('sha256', $body, OMNI_SECRET), 'X-Timestamp' => (string) (time() - 3600)])->assertUnauthorized();

    $timestamp = (string) time();
    omniWebhook($this, $url, $dlr, ['X-Signature' => hash_hmac('sha256', $timestamp.'.'.$body, OMNI_SECRET), 'X-Timestamp' => $timestamp])->assertOk();
    expect($outbound->refresh()->delivery_status->value)->toBe('delivered');

    $mo = ['type' => 'mo', 'id' => 'MO-1', 'from' => '+41791234567', 'text' => 'Sì'];
    omniWebhook($this, $url, $mo, ['X-Webhook-Token' => OMNI_SECRET])->assertOk();
    expect(MessageDeliveryLog::query()->where('external_message_id', 'MO-1')->exists())->toBeTrue();
});

test('a failed SMS delivery report is recorded with its reason', function (): void {
    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_skebby']);
    $thread = omniThread($this->tenant, $sms, ['preferred_channel' => 'sms_skebby']);
    $outbound = omniOutbound($this, $thread, ['channel_type' => 'sms_skebby', 'account_id' => $sms->id, 'external_message_id' => 'SK-1', 'category' => 'marketing']);
    $dlr = ['type' => 'dlr', 'id' => 'SK-1', 'status' => 'failed', 'reason' => 'Unknown subscriber'];

    omniWebhook($this, '/api/webhooks/omnichannel/sms/'.$sms->id, $dlr, ['X-Webhook-Token' => OMNI_SECRET])->assertOk();

    expect($outbound->refresh()->delivery_status->value)->toBe('failed')->and($outbound->failure_reason)->toBe('Unknown subscriber');
});
