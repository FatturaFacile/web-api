<?php

declare(strict_types=1);

use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Exceptions\IndustrialIotException;
use Modules\IndustrialIot\Infrastructure\Drivers\ModbusTcpDriver;
use Modules\IndustrialIot\Infrastructure\Drivers\MqttSparkplugBDriver;
use Modules\IndustrialIot\Infrastructure\Drivers\MtConnectDriver;
use Modules\IndustrialIot\Infrastructure\Drivers\OpcUaDriver;
use Modules\IndustrialIot\Infrastructure\Drivers\ProtocolDriverRegistry;
use Modules\IndustrialIot\Models\IoTGateway;

/**
 * @param  array<string, mixed>  $attributes
 */
function iotUnitGateway(ProtocolType $protocol, string $endpoint, array $nodes, array $attributes = []): IoTGateway
{
    return new IoTGateway($attributes + [
        'protocol_type' => $protocol->value, 'endpoint_url_or_topic' => $endpoint, 'node_mappings' => $nodes,
        'auth_config_encrypted' => ['username' => 'edge', 'secret' => 's3cret'],
    ]);
}

test('the registry returns the adapter of each protocol', function (): void {
    $registry = new ProtocolDriverRegistry(new OpcUaDriver, new MqttSparkplugBDriver, new ModbusTcpDriver, new MtConnectDriver);

    foreach (ProtocolType::cases() as $protocol) {
        expect($registry->for($protocol)->protocol())->toBe($protocol);
    }
});

test('OPC-UA writes the program, quantity, order and recipe parameters to nodes', function (): void {
    $gateway = iotUnitGateway(ProtocolType::OPC_UA, 'opc.tcp://10.0.0.5:4840/cnc', [
        'machine_state_node' => 'ns=2;s=State', 'good_parts_counter_node' => 'ns=2;s=Good',
        'part_program_recipe_node' => 'ns=2;s=Program', 'target_quantity_node' => 'ns=2;s=Target', 'work_order_number_node' => 'ns=2;s=Order',
    ]);

    $payload = (new OpcUaDriver)->buildDownlinkPayload($gateway, 'PRG-7', 250.0, 'PO-9', ['ns=2;s=Recipe.Feed' => 1200, 'coolant' => 'on', 'empty' => null]);

    expect($payload['kind'])->toBe('opcua.write')
        ->and($payload['writes'])->toHaveCount(5)
        ->and($payload['writes'][0])->toBe(['node_id' => 'ns=2;s=Program', 'data_type' => 'String', 'value' => 'PRG-7'])
        ->and($payload['writes'][1])->toBe(['node_id' => 'ns=2;s=Target', 'data_type' => 'Double', 'value' => 250.0])
        ->and($payload['writes'][2]['value'])->toBe('PO-9')
        ->and($payload['writes'][3])->toBe(['node_id' => 'ns=2;s=Recipe.Feed', 'name' => 'ns=2;s=Recipe.Feed', 'data_type' => 'Double', 'value' => 1200.0])
        ->and($payload['writes'][4]['node_id'])->toBeNull();
});

test('Sparkplug B builds a DCMD topic for a device and an NCMD topic for an edge node', function (): void {
    $nodes = ['machine_state_node' => 'Press/State', 'good_parts_counter_node' => 'Press/Good', 'part_program_recipe_node' => 'Press/Recipe', 'target_quantity_node' => 'Press/Target'];
    $driver = new MqttSparkplugBDriver;

    $device = iotUnitGateway(ProtocolType::MQTT_SPARKPLUG_B, 'mqtts://broker:8883/spBv1.0/Plant1/NDATA/Press02/Line', $nodes);
    $payload = $driver->buildDownlinkPayload($device, 'R-12', 80.0, null, ['Speed' => 3.5]);

    expect($payload['topic'])->toBe('spBv1.0/Plant1/DCMD/Press02/Line')
        ->and(array_column($payload['metrics'], 'name'))->toBe(['Press/Recipe', 'Press/Target', 'Recipe/Speed']);

    $edge = iotUnitGateway(ProtocolType::MQTT_SPARKPLUG_B, 'spBv1.0/Plant1/NDATA/Press02', $nodes);
    expect($driver->commandTopic($edge))->toBe('spBv1.0/Plant1/NCMD/Press02');

    $broken = iotUnitGateway(ProtocolType::MQTT_SPARKPLUG_B, 'spBv1.0/Plant1', $nodes);
    expect(static fn () => $driver->commandTopic($broken))->toThrow(IndustrialIotException::class);
});

test('Modbus builds a register map and refuses a non numeric program or a non register parameter', function (): void {
    $gateway = iotUnitGateway(ProtocolType::MODBUS_TCP, 'modbus+tls://10.0.0.7:802/1', [
        'machine_state_node' => 'hr:100', 'good_parts_counter_node' => 'hr:102:u32', 'part_program_recipe_node' => 'hr:110@3:u32', 'target_quantity_node' => '40113',
    ]);
    $driver = new ModbusTcpDriver;

    $payload = $driver->buildDownlinkPayload($gateway, '4711', 12.5, 'PO-1', ['hr:120' => 55]);

    expect($payload['function_code'])->toBe(16)
        ->and($payload['registers'][0])->toBe(['address' => 110, 'unit_id' => 3, 'area' => 'hr', 'type' => 'u32', 'value' => 4711])
        ->and($payload['registers'][1])->toBe(['address' => 112, 'unit_id' => 1, 'area' => 'hr', 'type' => 'f32', 'value' => 12.5])
        ->and($payload['registers'][2]['address'])->toBe(120);

    expect(static fn () => $driver->buildDownlinkPayload($gateway, 'PRG-A', 1.0, null, []))->toThrow(IndustrialIotException::class)
        ->and(static fn () => $driver->buildDownlinkPayload($gateway, '1', 1.0, null, ['coolant' => 1]))->toThrow(IndustrialIotException::class);
});

test('MTConnect posts a LoadProgram request to the agent', function (): void {
    $gateway = iotUnitGateway(ProtocolType::MTCONNECT, 'https://agent.local:5000/', ['machine_state_node' => 'execution', 'good_parts_counter_node' => 'part_count', 'part_program_recipe_node' => 'program']);

    $payload = (new MtConnectDriver)->buildDownlinkPayload($gateway, 'O1234', 40.0, 'PO-5', ['feed' => 900, 'blank' => '']);

    expect($payload['url'])->toBe('https://agent.local:5000/interfaces/request')
        ->and($payload['body']['request'])->toBe('LoadProgram')
        ->and($payload['body']['program'])->toBe('O1234')
        ->and($payload['body']['parameters'])->toBe(['feed' => 900])
        ->and($payload['body']['data_items']['program'])->toBe('program');
});

test('the configuration check flags a bad endpoint, a clear text channel, missing credentials and a broken mapping', function (): void {
    $driver = new MqttSparkplugBDriver;
    $good = iotUnitGateway(ProtocolType::MQTT_SPARKPLUG_B, 'mqtts://b:8883/spBv1.0/G/NDATA/N', ['machine_state_node' => 'S', 'good_parts_counter_node' => 'G']);
    expect($driver->configurationIssues($good))->toBe([]);

    $bad = new IoTGateway(['protocol_type' => 'MQTT_SPARKPLUG_B', 'endpoint_url_or_topic' => 'broker', 'node_mappings' => ['machine_state_node' => 'S']]);
    expect($driver->configurationIssues($bad))->toBe(['endpoint_invalid', 'endpoint_not_encrypted', 'auth_not_configured', 'node_mapping_invalid']);
});
