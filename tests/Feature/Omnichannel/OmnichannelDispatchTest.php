<?php

declare(strict_types=1);

use App\Services\Pdf\DocumentPdfService;
use App\Services\Pdf\RenderedPdf;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;
use Modules\OmnichannelMessaging\Application\Services\ConsentService;
use Modules\OmnichannelMessaging\Application\Services\PaymentLinkProvider;
use Modules\OmnichannelMessaging\Jobs\EvaluateOmnichannelFallbackJob;
use Modules\OmnichannelMessaging\Jobs\SendOmnichannelMessageJob;
use Modules\OmnichannelMessaging\Models\ConversationThread;
use Modules\OmnichannelMessaging\Models\MessageDeliveryLog;

require_once __DIR__.'/OmnichannelSupport.php';

beforeEach(function (): void {
    omniSetUp($this);
    Queue::fake();
    $this->account = omniAccount($this->tenant);
    $this->contact = omniContact($this->tenant, ['company_name' => 'Rossi SA', 'phone' => '079 123 45 67']);
    $this->invoice = omniInvoice($this->tenant, $this->contact, ['invoice_number' => 'FT-2026-0042']);
    $this->template = omniTemplate($this->tenant, $this->account, ['header_media_type' => 'document_pdf']);

    $this->mock(DocumentPdfService::class, fn ($mock) => $mock->shouldReceive('render')->andReturn(new RenderedPdf('%PDF-1.4 qr-bill', 'FT-2026-0042.pdf')));
    $this->mock(PaymentLinkProvider::class, function ($mock): void {
        $mock->shouldReceive('available')->andReturn(true);
        $mock->shouldReceive('linkFor')->andReturn('https://pay.example.test/l/abc123');
    });
});

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function omniDispatchPayload(object $test, array $overrides = []): array
{
    return array_merge(['template_id' => $test->template->id, 'entity_type' => 'invoice', 'entity_id' => $test->invoice->id], $overrides);
}

test('an invoice is dispatched with its QR-bill PDF and payment link: the message is queued, the PDF stored and the thread opened', function (): void {
    $response = $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['attach_pdf' => true, 'include_payment_link' => true]))->assertCreated()
        ->assertJsonPath('data.delivery_status', 'queued')
        ->assertJsonPath('data.channel_type', 'whatsapp_cloud_api_meta')
        ->assertJsonPath('data.direction', 'outbound')
        ->assertJsonPath('data.attachment_document_type', 'InvoiceQrBillPdf')
        ->assertJsonPath('data.has_attachment', true)
        ->assertJsonPath('data.payment_link_url', 'https://pay.example.test/l/abc123');

    $body = (string) $response->json('data.message_body');
    expect($body)->toContain('Buongiorno Rossi SA')->toContain('FT-2026-0042')->toContain('CHF 108.10')->toContain('https://pay.example.test/l/abc123');

    $log = MessageDeliveryLog::query()->findOrFail($response->json('data.id'));
    Storage::disk('omni-attachments')->assertExists((string) $log->attachment_storage_path);
    expect(Storage::disk('omni-attachments')->get((string) $log->attachment_storage_path))->toBe('%PDF-1.4 qr-bill')
        ->and($log->attachment_storage_path)->toEndWith('.pdf')
        ->and($log->interactive_payload['template_parameters'])->toBe(['Rossi SA', 'FT-2026-0042', 'CHF 108.10'])
        ->and($log->interactive_payload['language'])->toBe('it')
        ->and($log->interactive_payload['buttons'][0]['id'])->toBe('PAY_NOW_TWINT_STRIPE');

    $thread = ConversationThread::query()->findOrFail($log->thread_id);
    expect($thread->recipient_phone_e164)->toBe('+41791234567')
        ->and($thread->linked_entity_type->value)->toBe('invoice')
        ->and($thread->linked_entity_id)->toBe($this->invoice->id)
        ->and($thread->contact_id)->toBe($this->contact->id)
        ->and($thread->status->value)->toBe('pending_customer');

    Queue::assertPushed(SendOmnichannelMessageJob::class, fn (SendOmnichannelMessageJob $job): bool => $job->logId === $log->id && $job->tenantId === $this->tenant->id);
});

test('a template with a PDF header attaches the document even when the request does not ask for it', function (): void {
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this))->assertCreated()->assertJsonPath('data.has_attachment', true)->assertJsonPath('data.payment_link_url', null);
});

test('the cascade fallback check is scheduled after the delay of the account', function (): void {
    $this->account->forceFill(['fallback_delay_minutes' => 7])->save();

    $log = $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this))->assertCreated()->json('data.id');

    Queue::assertPushed(EvaluateOmnichannelFallbackJob::class, fn (EvaluateOmnichannelFallbackJob $job): bool => $job->logId === $log
        && $job->delay instanceof DateTimeInterface
        && abs($job->delay->getTimestamp() - now()->addMinutes(7)->getTimestamp()) <= 5);
});

test('marketing messages and SMS never schedule a fallback', function (): void {
    app(ConsentService::class)->record('+41791234567', 'whatsapp', false, true, 'test');
    $marketing = omniTemplate($this->tenant, $this->account, ['category' => 'marketing', 'header_media_type' => 'none']);
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['template_id' => $marketing->id]))->assertCreated();

    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_twilio']);
    $smsTemplate = omniTemplate($this->tenant, $sms);
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['template_id' => $smsTemplate->id]))->assertCreated();

    Queue::assertPushed(SendOmnichannelMessageJob::class, 2);
    Queue::assertNotPushed(EvaluateOmnichannelFallbackJob::class);
});

test('the recipient can be typed in any format and overrides the phone of the customer', function (): void {
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['recipient_phone' => '0041 78 555 12 34']))->assertCreated()->assertJsonPath('data.recipient_identifier', '+41785551234');
});

test('a missing or invalid phone number is refused', function (): void {
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['recipient_phone' => '12']))->assertUnprocessable()->assertJsonValidationErrors(['recipient_phone']);

    $noPhone = omniContact($this->tenant, ['phone' => null]);
    $invoice = omniInvoice($this->tenant, $noPhone);
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['entity_id' => $invoice->id]))->assertUnprocessable()->assertJsonValidationErrors(['recipient_phone']);

    Queue::assertNothingPushed();
});

test('a Swiss landline cannot receive WhatsApp (UCA / nLPD telecom rule)', function (): void {
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['recipient_phone' => '044 123 45 67']))->assertUnprocessable()->assertJsonValidationErrors(['recipient_phone']);
});

test('records and templates of another company are not reachable', function (): void {
    $foreignContact = omniContact($this->otherTenant);
    $foreignInvoice = omniInvoice($this->otherTenant, $foreignContact);
    $foreignTemplate = omniTemplate($this->otherTenant, omniAccount($this->otherTenant));

    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['entity_id' => $foreignInvoice->id]))->assertNotFound();
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['template_id' => $foreignTemplate->id]))->assertUnprocessable()->assertJsonValidationErrors(['template_id']);

    expect(MessageDeliveryLog::query()->count())->toBe(0);
    Queue::assertNothingPushed();
});

test('a draft or inactive template cannot be sent', function (): void {
    $draft = omniTemplate($this->tenant, $this->account, ['approval_status' => 'draft']);
    $inactive = omniTemplate($this->tenant, $this->account, ['is_active' => false]);

    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['template_id' => $draft->id]))->assertUnprocessable()->assertJsonValidationErrors(['template_id']);
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['template_id' => $inactive->id]))->assertUnprocessable()->assertJsonValidationErrors(['template_id']);
});

test('an inactive account cannot send', function (): void {
    $this->account->forceFill(['is_active' => false])->save();

    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this))->assertUnprocessable()->assertJsonValidationErrors(['account_id']);
});

test('marketing to a Swiss number needs the opt-in, then goes out', function (): void {
    $marketing = omniTemplate($this->tenant, $this->account, ['category' => 'marketing', 'header_media_type' => 'none']);

    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['template_id' => $marketing->id]))->assertUnprocessable()->assertJsonValidationErrors(['recipient_phone']);

    $this->postJson(OMNI_API.'/consents', ['phone_e164' => '079 123 45 67', 'channel_type' => 'whatsapp', 'utility_opt_in' => true, 'marketing_opt_in' => true, 'consent_source' => 'web_form'])->assertOk();

    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['template_id' => $marketing->id]))->assertCreated();
});

test('an opted out number is blocked even for an invoice', function (): void {
    app(ConsentService::class)->optOut('+41791234567', 'whatsapp', 'STOP', 'inbound_keyword');

    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this))->assertUnprocessable()->assertJsonValidationErrors(['recipient_phone']);
    Queue::assertNothingPushed();
});

test('an unregistered Italian SMS alias is blocked instead of spoofed (AGCOM Delibera 42/13/CIR)', function (): void {
    $italian = omniContact($this->tenant, ['country' => 'IT', 'phone' => '333 123 4567']);
    $invoice = omniInvoice($this->tenant, $italian, ['currency' => 'EUR']);
    $sms = omniAccount($this->tenant, ['channel_type' => 'sms_skebby', 'alphanumeric_sender_id' => 'ACMESRL']);
    $template = omniTemplate($this->tenant, $sms, ['locale_code' => 'it-IT']);
    $payload = ['template_id' => $template->id, 'entity_type' => 'invoice', 'entity_id' => $invoice->id, 'recipient_phone' => '+39 333 123 4567'];

    $this->postJson(OMNI_API.'/messages/dispatch', $payload)->assertUnprocessable()->assertJsonValidationErrors(['recipient_phone']);

    $sms->forceFill(['agcom_alias_registration_code' => 'AGCOM-2026-000123'])->save();
    $this->postJson(OMNI_API.'/messages/dispatch', $payload)->assertCreated();
});

test('a Telegram message needs a chat the customer started with the bot', function (): void {
    $telegram = omniAccount($this->tenant, ['channel_type' => 'telegram_bot']);
    $template = omniTemplate($this->tenant, $telegram);
    $payload = ['template_id' => $template->id, 'entity_type' => 'invoice', 'entity_id' => $this->invoice->id];

    $this->postJson(OMNI_API.'/messages/dispatch', $payload)->assertUnprocessable()->assertJsonValidationErrors(['recipient_phone']);

    omniThread($this->tenant, $telegram, ['recipient_phone_e164' => null, 'recipient_telegram_chat_id' => '555000111', 'contact_id' => $this->contact->id]);

    $this->postJson(OMNI_API.'/messages/dispatch', $payload)->assertCreated()->assertJsonPath('data.recipient_identifier', '555000111')->assertJsonPath('data.channel_type', 'telegram_bot');
});

test('missing variables are reported and explicit variables win over the record', function (): void {
    $custom = omniTemplate($this->tenant, $this->account, ['body_text' => 'Codice {{1}} per {{2}}', 'header_media_type' => 'none', 'body_placeholders_schema' => [
        ['index' => 1, 'key' => 'code', 'label' => 'Code', 'source' => 'otp.code'],
        ['index' => 2, 'key' => 'company', 'label' => 'Company', 'source' => 'tenant.name'],
    ], 'interactive_buttons' => []]);
    $payload = ['template_id' => $custom->id, 'entity_type' => 'contact', 'entity_id' => $this->contact->id];

    $this->postJson(OMNI_API.'/messages/dispatch', $payload)->assertUnprocessable()->assertJsonValidationErrors(['variables']);

    $this->postJson(OMNI_API.'/messages/dispatch', $payload + ['variables' => ['1' => '482913']])->assertCreated()->assertJsonPath('data.message_body', 'Codice 482913 per Omni Alfa');
});

test('a PDF cannot be attached to a record that has none', function (): void {
    $payload = ['template_id' => $this->template->id, 'entity_type' => 'contact', 'entity_id' => $this->contact->id, 'attach_pdf' => true];

    $this->postJson(OMNI_API.'/messages/dispatch', $payload)->assertUnprocessable()->assertJsonValidationErrors(['attach_pdf']);
});

test('the dispatch is validated', function (): void {
    $this->postJson(OMNI_API.'/messages/dispatch', [])->assertUnprocessable()->assertJsonValidationErrors(['template_id', 'entity_type', 'entity_id']);
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this, ['entity_type' => 'spaceship']))->assertUnprocessable()->assertJsonValidationErrors(['entity_type']);
});

test('the send drawer gets the conversation, the recipient, the availability of PDF and payment link and the sendable templates', function (): void {
    $this->postJson(OMNI_API.'/messages/dispatch', omniDispatchPayload($this))->assertCreated();
    $draft = omniTemplate($this->tenant, $this->account, ['approval_status' => 'draft']);

    $response = $this->getJson(OMNI_API.'/entities/invoice/'.$this->invoice->id.'/context')->assertOk()
        ->assertJsonPath('data.recipient_phone', '079 123 45 67')
        ->assertJsonPath('data.contact_name', 'Rossi SA')
        ->assertJsonPath('data.document_available', true)
        ->assertJsonPath('data.payment_link_available', true)
        ->assertJsonPath('data.thread.linked_entity_label', 'FT-2026-0042')
        ->assertJsonCount(1, 'data.messages');

    $ids = collect($response->json('data.templates'))->pluck('id')->all();
    expect($ids)->toContain($this->template->id)->not->toContain($draft->id)
        ->and($response->json('data.templates.0.suggested_variables'))->toHaveKey('1');

    $this->getJson(OMNI_API.'/entities/contact/'.$this->contact->id.'/context')->assertOk()->assertJsonPath('data.document_available', false);
    $this->getJson(OMNI_API.'/entities/spaceship/'.$this->invoice->id.'/context')->assertNotFound();
});

test('the context of a record of another company is not found', function (): void {
    $foreign = omniInvoice($this->otherTenant, omniContact($this->otherTenant));

    $this->getJson(OMNI_API.'/entities/invoice/'.$foreign->id.'/context')->assertNotFound();
});
