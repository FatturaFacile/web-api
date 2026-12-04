<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;

require_once __DIR__.'/EamSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    eamSetUp($this);
    eamFreeze('2027-03-01 09:00:00');
    $this->assetId = eamAsset($this, 'SP-1');
});

afterEach(function (): void {
    eamThaw();
});

it('configures a critical spare part and shows its stock', function (): void {
    $response = $this->postJson(EAM_API.'/mro-spares', [
        'asset_id' => $this->assetId,
        'warehouse_item_id' => (string) $this->product->id,
        'min_stock_threshold' => 8,
        'reorder_qty' => 25,
        'lead_time_days' => 10,
    ])->assertCreated();

    $response->assertJsonPath('data.asset_id', $this->assetId)
        ->assertJsonPath('data.asset_code', 'SP-1')
        ->assertJsonPath('data.warehouse_item_id', (string) $this->product->id)
        ->assertJsonPath('data.sku', 'EAM-BEARING')
        ->assertJsonPath('data.item_name', 'Product EAM-BEARING')
        ->assertJsonPath('data.min_stock_threshold', 8.0)
        ->assertJsonPath('data.reorder_qty', 25.0)
        ->assertJsonPath('data.lead_time_days', 10)
        ->assertJsonPath('data.is_critical_spare', true)
        ->assertJsonPath('data.on_hand', 20.0)
        ->assertJsonPath('data.reserved_qty', 0.0)
        ->assertJsonPath('data.available_qty', 20.0)
        ->assertJsonPath('data.health', 'ok')
        ->assertJsonPath('data.reorder_status', 'none');
});

it('defaults the reorder data and the critical flag', function (): void {
    $this->postJson(EAM_API.'/mro-spares', ['asset_id' => $this->assetId, 'warehouse_item_id' => (string) $this->product->id, 'min_stock_threshold' => 3])->assertCreated()
        ->assertJsonPath('data.reorder_qty', 0.0)
        ->assertJsonPath('data.lead_time_days', 0)
        ->assertJsonPath('data.is_critical_spare', true);
});

it('refuses the same spare part twice on the same asset', function (): void {
    eamSpare($this, $this->assetId);

    $response = $this->postJson(EAM_API.'/mro-spares', ['asset_id' => $this->assetId, 'warehouse_item_id' => (string) $this->product->id, 'min_stock_threshold' => 2]);
    eamAssertProblem($response, 409, 'spare_already_configured');
    expect($response->json('detail'))->toBe(eamText($this, 'EAM.ERR.spare_already_configured'));

    // Another asset can have the same part.
    $other = eamAsset($this, 'SP-2');
    $this->postJson(EAM_API.'/mro-spares', ['asset_id' => $other, 'warehouse_item_id' => (string) $this->product->id, 'min_stock_threshold' => 2])->assertCreated();
});

it('validates the spare part payload', function (): void {
    $this->postJson(EAM_API.'/mro-spares', [])->assertStatus(422)->assertJsonValidationErrors(['asset_id', 'warehouse_item_id', 'min_stock_threshold']);
    $this->postJson(EAM_API.'/mro-spares', ['asset_id' => $this->assetId, 'warehouse_item_id' => (string) $this->product->id, 'min_stock_threshold' => -1])->assertStatus(422)->assertJsonValidationErrors(['min_stock_threshold']);
    $this->postJson(EAM_API.'/mro-spares', ['asset_id' => $this->assetId, 'warehouse_item_id' => 'bearing', 'min_stock_threshold' => 1])->assertStatus(422)->assertJsonValidationErrors(['warehouse_item_id']);
    $this->postJson(EAM_API.'/mro-spares', ['asset_id' => (string) Str::uuid(), 'warehouse_item_id' => (string) $this->product->id, 'min_stock_threshold' => 1])->assertNotFound();
});

it('classifies the stock as ok, low or out', function (): void {
    $spare = eamSpare($this, $this->assetId, ['min_stock_threshold' => 8]);
    $health = fn (): array => collect($this->getJson(EAM_API.'/mro-spares')->assertOk()->json('data'))->firstWhere('id', $spare);

    expect($health()['health'])->toBe('ok')->and($health()['reorder_status'])->toBe('none');

    // At the minimum is already "low": the reorder point.
    eamLowerStockTo($this, 8);
    expect($health()['on_hand'])->toBe(8.0)->and($health()['available_qty'])->toBe(8.0)->and($health()['health'])->toBe('low')->and($health()['reorder_status'])->toBe('reorder_needed');

    eamLowerStockTo($this, 3);
    expect($health()['health'])->toBe('low');

    eamLowerStockTo($this, 0);
    expect($health()['on_hand'])->toBe(0.0)->and($health()['available_qty'])->toBe(0.0)->and($health()['health'])->toBe('out')->and($health()['reorder_status'])->toBe('reorder_needed');
});

it('subtracts the quantity reserved by open work orders from the available stock', function (): void {
    $spare = eamSpare($this, $this->assetId, ['min_stock_threshold' => 8]);
    eamPlan($this, $this->assetId, ['calendar_interval_days' => 1, 'required_spare_parts_kit' => eamKit($this, 15)]);

    eamFreeze('2027-03-02 09:00:00');
    $orderId = (string) $this->postJson(EAM_API.'/preventive-plans/evaluate')->assertOk()->assertJsonCount(1, 'data.generated')->json('data.generated.0.id');

    $row = collect($this->getJson(EAM_API.'/mro-spares')->assertOk()->json('data'))->firstWhere('id', $spare);
    expect($row['on_hand'])->toBe(20.0)->and($row['reserved_qty'])->toBe(15.0)->and($row['available_qty'])->toBe(5.0)->and($row['health'])->toBe('low');

    // The reservation goes away when the order does.
    $this->postJson(EAM_API."/work-orders/{$orderId}/cancel")->assertOk();
    $row = collect($this->getJson(EAM_API.'/mro-spares')->assertOk()->json('data'))->firstWhere('id', $spare);
    expect($row['reserved_qty'])->toBe(0.0)->and($row['available_qty'])->toBe(20.0)->and($row['health'])->toBe('ok');
});

it('lists only the critical spare parts under their minimum as alerts', function (): void {
    $low = eamSpare($this, $this->assetId, ['min_stock_threshold' => 25]);
    $healthy = eamAsset($this, 'SP-OK');
    eamSpare($this, $healthy, ['min_stock_threshold' => 5]);
    $notCritical = eamAsset($this, 'SP-NC');
    eamSpare($this, $notCritical, ['min_stock_threshold' => 99, 'is_critical_spare' => false]);

    $this->getJson(EAM_API.'/mro-spares/alerts')->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('data.0.id', $low)
        ->assertJsonPath('data.0.asset_code', 'SP-1')
        ->assertJsonPath('data.0.health', 'low')
        ->assertJsonPath('data.0.available_qty', 20.0);

    $this->getJson(EAM_API.'/dashboard')->assertOk()->assertJsonPath('data.critical_spares_below_min', 1);

    eamLowerStockTo($this, 0);
    $this->getJson(EAM_API.'/mro-spares/alerts')->assertOk()->assertJsonCount(2, 'data');
});

it('filters the spare list by health, low only and asset', function (): void {
    $low = eamSpare($this, $this->assetId, ['min_stock_threshold' => 25]);
    $secondAsset = eamAsset($this, 'SP-OK');
    $ok = eamSpare($this, $secondAsset, ['min_stock_threshold' => 5]);
    $thirdAsset = eamAsset($this, 'SP-NC');
    $nonCritical = eamSpare($this, $thirdAsset, ['min_stock_threshold' => 99, 'is_critical_spare' => false]);

    // The rows share a creation second: compare them as sets.
    $ids = static function ($response): array {
        $ids = array_column($response->json('data'), 'id');
        sort($ids);

        return $ids;
    };
    $sorted = static function (array $ids): array {
        sort($ids);

        return $ids;
    };

    expect($ids($this->getJson(EAM_API.'/mro-spares')->assertOk()->assertJsonPath('meta.total', 3)))->toBe($sorted([$low, $ok, $nonCritical]))
        ->and($ids($this->getJson(EAM_API.'/mro-spares?only_low=1')))->toBe($sorted([$low, $nonCritical]))
        ->and($ids($this->getJson(EAM_API.'/mro-spares?health=low')))->toBe($sorted([$low, $nonCritical]))
        ->and($ids($this->getJson(EAM_API.'/mro-spares?health=ok')))->toBe([$ok])
        ->and($ids($this->getJson(EAM_API.'/mro-spares?health=out')))->toBe([])
        ->and($ids($this->getJson(EAM_API."/mro-spares?asset_id={$secondAsset}")))->toBe([$ok]);

    eamLowerStockTo($this, 0);
    expect($ids($this->getJson(EAM_API.'/mro-spares?health=out')))->toBe($sorted([$low, $ok, $nonCritical]));

    $this->getJson(EAM_API.'/mro-spares?health=great')->assertStatus(422)->assertJsonValidationErrors(['health']);
});

it('paginates the spare list', function (): void {
    eamSpare($this, $this->assetId);
    $other = eamAsset($this, 'SP-2');
    eamSpare($this, $other);

    $this->getJson(EAM_API.'/mro-spares?per_page=1')->assertOk()
        ->assertJsonCount(1, 'data')
        ->assertJsonPath('meta.total', 2)
        ->assertJsonPath('meta.last_page', 2)
        ->assertJsonPath('meta.current_page', 1);
    $second = $this->getJson(EAM_API.'/mro-spares?per_page=1&page=2')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.current_page', 2);
    $first = $this->getJson(EAM_API.'/mro-spares?per_page=1&page=1')->assertOk();

    $codes = [$first->json('data.0.asset_code'), $second->json('data.0.asset_code')];
    sort($codes);
    expect($codes)->toBe(['SP-1', 'SP-2']);
});

it('updates a configuration', function (): void {
    $spare = eamSpare($this, $this->assetId, ['min_stock_threshold' => 8, 'reorder_qty' => 25, 'lead_time_days' => 10]);

    $this->putJson(EAM_API."/mro-spares/{$spare}", ['min_stock_threshold' => 30, 'reorder_qty' => 40, 'lead_time_days' => 3, 'is_critical_spare' => false])->assertOk()
        ->assertJsonPath('data.id', $spare)
        ->assertJsonPath('data.min_stock_threshold', 30.0)
        ->assertJsonPath('data.reorder_qty', 40.0)
        ->assertJsonPath('data.lead_time_days', 3)
        ->assertJsonPath('data.is_critical_spare', false)
        ->assertJsonPath('data.health', 'low')
        ->assertJsonPath('data.reorder_status', 'reorder_needed');

    // Not critical any more: it is out of the alerts although it is still under the minimum.
    $this->getJson(EAM_API.'/mro-spares/alerts')->assertOk()->assertJsonCount(0, 'data');

    // A partial update keeps the rest, and the asset and the part cannot be moved.
    $this->putJson(EAM_API."/mro-spares/{$spare}", ['min_stock_threshold' => 2])->assertOk()
        ->assertJsonPath('data.min_stock_threshold', 2.0)
        ->assertJsonPath('data.reorder_qty', 40.0)
        ->assertJsonPath('data.asset_id', $this->assetId)
        ->assertJsonPath('data.health', 'ok');

    $this->putJson(EAM_API."/mro-spares/{$spare}", ['min_stock_threshold' => -5])->assertStatus(422)->assertJsonValidationErrors(['min_stock_threshold']);
    $this->putJson(EAM_API.'/mro-spares/'.Str::uuid(), ['min_stock_threshold' => 2])->assertNotFound();
});

it('deletes a configuration', function (): void {
    $spare = eamSpare($this, $this->assetId);

    $this->deleteJson(EAM_API."/mro-spares/{$spare}")->assertOk();

    $this->getJson(EAM_API.'/mro-spares')->assertOk()->assertJsonCount(0, 'data')->assertJsonPath('meta.total', 0);
    $this->deleteJson(EAM_API."/mro-spares/{$spare}")->assertNotFound();
    $this->putJson(EAM_API."/mro-spares/{$spare}", ['min_stock_threshold' => 1])->assertNotFound();
});

it('keeps the spare parts of one company away from another', function (): void {
    $spare = eamSpare($this, $this->assetId);
    eamOtherCompany('Altra Spa');

    $this->getJson(EAM_API.'/mro-spares')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(EAM_API.'/mro-spares/alerts')->assertOk()->assertJsonCount(0, 'data');
    $this->putJson(EAM_API."/mro-spares/{$spare}", ['min_stock_threshold' => 1])->assertNotFound();
    $this->deleteJson(EAM_API."/mro-spares/{$spare}")->assertNotFound();
});
