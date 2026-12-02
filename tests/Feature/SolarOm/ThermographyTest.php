<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\SolarOm\Models\Defect;
use Modules\SolarOm\Models\ModuleSerial;
use Modules\SolarOm\Models\PlantTwin;
use Modules\SolarOm\Models\WorkOrder;

require_once __DIR__.'/SolarOmSupport.php';

uses(RefreshDatabase::class);

/**
 * Five anomalies on a plant whose string S1 carries four modules on table T1 (S2 is an empty string):
 *  position 2 hot spot (class 3), SN-3 bypass diode (class 2), position 4 PID (class 1), an unknown serial and an open string S2.
 *
 * @return array<string, mixed>
 */
function soReport(): array
{
    return [
        'inspected_on' => '2026-11-16',
        'operator' => 'Aerial Survey Srl',
        'drone_model' => 'DJI Matrice 350',
        'report_reference' => 'AS-2026-17',
        'defects' => [
            ['string_code' => 'S1', 'table_code' => 'T1', 'module_position_number' => 2, 'defect_type' => 'hot_spot_delta_t_gt_20c', 'max_temp_c' => 78.2, 'delta_t_c' => 25, 'latitude' => 41.2001, 'longitude' => 14.5002, 'thermal_image_url' => '/ir/2.jpg', 'rgb_image_url' => '/rgb/2.jpg'],
            ['serial_number' => 'SN-3', 'defect_type' => 'bypass_diode_short_open_substring', 'delta_t_c' => 12],
            ['string_code' => 'S1', 'table_code' => 'T1', 'module_position_number' => 4, 'defect_type' => 'pid_potential_induced_degradation', 'delta_t_c' => 5],
            ['serial_number' => 'UNKNOWN-1', 'defect_type' => 'hot_spot_delta_t_gt_20c', 'delta_t_c' => 30],
            ['string_code' => 'S2', 'defect_type' => 'open_string'],
        ],
    ];
}

beforeEach(function (): void {
    soSetUp($this);
    $this->plant = soPlant($this);
    $this->twin = soTwin($this, $this->plant, ['S1', 'S2'], 4);
});

it('maps every anomaly on its place of the digital twin, classifies it and opens the work orders and the RMA dossiers', function (): void {
    $result = $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', soReport())->assertCreated()->json('data');

    expect($result['defects'])->toBe(5)
        ->and($result['mapped'])->toBe(3)
        ->and($result['unmapped'])->toBe(2)
        ->and($result['work_orders'])->toBe(4)
        ->and($result['rma_dossiers'])->toBe(2)
        ->and($result['by_class'])->toBe(['iec_class_1' => 1, 'iec_class_2' => 1, 'iec_class_3' => 3]);

    $inspections = $this->getJson(SO_API.'/plants/'.$this->plant->id.'/inspections')->assertOk()->json('data');

    expect($inspections)->toHaveCount(1)
        ->and($inspections[0]['standard'])->toBe('CEI EN 62446-3')
        ->and($inspections[0]['defects_count'])->toBe(5)
        ->and($inspections[0]['summary']['by_class']['iec_class_3'])->toBe(3);
});

it('shows the exact location, the module serial and flash test, the work order and the RMA dossier of an anomaly', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', soReport())->assertCreated();
    $hotSpot = treasuryInTenant($this->tenant, fn (): Defect => Defect::query()->where('defect_type', 'hot_spot_delta_t_gt_20c')->where('is_mapped', true)->firstOrFail());

    $detail = $this->getJson(SO_API.'/defects/'.$hotSpot->id)->assertOk()->json('data');

    expect($detail['location'])->toBe(['subfield' => 'SF1', 'inverter' => 'INV-1', 'string' => 'S1', 'table' => 'T1', 'module_position' => 2])
        ->and($detail['severity'])->toBe('iec_class_3')
        ->and($detail['delta_t_c'])->toEqual(25.0)
        ->and($detail['thermal_image_url'])->toBe('/ir/2.jpg')
        ->and($detail['module']['serial_number'])->toBe('SN-2')
        ->and($detail['module']['flash_test_pmax_wp'])->toBe(545.5)
        ->and($detail['module']['rma_status'])->toBe('draft')
        ->and($detail['work_order']['priority'])->toBe('critical')
        ->and($detail['work_order']['work_order_type'])->toBe('module_replacement')
        ->and($detail['rma_status'])->toBe('draft')
        ->and($detail['rma_dossier']['reference'])->toBe('RMA-IT-PV-001-SN-2')
        ->and($detail['rma_dossier']['factory_flash_test']['pmax_wp'])->toBe(545.5)
        ->and($detail['rma_dossier']['defect']['delta_t_c'])->toEqual(25.0)
        ->and($detail['rma_dossier']['defect']['iec_class'])->toBe('iec_class_3')
        ->and($detail['rma_dossier']['module']['warranty_years'])->toBe(25)
        ->and($detail['rma_dossier']['location']['table'])->toBe('T1');
});

it('colours the module matrix by thermal state', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', soReport())->assertCreated();

    $map = $this->getJson(SO_API.'/plants/'.$this->plant->id.'/thermography-map')->assertOk()->json('data');
    $states = collect($map['modules'])->pluck('state', 'position')->all();

    expect($map['inspection']['standard'])->toBe('CEI EN 62446-3')
        ->and($map['counts'])->toBe(['healthy' => 1, 'hot_spot' => 1, 'bypass_diode' => 1, 'pid_delamination' => 1, 'open_string' => 0])
        ->and($states)->toBe([1 => 'healthy', 2 => 'hot_spot', 3 => 'bypass_diode', 4 => 'pid_delamination'])
        ->and(collect($map['modules'])->firstWhere('position', 1)['defect_id'])->toBeNull()
        ->and(collect($map['modules'])->firstWhere('position', 2)['defect_id'])->not->toBeNull()
        ->and($map['truncated'])->toBeFalse();

    $filtered = $this->getJson(SO_API.'/plants/'.$this->plant->id.'/thermography-map?string_id='.$this->twin['strings']['S2'])->assertOk()->json('data');

    expect($filtered['modules'])->toBe([]);
});

it('imports a CSV report and refuses an unknown defect type with its row', function (): void {
    $csv = "string_code,table_code,module_position_number,defect_type,delta_t_c\nS1,T1,1,hot_spot_delta_t_gt_20c,27.5\nS1,T1,3,junction_box_overheating,14\n";

    $result = $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', ['inspected_on' => '2026-11-20', 'csv' => $csv])->assertCreated()->json('data');

    expect($result['defects'])->toBe(2)->and($result['mapped'])->toBe(2)->and($result['work_orders'])->toBe(2)->and($result['rma_dossiers'])->toBe(2);

    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', ['inspected_on' => '2026-11-21', 'csv' => "string_code,defect_type\nS1,melted\n"])
        ->assertUnprocessable()
        ->assertJsonPath('code', 'thermography_defect_type_invalid')
        ->assertJsonPath('context.row', 1);
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', ['inspected_on' => '2026-11-21'])->assertUnprocessable()->assertJsonValidationErrors(['defects', 'csv']);
});

it('opens the work order of a class 1 anomaly by hand, once', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', soReport())->assertCreated();
    $pid = treasuryInTenant($this->tenant, fn (): Defect => Defect::query()->where('severity', 'iec_class_1')->firstOrFail());

    expect($pid->work_order_id)->toBeNull();

    $order = $this->postJson(SO_API.'/defects/'.$pid->id.'/work-order', ['assigned_to' => 'Crew 3', 'due_date' => '2026-12-10'])->assertCreated()->json('data');

    expect($order['assigned_to'])->toBe('Crew 3')->and($order['due_date'])->toBe('2026-12-10')->and($order['status'])->toBe('open')->and($order['code'])->toStartWith('WO-');

    $this->postJson(SO_API.'/defects/'.$pid->id.'/work-order', [])->assertStatus(409)->assertJsonPath('code', 'defect_work_order_exists');
});

it('generates the RMA dossier on demand and refuses it for an unmapped anomaly and a module out of warranty', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', soReport())->assertCreated();
    $pid = treasuryInTenant($this->tenant, fn (): Defect => Defect::query()->where('severity', 'iec_class_1')->firstOrFail());

    expect($pid->rma_status)->toBe('none');
    $this->postJson(SO_API.'/defects/'.$pid->id.'/rma-dossier', [])->assertOk()->assertJsonPath('data.reference', 'RMA-IT-PV-001-SN-4');
    expect(treasuryInTenant($this->tenant, fn (): string => ModuleSerial::query()->where('serial_number', 'SN-4')->firstOrFail()->rma_status))->toBe('draft');

    $unmapped = treasuryInTenant($this->tenant, fn (): Defect => Defect::query()->where('serial_number', 'UNKNOWN-1')->firstOrFail());
    $this->postJson(SO_API.'/defects/'.$unmapped->id.'/rma-dossier', [])->assertUnprocessable()->assertJsonPath('code', 'defect_not_mapped');

    $bypass = treasuryInTenant($this->tenant, fn (): Defect => Defect::query()->where('defect_type', 'bypass_diode_short_open_substring')->firstOrFail());
    treasuryInTenant($this->tenant, fn () => ModuleSerial::query()->where('serial_number', 'SN-3')->update(['installation_date' => '2000-01-01', 'warranty_years' => 10]));
    $this->postJson(SO_API.'/defects/'.$bypass->id.'/rma-dossier', [])->assertUnprocessable()->assertJsonPath('code', 'module_out_of_warranty');
});

it('moves a work order to done and stamps the completion', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', soReport())->assertCreated();
    $order = treasuryInTenant($this->tenant, fn (): WorkOrder => WorkOrder::query()->where('priority', 'critical')->firstOrFail());

    $this->postJson(SO_API.'/work-orders/'.$order->id.'/status', ['status' => 'in_progress', 'assigned_to' => 'Crew 1'])->assertOk()->assertJsonPath('data.status', 'in_progress')->assertJsonPath('data.assigned_to', 'Crew 1');
    $done = $this->postJson(SO_API.'/work-orders/'.$order->id.'/status', ['status' => 'done'])->assertOk()->json('data');

    expect($done['status'])->toBe('done')->and($done['assigned_to'])->toBe('Crew 1');
    expect(treasuryInTenant($this->tenant, fn (): bool => WorkOrder::query()->findOrFail($order->id)->completed_at !== null))->toBeTrue();
    expect(collect($this->getJson(SO_API.'/work-orders?status=open')->assertOk()->json('data'))->pluck('id')->all())->not->toContain((string) $order->id);
    $this->postJson(SO_API.'/work-orders/'.$order->id.'/status', ['status' => 'exploded'])->assertUnprocessable();
});

it('keeps the anomalies of another company out of reach', function (): void {
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', soReport())->assertCreated();
    $defect = treasuryInTenant($this->tenant, fn (): Defect => Defect::query()->firstOrFail());
    $foreign = treasuryInTenant($this->otherTenant, fn (): PlantTwin => PlantTwin::query()->create(soPlantPayload(['code' => 'FOREIGN-9'])));

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);

    $this->getJson(SO_API.'/defects/'.$defect->id)->assertNotFound();
    $this->postJson(SO_API.'/defects/'.$defect->id.'/work-order', [])->assertNotFound();
    $this->postJson(SO_API.'/plants/'.$this->plant->id.'/inspections/import', soReport())->assertNotFound();
    expect($this->getJson(SO_API.'/plants/'.$foreign->id.'/inspections')->assertOk()->json('data'))->toBe([]);
});
