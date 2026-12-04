<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\IndustrialIot\Models\IoTGateway;

require_once __DIR__.'/IotSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    iotSetUp($this);
});

test('a gateway is created with an encrypted credential that the API never returns', function (): void {
    $gateway = iotGateway($this);

    expect($gateway['code'])->toBe('CNC-01')
        ->and($gateway['protocol_type'])->toBe('OPC_UA')
        ->and($gateway['has_auth_config'])->toBeTrue()
        ->and($gateway['heartbeat_status'])->toBe('OFFLINE')
        ->and($gateway['micro_stop_threshold_seconds'])->toBe(180)
        ->and($gateway['work_center']['id'])->toBe($this->order['work_center_id'])
        ->and($gateway['node_mappings']['machine_state_node'])->toBe('ns=2;s=Machine.State')
        ->and($gateway)->not->toHaveKey('auth_config')->not->toHaveKey('auth_config_encrypted');

    $stored = (string) DB::table('industrial_machine_iot_gateways')->where('id', $gateway['id'])->value('auth_config_encrypted');
    expect($stored)->not->toBe('')->and($stored)->not->toContain('plain-secret-value')->not->toContain('edge-collector');
    expect(IoTGateway::query()->findOrFail($gateway['id'])->auth_config_encrypted)->toBe(['username' => 'edge-collector', 'secret' => 'plain-secret-value']);
});

test('the endpoint, the node mapping and the code are validated', function (): void {
    $this->postJson(IOT_API.'/gateways', iotGatewayPayload($this, ['endpoint_url_or_topic' => 'http://wrong-scheme']))->assertUnprocessable()->assertJsonValidationErrors(['endpoint_url_or_topic']);

    $mappings = iotGatewayPayload($this)['node_mappings'];
    $mappings['good_parts_counter_node'] = 'not a node';
    $this->postJson(IOT_API.'/gateways', iotGatewayPayload($this, ['node_mappings' => $mappings]))->assertUnprocessable()->assertJsonValidationErrors(['node_mappings.good_parts_counter_node']);

    unset($mappings['machine_state_node']);
    $this->postJson(IOT_API.'/gateways', iotGatewayPayload($this, ['node_mappings' => $mappings + ['good_parts_counter_node' => 'ns=2;s=Good']]))->assertUnprocessable()->assertJsonValidationErrors(['node_mappings.machine_state_node']);

    $this->postJson(IOT_API.'/gateways', iotGatewayPayload($this, ['protocol_type' => 'PROFINET']))->assertUnprocessable()->assertJsonValidationErrors(['protocol_type']);
    $this->postJson(IOT_API.'/gateways', iotGatewayPayload($this, ['micro_stop_threshold_seconds' => 0]))->assertUnprocessable()->assertJsonValidationErrors(['micro_stop_threshold_seconds']);

    iotGateway($this);
    $this->postJson(IOT_API.'/gateways', iotGatewayPayload($this))->assertUnprocessable()->assertJsonValidationErrors(['code']);
});

test('a work centre of another company is refused', function (): void {
    $foreign = mfgWorkCenter($this, 'WC-FOREIGN', '10', '5', $this->otherTenant);

    $this->postJson(IOT_API.'/gateways', iotGatewayPayload($this, ['work_center_id' => $foreign->id]))->assertUnprocessable()->assertJsonValidationErrors(['work_center_id']);
});

test('a gateway can be shown, changed, filtered and deleted', function (): void {
    $cnc = iotGateway($this);
    $press = iotGateway($this, [
        'name' => 'Press 02', 'code' => 'PRESS-02', 'protocol_type' => 'MQTT_SPARKPLUG_B', 'endpoint_url_or_topic' => 'mqtts://broker:8883/spBv1.0/Plant1/NDATA/Press02',
        'node_mappings' => ['machine_state_node' => 'Press/State', 'good_parts_counter_node' => 'Press/Good'],
    ]);

    $this->getJson(IOT_API.'/gateways')->assertOk()->assertJsonPath('meta.total', 2);
    $this->getJson(IOT_API.'/gateways?protocol_type=MQTT_SPARKPLUG_B')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.code', 'PRESS-02');
    $this->getJson(IOT_API.'/gateways?search=cnc')->assertOk()->assertJsonPath('meta.total', 1)->assertJsonPath('data.0.id', $cnc['id']);
    $this->getJson(IOT_API.'/gateways/'.$press['id'])->assertOk()->assertJsonPath('data.name', 'Press 02');

    $this->putJson(IOT_API.'/gateways/'.$cnc['id'], iotGatewayPayload($this, ['name' => 'CNC renamed', 'micro_stop_threshold_seconds' => 240, 'kwh_unit_cost_rate' => '0.25']))
        ->assertOk()->assertJsonPath('data.name', 'CNC renamed')->assertJsonPath('data.micro_stop_threshold_seconds', 240)->assertJsonPath('data.kwh_unit_cost_rate', '0.250000');

    $this->deleteJson(IOT_API.'/gateways/'.$cnc['id'])->assertOk();
    $this->getJson(IOT_API.'/gateways/'.$cnc['id'])->assertNotFound()->assertJsonPath('code', 'gateway_not_found');
    $this->getJson(IOT_API.'/gateways')->assertOk()->assertJsonPath('meta.total', 1);
});

test('a gateway keeps its credentials when an update sends none', function (): void {
    $gateway = iotGateway($this);
    $payload = iotGatewayPayload($this, ['name' => 'Renamed']);
    unset($payload['auth_config']);

    $this->putJson(IOT_API.'/gateways/'.$gateway['id'], $payload)->assertOk()->assertJsonPath('data.has_auth_config', true);
    expect(IoTGateway::query()->findOrFail($gateway['id'])->auth_config_encrypted['secret'])->toBe('plain-secret-value');
});

test('gateways of another company are invisible', function (): void {
    $gateway = iotGateway($this);

    mfgActAs($this, mfgUser($this, 'owner', $this->otherTenant), $this->otherTenant);

    $this->getJson(IOT_API.'/gateways')->assertOk()->assertJsonPath('meta.total', 0);
    $this->getJson(IOT_API.'/gateways/'.$gateway['id'])->assertNotFound();
    $this->deleteJson(IOT_API.'/gateways/'.$gateway['id'])->assertNotFound();
});

test('a reader consults the module but cannot write', function (): void {
    $gateway = iotGateway($this);

    mfgActAs($this, $this->reader);

    $this->getJson(IOT_API.'/gateways')->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(IOT_API.'/andon-board')->assertOk();
    $this->postJson(IOT_API.'/gateways', iotGatewayPayload($this, ['code' => 'OTHER']))->assertForbidden();
    $this->putJson(IOT_API.'/gateways/'.$gateway['id'], iotGatewayPayload($this))->assertForbidden();
    $this->deleteJson(IOT_API.'/gateways/'.$gateway['id'])->assertForbidden();
});

test('the connection test follows the heartbeat of the edge collector', function (): void {
    $gateway = iotGateway($this);

    $cold = $this->postJson(IOT_API."/gateways/{$gateway['id']}/test-connection")->assertOk()->json('data');
    expect($cold['reachable'])->toBeFalse()->and($cold['issues'])->toContain('no_recent_heartbeat')->and($cold['protocol_type'])->toBe('OPC_UA');

    $this->postJson(IOT_API.'/collector/heartbeat', ['gateway_id' => $gateway['id']])->assertOk()->assertJsonPath('data.heartbeat_status', 'ONLINE');

    $warm = $this->postJson(IOT_API."/gateways/{$gateway['id']}/test-connection")->assertOk()->json('data');
    expect($warm['reachable'])->toBeTrue()->and($warm['issues'])->toBe([]);
});

test('the connection test reports a clear text endpoint and a missing credential', function (): void {
    $gateway = iotGateway($this, [
        'code' => 'PLAIN', 'protocol_type' => 'MTCONNECT', 'endpoint_url_or_topic' => 'http://agent.local:5000',
        'node_mappings' => ['machine_state_node' => 'execution', 'good_parts_counter_node' => 'part_count'], 'auth_config' => null,
    ]);

    $result = $this->postJson(IOT_API."/gateways/{$gateway['id']}/test-connection")->assertOk()->json('data');

    expect($result['issues'])->toContain('endpoint_not_encrypted')->toContain('auth_not_configured');
});

test('a node mapping can be validated without saving it', function (): void {
    $ok = $this->postJson(IOT_API.'/gateways/validate-mappings', ['protocol_type' => 'MODBUS_TCP', 'node_mappings' => ['machine_state_node' => 'hr:100', 'good_parts_counter_node' => 'hr:102:u32']])->assertOk();
    expect($ok->json('data.valid'))->toBeTrue()->and($ok->json('data.errors'))->toBe([]);

    $bad = $this->postJson(IOT_API.'/gateways/validate-mappings', ['protocol_type' => 'MODBUS_TCP', 'node_mappings' => ['machine_state_node' => 'ns=2;s=State', 'good_parts_counter_node' => 'hr:1', 'scrap_counter_node' => 'hr:1']])->assertOk();
    expect($bad->json('data.valid'))->toBeFalse()
        ->and($bad->json('data.errors.machine_state_node'))->toContain('invalid_format')
        ->and($bad->json('data.errors.good_parts_counter_node'))->toContain('duplicate');
});

test('the dictionary and the lookups feed the forms', function (): void {
    $dictionary = $this->getJson(IOT_API.'/dictionary')->assertOk()->json('data');

    expect($dictionary['protocol_types'])->toBe(['OPC_UA', 'MQTT_SPARKPLUG_B', 'MODBUS_TCP', 'MTCONNECT'])
        ->and($dictionary['display_statuses'])->toContain('OFFLINE')
        ->and($dictionary['stop_categories'])->toBe(['UNPLANNED_BREAKDOWN', 'IDLE_STARVED', 'SETUP', 'PLANNED_MAINTENANCE'])
        ->and($dictionary['reason_codes'])->toContain('MECHANICAL_FAILURE')
        ->and($dictionary['node_mapping_keys'])->toHaveCount(9)
        ->and($dictionary['export_formats'])->toBe(['json', 'csv', 'pdf'])
        ->and($dictionary['tenant_country'])->toBe('IT')
        ->and($dictionary['compliance_profile'])->toBe('IT');

    $lookups = $this->getJson(IOT_API.'/lookups')->assertOk()->json('data');

    expect(array_column($lookups['work_centers'], 'code'))->toContain('WC-ASSY')
        ->and(array_column($lookups['work_orders'], 'order_number'))->toContain($this->order['number'])
        ->and(array_column($lookups['phases'], 'id'))->toContain($this->order['op10']);
});
