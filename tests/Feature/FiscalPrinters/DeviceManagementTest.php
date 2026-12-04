<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\Client\ConnectionException;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Http;
use Illuminate\Support\Str;
use Modules\FiscalPrinters\Models\FiscalPrinterDevice;

require_once __DIR__.'/FiscalPrintersSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fpSetUp($this);
});

test('an Italian RT is created with its matricola, the default VAT departments and encrypted credentials', function (): void {
    $response = $this->postJson(FP_API.'/devices', fpItalianPayload(['driver_config' => ['ade_client_id' => 'client-123', 'ade_client_secret' => 'secret-456', 'webhook_secret' => 'a-long-webhook-secret']]))
        ->assertCreated()
        ->assertJsonPath('data.country_code', 'IT')
        ->assertJsonPath('data.driver_protocol', 'EpsonFiscalXml')
        ->assertJsonPath('data.matricola_rt', '99IEC000123')
        ->assertJsonPath('data.status', 'Offline')
        ->assertJsonPath('data.has_driver_config', true)
        ->assertJsonPath('data.vat_department_mapping.22', 1)
        ->assertJsonPath('data.vat_department_mapping.N6', 10)
        ->assertJsonMissingPath('data.driver_config')
        ->assertJsonMissingPath('data.driver_config_encrypted');

    $id = $response->json('data.id');
    $stored = DB::table('fiscal_printer_devices')->where('id', $id)->value('driver_config_encrypted');

    expect((string) $stored)->not->toContain('client-123')->not->toContain('secret-456')
        ->and(FiscalPrinterDevice::query()->findOrFail($id)->driverSetting('ade_client_id'))->toBe('client-123');
    expect($response->getContent())->not->toContain('secret-456');
});

test('a Swiss device needs a valid UID-MWST and keeps no matricola', function (): void {
    $this->postJson(FP_API.'/devices', fpSwissPayload(['matricola_rt' => '99IEC000123', 'uid_mwst' => 'che-109.322.551']))
        ->assertCreated()
        ->assertJsonPath('data.uid_mwst', 'CHE-109.322.551 MWST')
        ->assertJsonPath('data.matricola_rt', null)
        ->assertJsonPath('data.vat_department_mapping', null)
        ->assertJsonPath('data.payment_terminal_config.provider', 'WorldlineEp2');

    $this->postJson(FP_API.'/devices', fpSwissPayload(['uid_mwst' => 'CHE-109.322.552 MWST']))->assertUnprocessable()->assertJsonValidationErrors(['uid_mwst']);
    $this->postJson(FP_API.'/devices', fpSwissPayload(['uid_mwst' => '']))->assertUnprocessable()->assertJsonValidationErrors(['uid_mwst']);
});

test('the device rules of the country are enforced', function (): void {
    $this->postJson(FP_API.'/devices', fpItalianPayload(['matricola_rt' => null]))->assertUnprocessable()->assertJsonValidationErrors(['matricola_rt']);
    $this->postJson(FP_API.'/devices', fpItalianPayload(['driver_protocol' => 'SwissEscPos']))->assertUnprocessable()->assertJsonValidationErrors(['driver_protocol']);
    $this->postJson(FP_API.'/devices', fpSwissPayload(['driver_protocol' => 'RchProtocol']))->assertUnprocessable()->assertJsonValidationErrors(['driver_protocol']);
    $this->postJson(FP_API.'/devices', fpItalianPayload(['country_code' => 'DE']))->assertUnprocessable()->assertJsonValidationErrors(['country_code']);
    $this->postJson(FP_API.'/devices', fpItalianPayload(['driver_protocol' => 'Unknown']))->assertUnprocessable()->assertJsonValidationErrors(['driver_protocol']);
    $this->postJson(FP_API.'/devices', fpItalianPayload(['payment_terminal_config' => ['provider' => 'Nope']]))->assertUnprocessable()->assertJsonValidationErrors(['payment_terminal_config.provider']);
    $this->postJson(FP_API.'/devices', fpItalianPayload(['store_warehouse_id' => (string) Str::uuid()]))->assertUnprocessable()->assertJsonValidationErrors(['store_warehouse_id']);

    // The AdE cloud channel has no hardware, so no matricola is needed.
    $this->postJson(FP_API.'/devices', fpItalianPayload(['driver_protocol' => 'AdeCloudDocumentoCommerciale', 'matricola_rt' => null, 'name' => 'AdE cloud']))->assertCreated()->assertJsonPath('data.matricola_rt', null);
});

test('an update keeps the credentials that are not sent, replaces the ones sent and removes the empty ones', function (): void {
    $id = fpDevice($this, ['driver_config' => ['ade_client_id' => 'client-123', 'ade_client_secret' => 'secret-456']]);

    $this->putJson(FP_API.'/devices/'.$id, ['name' => 'RT Cassa 2', 'vat_department_mapping' => ['22' => 3]])
        ->assertOk()->assertJsonPath('data.name', 'RT Cassa 2')->assertJsonPath('data.vat_department_mapping.22', 3)->assertJsonPath('data.vat_department_mapping.10', 2)->assertJsonPath('data.has_driver_config', true);

    expect(FiscalPrinterDevice::query()->findOrFail($id)->driverSetting('ade_client_secret'))->toBe('secret-456');

    $this->putJson(FP_API.'/devices/'.$id, ['driver_config' => ['ade_client_secret' => 'rotated-789', 'ade_client_id' => '']])->assertOk();

    $device = FiscalPrinterDevice::query()->findOrFail($id);
    expect($device->driverSetting('ade_client_secret'))->toBe('rotated-789')->and($device->driverSetting('ade_client_id'))->toBeNull();

    $this->putJson(FP_API.'/devices/'.$id, ['driver_protocol' => 'SwissEscPos'])->assertUnprocessable()->assertJsonValidationErrors(['driver_protocol']);
});

test('the devices are listed with filters and each company sees only its own', function (): void {
    $italian = fpDevice($this);
    fpSwissDevice($this);
    $foreign = fpForeignDevice($this);

    $this->getJson(FP_API.'/devices')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('meta.total', 2);
    $this->getJson(FP_API.'/devices?country_code=CH')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.country_code', 'CH');
    $this->getJson(FP_API.'/devices?q=99iec000')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', $italian);
    $this->getJson(FP_API.'/devices?q=192.168.1.6')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.country_code', 'CH');
    $this->getJson(FP_API.'/devices?status=Online')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(FP_API.'/devices?country_code=XX')->assertUnprocessable();

    $this->getJson(FP_API.'/devices/'.$foreign->id)->assertNotFound();
    $this->putJson(FP_API.'/devices/'.$foreign->id, ['name' => 'Mine now'])->assertNotFound();
    $this->deleteJson(FP_API.'/devices/'.$foreign->id)->assertNotFound();
    $this->postJson(FP_API.'/devices/'.$foreign->id.'/test-connection')->assertNotFound();
});

test('the connection test and the status check refresh the stored state', function (): void {
    $id = fpDevice($this);

    $this->postJson(FP_API.'/devices/'.$id.'/test-connection')->assertOk()->assertJsonPath('data.reachable', true)->assertJsonPath('data.transport', 'simulated');
    $this->getJson(FP_API.'/devices/'.$id)->assertOk()->assertJsonPath('data.status', 'Online');

    $this->getJson(FP_API.'/devices/'.$id.'/status')->assertOk()
        ->assertJsonPath('data.status', 'Online')->assertJsonPath('data.z_closure_required', false)->assertJsonPath('data.paper_ok', true)
        ->assertJsonPath('data.transport', 'simulated')->assertJsonPath('data.pending_z_closure_dates', [])->assertJsonPath('data.firmware_version', 'SIM-1.0');
});

test('a receipt of a past day that is still open makes the device ask for the Z closure', function (): void {
    $id = fpDevice($this);
    fpEmit($this, $id);

    $this->travelTo('2027-01-19 10:00:00');

    $this->getJson(FP_API.'/devices/'.$id.'/status')->assertOk()
        ->assertJsonPath('data.status', 'ZClosureRequired')->assertJsonPath('data.z_closure_required', true)->assertJsonPath('data.pending_z_closure_dates', ['2027-01-18']);

    // A device that asks for the Z closure prints nothing until it is done.
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertUnprocessable()->assertJsonValidationErrors(['fiscal_device_id']);
});

test('a device behind the network that does not answer is reported offline', function (): void {
    config(['fiscal_printers.transport' => 'network']);
    Http::fake(static fn () => throw new ConnectionException('refused'));
    $id = fpDevice($this);

    $this->getJson(FP_API.'/devices/'.$id.'/status')->assertOk()->assertJsonPath('data.status', 'Offline')->assertJsonPath('data.transport', 'network');
    $this->getJson(FP_API.'/devices/'.$id)->assertJsonPath('data.status', 'Offline');
});

test('a device with receipts of the open day cannot be deleted before the Z closure', function (): void {
    $id = fpDevice($this);
    fpEmit($this, $id);

    $this->deleteJson(FP_API.'/devices/'.$id)->assertUnprocessable()->assertJsonValidationErrors(['device']);
    $this->postJson(FP_API.'/devices/'.$id.'/z-closure')->assertCreated();
    $this->deleteJson(FP_API.'/devices/'.$id)->assertOk();
    $this->getJson(FP_API.'/devices/'.$id)->assertNotFound();
});

test('the options give the forms the drivers, the departments and the rounding step', function (): void {
    $this->getJson(FP_API.'/options')->assertOk()
        ->assertJsonPath('data.countries', ['IT', 'CH'])
        ->assertJsonPath('data.cash_rounding_step', '0.05')
        ->assertJsonPath('data.swiss_vat_rates', ['8.1', '2.6', '3.8', '0.0'])
        ->assertJsonPath('data.vat_departments_default.N4', 8)
        ->assertJsonCount(5, 'data.drivers')
        ->assertJsonFragment(['value' => 'SwissEscPos', 'countries' => ['CH'], 'label_key' => 'FISCAL_PRINTERS.V.SwissEscPos', 'payload_format' => 'escpos-base64']);
});

test('only members with the module access reach the fiscal printers', function (): void {
    $id = fpDevice($this);

    treasuryActor($this, 'accountant_readonly');
    $this->getJson(FP_API.'/devices')->assertOk();
    $this->postJson(FP_API.'/devices', fpItalianPayload())->assertForbidden();
    $this->deleteJson(FP_API.'/devices/'.$id)->assertForbidden();

    treasuryActor($this, 'sales');
    $this->postJson(FP_API.'/receipts', fpReceiptPayload($id))->assertCreated();

    treasuryActor($this, 'technician');
    $this->getJson(FP_API.'/devices')->assertForbidden();
});
