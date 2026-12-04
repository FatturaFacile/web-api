<?php

declare(strict_types=1);

use App\Models\EiInboundLog;
use App\Models\PassiveInvoice;
use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;
use Modules\ArubaEInvoicing\Application\Services\ArubaSyncService;
use Modules\ArubaEInvoicing\Application\Services\ArubaTransmissionLedger;
use Modules\ArubaEInvoicing\Domain\Enums\ArubaInvoiceStatus;
use Modules\ArubaEInvoicing\Jobs\SyncArubaJob;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

require_once __DIR__.'/ArubaSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    arubaSetUp($this);
    Storage::fake('local');
    $this->configuration = arubaConfiguration($this, ['hourly_limit' => 10000, 'last_sync_out_at' => now()->subHours(3), 'last_sync_in_at' => now()->subHours(3)]);
});

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function arubaListItem(string $filename, string $statusDescription = 'Consegnata', array $overrides = []): array
{
    return array_merge([
        'id' => 'ar-'.$filename, 'filename' => $filename, 'idSdi' => '9988776', 'invoiceType' => 'FPR12', 'docType' => 'TD01',
        'sender' => ['description' => 'Rossi Srl', 'countryCode' => 'IT', 'vatCode' => '00811720580', 'fiscalCode' => '00811720580'],
        'receiver' => ['description' => 'Bianchi SpA', 'countryCode' => 'IT', 'vatCode' => '01234567897', 'fiscalCode' => '01234567897'],
        'creationDate' => '2027-01-20T07:30:00Z', 'lastUpdate' => '2027-01-20T07:45:00Z', 'pddAvailable' => false,
        'invoices' => [['invoiceDate' => '2027-01-19', 'number' => '12', 'totalDocument' => 122.0, 'documentType' => 'TD01', 'status' => '7', 'statusDescription' => $statusDescription]],
    ], $overrides);
}

function arubaPage(array $content, bool $last = true): array
{
    return ['content' => $content, 'first' => true, 'last' => $last, 'number' => 0, 'size' => 100, 'totalElements' => count($content), 'totalPages' => 1, 'numberOfElements' => count($content)];
}

test('the sent invoices are read in windows of at most two days and the ledger keeps one row per file', function (): void {
    Http::fake([
        ARUBA_DEMO_WS.'/api/v2/invoices-out/notifications*' => Http::response(['count' => 0, 'notifications' => []], 200),
        ARUBA_DEMO_WS.'/api/v2/invoices-out*' => Http::response(arubaPage([arubaListItem('IT00811720580_00001.xml')]), 200),
    ]);

    $result = app(ArubaSyncService::class)->syncOut($this->configuration);

    expect($result['synced'])->toBeGreaterThanOrEqual(1);
    Http::assertSent(function ($request): bool {
        if (! str_contains($request->url(), '/api/v2/invoices-out?')) {
            return true;
        }
        parse_str((string) parse_url($request->url(), PHP_URL_QUERY), $query);

        return isset($query['creationStartDate'], $query['creationEndDate'])
            && CarbonImmutable::parse($query['creationEndDate'])->diffInHours(CarbonImmutable::parse($query['creationStartDate'])) <= 48
            && $query['senderVatcode'] === '00811720580';
    });

    $row = ArubaTransmission::query()->where('filename', 'IT00811720580_00001.xml')->firstOrFail();
    expect($row)->direction->toBe('out')->status->toBe('delivered')->status_code->toBe(7)->sdi_id->toBe('9988776')
        ->invoice_number->toBe('12')->receiver_description->toBe('Bianchi SpA')->and($row->total_document)->toBe('122.00');
    expect(ArubaTransmission::query()->count())->toBe(1);
    expect($this->configuration->refresh()->last_sync_out_at->isAfter(now()->subMinute()))->toBeTrue();
});

test('every state of Aruba is mapped to its status and the status never goes backwards', function (): void {
    $states = ['Presa in carico' => 'processing', 'Errore elaborazione' => 'processing_error', 'Inviata' => 'sent', 'Scartata' => 'rejected', 'Non consegnata' => 'not_delivered',
        'Recapito impossibile' => 'undeliverable_address', 'Consegnata' => 'delivered', 'Accettata' => 'accepted', 'Rifiutata' => 'refused', 'Decorrenza termini' => 'deadline_expired'];
    $items = [];
    $i = 1;
    foreach ($states as $text => $expected) {
        $items[] = arubaListItem('IT00811720580_'.str_pad((string) $i++, 5, '0', STR_PAD_LEFT).'.xml', $text, ['invoices' => [['number' => (string) $i, 'status' => $text, 'statusDescription' => $text]]]);
    }
    Http::fake([
        ARUBA_DEMO_WS.'/api/v2/invoices-out/notifications*' => Http::response(['count' => 0, 'notifications' => []], 200),
        ARUBA_DEMO_WS.'/api/v2/invoices-out*' => Http::response(arubaPage($items), 200),
    ]);

    app(ArubaSyncService::class)->syncOut($this->configuration);

    foreach (array_values($states) as $index => $expected) {
        $name = 'IT00811720580_'.str_pad((string) ($index + 1), 5, '0', STR_PAD_LEFT).'.xml';
        expect(ArubaTransmission::query()->where('filename', $name)->value('status'))->toBe($expected);
    }

    // A late "Presa in carico" for an accepted invoice changes nothing.
    $accepted = ArubaTransmission::query()->where('status', 'accepted')->firstOrFail();
    app(ArubaTransmissionLedger::class)->applyStatus($accepted, ArubaInvoiceStatus::Processing);
    expect($accepted->refresh()->status)->toBe('accepted');
});

test('the asynchronous errors of the SDI are kept on the sent invoice', function (): void {
    Http::fake([
        ARUBA_DEMO_WS.'/api/v2/invoices-out/notifications*' => Http::response(['count' => 0, 'notifications' => []], 200),
        ARUBA_DEMO_WS.'/api/v2/invoices-out*' => Http::response(arubaPage([arubaListItem('IT00811720580_00007.xml', 'Scartata', ['sdiErrors' => [['code' => '00305', 'description' => 'IdPaese non valido']]])]), 200),
    ]);

    app(ArubaSyncService::class)->syncOut($this->configuration);

    $this->getJson(ARUBA_API.'/invoices-out?status=rejected')->assertOk()->assertJsonPath('data.0.async_errors.0.code', '00305')->assertJsonPath('data.0.is_final', true);
});

test('a received invoice is stored with its file and imported into the supplier invoices once', function (): void {
    $xml = arubaFatturaXml('F-77');
    $item = arubaListItem('IT01234567890_00001.xml', 'Ricevuta', [
        'id' => 'in-1', 'invoiceType' => 'FPR12', 'file' => base64_encode($xml),
        'sender' => ['description' => 'Fornitore Srl', 'countryCode' => 'IT', 'vatCode' => '01234567890', 'fiscalCode' => '01234567890'],
        'receiver' => ['description' => 'Rossi Srl', 'countryCode' => 'IT', 'vatCode' => '00811720580'],
        'invoices' => [['invoiceDate' => '2027-01-15', 'number' => 'F-77', 'totalDocument' => 122.0, 'documentType' => 'TD01']],
    ]);
    Http::fake([ARUBA_DEMO_WS.'/api/v2/invoices-in*' => Http::response(arubaPage([$item]), 200)]);

    $first = app(ArubaSyncService::class)->syncIn($this->configuration, $this->tenant);
    $second = app(ArubaSyncService::class)->syncIn($this->configuration, $this->tenant);

    expect($first)->toMatchArray(['imported' => 1, 'failed' => 0])->and($second['imported'])->toBe(0);
    expect(PassiveInvoice::query()->count())->toBe(1);

    $row = ArubaTransmission::query()->where('direction', 'in')->firstOrFail();
    expect($row)->status->toBe('received')->imported_at->not->toBeNull()->passive_invoice_id->not->toBeNull()->xml_path->not->toBeNull();
    Storage::disk('local')->assertExists($row->xml_path);
    expect(EiInboundLog::query()->where('provider', 'aruba')->count())->toBe(1);
});

test('a received file that cannot be imported is kept and reported, and the import can be repeated from the API', function (): void {
    $item = arubaListItem('IT01234567890_00002.xml', 'Ricevuta', ['id' => 'in-2', 'file' => base64_encode('<broken>')]);
    Http::fake([ARUBA_DEMO_WS.'/api/v2/invoices-in*' => Http::response(arubaPage([$item]), 200)]);

    $result = app(ArubaSyncService::class)->syncIn($this->configuration, $this->tenant);

    expect($result['failed'])->toBe(1);
    $row = ArubaTransmission::query()->where('direction', 'in')->firstOrFail();
    expect($row->imported_at)->toBeNull();

    $this->getJson(ARUBA_API.'/invoices-in/'.$row->id)->assertOk()->assertJsonPath('data.imported_at', null)->assertJsonPath('data.import_error', fn ($error) => is_string($error) && $error !== '');
    $this->getJson(ARUBA_API.'/invoices-in?imported=0')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(ARUBA_API.'/invoices-in?imported=1')->assertOk()->assertJsonCount(0, 'data');
});

test('the list filters by status, text and period and reports the counters', function (): void {
    arubaTransmission(['filename' => 'IT00811720580_00010.xml', 'status' => 'delivered', 'invoice_number' => 'A-1', 'receiver_description' => 'Bianchi SpA', 'invoice_date' => '2027-01-10']);
    arubaTransmission(['filename' => 'IT00811720580_00011.xml', 'status' => 'rejected', 'invoice_number' => 'A-2', 'receiver_description' => 'Verdi Srl', 'invoice_date' => '2027-01-18']);
    arubaTransmission(['direction' => 'in', 'filename' => 'IT01234567890_00012.xml', 'status' => 'received']);

    $this->getJson(ARUBA_API.'/invoices-out?status=rejected')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.invoice_number', 'A-2');
    $this->getJson(ARUBA_API.'/invoices-out?search=bianchi')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.invoice_number', 'A-1');
    $this->getJson(ARUBA_API.'/invoices-out?from=2027-01-15')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.invoice_number', 'A-2');
    $this->getJson(ARUBA_API.'/invoices-out?status=nonsense')->assertUnprocessable();
    $this->getJson(ARUBA_API.'/summary')->assertOk()->assertJsonPath('data.out_total', 2)->assertJsonPath('data.out_failed', 1)->assertJsonPath('data.in_total', 1)->assertJsonPath('data.in_to_import', 1);
});

test('the remote search passes the Aruba filters with their API names and limits the window to two days', function (): void {
    Http::fake([ARUBA_DEMO_WS.'/api/v2/invoices-out*' => Http::response(arubaPage([arubaListItem('IT00811720580_00020.xml')]), 200)]);

    $this->getJson(ARUBA_API.'/invoices-out/remote?creation_start_date=2027-01-19T00:00:00Z&creation_end_date=2027-01-20T00:00:00Z&receiver_vatcode=01234567897&document_type=TD01&size=50')
        ->assertOk()
        ->assertJsonPath('data.content.0.filename', 'IT00811720580_00020.xml');

    Http::assertSent(function ($request): bool {
        parse_str((string) parse_url($request->url(), PHP_URL_QUERY), $query);

        return ($query['receiverVatcode'] ?? null) === '01234567897' && ($query['documentType'] ?? null) === 'TD01' && ($query['size'] ?? null) === '50';
    });

    $this->getJson(ARUBA_API.'/invoices-out/remote?creation_start_date=2027-01-10T00:00:00Z&creation_end_date=2027-01-20T00:00:00Z')->assertUnprocessable()->assertJsonValidationErrors('creation_end_date');
});

test('the sync endpoint queues the reconciliation of both directions', function (): void {
    Queue::fake();

    $this->postJson(ARUBA_API.'/sync')->assertStatus(202);

    Queue::assertPushed(SyncArubaJob::class, fn (SyncArubaJob $job): bool => $job->scope === 'all');
});

test('the sync command queues one job per enabled configuration', function (): void {
    Queue::fake();

    $this->artisan('aruba:sync')->assertSuccessful();

    Queue::assertPushed(SyncArubaJob::class, 1);
});
