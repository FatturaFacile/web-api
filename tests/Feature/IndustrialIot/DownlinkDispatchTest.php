<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\IndustrialIot\Listeners\DispatchRecipeOnPhaseStarted;
use Modules\IndustrialIot\Models\IoTGateway;
use Modules\IndustrialIot\Models\MachineDownlinkDispatch;
use Modules\Manufacturing\Events\MesExecutionStartedEvent;

require_once __DIR__.'/IotSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    iotSetUp($this);
    $this->gateway = iotGateway($this);
});

test('a recipe is queued for the machine in the native form of the protocol and audited', function (): void {
    $response = $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this))->assertCreated();

    expect($response->json('data.dispatch_status'))->toBe('QUEUED')
        ->and($response->json('data.protocol_used'))->toBe('OPC_UA')
        ->and($response->json('data.work_order_id'))->toBe($this->order['id'])
        ->and($response->json('data.work_order_phase_id'))->toBe($this->order['op10'])
        ->and($response->json('data.part_program_code'))->toBe('PRG-7')
        ->and($response->json('data.target_quantity'))->toBe('250.0000')
        ->and($response->json('data.dispatched_by_user_id'))->toBe((string) $this->owner->id)
        ->and($response->json('data.acknowledged_at'))->toBeNull();

    $dispatch = MachineDownlinkDispatch::query()->findOrFail($response->json('data.id'));
    $writes = $dispatch->command_payload['writes'];
    expect($dispatch->command_payload['kind'])->toBe('opcua.write')
        ->and($writes[0])->toBe(['node_id' => 'ns=2;s=Program.Name', 'data_type' => 'String', 'value' => 'PRG-7'])
        ->and($writes[1]['value'])->toBe(250.0)
        ->and($writes[2]['value'])->toBe($this->order['number']);

    $gateway = IoTGateway::query()->findOrFail($this->gateway['id']);
    expect($gateway->current_part_program_code)->toBe('PRG-7')->and($gateway->current_work_order_id)->toBe($this->order['id']);

    $this->getJson(IOT_API."/gateways/{$this->gateway['id']}/dispatches")->assertOk()->assertJsonPath('meta.total', 1);
    $this->getJson(IOT_API."/gateways/{$this->gateway['id']}/logs")->assertOk()->assertJsonCount(1, 'data.downlinks')->assertJsonCount(0, 'data.uplinks');
});

test('each protocol builds its own command', function (): void {
    $sparkplug = iotGateway($this, [
        'code' => 'PRESS-02', 'protocol_type' => 'MQTT_SPARKPLUG_B', 'endpoint_url_or_topic' => 'mqtts://broker:8883/spBv1.0/Plant1/NDATA/Press02/Line',
        'node_mappings' => ['machine_state_node' => 'Press/State', 'good_parts_counter_node' => 'Press/Good', 'part_program_recipe_node' => 'Press/Recipe', 'target_quantity_node' => 'Press/Target'],
    ]);
    $modbus = iotGateway($this, [
        'code' => 'OVEN-03', 'protocol_type' => 'MODBUS_TCP', 'endpoint_url_or_topic' => 'modbus+tls://10.0.0.7:802/1',
        'node_mappings' => ['machine_state_node' => 'hr:100', 'good_parts_counter_node' => 'hr:102:u32', 'part_program_recipe_node' => 'hr:110:u32', 'target_quantity_node' => 'hr:112:f32'],
    ]);
    $mtconnect = iotGateway($this, [
        'code' => 'LATHE-04', 'protocol_type' => 'MTCONNECT', 'endpoint_url_or_topic' => 'https://agent.local:5000',
        'node_mappings' => ['machine_state_node' => 'execution', 'good_parts_counter_node' => 'part_count'],
    ]);

    $mqtt = $this->postJson(IOT_API."/gateways/{$sparkplug['id']}/dispatch-recipe", iotRecipe($this, ['recipe_parameters' => ['Speed' => 3.5]]))->assertCreated()->json('data.id');
    expect(MachineDownlinkDispatch::query()->findOrFail($mqtt)->command_payload['topic'])->toBe('spBv1.0/Plant1/DCMD/Press02/Line');

    $reg = $this->postJson(IOT_API."/gateways/{$modbus['id']}/dispatch-recipe", iotRecipe($this, ['part_program_code' => '4711', 'recipe_parameters' => []]))->assertCreated()->json('data.id');
    expect(MachineDownlinkDispatch::query()->findOrFail($reg)->command_payload['registers'][0]['value'])->toBe(4711);

    $mtc = $this->postJson(IOT_API."/gateways/{$mtconnect['id']}/dispatch-recipe", iotRecipe($this, ['recipe_parameters' => []]))->assertCreated()->json('data.id');
    expect(MachineDownlinkDispatch::query()->findOrFail($mtc)->command_payload['url'])->toBe('https://agent.local:5000/interfaces/request');

    $this->postJson(IOT_API."/gateways/{$modbus['id']}/dispatch-recipe", iotRecipe($this, ['part_program_code' => 'PRG-A', 'recipe_parameters' => []]))
        ->assertUnprocessable()->assertJsonPath('code', 'modbus_part_program_must_be_numeric');
});

test('the dispatch is refused for an inactive gateway, a work order that is not open or a phase of another order', function (): void {
    $planned = (string) $this->postJson('/api/v1/manufacturing/production-orders', [
        'mfg_item_id' => $this->product['fg']->id, 'target_quantity' => '5', 'planned_start_date' => now()->toDateString(), 'planned_end_date' => now()->addDays(2)->toDateString(),
    ])->assertCreated()->json('data.id');

    $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this, ['work_order_id' => $planned, 'work_order_phase_id' => null]))
        ->assertUnprocessable()->assertJsonPath('code', 'work_order_not_open');

    $other = iotReleasedOrder($this, '4');
    $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this, ['work_order_phase_id' => $other['op10']]))
        ->assertUnprocessable()->assertJsonPath('code', 'work_order_phase_mismatch');

    $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this, ['work_order_id' => (string) Str::uuid()]))->assertUnprocessable()->assertJsonValidationErrors(['work_order_id']);
    $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this, ['target_quantity' => 0]))->assertUnprocessable()->assertJsonValidationErrors(['target_quantity']);
    $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this, ['part_program_code' => '']))->assertUnprocessable()->assertJsonValidationErrors(['part_program_code']);

    $this->putJson(IOT_API."/gateways/{$this->gateway['id']}", iotGatewayPayload($this, ['is_active' => false]))->assertOk();
    $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this))->assertUnprocessable()->assertJsonPath('code', 'gateway_inactive');

    expect(MachineDownlinkDispatch::query()->count())->toBe(0);
});

test('the edge collector polls the queued commands and acknowledges them once', function (): void {
    $id = (string) $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this))->assertCreated()->json('data.id');

    $pending = $this->getJson(IOT_API.'/collector/pending-downlinks?gateway_id='.$this->gateway['id'])->assertOk();
    expect($pending->json('data'))->toHaveCount(1)
        ->and($pending->json('data.0.id'))->toBe($id)
        ->and($pending->json('data.0.command_payload.kind'))->toBe('opcua.write')
        ->and($pending->json('data.0'))->not->toHaveKey('recipe_parameters');

    $ack = $this->postJson(IOT_API."/collector/downlinks/{$id}/ack", ['success' => true, 'machine_ack_payload' => ['status' => 'loaded', 'program' => 'PRG-7']])->assertOk();
    expect($ack->json('data.dispatch_status'))->toBe('ACKNOWLEDGED')
        ->and($ack->json('data.acknowledged_at'))->not->toBeNull()
        ->and($ack->json('data.machine_ack_payload.status'))->toBe('loaded');

    $this->getJson(IOT_API.'/collector/pending-downlinks')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson(IOT_API."/collector/downlinks/{$id}/ack", ['success' => false])->assertStatus(409)->assertJsonPath('code', 'dispatch_already_closed');
    $this->postJson(IOT_API.'/collector/downlinks/'.Str::uuid().'/ack', [])->assertNotFound()->assertJsonPath('code', 'dispatch_not_found');
});

test('a command the machine rejected is recorded as failed', function (): void {
    $id = (string) $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this))->assertCreated()->json('data.id');

    $this->postJson(IOT_API."/collector/downlinks/{$id}/ack", ['success' => false, 'machine_ack_payload' => ['error' => 'program not found']])
        ->assertOk()->assertJsonPath('data.dispatch_status', 'FAILED');

    $this->getJson(IOT_API.'/collector/pending-downlinks')->assertOk()->assertJsonCount(0, 'data');
});

test('the audit entry keeps the command and the dispatch time when the machine answers', function (): void {
    $id = (string) $this->postJson(IOT_API."/gateways/{$this->gateway['id']}/dispatch-recipe", iotRecipe($this))->assertCreated()->json('data.id');
    $before = MachineDownlinkDispatch::query()->findOrFail($id);

    $this->postJson(IOT_API."/collector/downlinks/{$id}/ack", ['success' => true])->assertOk();

    $after = MachineDownlinkDispatch::query()->findOrFail($id);
    expect($after->command_payload)->toBe($before->command_payload)
        ->and($after->dispatched_at->equalTo($before->dispatched_at))->toBeTrue()
        ->and($after->part_program_code)->toBe($before->part_program_code);
});

test('starting a work order phase on a work centre with a gateway queues its part program automatically', function (): void {
    $event = new MesExecutionStartedEvent('work-orders', $this->order['op10'], 1, (string) $this->tenant->id);

    app(DispatchRecipeOnPhaseStarted::class)->handle($event);

    $dispatch = MachineDownlinkDispatch::query()->firstOrFail();
    expect($dispatch->gateway_id)->toBe($this->gateway['id'])
        ->and($dispatch->work_order_id)->toBe($this->order['id'])
        ->and($dispatch->work_order_phase_id)->toBe($this->order['op10'])
        ->and($dispatch->part_program_code)->toBe('OP10')
        ->and((float) $dispatch->target_quantity)->toBe(10.0)
        ->and($dispatch->dispatch_status->value)->toBe('QUEUED')
        ->and($dispatch->dispatched_by_user_id)->toBeNull();
});

test('starting a phase never fails when there is no gateway or the dispatch is impossible', function (): void {
    $this->deleteJson(IOT_API."/gateways/{$this->gateway['id']}")->assertOk();

    app(DispatchRecipeOnPhaseStarted::class)->handle(new MesExecutionStartedEvent('work-orders', $this->order['op10'], 1, (string) $this->tenant->id));
    app(DispatchRecipeOnPhaseStarted::class)->handle(new MesExecutionStartedEvent('work-orders', (string) Str::uuid(), 2, (string) $this->tenant->id));

    expect(MachineDownlinkDispatch::query()->count())->toBe(0);
});
