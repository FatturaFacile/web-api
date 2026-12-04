<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Manufacturing\Models\MfgBom;
use Modules\Manufacturing\Models\MfgBomComponent;
use Modules\Manufacturing\Models\MfgItem;
use Modules\ManufacturingCosting\Domain\Exceptions\ManufacturingCostingException;
use Modules\ManufacturingCosting\Models\StandardCostRollupVersion;

require_once __DIR__.'/ManufacturingCostingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    mfgSetUp($this);
    $this->product = mfgProductSetUp($this);
});

test('the rollup explodes the BOM bottom-up into the standard cost components of the finished good', function (): void {
    $id = mfcRollup($this, ['item_ids' => [$this->product['fg']->id]]);

    $this->getJson(MFC_API."/rollup-versions/{$id}")->assertOk()
        ->assertJsonPath('data.status', 'simulated')
        ->assertJsonPath('data.items_count', 3)
        ->assertJsonPath('data.nodes_count', 5)
        ->assertJsonPath('data.valuation_standard', 'swiss_co_fer17');

    // Per unit of the BOM base quantity (1): material 2 x 10 + 1 x 2, OP10 30 + 6 min and OP20 3 min at 60 / h labor and 30 / h overhead.
    $this->getJson(MFC_API."/rollup-versions/{$id}/items")->assertOk()
        ->assertJsonPath('data.0.item_code', 'FG-PUMP')
        ->assertJsonPath('data.0.is_manufactured', true)
        ->assertJsonPath('data.0.component_material_cost', 22.0)
        ->assertJsonPath('data.0.direct_labor_cost', 39.0)
        ->assertJsonPath('data.0.machine_run_and_setup_cost', 0.0)
        ->assertJsonPath('data.0.subcontracting_cost', 0.0)
        ->assertJsonPath('data.0.manufacturing_overhead_surcharge', 19.5)
        ->assertJsonPath('data.0.co_product_by_product_credit', 0.0)
        ->assertJsonPath('data.0.total_standard_unit_cost', 80.5)
        ->assertJsonPath('data.0.excluded_non_production_cost', 6.44);
});

test('the exploded tree lists the components and the routing operations with their cost center and level', function (): void {
    $id = mfcRollup($this, ['item_ids' => [$this->product['fg']->id]]);

    $nodes = collect($this->getJson(MFC_API."/rollup-versions/{$id}/tree")->assertOk()->json('data'));

    expect($nodes)->toHaveCount(5)
        ->and($nodes->first()['level'])->toBe(0)
        ->and($nodes->first()['node_type'])->toBe('item')
        ->and($nodes->first()['total_standard_unit_cost'])->toBe(80.5)
        ->and($nodes->where('node_type', 'operation'))->toHaveCount(2)
        ->and($nodes->where('node_type', 'operation')->pluck('level')->unique()->all())->toBe([1])
        ->and($nodes->where('node_type', 'operation')->first()['routing_id'])->toBe($this->product['routing_id'])
        ->and($nodes->where('node_type', 'item')->where('level', 1))->toHaveCount(2);
});

test('machine setup and run time are costed at the machine hour rates of the work center', function (): void {
    mfcMachineRates($this->product['wc'], '120', '60');
    $id = mfcRollup($this, ['item_ids' => [$this->product['fg']->id]]);

    // OP10: 30 min setup at 120 / h + 6 min run at 60 / h = 66; OP20: 3 min run = 3.
    $this->getJson(MFC_API."/rollup-versions/{$id}/items")->assertOk()
        ->assertJsonPath('data.0.machine_run_and_setup_cost', 69.0)
        ->assertJsonPath('data.0.total_standard_unit_cost', 149.5);
});

test('a three level BOM rolls the sub-assembly up into its parent with the quantity and scrap of each level', function (): void {
    $sub = mfcSubassembly($this, 'SUB-FRAME', '3');
    $parent = mfgItem($this, 'FG-MACHINE', 'finished_good');
    $bomId = (string) $this->postJson('/api/v1/manufacturing/boms', [
        'mfg_item_id' => $parent->id,
        'name' => 'Machine BOM',
        'components' => [
            ['component_item_id' => $sub['item']->id, 'quantity_per' => '2', 'scrap_percentage' => '10'],
            ['component_item_id' => $this->product['steel']->id, 'quantity_per' => '1'],
        ],
    ])->assertCreated()->json('data.id');
    $this->postJson("/api/v1/manufacturing/boms/{$bomId}/activate")->assertOk();

    $id = mfcRollup($this, ['item_ids' => [$parent->id]]);
    $nodes = collect($this->getJson(MFC_API."/rollup-versions/{$id}/tree")->assertOk()->json('data'))->where('node_type', 'item')->values();

    $subNode = $nodes->firstWhere('item_id', $sub['item']->id);
    $steelUnderParent = $nodes->first(fn (array $node): bool => $node['item_id'] === $this->product['steel']->id && $node['level'] === 1);
    $steelUnderSub = $nodes->first(fn (array $node): bool => $node['item_id'] === $this->product['steel']->id && $node['level'] === 2);

    // The sub-assembly costs 3 steel at 10; the machine costs the scrapped quantity of sub-assemblies plus one steel.
    expect($nodes->max('level'))->toBe(2)
        ->and($subNode['total_standard_unit_cost'])->toBe(30.0)
        ->and($subNode['scrap_factor'])->toBe(0.1)
        ->and($subNode['quantity_per_parent'])->toBeGreaterThanOrEqual(2.0)
        ->and($steelUnderSub['quantity_per_parent'])->toBe(3.0)
        ->and($nodes->first()['total_standard_unit_cost'])->toBe(round($subNode['quantity_per_parent'] * 30.0 + $steelUnderParent['quantity_per_parent'] * 10.0, 6));
});

test('a circular bill of materials is refused with the item path of the cycle', function (): void {
    $a = mfgItem($this, 'CY-A', 'finished_good');
    $b = mfgItem($this, 'CY-B', 'subassembly');
    $bomA = (string) $this->postJson('/api/v1/manufacturing/boms', ['mfg_item_id' => $a->id, 'name' => 'A', 'components' => [['component_item_id' => $b->id, 'quantity_per' => '1']]])->assertCreated()->json('data.id');
    $bomB = (string) $this->postJson('/api/v1/manufacturing/boms', ['mfg_item_id' => $b->id, 'name' => 'B', 'components' => [['component_item_id' => $this->product['steel']->id, 'quantity_per' => '1']]])->assertCreated()->json('data.id');
    $this->postJson("/api/v1/manufacturing/boms/{$bomB}/activate")->assertOk();
    $this->postJson("/api/v1/manufacturing/boms/{$bomA}/activate")->assertOk();

    // The API refuses to close the loop, so the component that does is written straight into the BOM of B.
    MfgBomComponent::create([
        'tenant_id' => $this->tenant->id, 'bom_id' => $bomB, 'component_item_id' => $a->id, 'sequence' => 99, 'quantity_per' => '1', 'uom' => 'ea',
        'scrap_percentage' => '0', 'yield_percentage' => '100', 'is_phantom' => false, 'issue_method' => 'backflush', 'fixed_scrap_quantity' => '0',
    ]);

    $this->postJson(MFC_API.'/rollup-versions', mfcRollupPayload(['item_ids' => [$a->id]]))
        ->assertUnprocessable()
        ->assertJsonPath('code', 'circular_bom')
        ->assertJsonPath('context.cycle', ['CY-A', 'CY-B', 'CY-A']);

    expect(StandardCostRollupVersion::query()->count())->toBe(0)->and(MfgBom::query()->count())->toBeGreaterThanOrEqual(2);
});

test('a simulated version is recalculated in place and its code is unique in the company', function (): void {
    $id = mfcRollup($this, ['item_ids' => [$this->product['fg']->id]]);

    $this->postJson(MFC_API.'/rollup-versions', mfcRollupPayload())->assertUnprocessable()->assertJsonValidationErrors(['code']);

    mfcMachineRates($this->product['wc'], '120', '60');
    $this->putJson(MFC_API."/rollup-versions/{$id}", [
        'name' => 'Recalculated', 'fiscal_year' => (int) now()->year, 'effective_from' => now()->startOfYear()->toDateString(), 'valuation_standard' => 'italian_oic13_tuir',
        'item_ids' => [$this->product['fg']->id],
    ])->assertOk()->assertJsonPath('data.name', 'Recalculated')->assertJsonPath('data.valuation_standard', 'italian_oic13_tuir');

    $this->getJson(MFC_API."/rollup-versions/{$id}/items")->assertOk()->assertJsonPath('data.0.total_standard_unit_cost', 149.5)->assertJsonCount(3, 'data');
});

test('freezing a version makes it the active standard, publishes the unit costs to the items and locks it', function (): void {
    $id = mfcRollup($this, ['item_ids' => [$this->product['fg']->id]]);

    $this->postJson(MFC_API."/rollup-versions/{$id}/freeze")->assertOk()->assertJsonPath('data.status', 'frozen_active');

    $fg = MfgItem::query()->find($this->product['fg']->id);
    expect($fg->standard_cost)->toBe('80.5000')->and($fg->standard_material_cost)->toBe('22.0000')->and($fg->standard_labor_cost)->toBe('39.0000')->and($fg->standard_overhead_cost)->toBe('19.5000');

    // Immutable: no recalculation, no deletion, no second freeze.
    $this->putJson(MFC_API."/rollup-versions/{$id}", ['name' => 'Again', 'fiscal_year' => (int) now()->year, 'effective_from' => now()->startOfYear()->toDateString(), 'valuation_standard' => 'swiss_co_fer17'])
        ->assertConflict()->assertJsonPath('code', 'version_frozen');
    $this->deleteJson(MFC_API."/rollup-versions/{$id}")->assertConflict()->assertJsonPath('code', 'version_frozen');
    $this->postJson(MFC_API."/rollup-versions/{$id}/freeze")->assertConflict()->assertJsonPath('code', 'version_frozen');

    expect(fn () => StandardCostRollupVersion::query()->find($id)->update(['name' => 'Tampered']))->toThrow(ManufacturingCostingException::class);
});

test('only one frozen version can be active in a fiscal year or over an overlapping period', function (): void {
    $first = mfcRollup($this, ['item_ids' => [$this->product['fg']->id]]);
    $this->postJson(MFC_API."/rollup-versions/{$first}/freeze")->assertOk();

    $sameYear = mfcRollup($this, ['code' => 'STD-B', 'item_ids' => [$this->product['fg']->id]]);
    $this->postJson(MFC_API."/rollup-versions/{$sameYear}/freeze")->assertConflict()->assertJsonPath('code', 'active_version_exists');

    $overlapping = mfcRollup($this, ['code' => 'STD-C', 'fiscal_year' => (int) now()->year + 1, 'effective_from' => now()->startOfYear()->addMonth()->toDateString(), 'effective_to' => null, 'item_ids' => [$this->product['fg']->id]]);
    $this->postJson(MFC_API."/rollup-versions/{$overlapping}/freeze")->assertConflict()->assertJsonPath('code', 'active_version_exists');

    // Archiving the active one frees the period.
    $this->postJson(MFC_API."/rollup-versions/{$first}/archive")->assertOk()->assertJsonPath('data.status', 'archived');
    $this->postJson(MFC_API."/rollup-versions/{$sameYear}/freeze")->assertOk()->assertJsonPath('data.status', 'frozen_active');
});

test('an empty version cannot be frozen', function (): void {
    $id = (string) $this->postJson(MFC_API.'/rollup-versions', mfcRollupPayload(['item_ids' => [mfgItem($this, 'LONELY', 'raw_material', '5')->id]]))->assertCreated()->json('data.id');
    StandardCostRollupVersion::query()->whereKey($id)->update(['items_count' => 0]);

    $this->postJson(MFC_API."/rollup-versions/{$id}/freeze")->assertUnprocessable()->assertJsonPath('code', 'version_not_calculated');
});

test('the rollup versions of a company are invisible to another company', function (): void {
    $id = mfcRollup($this, ['item_ids' => [$this->product['fg']->id]]);

    mfgActAs($this, mfgUser($this, 'owner', $this->otherTenant), $this->otherTenant);

    $this->getJson(MFC_API.'/rollup-versions')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(MFC_API."/rollup-versions/{$id}")->assertNotFound();
    $this->postJson(MFC_API."/rollup-versions/{$id}/freeze")->assertNotFound();
});

test('reading needs the module access, writing finance or operations and freezing finance only', function (): void {
    $id = mfcRollup($this, ['item_ids' => [$this->product['fg']->id]]);

    mfgActAs($this, $this->member);
    $this->getJson(MFC_API.'/rollup-versions')->assertForbidden();

    mfgActAs($this, $this->production);
    $this->getJson(MFC_API.'/rollup-versions')->assertOk();
    $this->postJson(MFC_API.'/rollup-versions', mfcRollupPayload(['code' => 'NOPE']))->assertForbidden();

    mfgActAs($this, mfgUser($this, 'operations_manager'));
    $this->postJson(MFC_API.'/rollup-versions', mfcRollupPayload(['code' => 'OPS', 'item_ids' => [$this->product['fg']->id]]))->assertCreated();
    $this->postJson(MFC_API."/rollup-versions/{$id}/freeze")->assertForbidden();

    mfgActAs($this, $this->reader);
    $this->postJson(MFC_API."/rollup-versions/{$id}/freeze")->assertOk();
});
