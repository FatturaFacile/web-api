<?php

declare(strict_types=1);

use App\Services\Pdf\DocumentPdfService;
use App\Services\Pdf\RenderedPdf;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\Event;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;
use Modules\OmnichannelMessaging\Application\Services\ConsentService;
use Modules\OmnichannelMessaging\Application\Services\DocumentAttachmentService;
use Modules\OmnichannelMessaging\Application\Services\FallbackEngine;
use Modules\OmnichannelMessaging\Application\Services\MessageSender;
use Modules\OmnichannelMessaging\Events\OmnichannelDeliveryStatusUpdatedEvent;
use Modules\OmnichannelMessaging\Jobs\EvaluateOmnichannelFallbackJob;
use Modules\OmnichannelMessaging\Jobs\SendOmnichannelMessageJob;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

require_once __DIR__.'/OmnichannelSupport.php';

beforeEach(function (): void {
    omniSetUp($this);
    $this->account = omniAccount($this->tenant);
    $this->contact = omniContact($this->tenant, ['company_name' => 'Rossi SA']);
    $this->invoice = omniInvoice($this->tenant, $this->contact, ['invoice_number' => 'FT-7']);
    $this->template = omniTemplate($this->tenant, $this->account, ['header_media_type' => 'document_pdf']);
    $this->mock(DocumentPdfService::class, fn ($mock) => $mock->shouldReceive('render')->andReturn(new RenderedPdf('%PDF-1.4 qr-bill', 'FT-7.pdf')));
});

/**
 * Dispatches the template of the test with the queue faked, and returns the queued message.
 */
function omniQueueInvoiceMessage(object $test, array $overrides = []): MessageDeliveryLog
{
    Queue::fake();

    $id = $test->postJson(OMNI_API.'/messages/dispatch', array_merge(['template_id' => $test->template->id, 'entity_type' => 'invoice', 'entity_id' => $test->invoice->id], $overrides))->assertCreated()->json('data.id');

    return MessageDeliveryLog::query()->findOrFail($id);
}

/**
 * Runs the send job the way a worker does.
 */
function omniRunSend(object $test, MessageDeliveryLog $log): void
{
    (new SendOmnichannelMessageJob($test->tenant->id, $log->id))->handle(app(TenantContext::class), app(MessageSender::class), app(FallbackEngine::class));
}

test('the WhatsApp gateway sends the template with the PDF header, body variables and quick reply buttons', function (): void {
    $log = omniQueueInvoiceMessage($this);
    Http::fake(['graph.facebook.com/*' => Http::response(['messages' => [['id' => 'wamid.HBgM123']]], 200)]);

    omniRunSend($this, $log);

    Http::assertSent(function ($request): bool {
        $template = $request['template'];

        return $request->url() === 'https://graph.facebook.com/v21.0/1099887766/messages'
            && $request->hasHeader('Authorization', 'Bearer EAAG-token')
            && $request['messaging_product'] === 'whatsapp'
            && $request['to'] === '41791234567'
            && $request['type'] === 'template'
            && $template['name'] === 'invoice_dispatch'
            && $template['language']['code'] === 'it'
            && $template['components'][0]['type'] === 'header'
            && str_contains($template['components'][0]['parameters'][0]['document']['link'], '/api/webhooks/omnichannel/media/')
            && $template['components'][1]['parameters'][1]['text'] === 'FT-7'
            && $template['components'][2]['sub_type'] === 'quick_reply'
            && $template['components'][2]['parameters'][0]['payload'] === 'PAY_NOW_TWINT_STRIPE';
    });

    $log->refresh();
    expect($log->delivery_status->value)->toBe('sent')
        ->and($log->external_message_id)->toBe('wamid.HBgM123')
        ->and($log->sent_at)->not->toBeNull()
        ->and($log->sender_identifier)->toBe('1099887766');
});

test('the signed media link serves the PDF while it is valid and refuses a forged one', function (): void {
    $log = omniQueueInvoiceMessage($this);
    $url = app(DocumentAttachmentService::class)->signedUrl($log);

    $response = $this->get($url)->assertOk();
    expect($response->headers->get('Content-Type'))->toContain('application/pdf')
        ->and($response->streamedContent())->toBe('%PDF-1.4 qr-bill');

    $this->get(preg_replace('/signature=[^&]+/', 'signature=forged', $url))->assertForbidden();
    $this->get('/api/webhooks/omnichannel/media/'.$log->id)->assertForbidden();
});

test('a status change is broadcast to the open inboxes', function (): void {
    $log = omniQueueInvoiceMessage($this);
    Http::fake(['graph.facebook.com/*' => Http::response(['messages' => [['id' => 'wamid.1']]], 200)]);
    Event::fake([OmnichannelDeliveryStatusUpdatedEvent::class]);

    omniRunSend($this, $log);

    Event::assertDispatched(OmnichannelDeliveryStatusUpdatedEvent::class, fn (OmnichannelDeliveryStatusUpdatedEvent $event): bool => $event->messageId === $log->id && $event->deliveryStatus === 'sent' && $event->tenantId === $this->tenant->id);
});

test('a permanent rejection marks the message failed and sends the SMS fallback linked to it', function (): void {
    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_twilio', 'is_default_for_channel' => true]);
    $log = omniQueueInvoiceMessage($this);
    Http::fake(['graph.facebook.com/*' => Http::response(['error' => ['message' => 'Recipient phone number not in allowed list']], 400)]);

    omniRunSend($this, $log);

    $primary = $log->refresh();
    $fallback = MessageDeliveryLog::query()->where('parent_message_id', $log->id)->firstOrFail();

    expect($primary->delivery_status->value)->toBe('fallback_triggered')
        ->and($primary->failure_reason)->toContain('Recipient phone number not in allowed list')
        ->and($fallback->is_fallback_attempt)->toBeTrue()
        ->and($fallback->channel_type->value)->toBe('sms_twilio')
        ->and($fallback->account_id)->toBe($sms->id)
        ->and($fallback->thread_id)->toBe($log->thread_id)
        ->and($fallback->delivery_status->value)->toBe('queued')
        ->and($fallback->message_body)->toContain('FT-7')->toContain('/api/webhooks/omnichannel/media/');

    Queue::assertPushed(SendOmnichannelMessageJob::class, fn (SendOmnichannelMessageJob $job): bool => $job->logId === $fallback->id);
});

test('the SMS fallback goes out through Twilio with the alphanumeric sender and its cost in credits', function (): void {
    omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    $log = omniQueueInvoiceMessage($this);
    Http::fake([
        'graph.facebook.com/*' => Http::response(['error' => ['message' => 'bad']], 400),
        'api.twilio.com/*' => Http::response(['sid' => 'SM123'], 201),
    ]);

    omniRunSend($this, $log);
    $fallback = MessageDeliveryLog::query()->where('parent_message_id', $log->id)->firstOrFail();
    omniRunSend($this, $fallback);

    Http::assertSent(fn ($request): bool => str_contains($request->url(), '/Accounts/AC123/Messages.json')
        && $request['To'] === '+41791234567'
        && $request['From'] === 'ACME'
        && str_contains((string) $request['Body'], 'FT-7')
        && str_contains((string) $request['StatusCallback'], '/api/webhooks/omnichannel/sms/'));

    $fallback->refresh();
    expect($fallback->delivery_status->value)->toBe('sent')->and($fallback->external_message_id)->toBe('SM123')->and((float) $fallback->cost_credits_used)->toBeGreaterThanOrEqual(1.0);
});

test('a temporary provider error leaves the message queued for another attempt', function (): void {
    omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    $log = omniQueueInvoiceMessage($this);
    Http::fake(['graph.facebook.com/*' => Http::response(['error' => ['message' => 'Service unavailable']], 503)]);

    omniRunSend($this, $log);

    expect($log->refresh()->delivery_status->value)->toBe('queued');
    expect(MessageDeliveryLog::query()->where('parent_message_id', $log->id)->exists())->toBeFalse();
});

test('a STOP that arrives while the message waits in the queue still blocks it', function (): void {
    $log = omniQueueInvoiceMessage($this);
    app(ConsentService::class)->optOut('+41791234567', 'whatsapp', 'STOP', 'inbound_keyword');
    Http::fake();

    omniRunSend($this, $log);

    $log->refresh();
    expect($log->delivery_status->value)->toBe('failed')->and($log->failure_reason)->toContain('opted_out');
    Http::assertNothingSent();
});

test('the delayed check sends the SMS when the WhatsApp message is still not delivered', function (): void {
    omniAccount($this->tenant, ['channel_type' => 'sms_skebby']);
    $log = omniQueueInvoiceMessage($this);
    $log->forceFill(['delivery_status' => 'sent', 'sent_at' => now()->subMinutes(6)])->save();

    (new EvaluateOmnichannelFallbackJob($this->tenant->id, $log->id))->handle(app(TenantContext::class), app(FallbackEngine::class));

    expect($log->refresh()->delivery_status->value)->toBe('fallback_triggered')
        ->and(MessageDeliveryLog::query()->where('parent_message_id', $log->id)->count())->toBe(1);

    (new EvaluateOmnichannelFallbackJob($this->tenant->id, $log->id))->handle(app(TenantContext::class), app(FallbackEngine::class));

    expect(MessageDeliveryLog::query()->where('parent_message_id', $log->id)->count())->toBe(1);
});

test('the delayed check does nothing when the message was delivered or read', function (string $status): void {
    omniAccount($this->tenant, ['channel_type' => 'sms_skebby']);
    $log = omniQueueInvoiceMessage($this);
    $log->forceFill(['delivery_status' => $status])->save();

    (new EvaluateOmnichannelFallbackJob($this->tenant->id, $log->id))->handle(app(TenantContext::class), app(FallbackEngine::class));

    expect(MessageDeliveryLog::query()->where('parent_message_id', $log->id)->exists())->toBeFalse()
        ->and($log->refresh()->delivery_status->value)->toBe($status);
})->with(['delivered', 'read', 'replied']);

test('the fallback needs an active SMS gateway and respects an SMS opt-out', function (): void {
    $log = omniQueueInvoiceMessage($this);
    $log->forceFill(['delivery_status' => 'failed'])->save();

    expect(app(FallbackEngine::class)->evaluate($log->refresh()))->toBeNull();

    omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    app(ConsentService::class)->optOut('+41791234567', 'sms', 'STOP', 'inbound_keyword');

    expect(app(FallbackEngine::class)->evaluate($log->refresh()))->toBeNull()
        ->and(MessageDeliveryLog::query()->where('parent_message_id', $log->id)->exists())->toBeFalse();
});

test('marketing messages never fall back to SMS', function (): void {
    omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    app(ConsentService::class)->record('+41791234567', 'whatsapp', false, true, 'test');
    $marketing = omniTemplate($this->tenant, $this->account, ['category' => 'marketing', 'header_media_type' => 'none']);
    $log = omniQueueInvoiceMessage($this, ['template_id' => $marketing->id]);
    $log->forceFill(['delivery_status' => 'failed'])->save();

    expect(app(FallbackEngine::class)->evaluate($log->refresh()))->toBeNull();
});

test('the Telegram gateway sends the document and the inline keyboard, and counts the message as delivered', function (): void {
    $telegram = omniAccount($this->tenant, ['channel_type' => 'telegram_bot']);
    omniThread($this->tenant, $telegram, ['recipient_phone_e164' => null, 'recipient_telegram_chat_id' => '555000111', 'contact_id' => $this->contact->id]);
    $template = omniTemplate($this->tenant, $telegram, ['header_media_type' => 'document_pdf']);
    $log = omniQueueInvoiceMessage($this, ['template_id' => $template->id]);
    Http::fake(['api.telegram.org/*' => Http::response(['ok' => true, 'result' => ['message_id' => 77]], 200)]);

    omniRunSend($this, $log);

    Http::assertSent(fn ($request): bool => str_ends_with($request->url(), '/bot123:ABC/sendDocument')
        && $request['chat_id'] === '555000111'
        && str_contains((string) $request['document'], '/api/webhooks/omnichannel/media/')
        && $request['reply_markup']['inline_keyboard'][0][0]['callback_data'] === 'PAY_NOW_TWINT_STRIPE');

    $log->refresh();
    expect($log->delivery_status->value)->toBe('delivered')->and($log->external_message_id)->toBe('77')->and($log->delivered_at)->not->toBeNull();
});

test('the operator reply on WhatsApp needs the 24 hour window, other channels do not', function (): void {
    Queue::fake();
    $thread = omniThread($this->tenant, $this->account, ['last_inbound_at' => now()->subHours(25)]);

    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/reply', ['body' => 'Ciao'])->assertUnprocessable()->assertJsonValidationErrors(['body']);

    $thread->forceFill(['last_inbound_at' => now()->subHours(2)])->save();
    $this->postJson(OMNI_API.'/threads/'.$thread->id.'/reply', ['body' => 'Ciao'])->assertCreated()
        ->assertJsonPath('data.delivery_status', 'queued')->assertJsonPath('data.message_body', 'Ciao')->assertJsonPath('data.template_id', null);
    Queue::assertPushed(SendOmnichannelMessageJob::class, 1);

    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    $smsThread = omniThread($this->tenant, $sms, ['recipient_phone_e164' => '+41781234567']);
    $this->postJson(OMNI_API.'/threads/'.$smsThread->id.'/reply', ['body' => 'Ciao SMS'])->assertCreated();
});

test('a freeform reply goes out as plain WhatsApp text', function (): void {
    $thread = omniThread($this->tenant, $this->account, ['last_inbound_at' => now()->subMinutes(5)]);
    Queue::fake();
    $id = $this->postJson(OMNI_API.'/threads/'.$thread->id.'/reply', ['body' => 'Grazie, a presto'])->assertCreated()->json('data.id');
    Http::fake(['graph.facebook.com/*' => Http::response(['messages' => [['id' => 'wamid.2']]], 200)]);

    omniRunSend($this, MessageDeliveryLog::query()->findOrFail($id));

    Http::assertSent(fn ($request): bool => $request['type'] === 'text' && $request['text']['body'] === 'Grazie, a presto' && $request['to'] === '41791234567');
});

test('an operator cannot reply to a thread of another company', function (): void {
    $foreign = omniThread($this->otherTenant, omniAccount($this->otherTenant), ['last_inbound_at' => now()]);

    $this->postJson(OMNI_API.'/threads/'.$foreign->id.'/reply', ['body' => 'Hi'])->assertNotFound();
});

test('attachments are written to the configured disk under the company', function (): void {
    $log = omniQueueInvoiceMessage($this);

    expect($log->attachment_storage_path)->toStartWith('omnichannel/'.$this->tenant->id.'/');
    Storage::disk('omni-attachments')->assertExists((string) $log->attachment_storage_path);
});
