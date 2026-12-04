<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;
use Modules\ArubaEInvoicing\Application\Services\ArubaWebhookService;
use Modules\ArubaEInvoicing\Jobs\ProcessArubaWebhookJob;
use Modules\ArubaEInvoicing\Models\ArubaConfiguration;
use Modules\ArubaEInvoicing\Models\ArubaEsitoCommittente;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;
use Modules\ArubaEInvoicing\Models\ArubaWebhookLog;

require_once __DIR__.'/ArubaSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    arubaSetUp($this);
    Storage::fake('local');
    $this->configuration = arubaConfiguration($this, ['hourly_limit' => 10000]);
});

/** @return array<string, mixed> */
function arubaStatusPayload(string $file, string $status = 'Inviata', array $extra = []): array
{
    return array_merge(['username' => 'rossi-demo', 'invoiceFileName' => $file, 'sdiIdentification' => '4455', 'status' => $status], $extra);
}

test('a callback without the API key is refused and nothing is stored', function (): void {
    $this->postJson('/api/webhooks/aruba/updateUsage', ['username' => 'x', 'maxSpaceKB' => 1, 'usedSpaceKB' => 1])->assertUnauthorized();
    $this->withHeader('Authorization', 'wrong-key')->postJson('/api/webhooks/aruba/updateUsage', ['username' => 'x', 'maxSpaceKB' => 1, 'usedSpaceKB' => 1])->assertUnauthorized();

    expect(ArubaWebhookLog::query()->count())->toBe(0);
});

test('an unknown callback name is not found', function (): void {
    $this->withHeader('Authorization', 'webhook-key-123')->postJson('/api/webhooks/aruba/doesNotExist', ['username' => 'x'])->assertNotFound();
});

test('an invalid payload is answered with 400 and is not queued', function (): void {
    Queue::fake();

    $this->withHeader('Authorization', 'webhook-key-123')->postJson('/api/webhooks/aruba/updateInvoiceStatus', ['username' => 'rossi-demo'])->assertStatus(400);
    $this->withHeader('Authorization', 'webhook-key-123')->postJson('/api/webhooks/aruba/updateInvoiceStatus', arubaStatusPayload('a.xml', 'Errore Elaborazione'))->assertStatus(400);

    Queue::assertNothingPushed();
});

test('updateInvoiceStatus stores the call, answers at once and moves the invoice', function (): void {
    Queue::fake();
    $row = arubaTransmission(['filename' => 'IT00811720580_00050.xml', 'status' => 'processing']);

    $this->withHeader('Authorization', 'webhook-key-123')->postJson('/api/webhooks/aruba/updateInvoiceStatus', arubaStatusPayload($row->filename))->assertStatus(202);

    Queue::assertPushed(ProcessArubaWebhookJob::class, 1);
    $log = ArubaWebhookLog::query()->firstOrFail();
    expect($log->state)->toBe('received')->and($log->endpoint)->toBe('updateInvoiceStatus');

    app(ArubaWebhookService::class)->process($log);

    expect($row->refresh()->status)->toBe('sent')->and($log->refresh()->state)->toBe('processed');
});

test('an error status keeps the description of the error', function (): void {
    $row = arubaTransmission(['filename' => 'IT00811720580_00051.xml']);
    $log = ArubaWebhookLog::query()->create([
        'endpoint' => 'updateInvoiceStatus', 'idempotency_key' => 'k1', 'state' => 'received',
        'payload' => json_encode(arubaStatusPayload($row->filename, 'Errore Elaborazione', ['errorDescription' => 'Processing failed'])),
    ]);

    app(ArubaWebhookService::class)->process($log);

    expect($row->refresh()->status)->toBe('processing_error');
});

test('the same callback delivered twice is stored once and a processed one is not run again', function (): void {
    Queue::fake();
    $payload = arubaStatusPayload('IT00811720580_00052.xml');

    $this->withHeader('Authorization', 'webhook-key-123')->postJson('/api/webhooks/aruba/updateInvoiceStatus', $payload)->assertStatus(202);
    $this->withHeader('Authorization', 'webhook-key-123')->postJson('/api/webhooks/aruba/updateInvoiceStatus', $payload)->assertStatus(202);
    expect(ArubaWebhookLog::query()->count())->toBe(1);

    ArubaWebhookLog::query()->update(['state' => 'processed']);
    $this->withHeader('Authorization', 'webhook-key-123')->postJson('/api/webhooks/aruba/updateInvoiceStatus', $payload)->assertStatus(200);
    Queue::assertPushed(ProcessArubaWebhookJob::class, 2);
});

test('updateUsage stores the space of the account', function (): void {
    $log = ArubaWebhookLog::query()->create([
        'endpoint' => 'updateUsage', 'idempotency_key' => 'k2', 'state' => 'received',
        'payload' => json_encode(['username' => 'rossi-demo', 'maxSpaceKB' => 2048, 'usedSpaceKB' => 1500]),
    ]);

    app(ArubaWebhookService::class)->process($log);

    expect($this->configuration->refresh())->used_space_kb->toBe(1500)->max_space_kb->toBe(2048);
});

test('a callback of another API key never touches this company', function (): void {
    Queue::fake();
    arubaAsOtherTenant($this);
    ArubaConfiguration::query()->create(['environment' => 'demo', 'username' => 'altra', 'password' => 'pw', 'webhook_secret' => 'other-key', 'webhook_secret_hash' => ArubaConfiguration::hashSecret('other-key')]);

    $this->withHeader('Authorization', 'other-key')->postJson('/api/webhooks/aruba/updateUsage', ['username' => 'altra', 'maxSpaceKB' => 5, 'usedSpaceKB' => 1])->assertStatus(202);

    expect(ArubaConfiguration::withoutGlobalScopes()->where('username', 'rossi-demo')->first()->used_space_kb)->not->toBe(1);
});

test('the buyer outcome is sent for a received FatturaPA and recorded as in processing', function (): void {
    $row = arubaTransmission(['direction' => 'in', 'filename' => 'IT01234567890_00060.xml', 'status' => 'received', 'sdi_id' => '8812', 'invoice_type' => 'FPA12', 'invoice_number' => '9', 'invoice_date' => '2027-01-10', 'aruba_created_at' => now()->subDays(3)]);
    Http::fake([ARUBA_DEMO_WS.'/services/invoice/in/sendEsitoCommittente' => Http::response(['errorCode' => '0000', 'esitoFileName' => 'IT01234567890_00060_EC_001.xml'], 200)]);

    $this->postJson(ARUBA_API.'/invoices-in/'.$row->id.'/esito', ['esito' => 'EC01'])->assertCreated()->assertJsonPath('data.status', ArubaEsitoCommittente::StatusProcessing)->assertJsonPath('data.esito', 'EC01');

    Http::assertSent(fn ($request): bool => $request['esito'] === 'EC01' && $request['sdiId'] === 8812 && $request['filename'] === 'IT01234567890_00060.xml' && ! empty($request['messageId']));
});

test('a refusal needs a reason and an outcome is sent only once', function (): void {
    $row = arubaTransmission(['direction' => 'in', 'filename' => 'IT01234567890_00061.xml', 'status' => 'received', 'sdi_id' => '8813', 'invoice_type' => 'FPA12']);
    Http::fake([ARUBA_DEMO_WS.'/services/invoice/in/sendEsitoCommittente' => Http::response(['errorCode' => '0000'], 200)]);

    $this->postJson(ARUBA_API.'/invoices-in/'.$row->id.'/esito', ['esito' => 'EC02'])->assertUnprocessable()->assertJsonValidationErrors('description');
    $this->postJson(ARUBA_API.'/invoices-in/'.$row->id.'/esito', ['esito' => 'EC02', 'description' => 'Wrong amount'])->assertCreated();
    $this->postJson(ARUBA_API.'/invoices-in/'.$row->id.'/esito', ['esito' => 'EC01'])->assertUnprocessable();

    expect(ArubaEsitoCommittente::query()->count())->toBe(1);
});

test('the buyer outcome is refused for a private invoice, a sent invoice and after fifteen days', function (): void {
    Http::fake();
    $private = arubaTransmission(['direction' => 'in', 'status' => 'received', 'sdi_id' => '1', 'invoice_type' => 'FPR12']);
    $sent = arubaTransmission(['direction' => 'out', 'status' => 'delivered', 'sdi_id' => '2', 'invoice_type' => 'FPA12']);
    $late = arubaTransmission(['direction' => 'in', 'status' => 'received', 'sdi_id' => '3', 'invoice_type' => 'FPA12', 'aruba_created_at' => now()->subDays(16)]);

    $this->postJson(ARUBA_API.'/invoices-in/'.$private->id.'/esito', ['esito' => 'EC01'])->assertUnprocessable();
    $this->postJson(ARUBA_API.'/invoices-in/'.$late->id.'/esito', ['esito' => 'EC01'])->assertUnprocessable();
    $this->postJson(ARUBA_API.'/invoices-in/'.$sent->id.'/esito', ['esito' => 'EC01'])->assertNotFound();

    Http::assertNothingSent();
    expect(ArubaEsitoCommittente::query()->count())->toBe(0);
});

test('an error code of Aruba on the outcome is returned and recorded as failed', function (): void {
    $row = arubaTransmission(['direction' => 'in', 'status' => 'received', 'sdi_id' => '4', 'invoice_type' => 'FPA12']);
    Http::fake([ARUBA_DEMO_WS.'/services/invoice/in/sendEsitoCommittente' => Http::response(['errorCode' => '0099', 'errorDescription' => 'Refused'], 200)]);

    $this->postJson(ARUBA_API.'/invoices-in/'.$row->id.'/esito', ['esito' => 'EC01'])->assertUnprocessable()->assertJsonPath('invalid_params.aruba_code', '0099');

    expect(ArubaEsitoCommittente::query()->first())->status->toBe(ArubaEsitoCommittente::StatusFailed)->error_code->toBe('0099');
});

test('the demo simulator is refused in production', function (): void {
    Http::fake();
    $this->configuration->forceFill(['environment' => 'production'])->save();

    $this->postJson(ARUBA_API.'/simulator/received-invoice', ['vatcode_receiver' => '00811720580'])->assertClientError();

    Http::assertNothingSent();
    expect(ArubaTransmission::query()->count())->toBe(0);
});
