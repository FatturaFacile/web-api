<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Modules\EyewearManufacturing\Events\ProductionLotLaunched;
use Modules\EyewearManufacturing\Events\StageCompleted;

require_once __DIR__.'/EyewearSupport.php';

uses(RefreshDatabase::class);

/**
 * @return array{model: string, colorways: array<string, string>, calibers: array<string, string>, variants: list<array<string, mixed>>}
 */
function ewLotCatalog(object $test): array
{
    $catalog = ewCatalog($test);
    ewStandardBom($test, $catalog['model'], $catalog['colorways']);

    return $catalog;
}

/**
 * @param  array<string, mixed>  $catalog
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function ewLotPayload(array $catalog, array $overrides = []): array
{
    return array_merge(['model_id' => $catalog['model'], 'colorway_id' => $catalog['colorways']['C01'], 'caliber_id' => $catalog['calibers']['52□18-145'], 'quantity' => 100], $overrides);
}

// --- Bill of materials ---------------------------------------------------------------------------------------------------------------------

test('the bill of materials matrix maps the sheet to its colorway and keeps the neutral components for every combination', function (): void {
    ewSetUp($this);
    $catalog = ewLotCatalog($this);

    $cells = collect($this->getJson(EW_API.'/models/'.$catalog['model'].'/bom-matrix')->assertOk()->json('data.cells'));
    expect($cells)->toHaveCount(4);

    $black = $cells->first(fn (array $cell): bool => $cell['colorway_id'] === $catalog['colorways']['C01'] && $cell['caliber_id'] === $catalog['calibers']['52□18-145']);
    $havana = $cells->first(fn (array $cell): bool => $cell['colorway_id'] === $catalog['colorways']['C02'] && $cell['caliber_id'] === $catalog['calibers']['52□18-145']);
    expect(collect($black['components'])->pluck('component_code')->sort()->values()->all())->toBe(['CASE-BRANDED', 'HINGE-FLEX', 'MAZZ-M1001'])
        ->and(collect($havana['components'])->pluck('component_code')->sort()->values()->all())->toBe(['CASE-BRANDED', 'HINGE-FLEX']);
});

test('a mapped rule of a colorway replaces the neutral sheet for it', function (): void {
    ewSetUp($this);
    $catalog = ewLotCatalog($this);
    ewBomRule($this, $catalog['model'], ['component_type' => 'ACETATE_SHEET', 'component_code' => 'MAZZ-GENERIC', 'thickness_mm' => 4, 'quantity_per_unit' => 0.02, 'yield_factor' => 0.5, 'stock_on_hand' => 10]);

    $cells = collect($this->getJson(EW_API.'/models/'.$catalog['model'].'/bom-matrix')->assertOk()->json('data.cells'));
    $black = $cells->first(fn (array $cell): bool => $cell['colorway_id'] === $catalog['colorways']['C01']);
    $havana = $cells->first(fn (array $cell): bool => $cell['colorway_id'] === $catalog['colorways']['C02']);
    expect(collect($black['components'])->where('component_type', 'ACETATE_SHEET')->pluck('component_code')->all())->toBe(['MAZZ-M1001'])
        ->and(collect($havana['components'])->where('component_type', 'ACETATE_SHEET')->pluck('component_code')->all())->toBe(['MAZZ-GENERIC']);
});

test('a rule only accepts a colorway and caliber of its own model', function (): void {
    ewSetUp($this);
    $catalog = ewLotCatalog($this);
    $other = ewCatalog($this, ['code' => 'OTH-01']);

    $this->postJson(EW_API.'/models/'.$catalog['model'].'/bom-rules', ['component_type' => 'HINGE', 'component_code' => 'X', 'quantity_per_unit' => 1, 'colorway_id' => $other['colorways']['C01']])
        ->assertNotFound()->assertJsonPath('code', 'colorway_not_found');
});

// --- Explosion and launch ------------------------------------------------------------------------------------------------------------------

test('the explosion enlarges the start quantity by the physiological scrap and divides the sheet by the nesting yield', function (): void {
    ewSetUp($this);
    $catalog = ewLotCatalog($this);

    $result = $this->postJson(EW_API.'/lots/explode', ewLotPayload($catalog))->assertOk()->json('data');
    $start = $result['quantity_start'];
    $requirements = collect($result['requirements'])->keyBy('component_code');

    expect($start)->toBeGreaterThan(100)->toBeLessThan(130)
        ->and($requirements['MAZZ-M1001']['required'])->toBe((int) ceil(round($start * 0.02 / 0.62, 6)))
        ->and($requirements['MAZZ-M1001']['thickness_mm'])->toEqual(6)
        ->and($requirements['HINGE-FLEX']['required'])->toBe($start * 2)
        ->and($result['shortfalls'])->toBe([])
        ->and($result['lot'])->toBeNull()
        ->and($result['eta'])->toBe('2027-03-23')
        ->and($result['stages'])->toHaveCount(7)
        ->and($result['stages'][0]['stage'])->toBe('CNC_MILLING')
        ->and($result['stages'][0]['quantity_in'])->toBe($start);
    $this->getJson(EW_API.'/lots')->assertOk()->assertJsonCount(0, 'data');
});

test('a lot is launched with its chained stages, a reference, the first stage running and the ETA on the variants', function (): void {
    ewSetUp($this);
    Event::fake([ProductionLotLaunched::class]);
    $catalog = ewLotCatalog($this);

    $lot = $this->postJson(EW_API.'/lots', ewLotPayload($catalog))
        ->assertCreated()
        ->assertJsonPath('data.reference', 'LOT-2027-0001')
        ->assertJsonPath('data.status', 'IN_PRODUCTION')
        ->assertJsonPath('data.current_stage', 'CNC_MILLING')
        ->assertJsonPath('data.eta', '2027-03-23')
        ->assertJsonPath('data.stages.0.status', 'IN_PROGRESS')
        ->assertJsonPath('data.stages.1.status', 'PENDING')
        ->assertJsonCount(7, 'data.stages')
        ->json('data');

    expect($lot['stages'][0]['quantity_in'])->toBe($lot['quantity_start'])->and($lot['stages'][6]['stage'])->toBe('LASER_MARKING_QC');
    Event::assertDispatched(ProductionLotLaunched::class, fn (ProductionLotLaunched $event): bool => $event->quantity === 100 && $event->reference === 'LOT-2027-0001');

    $variants = collect($this->getJson(EW_API.'/variants?model_id='.$catalog['model'])->json('data'));
    expect($variants->firstWhere('id', ewVariant($catalog['variants'], 'C01', '52□18-145')['id'])['next_lot_eta'])->toBe('2027-03-23')
        ->and($variants->firstWhere('id', ewVariant($catalog['variants'], 'C02', '52□18-145')['id'])['next_lot_eta'])->toBeNull();
    $this->postJson(EW_API.'/lots', ewLotPayload($catalog))->assertCreated()->assertJsonPath('data.reference', 'LOT-2027-0002');
});

test('a launch with insufficient raw material is refused unless the shortfall is accepted', function (): void {
    ewSetUp($this);
    $catalog = ewLotCatalog($this);
    ewBomRule($this, $catalog['model'], ['component_type' => 'CORE_WIRE', 'component_code' => 'CORE-LOW', 'quantity_per_unit' => 2, 'stock_on_hand' => 1]);

    $this->postJson(EW_API.'/lots', ewLotPayload($catalog))->assertStatus(422)->assertJsonPath('code', 'material_shortfall');
    $this->getJson(EW_API.'/lots')->assertOk()->assertJsonCount(0, 'data');

    $shortfalls = $this->postJson(EW_API.'/lots/explode', ewLotPayload($catalog))->assertOk()->json('data.shortfalls');
    expect($shortfalls)->toHaveCount(1)->and($shortfalls[0]['component_code'])->toBe('CORE-LOW')->and($shortfalls[0]['shortfall'])->toBeGreaterThan(0);
    $this->postJson(EW_API.'/lots', ewLotPayload($catalog, ['allow_shortfall' => true]))->assertCreated()->assertJsonCount(1, 'data.shortfalls');
});

test('a model without bill of materials for the combination cannot be launched', function (): void {
    ewSetUp($this);
    $catalog = ewCatalog($this);

    $this->postJson(EW_API.'/lots', ewLotPayload($catalog))->assertStatus(422)->assertJsonPath('code', 'bom_empty');
});

test('a lot may run through a subset of the stages and rejects a repeated one', function (): void {
    ewSetUp($this);
    $catalog = ewLotCatalog($this);

    $this->postJson(EW_API.'/lots', ewLotPayload($catalog, ['stages' => [['stage' => 'LASER_MARKING_QC'], ['stage' => 'CNC_MILLING']]]))
        ->assertCreated()
        ->assertJsonCount(2, 'data.stages')
        ->assertJsonPath('data.stages.0.stage', 'CNC_MILLING')
        ->assertJsonPath('data.stages.1.stage', 'LASER_MARKING_QC');
    $this->postJson(EW_API.'/lots', ewLotPayload($catalog, ['stages' => [['stage' => 'CNC_MILLING'], ['stage' => 'CNC_MILLING']]]))->assertStatus(422)->assertJsonPath('code', 'invalid_stage');
});

// --- Subcontracting chain ------------------------------------------------------------------------------------------------------------------

/**
 * A lot milled by workshop A, tumbled and laser marked by workshop B.
 *
 * @return array{lot: array<string, mixed>, catalog: array<string, mixed>, a: string, b: string}
 */
function ewChainLot(object $test): array
{
    $catalog = ewLotCatalog($test);
    $a = (string) ewWorkshop($test, 'Pantografia Alfa')->id;
    $b = (string) ewWorkshop($test, 'Finiture Beta')->id;
    $lot = $test->postJson(EW_API.'/lots', ewLotPayload($catalog, ['stages' => [
        ['stage' => 'CNC_MILLING', 'subcontractor_contact_id' => $a],
        ['stage' => 'TUMBLING', 'subcontractor_contact_id' => $b],
        ['stage' => 'LASER_MARKING_QC', 'subcontractor_contact_id' => $b],
    ]]))->assertCreated()->json('data');

    return ['lot' => $lot, 'catalog' => $catalog, 'a' => $a, 'b' => $b];
}

test('frames moving from one workshop directly to the next travel on a triangulation delivery note', function (): void {
    ewSetUp($this);
    Event::fake([StageCompleted::class]);
    $chain = ewChainLot($this);
    $lot = $chain['lot'];
    $in = $lot['quantity_start'];

    $response = $this->postJson(EW_API.'/lots/'.$lot['id'].'/transfer', ['stage_id' => $lot['stages'][0]['id'], 'quantity_out' => $in - 6])
        ->assertOk()
        ->assertJsonPath('data.transfer.ddt_type', 'TRIANGULATION')
        ->assertJsonPath('data.transfer.ddt_number', 'DDT-TR-2027-0001')
        ->assertJsonPath('data.transfer.from_contact_id', $chain['a'])
        ->assertJsonPath('data.transfer.to_contact_id', $chain['b'])
        ->assertJsonPath('data.transfer.scrap_quantity', 6)
        ->assertJsonPath('data.stage.status', 'DONE')
        ->assertJsonPath('data.next_stage.status', 'IN_PROGRESS')
        ->assertJsonPath('data.next_stage.quantity_in', $in - 6)
        ->assertJsonPath('data.over_scrap', false)
        ->assertJsonPath('data.lot.current_stage', 'TUMBLING');
    Event::assertDispatched(StageCompleted::class, fn (StageCompleted $event): bool => $event->stage === 'CNC_MILLING' && $event->scrap === 6);

    $ddt = $this->get(EW_API.'/transfers/'.$response->json('data.transfer.id').'/ddt?format=html')->assertOk();
    expect($ddt->getContent())->toContain('DDT-TR-2027-0001')->toContain('Pantografia Alfa')->toContain('Finiture Beta');

    $wip = collect($this->getJson(EW_API.'/work-in-progress')->assertOk()->json('data'));
    expect($wip->firstWhere('subcontractor_id', $chain['b'])['pieces'])->toBe($in - 6)->and($wip->firstWhere('subcontractor_name', 'Finiture Beta')['stages'][0]['stage'])->toBe('TUMBLING');
});

test('the same workshop keeping the frames needs no document and the last stage returns them to the house with the scrap variance flagged', function (): void {
    ewSetUp($this);
    $chain = ewChainLot($this);
    $lot = $chain['lot'];
    $in = $lot['quantity_start'];
    $this->postJson(EW_API.'/lots/'.$lot['id'].'/transfer', ['stage_id' => $lot['stages'][0]['id'], 'quantity_out' => $in - 6])->assertOk();

    $second = $this->postJson(EW_API.'/lots/'.$lot['id'].'/transfer', ['stage_id' => $lot['stages'][1]['id'], 'quantity_out' => $in - 7])
        ->assertOk()
        ->assertJsonPath('data.transfer.ddt_type', 'NONE')
        ->assertJsonPath('data.transfer.ddt_number', null)
        ->json('data');
    $good = $second['next_stage']['quantity_in'];

    $final = $this->postJson(EW_API.'/lots/'.$lot['id'].'/transfer', ['stage_id' => $lot['stages'][2]['id'], 'quantity_out' => $good - 10])
        ->assertOk()
        ->assertJsonPath('data.transfer.ddt_type', 'RETURN_TO_HOUSE')
        ->assertJsonPath('data.transfer.ddt_number', 'DDT-RT-2027-0001')
        ->assertJsonPath('data.over_scrap', true)
        ->assertJsonPath('data.stage.scrap_alert', true)
        ->assertJsonPath('data.next_stage', null)
        ->assertJsonPath('data.lot.status', 'COMPLETED')
        ->assertJsonPath('data.lot.quantity_good', $good - 10)
        ->assertJsonPath('data.lot.quantity_scrap', 6 + 1 + 10)
        ->assertJsonPath('data.lot.current_stage', null);
    expect($final->json('data.stage.scrap_variance'))->toBeGreaterThan(1.5);

    $variants = collect($this->getJson(EW_API.'/variants?model_id='.$chain['catalog']['model'])->json('data'));
    $black = $variants->firstWhere('id', ewVariant($chain['catalog']['variants'], 'C01', '52□18-145')['id']);
    expect($black['stock_on_hand'])->toBe($good - 10)->and($black['next_lot_eta'])->toBeNull()->and($black['availability'])->toBe('READY_TO_SHIP');
    $this->postJson(EW_API.'/lots/'.$lot['id'].'/transfer', ['stage_id' => $lot['stages'][2]['id'], 'quantity_out' => 1])->assertStatus(422)->assertJsonPath('code', 'lot_closed');
});

test('the quantities of a stage must add up and only the stage in progress can be completed', function (): void {
    ewSetUp($this);
    $chain = ewChainLot($this);
    $lot = $chain['lot'];

    $this->postJson(EW_API.'/lots/'.$lot['id'].'/transfer', ['stage_id' => $lot['stages'][0]['id'], 'quantity_out' => 5, 'scrap_quantity' => 1])->assertStatus(422)->assertJsonPath('code', 'quantity_mismatch');
    $this->postJson(EW_API.'/lots/'.$lot['id'].'/transfer', ['stage_id' => $lot['stages'][1]['id'], 'quantity_out' => 5])->assertStatus(422)->assertJsonPath('code', 'stage_not_active');
    $this->getJson(EW_API.'/lots/'.$lot['id'])->assertOk()->assertJsonPath('data.stages.0.status', 'IN_PROGRESS');
});

test('the next workshop can be chosen while handing the frames over', function (): void {
    ewSetUp($this);
    $chain = ewChainLot($this);
    $lot = $chain['lot'];
    $c = (string) ewWorkshop($this, 'Lucidatura Gamma')->id;

    $this->postJson(EW_API.'/lots/'.$lot['id'].'/transfer', ['stage_id' => $lot['stages'][0]['id'], 'quantity_out' => $lot['quantity_start'] - 3, 'next_subcontractor_contact_id' => $c, 'direct' => false])
        ->assertOk()
        ->assertJsonPath('data.transfer.ddt_type', 'RETURN_TO_HOUSE')
        ->assertJsonPath('data.transfer.to_contact_id', $c)
        ->assertJsonPath('data.next_stage.subcontractor_contact_id', $c);
});

test('the laser job lists the temple strings of the lot in CSV, JSON and XML', function (): void {
    ewSetUp($this);
    $chain = ewChainLot($this);
    $lot = $chain['lot'];
    $left = 'Demo Eyewear | Aurora | Glossy Black | 52□18-145 | CE | UKCA | Made in Italy';

    $csv = $this->get(EW_API.'/lots/'.$lot['id'].'/laser-export?format=CSV')->assertOk();
    expect($csv->getContent())->toContain('left_temple')->toContain($left)->toContain('LOT-2027-0001');
    $this->get(EW_API.'/lots/'.$lot['id'].'/laser-export?format=JSON')->assertOk()->assertJsonPath('lot', 'LOT-2027-0001')->assertJsonPath('jobs.0.left_temple', $left)->assertJsonPath('jobs.0.right_temple', 'Demo Eyewear | Aurora | C01')->assertJsonPath('jobs.0.quantity', 100);
    expect($this->get(EW_API.'/lots/'.$lot['id'].'/laser-export?format=XML')->assertOk()->getContent())->toContain('<laserJob lot="LOT-2027-0001">')->toContain('<right_temple>');
    $this->get(EW_API.'/lots/'.$lot['id'].'/laser-export?format=DXF')->assertStatus(422)->assertJsonPath('code', 'laser_format_invalid');
});

test('a model with a production lot cannot be deleted and the lots of another company are unreachable', function (): void {
    ewSetUp($this);
    $chain = ewChainLot($this);

    $this->deleteJson(EW_API.'/models/'.$chain['catalog']['model'])->assertStatus(422)->assertJsonPath('code', 'model_in_use');

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->getJson(EW_API.'/lots/'.$chain['lot']['id'])->assertNotFound();
    $this->getJson(EW_API.'/lots')->assertOk()->assertJsonCount(0, 'data');
});
