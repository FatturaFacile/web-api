<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Inventory\Models\Warehouse;
use Modules\Inventory\Models\WarehouseBin;

uses(RefreshDatabase::class);

require_once __DIR__.'/enterprise_fixtures.php';

beforeEach(fn () => enterpriseSetUp());

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * @return list<array<string, mixed>>
 */
function mapBins(array $map): array
{
    $bins = [];

    foreach ($map['zones'] as $zone) {
        foreach ($zone['aisles'] as $aisle) {
            foreach ($aisle['racks'] as $rack) {
                foreach ($rack['levels'] as $level) {
                    foreach ($level['bins'] as $bin) {
                        $bins[] = $bin;
                    }
                }
            }
        }
    }

    return $bins;
}

test('the occupancy map colours bins by their utilisation and keeps their 3D coordinates', function (): void {
    $empty = enterpriseBin(['max_weight_kg' => 100, 'coord_x' => 1, 'coord_y' => 2, 'coord_z' => 3, 'level_number' => 2]);
    $half = enterpriseBin(['max_weight_kg' => 40]);
    $full = enterpriseBin(['max_weight_kg' => 20]);
    $locked = enterpriseBin(['is_locked' => true, 'block_reason' => 'Damaged rack']);
    $item = enterpriseItem();
    wmsReceive($half, $item, '10');
    wmsReceive($full, $item, '10');

    $map = $this->getJson("/api/v1/wms/warehouses/{$this->warehouse->id}/map")->assertOk()->assertJsonPath('data.metric', 'occupancy')->json('data');
    $bins = collect(mapBins($map))->keyBy('id');

    expect($bins[$empty->id]['bucket'])->toBe('empty')
        ->and($bins[$empty->id]['coord_z'])->toEqual(3.0)
        ->and($bins[$half->id]['bucket'])->toBe('medium')
        ->and($bins[$half->id]['occupancy_pct'])->toEqual(50.0)
        ->and($bins[$full->id]['bucket'])->toBe('full')
        ->and($bins[$locked->id]['bucket'])->toBe('blocked')
        ->and($map['summary']['bins'])->toBe(4)
        ->and($map['summary']['blocked_bins'])->toBe(1)
        ->and($map['summary']['occupied_bins'])->toBe(2);
});

test('the ABC, temperature and blocked lenses bucket the bins by their own attributes', function (): void {
    $a = enterpriseBin(['abc_velocity_class' => 'A', 'min_temp_c' => -25, 'max_temp_c' => -18]);
    $b = enterpriseBin(['abc_velocity_class' => 'B', 'min_temp_c' => 2, 'max_temp_c' => 8]);
    $none = enterpriseBin();
    $locked = enterpriseBin(['is_locked' => true]);

    $abc = collect(mapBins($this->getJson("/api/v1/wms/warehouses/{$this->warehouse->id}/map?metric=abc")->json('data')))->keyBy('id');
    $temperature = collect(mapBins($this->getJson("/api/v1/wms/warehouses/{$this->warehouse->id}/map?metric=temperature")->json('data')))->keyBy('id');
    $blocked = collect(mapBins($this->getJson("/api/v1/wms/warehouses/{$this->warehouse->id}/map?metric=blocked")->json('data')))->keyBy('id');

    expect($abc[$a->id]['bucket'])->toBe('A')->and($abc[$b->id]['bucket'])->toBe('B')->and($abc[$none->id]['bucket'])->toBe('none')
        ->and($temperature[$a->id]['bucket'])->toBe('frozen')->and($temperature[$b->id]['bucket'])->toBe('chilled')->and($temperature[$none->id]['bucket'])->toBe('none')
        ->and($blocked[$locked->id]['bucket'])->toBe('blocked')->and($blocked[$none->id]['bucket'])->toBe('free');
});

test('an unknown lens is refused', function (): void {
    $this->getJson("/api/v1/wms/warehouses/{$this->warehouse->id}/map?metric=colour")->assertUnprocessable();
});

test('the map of a warehouse of another company is not found', function (): void {
    $other = wmsInOtherTenant(fn (): string => (string) Warehouse::factory()->create()->id);

    $this->getJson("/api/v1/wms/warehouses/$other/map")->assertNotFound();
});

test('the overview counts space, units, shipments and the carrier cut-offs', function (): void {
    $bin = enterpriseBin(['max_handling_units' => 2]);
    enterpriseUnit($bin);
    enterpriseService(enterpriseCarrier(), ['cutoff_time' => '23:59']);

    $data = $this->getJson("/api/v1/wms/enterprise/overview?warehouse_id={$this->warehouse->id}&days=3")->assertOk()->json('data');

    expect($data['warehouse']['id'])->toBe($this->warehouse->id)
        ->and($data['space']['bins'])->toBe(1)
        ->and($data['space']['average_occupancy_pct'])->toEqual(50.0)
        ->and($data['load_units']['created'])->toBe(1)
        ->and($data['shipments']['draft'])->toBe(0)
        ->and($data['open_tasks'])->toHaveKeys(['putaway', 'pick', 'replenish', 'count', 'move'])
        ->and($data['cutoffs'])->toHaveCount(1)
        ->and($data['cutoffs'][0]['cutoff_time'])->toBe('23:59')
        ->and($data['dispatch_trend'])->toHaveCount(3);
});

test('the bulk generator stores levels, bays, physical limits and temperature on the bins', function (): void {
    $this->postJson("/api/v1/inventory/warehouses/{$this->warehouse->id}/locations/bulk", [
        'zone_code' => 'COLD', 'zone_type' => 'cold', 'aisles' => 1, 'racks' => 1, 'shelves' => 2, 'bins' => 2,
        'max_weight_kg' => 800, 'storage_type' => 'flow_rack', 'min_temp_c' => 2, 'max_temp_c' => 8, 'abc_velocity_class' => 'A', 'max_handling_units' => 1,
    ])->assertSuccessful();

    $bins = WarehouseBin::query()->where('barcode', 'like', '%-COLD-%')->get();

    expect($bins)->toHaveCount(4)
        ->and($bins->pluck('level_number')->unique()->sort()->values()->all())->toBe([1, 2])
        ->and($bins->first()->storage_type)->toBe('flow_rack')
        ->and((float) $bins->first()->min_temp_c)->toBe(2.0)
        ->and($bins->first()->abc_velocity_class)->toBe('A')
        ->and($bins->first()->max_handling_units)->toBe(1);
});
