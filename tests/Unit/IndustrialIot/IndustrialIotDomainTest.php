<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Modules\IndustrialIot\Application\Compliance\ItIndustria40Transizione50PeriziaStrategy;
use Modules\IndustrialIot\Application\Data\TelemetrySampleData;
use Modules\IndustrialIot\Domain\Enums\HeartbeatStatus;
use Modules\IndustrialIot\Domain\Enums\MachineStatus;
use Modules\IndustrialIot\Domain\Enums\ProtocolType;
use Modules\IndustrialIot\Domain\Enums\StopCategory;
use Modules\IndustrialIot\Domain\Services\NodeMappingValidator;
use Modules\IndustrialIot\Domain\Services\OeeCalculator;
use Modules\IndustrialIot\Domain\Services\ParetoBuilder;
use Modules\IndustrialIot\Domain\Services\StopClassifier;
use Modules\IndustrialIot\Infrastructure\Drivers\NodeAddress;

test('OEE is availability times performance times quality', function (): void {
    // 8 h planned, 6 h run, nominal 30 s per part, 540 parts of which 513 good.
    $oee = OeeCalculator::compute(28800, 21600, 513, 27, 30.0);

    expect($oee['availability_pct'])->toBe(75.0)
        ->and($oee['performance_pct'])->toBe(75.0)
        ->and($oee['quality_pct'])->toBe(95.0)
        ->and($oee['total_oee_pct'])->toBe(56.25);
});

test('performance is capped at 100 percent and a machine that never ran has an OEE of zero', function (): void {
    expect(OeeCalculator::compute(3600, 3600, 500, 0, 30.0)['performance_pct'])->toBe(100.0);

    $idle = OeeCalculator::compute(3600, 0, 0, 0, 30.0);
    expect($idle['availability_pct'])->toBe(0.0)->and($idle['performance_pct'])->toBe(0.0)->and($idle['quality_pct'])->toBe(0.0)->and($idle['total_oee_pct'])->toBe(0.0);
    expect(OeeCalculator::compute(0, 0, 0, 0, 30.0)['total_oee_pct'])->toBe(0.0);
});

test('run time never exceeds the planned time and a missing cycle time gives no performance', function (): void {
    expect(OeeCalculator::compute(100, 500, 10, 0, 5.0)['availability_pct'])->toBe(100.0);
    expect(OeeCalculator::compute(3600, 1800, 100, 0, 0.0)['performance_pct'])->toBe(0.0);
});

test('specific energy is kWh per good unit and the energy cost is kWh times the tariff', function (): void {
    expect(OeeCalculator::kwhPerUnit(50.0, 200))->toBe(0.25)
        ->and(OeeCalculator::kwhPerUnit(50.0, 0))->toBe(0.0)
        ->and(OeeCalculator::energyCost(12.5, 0.185))->toBe(2.3125);
});

test('the stop state machine opens, closes and chains stops', function (): void {
    expect(StopClassifier::transition(MachineStatus::RUNNING_PRODUCTION, MachineStatus::IDLE_STARVED))->toBe(StopClassifier::OPEN)
        ->and(StopClassifier::transition(null, MachineStatus::UNPLANNED_BREAKDOWN))->toBe(StopClassifier::OPEN)
        ->and(StopClassifier::transition(MachineStatus::SETUP, MachineStatus::RUNNING_PRODUCTION))->toBe(StopClassifier::CLOSE)
        ->and(StopClassifier::transition(MachineStatus::SETUP, MachineStatus::UNPLANNED_BREAKDOWN))->toBe(StopClassifier::CLOSE_AND_OPEN)
        ->and(StopClassifier::transition(MachineStatus::SETUP, MachineStatus::SETUP))->toBe(StopClassifier::NONE)
        ->and(StopClassifier::transition(MachineStatus::RUNNING_PRODUCTION, MachineStatus::RUNNING_PRODUCTION))->toBe(StopClassifier::NONE)
        ->and(StopClassifier::transition(null, MachineStatus::RUNNING_PRODUCTION))->toBe(StopClassifier::NONE);
});

test('a stop shorter than the threshold is a micro-stop and a prolonged one asks for a reason', function (): void {
    expect(StopClassifier::isMicroStop(179, 180))->toBeTrue()
        ->and(StopClassifier::isMicroStop(180, 180))->toBeFalse();

    expect(StopClassifier::requiresReason(StopCategory::UNPLANNED_BREAKDOWN, 180, 180, null))->toBeTrue()
        ->and(StopClassifier::requiresReason(StopCategory::UNPLANNED_BREAKDOWN, 179, 180, null))->toBeFalse()
        ->and(StopClassifier::requiresReason(StopCategory::UNPLANNED_BREAKDOWN, 900, 180, 'TOOL_CHANGE'))->toBeFalse()
        ->and(StopClassifier::requiresReason(StopCategory::PLANNED_MAINTENANCE, 900, 180, null))->toBeFalse();
});

test('controllers report their states in many spellings and unknown ones count as starved', function (): void {
    expect(MachineStatus::fromController('RUNNING'))->toBe(MachineStatus::RUNNING_PRODUCTION)
        ->and(MachineStatus::fromController(1))->toBe(MachineStatus::RUNNING_PRODUCTION)
        ->and(MachineStatus::fromController(true))->toBe(MachineStatus::RUNNING_PRODUCTION)
        ->and(MachineStatus::fromController('fault'))->toBe(MachineStatus::UNPLANNED_BREAKDOWN)
        ->and(MachineStatus::fromController('setup'))->toBe(MachineStatus::SETUP)
        ->and(MachineStatus::fromController('MAINTENANCE'))->toBe(MachineStatus::PLANNED_MAINTENANCE)
        ->and(MachineStatus::fromController('SETUP'))->toBe(MachineStatus::SETUP)
        ->and(MachineStatus::fromController('whatever'))->toBe(MachineStatus::IDLE_STARVED)
        ->and(MachineStatus::fromController(null))->toBe(MachineStatus::IDLE_STARVED);

    expect(MachineStatus::RUNNING_PRODUCTION->stopCategory())->toBeNull()
        ->and(MachineStatus::SETUP->stopCategory())->toBe(StopCategory::SETUP)
        ->and(StopCategory::PLANNED_MAINTENANCE->countsAsAvailabilityLoss())->toBeFalse();
});

test('the heartbeat status follows the silence of the collector', function (): void {
    expect(HeartbeatStatus::fromSilence(30))->toBe(HeartbeatStatus::ONLINE)
        ->and(HeartbeatStatus::fromSilence(120))->toBe(HeartbeatStatus::ONLINE)
        ->and(HeartbeatStatus::fromSilence(121))->toBe(HeartbeatStatus::DEGRADED)
        ->and(HeartbeatStatus::fromSilence(360))->toBe(HeartbeatStatus::DEGRADED)
        ->and(HeartbeatStatus::fromSilence(361))->toBe(HeartbeatStatus::OFFLINE)
        ->and(HeartbeatStatus::fromSilence(null))->toBe(HeartbeatStatus::OFFLINE);
});

test('the node mapping is checked against the addressing of the protocol', function (): void {
    $opc = ['machine_state_node' => 'ns=2;s=Machine.State', 'good_parts_counter_node' => 'ns=2;i=1042', 'scrap_counter_node' => 's=Scrap'];
    expect(NodeMappingValidator::validate(ProtocolType::OPC_UA, $opc))->toBe([]);

    $modbus = ['machine_state_node' => 'hr:100', 'good_parts_counter_node' => '40003@7:u32', 'active_power_kw_node' => 'ir:200:f32'];
    expect(NodeMappingValidator::validate(ProtocolType::MODBUS_TCP, $modbus))->toBe([]);

    expect(NodeMappingValidator::validate(ProtocolType::MTCONNECT, ['machine_state_node' => 'execution', 'good_parts_counter_node' => 'part_count']))->toBe([])
        ->and(NodeMappingValidator::validate(ProtocolType::MQTT_SPARKPLUG_B, ['machine_state_node' => 'Press/State', 'good_parts_counter_node' => 'Press/Good']))->toBe([]);
});

test('missing, malformed, unknown and duplicate mappings are reported with stable codes', function (): void {
    $errors = NodeMappingValidator::validate(ProtocolType::OPC_UA, ['good_parts_counter_node' => 'not-a-node', 'bogus' => 'x', 'scrap_counter_node' => 'not-a-node']);

    expect($errors['machine_state_node'])->toBe(['required'])
        ->and($errors['good_parts_counter_node'])->toContain('invalid_format')->toContain('duplicate')
        ->and($errors['bogus'])->toBe(['unknown_key']);

    expect(NodeMappingValidator::validate(ProtocolType::MODBUS_TCP, ['machine_state_node' => 'ns=2;s=Tag', 'good_parts_counter_node' => 'hr:1']))->toHaveKey('machine_state_node');
});

test('Modbus register notation is parsed with the 4xxxx convention and unit ids', function (): void {
    expect(NodeAddress::parseModbus('40001'))->toBe(['area' => 'hr', 'address' => 0, 'unit_id' => 1, 'type' => null])
        ->and(NodeAddress::parseModbus('hr:102@7:u32'))->toBe(['area' => 'hr', 'address' => 102, 'unit_id' => 7, 'type' => 'u32'])
        ->and(NodeAddress::parseModbus('30010'))->toBe(['area' => 'ir', 'address' => 9, 'unit_id' => 1, 'type' => null])
        ->and(NodeAddress::isModbus('ns=2;s=x'))->toBeFalse();
});

test('endpoints fit the protocol and encryption is recognised', function (): void {
    expect(preg_match(ProtocolType::OPC_UA->endpointPattern(), 'opc.tcp://10.0.0.5:4840/cnc'))->toBe(1)
        ->and(preg_match(ProtocolType::OPC_UA->endpointPattern(), 'http://10.0.0.5'))->toBe(0)
        ->and(preg_match(ProtocolType::MQTT_SPARKPLUG_B->endpointPattern(), 'mqtts://broker:8883/spBv1.0/G1/NDATA/N1/D1'))->toBe(1)
        ->and(preg_match(ProtocolType::MQTT_SPARKPLUG_B->endpointPattern(), 'plain-topic'))->toBe(0)
        ->and(preg_match(ProtocolType::MODBUS_TCP->endpointPattern(), '10.0.0.7:502/1'))->toBe(1)
        ->and(preg_match(ProtocolType::MTCONNECT->endpointPattern(), 'https://agent.local:5000'))->toBe(1);

    expect(ProtocolType::MQTT_SPARKPLUG_B->isEncryptedEndpoint('mqtts://b/spBv1.0/G/NDATA/N'))->toBeTrue()
        ->and(ProtocolType::MQTT_SPARKPLUG_B->isEncryptedEndpoint('mqtt://b/spBv1.0/G/NDATA/N'))->toBeFalse()
        ->and(ProtocolType::MTCONNECT->isEncryptedEndpoint('http://agent'))->toBeFalse()
        ->and(ProtocolType::OPC_UA->isEncryptedEndpoint('opc.tcp://h:4840?securityMode=Sign'))->toBeTrue();
});

test('the Pareto ranks causes, shares add up and the cumulative line ends at 100', function (): void {
    $pareto = ParetoBuilder::build([
        'SETUP' => ['seconds' => 600, 'count' => 4],
        'UNPLANNED_BREAKDOWN' => ['seconds' => 3000, 'count' => 2],
        'IDLE_STARVED' => ['seconds' => 400, 'count' => 10],
    ]);

    expect($pareto['total_seconds'])->toBe(4000)
        ->and(array_column($pareto['items'], 'category'))->toBe(['UNPLANNED_BREAKDOWN', 'SETUP', 'IDLE_STARVED'])
        ->and($pareto['items'][0]['pct'])->toBe(75.0)
        ->and($pareto['items'][1]['cumulative_pct'])->toBe(90.0)
        ->and($pareto['items'][2]['cumulative_pct'])->toBe(100.0);

    expect(ParetoBuilder::build([]))->toBe(['total_seconds' => 0, 'items' => []]);
});

test('the Transizione 5.0 bracket follows the measured energy reduction', function (): void {
    expect(ItIndustria40Transizione50PeriziaStrategy::creditBracket(4.99))->toBe(0)
        ->and(ItIndustria40Transizione50PeriziaStrategy::creditBracket(5.0))->toBe(35)
        ->and(ItIndustria40Transizione50PeriziaStrategy::creditBracket(10.0))->toBe(40)
        ->and(ItIndustria40Transizione50PeriziaStrategy::creditBracket(15.0))->toBe(45)
        ->and(ItIndustria40Transizione50PeriziaStrategy::creditBracket(-3.0))->toBe(0);
});

test('a telemetry sample is parsed from the collector payload and keyed for idempotency', function (): void {
    $sample = TelemetrySampleData::fromArray([
        'recorded_at' => '2026-12-03T08:00:00+00:00', 'machine_status' => 'RUN', 'good_parts_counter' => '120', 'scrap_parts_counter' => 3,
        'instant_power_kw' => '17.5', 'cumulative_energy_kwh' => 1000.5, 'alarm_code' => '', 'work_order_number' => 'PO-1',
    ]);

    expect($sample->status)->toBe(MachineStatus::RUNNING_PRODUCTION)
        ->and($sample->goodCounter)->toBe(120.0)
        ->and($sample->scrapCounter)->toBe(3.0)
        ->and($sample->powerKw)->toBe(17.5)
        ->and($sample->alarmCode)->toBeNull()
        ->and($sample->recordedAt)->toBeInstanceOf(CarbonImmutable::class)
        ->and($sample->key('g1'))->toBe($sample->key('g1'))
        ->and($sample->key('g1'))->not->toBe($sample->key('g2'));

    $keyed = TelemetrySampleData::fromArray(['recorded_at' => '2026-12-03T08:00:00+00:00', 'machine_status' => 'RUN', 'sample_key' => 'edge-42']);
    expect($keyed->key('g1'))->toBe('edge-42');
});
