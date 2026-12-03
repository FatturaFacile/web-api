<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Wms\Scanning\Models\WmsScannerDevice;

require_once __DIR__.'/scanning_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    scanningSetUp();
});

/**
 * @param  array<string, mixed>  $extra
 * @return array<string, mixed>
 */
function scanningRegister(string $uid, string $driver, array $extra = []): array
{
    return test()->postJson('/api/v1/wms/devices/register', ['device_uid' => $uid, 'name' => 'Terminal '.$uid, 'vendor_driver' => $driver, ...$extra])->assertOk()->json('data');
}

test('a device registers once and keeps its record when it registers again', function (): void {
    $first = scanningRegister('ZEBRA-01', 'zebra_datawedge', ['model' => 'TC52', 'os_version' => 'Android 11', 'warehouse_id' => $this->warehouse->id]);
    $again = scanningRegister('ZEBRA-01', 'zebra_datawedge', ['app_version' => '2.4.0']);

    expect($again['id'])->toBe($first['id'])
        ->and($again['app_version'])->toBe('2.4.0')
        ->and($again['model'])->toBe('TC52')
        ->and($again['warehouse_id'])->toBe($this->warehouse->id)
        ->and($again['status'])->toBe('active')
        ->and($again['is_online'])->toBeTrue();
    $this->assertDatabaseCount('wms_scanner_devices', 1);
});

test('a device needs a unique id and a known driver', function (): void {
    $this->postJson('/api/v1/wms/devices/register', ['name' => 'X'])->assertStatus(422)->assertJsonValidationErrors(['device_uid', 'vendor_driver']);
    $this->postJson('/api/v1/wms/devices/register', ['device_uid' => 'bad uid!', 'vendor_driver' => 'zebra_datawedge'])->assertStatus(422)->assertJsonValidationErrors(['device_uid']);
    $this->postJson('/api/v1/wms/devices/register', ['device_uid' => 'A1', 'vendor_driver' => 'abacus'])->assertStatus(422)->assertJsonValidationErrors(['vendor_driver']);
});

test('a heartbeat stores the battery, the connectivity and the telemetry', function (): void {
    $device = scanningRegister('HONEY-01', 'honeywell_mobility');

    $this->postJson("/api/v1/wms/devices/{$device['id']}/heartbeat", ['battery_level' => 41, 'is_charging' => true, 'connectivity' => 'wifi', 'telemetry' => ['signal_dbm' => -61, 'queued_events' => 3]])
        ->assertOk()
        ->assertJsonPath('data.battery_level', 41)
        ->assertJsonPath('data.is_charging', true)
        ->assertJsonPath('data.connectivity', 'wifi')
        ->assertJsonPath('data.telemetry.queued_events', 3)
        ->assertJsonPath('data.is_online', true);
    $this->postJson("/api/v1/wms/devices/{$device['id']}/heartbeat", ['battery_level' => 140])->assertStatus(422)->assertJsonValidationErrors(['battery_level']);
});

test('a device that has not reported for a while is shown offline', function (): void {
    $device = scanningRegister('OLD-01', 'datalogic_sdk');
    WmsScannerDevice::query()->whereKey($device['id'])->update(['last_heartbeat_at' => now()->subHour()]);

    $this->getJson("/api/v1/wms/devices/{$device['id']}")->assertOk()->assertJsonPath('data.is_online', false);
    $this->getJson('/api/v1/wms/scanning/overview')->assertOk()->assertJsonPath('data.devices_total', 1)->assertJsonPath('data.devices_online', 0);
});

test('devices are listed with filters, updated, assigned and retired', function (): void {
    $zebra = scanningRegister('ZEBRA-01', 'zebra_datawedge', ['warehouse_id' => $this->warehouse->id]);
    scanningRegister('CAM-01', 'mobile_camera');

    $this->getJson('/api/v1/wms/devices')->assertOk()->assertJsonCount(2, 'data');
    $this->getJson('/api/v1/wms/devices?vendor_driver=mobile_camera')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.device_uid', 'CAM-01');
    $this->getJson('/api/v1/wms/devices?search=zebra')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/wms/devices?warehouse_id='.$this->warehouse->id)->assertOk()->assertJsonCount(1, 'data');

    $this->putJson("/api/v1/wms/devices/{$zebra['id']}", ['name' => 'Dock 1', 'assigned_user_id' => $this->user->id, 'status' => 'inactive'])
        ->assertOk()
        ->assertJsonPath('data.name', 'Dock 1')
        ->assertJsonPath('data.assigned_user_id', $this->user->id)
        ->assertJsonPath('data.status', 'inactive');
    $this->putJson("/api/v1/wms/devices/{$zebra['id']}", ['status' => 'exploded'])->assertStatus(422)->assertJsonValidationErrors(['status']);
    $this->deleteJson("/api/v1/wms/devices/{$zebra['id']}")->assertNoContent();
    $this->getJson("/api/v1/wms/devices/{$zebra['id']}")->assertNotFound();
});

test('devices of another company are not visible', function (): void {
    $other = wmsInOtherTenant(fn () => WmsScannerDevice::query()->create(['device_uid' => 'FOREIGN', 'name' => 'Foreign', 'vendor_driver' => 'zebra_datawedge']));

    $this->getJson("/api/v1/wms/devices/{$other->id}")->assertNotFound();
    $this->getJson('/api/v1/wms/devices')->assertOk()->assertJsonCount(0, 'data');
});

test('a Zebra device gets a DataWedge profile that broadcasts the scan to the app', function (): void {
    $profile = $this->postJson('/api/v1/wms/scanner-profiles', [
        'code' => 'ZEBRA-DOCK', 'name' => 'Zebra dock', 'vendor_driver' => 'zebra_datawedge', 'is_default' => true,
        'symbologies' => ['ean13', 'gs1_128', 'datamatrix'],
        'config' => ['action' => 'ch.example.SCAN', 'intent_delivery' => 2],
    ])->assertCreated()->json('data');
    $device = scanningRegister('ZEBRA-01', 'zebra_datawedge');

    expect($device['profile_id'])->toBe($profile['id']);

    $response = $this->getJson("/api/v1/wms/devices/{$device['id']}/provisioning")->assertOk()->assertJsonPath('data.format', 'datawedge_set_config')->assertJsonPath('data.driver', 'zebra_datawedge');
    $config = $response->json('data.payload.extras')['com.symbol.datawedge.api.SET_CONFIG'];
    $plugins = array_column($config['PLUGIN_CONFIG'], null, 'PLUGIN_NAME');

    expect($config['PROFILE_NAME'])->toBe('FFWMS_ZEBRA_DOCK')
        ->and($config['APP_LIST'][0]['PACKAGE_NAME'])->toBe(config('wms_scanning.application_package'))
        ->and($plugins['INTENT']['PARAM_LIST']['intent_action'])->toBe('ch.example.SCAN')
        ->and($plugins['INTENT']['PARAM_LIST']['intent_output_enabled'])->toBe('true')
        ->and($plugins['KEYSTROKE']['PARAM_LIST']['keystroke_output_enabled'])->toBe('false')
        ->and($plugins['BARCODE']['PARAM_LIST']['decoder_ean13'])->toBe('true')
        ->and($plugins['BARCODE']['PARAM_LIST']['decoder_code128'])->toBe('true')
        ->and($plugins['BARCODE']['PARAM_LIST']['decoder_datamatrix'])->toBe('true')
        ->and($plugins['BARCODE']['PARAM_LIST']['decoder_qrcode'])->toBe('false')
        ->and($response->json('data.checksum'))->toHaveLength(64);
});

test('every driver has a provisioning payload and it can be downloaded as JSON', function (): void {
    $expectations = [
        'honeywell_mobility' => ['honeywell_claim_scanner', 'extras'],
        'datalogic_sdk' => ['datalogic_decodewedge', 'decodewedge'],
        'uhf_rfid_reader' => ['uhf_rfid_settings', 'reader'],
        'mobile_camera' => ['camera_settings', 'camera'],
        'keyboard_wedge' => ['keyboard_wedge', 'wedge'],
    ];

    foreach ($expectations as $driver => [$format, $key]) {
        $device = scanningRegister('DEV-'.$driver, $driver);

        $this->getJson("/api/v1/wms/devices/{$device['id']}/provisioning")->assertOk()->assertJsonPath('data.format', $format)->assertJsonStructure(['data' => ['payload' => [$key]]]);
    }

    $rfid = scanningRegister('DEV-RFID-2', 'uhf_rfid_reader');
    $download = $this->get("/api/v1/wms/devices/{$rfid['id']}/provisioning?download=1")->assertOk();
    expect($download->headers->get('Content-Disposition'))->toContain('attachment; filename=')
        ->and(json_decode($download->getContent(), true)['reader']['antenna_power_dbm'])->toBe(27);
});

test('a scanner profile keeps one default per driver and cannot be deleted while devices use it', function (): void {
    $body = ['name' => 'Profile', 'vendor_driver' => 'uhf_rfid_reader', 'config' => ['antenna_power_dbm' => 30, 'session' => 'S2', 'rssi_threshold_dbm' => -65, 'dedup_window_ms' => 2000]];
    $first = $this->postJson('/api/v1/wms/scanner-profiles', $body + ['code' => 'RFID-A', 'is_default' => true])->assertCreated()->json('data');
    $second = $this->postJson('/api/v1/wms/scanner-profiles', $body + ['code' => 'RFID-B', 'is_default' => true])->assertCreated()->json('data');

    $this->getJson("/api/v1/wms/scanner-profiles/{$first['id']}")->assertOk()->assertJsonPath('data.is_default', false);
    $this->getJson('/api/v1/wms/scanner-profiles?vendor_driver=uhf_rfid_reader')->assertOk()->assertJsonCount(2, 'data');
    $this->putJson("/api/v1/wms/scanner-profiles/{$second['id']}", ['name' => 'Renamed'])->assertOk()->assertJsonPath('data.name', 'Renamed')->assertJsonPath('data.code', 'RFID-B');

    $device = scanningRegister('RFID-01', 'uhf_rfid_reader');
    expect($device['profile_id'])->toBe($second['id']);
    $this->deleteJson("/api/v1/wms/scanner-profiles/{$second['id']}")->assertStatus(422);
    $this->deleteJson("/api/v1/wms/scanner-profiles/{$first['id']}")->assertNoContent();

    $provisioning = $this->getJson("/api/v1/wms/devices/{$device['id']}/provisioning")->assertOk()->json('data.payload.reader');
    expect($provisioning['antenna_power_dbm'])->toBe(30)->and($provisioning['session'])->toBe('S2')->and($provisioning['dedup_window_ms'])->toBe(2000);
});

test('a scanner profile is validated', function (): void {
    $this->postJson('/api/v1/wms/scanner-profiles', ['code' => 'bad code', 'name' => 'X', 'vendor_driver' => 'zebra_datawedge'])->assertStatus(422)->assertJsonValidationErrors(['code']);
    $this->postJson('/api/v1/wms/scanner-profiles', ['code' => 'OK', 'name' => 'X', 'vendor_driver' => 'zebra_datawedge', 'symbologies' => ['morse']])->assertStatus(422)->assertJsonValidationErrors(['symbologies.0']);
    $this->postJson('/api/v1/wms/scanner-profiles', ['code' => 'OK', 'name' => 'X', 'vendor_driver' => 'uhf_rfid_reader', 'config' => ['antenna_power_dbm' => 99]])->assertStatus(422)->assertJsonValidationErrors(['config.antenna_power_dbm']);
    $this->postJson('/api/v1/wms/scanner-profiles', ['code' => 'OK', 'name' => 'X', 'vendor_driver' => 'zebra_datawedge'])->assertCreated();
    $this->postJson('/api/v1/wms/scanner-profiles', ['code' => 'OK', 'name' => 'Y', 'vendor_driver' => 'zebra_datawedge'])->assertStatus(422)->assertJsonValidationErrors(['code']);
});
