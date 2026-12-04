<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Facades\Queue;
use Illuminate\Support\Facades\Storage;
use Modules\ArubaEInvoicing\Application\Services\ArubaFileStore;
use Modules\ArubaEInvoicing\Jobs\UploadArubaInvoiceJob;
use Modules\ArubaEInvoicing\Models\ArubaTransmission;

require_once __DIR__.'/ArubaSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    arubaSetUp($this);
    arubaConfiguration($this, ['hourly_limit' => 1000]);
    Storage::fake('local');
});

/** A FatturaPA of the company to a customer, with a name that follows the SDI format. */
function arubaOutgoingFile(string $name = 'IT00811720580_00001.xml'): UploadedFile
{
    $xml = str_replace(
        ['<IdCodice>01234567890</IdCodice></IdTrasmittente>', '<IdCodice>01234567890</IdCodice></IdFiscaleIVA><Anagrafica><Denominazione>Fornitore Srl'],
        ['<IdCodice>00811720580</IdCodice></IdTrasmittente>', '<IdCodice>00811720580</IdCodice></IdFiscaleIVA><Anagrafica><Denominazione>Rossi Srl'],
        arubaFatturaXml('1'),
    );

    return UploadedFile::fake()->createWithContent($name, $xml);
}

test('the preflight reports a file that Aruba would refuse and sends nothing', function (): void {
    Http::fake();

    $this->post(ARUBA_API.'/uploads/unsigned/preflight', ['file' => UploadedFile::fake()->createWithContent('bad-name.xml', '<not-closed>')], ['Accept' => 'application/json'])
        ->assertOk()
        ->assertJsonPath('data.valid', false)
        ->assertJsonFragment(['code' => 'invalid_file_name'])
        ->assertJsonFragment(['code' => 'not_well_formed']);

    Http::assertNothingSent();
});

test('an XML to be signed by Aruba is uploaded and recorded as a transmission in processing', function (): void {
    Http::fake([ARUBA_DEMO_WS.'/services/invoice/upload' => Http::response(['errorCode' => '0000', 'errorDescription' => 'OK', 'uploadFileName' => 'IT00811720580_00001.xml'], 200)]);

    $this->post(ARUBA_API.'/uploads/unsigned', ['file' => arubaOutgoingFile()], ['Accept' => 'application/json'])
        ->assertCreated()
        ->assertJsonPath('data.dry_run', false)
        ->assertJsonPath('data.upload_file_name', 'IT00811720580_00001.xml')
        ->assertJsonPath('data.transmission.status', 'processing')
        ->assertJsonPath('data.transmission.direction', 'out')
        ->assertJsonPath('data.transmission.signed', false);

    Http::assertSent(function ($request): bool {
        return $request->url() === ARUBA_DEMO_WS.'/services/invoice/upload'
            && $request->hasHeader('Authorization', 'Bearer token-1')
            && base64_decode((string) $request['dataFile'], true) !== false
            && $request['dryRun'] === false
            && $request['senderPIVA'] === '00811720580';
    });

    $transmission = ArubaTransmission::query()->firstOrFail();
    expect($transmission->xml_path)->not->toBeNull();
    Storage::disk('local')->assertExists($transmission->xml_path);
});

test('a signed file goes to the signed endpoint', function (): void {
    Http::fake([ARUBA_DEMO_WS.'/services/invoice/uploadSigned' => Http::response(['errorCode' => '0000', 'uploadFileName' => 'IT00811720580_00001.xml'], 200)]);

    $this->post(ARUBA_API.'/uploads/signed', ['file' => arubaOutgoingFile()], ['Accept' => 'application/json'])
        ->assertCreated()
        ->assertJsonPath('data.transmission.signed', true);

    Http::assertSent(fn ($request): bool => $request->url() === ARUBA_DEMO_WS.'/services/invoice/uploadSigned');
});

test('a dry run asks Aruba to check the file and records nothing', function (): void {
    Http::fake([ARUBA_DEMO_WS.'/services/invoice/upload' => Http::response(['errorCode' => '0000', 'uploadFileName' => 'IT00811720580_00001.xml'], 200)]);

    $this->post(ARUBA_API.'/uploads/unsigned', ['file' => arubaOutgoingFile(), 'dry_run' => '1'], ['Accept' => 'application/json'])
        ->assertOk()
        ->assertJsonPath('data.dry_run', true)
        ->assertJsonPath('data.transmission', null);

    Http::assertSent(fn ($request): bool => $request['dryRun'] === true);
    expect(ArubaTransmission::query()->count())->toBe(0);
});

test('an error code of the synchronous checks of Aruba is returned with the code and nothing stays pending', function (): void {
    Http::fake([ARUBA_DEMO_WS.'/services/invoice/upload' => Http::response(['errorCode' => '0033', 'errorDescription' => 'File already uploaded', 'uploadFileName' => null], 200)]);

    $this->post(ARUBA_API.'/uploads/unsigned', ['file' => arubaOutgoingFile()], ['Accept' => 'application/json'])
        ->assertUnprocessable()
        ->assertJsonPath('type', 'aruba:validation')
        ->assertJsonPath('detail', 'File already uploaded')
        ->assertJsonPath('invalid_params.aruba_code', '0033');

    expect(ArubaTransmission::query()->count())->toBe(0);
});

test('an upload with the automatic signature switched off is refused: a signed file is needed', function (): void {
    Http::fake();
    $this->putJson(ARUBA_SETTINGS, ['environment' => 'demo', 'auto_sign' => false])->assertOk();

    $this->post(ARUBA_API.'/uploads/unsigned', ['file' => arubaOutgoingFile()], ['Accept' => 'application/json'])->assertUnprocessable();
    Http::assertNothingSent();
});

test('a broken file is refused with the list of problems and nothing is sent', function (): void {
    Http::fake();

    $this->post(ARUBA_API.'/uploads/unsigned', ['file' => UploadedFile::fake()->createWithContent('IT00811720580_00002.xml', '<root/>')], ['Accept' => 'application/json'])
        ->assertUnprocessable()
        ->assertJsonValidationErrors('file');

    Http::assertNothingSent();
});

test('a file over 5 MB is refused by the validation of the request', function (): void {
    Http::fake();

    $this->post(ARUBA_API.'/uploads/unsigned', ['file' => UploadedFile::fake()->create('IT00811720580_00003.xml', 5121)], ['Accept' => 'application/json'])
        ->assertUnprocessable()
        ->assertJsonValidationErrors('file');
    Http::assertNothingSent();
});

test('a queued upload checks the file now and uploads it in a job', function (): void {
    Queue::fake();
    Http::fake();

    $this->post(ARUBA_API.'/uploads/unsigned', ['file' => arubaOutgoingFile(), 'queue' => '1'], ['Accept' => 'application/json'])->assertStatus(202);

    Queue::assertPushed(UploadArubaInvoiceJob::class, fn (UploadArubaInvoiceJob $job): bool => $job->filename === 'IT00811720580_00001.xml' && $job->signed === false);
    Http::assertNothingSent();
});

test('the upload job sends the stored file and the ledger keeps one row per file', function (): void {
    Http::fake([ARUBA_DEMO_WS.'/services/invoice/upload' => Http::response(['errorCode' => '0000', 'uploadFileName' => 'IT00811720580_00001.xml'], 200)]);
    $file = arubaOutgoingFile();
    $path = app(ArubaFileStore::class)->put($this->tenant->id, 'uploads', 'IT00811720580_00001.xml', (string) $file->getContent());

    (new UploadArubaInvoiceJob($this->tenant->id, $path, 'IT00811720580_00001.xml', false))->handle(app(TenantContext::class));
    (new UploadArubaInvoiceJob($this->tenant->id, $path, 'IT00811720580_00001.xml', false))->handle(app(TenantContext::class));

    expect(ArubaTransmission::query()->where('filename', 'IT00811720580_00001.xml')->count())->toBe(1);
});

test('the invoices of another company are not listed', function (): void {
    arubaTransmission(['filename' => 'IT00811720580_00009.xml']);
    $owner = $this->actor;

    arubaAsOtherTenant($this);
    $this->getJson(ARUBA_API.'/invoices-out')->assertOk()->assertJsonCount(0, 'data');

    arubaBackToTenant($this, $owner);
    $this->getJson(ARUBA_API.'/invoices-out')->assertOk()->assertJsonCount(1, 'data');
});
