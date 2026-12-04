<?php

declare(strict_types=1);

use App\Models\Warehouse;
use App\Services\Inventory\StockService;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Cmms\Models\CmmsReorderRequest;
use Modules\Procurement\Models\PurchaseRequisition;

require_once __DIR__.'/CmmsSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    cmmsSetUp($this);
    $this->assetId = cmAsset($this, 'SP-ASSET', 'machine');
});

test('a spare part of the bill of materials shows the live stock and its health', function (): void {
    $id = cmSparePart($this, $this->assetId);

    $part = $this->getJson(CMMS_API."/assets/{$this->assetId}/spare-parts")->assertOk()->json('data.0');
    expect($part['id'])->toBe($id)->and($part['on_hand'])->toEqual(20)->and($part['health'])->toBe('ok')->and($part['product']['sku'])->toBe('CM-BEARING')
        ->and($part['is_critical'])->toBeTrue();

    cmLowerStockTo($this, 9);
    expect($this->getJson(CMMS_API."/assets/{$this->assetId}/spare-parts")->json('data.0.health'))->toBe('low');

    cmLowerStockTo($this, 3);
    expect($this->getJson(CMMS_API."/assets/{$this->assetId}/spare-parts")->json('data.0.health'))->toBe('critical');

    cmLowerStockTo($this, 0);
    $row = $this->getJson(CMMS_API.'/spare-parts?health=critical')->assertOk()->assertJsonPath('meta.total', 1)->json('data.0');
    expect($row['on_hand'])->toEqual(0)->and($row['asset']['code'])->toBe('SP-ASSET');

    $this->getJson(CMMS_API.'/spare-parts?health=ok')->assertOk()->assertJsonPath('meta.total', 0);
});

test('the same product cannot be added twice to an asset and the thresholds can be changed', function (): void {
    $id = cmSparePart($this, $this->assetId);

    $this->postJson(CMMS_API."/assets/{$this->assetId}/spare-parts", ['product_id' => (string) $this->product->id])->assertStatus(422)->assertJsonPath('code', 'SPARE_PART_DUPLICATE');

    $this->putJson(CMMS_API."/spare-parts/{$id}", ['reorder_point' => 30, 'is_critical' => false])->assertOk()->assertJsonPath('data.is_critical', false)->assertJsonPath('data.health', 'low');

    $this->deleteJson(CMMS_API."/spare-parts/{$id}")->assertOk();
    $this->getJson(CMMS_API.'/spare-parts')->assertOk()->assertJsonPath('meta.total', 0);
});

test('a spare part can be added through the general endpoint with the asset in the body', function (): void {
    $this->postJson(CMMS_API.'/spare-parts', ['asset_id' => $this->assetId, 'product_id' => (string) $this->product->id, 'reorder_point' => 5])->assertCreated()->assertJsonPath('data.asset_id', $this->assetId);
});

test('the consumption that takes the stock under the reorder point raises one request and tells the managers', function (): void {
    cmSparePart($this, $this->assetId);
    $orderId = (string) $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'Stop'])->json('data.id');
    $this->postJson(CMMS_API."/work-orders/{$orderId}/parts", ['product_id' => (string) $this->product->id, 'warehouse_id' => (string) $this->warehouse->id, 'quantity' => 15])->assertCreated();
    $partId = $this->getJson(CMMS_API."/work-orders/{$orderId}")->json('data.parts.0.id');

    $this->postJson(CMMS_API."/work-orders/{$orderId}/parts/{$partId}/consume", ['quantity' => 5])->assertOk();
    expect(CmmsReorderRequest::query()->count())->toBe(0);

    $this->postJson(CMMS_API."/work-orders/{$orderId}/parts/{$partId}/consume", ['quantity' => 5])->assertOk();

    $request = CmmsReorderRequest::query()->firstOrFail();
    expect($request->status->value)->toBe('pending')
        ->and($request->trigger->value)->toBe('work_order')
        ->and((string) $request->work_order_id)->toBe($orderId)
        ->and($request->quantity)->toEqual(25)
        ->and($request->number)->toStartWith('RR-');

    // 5 pieces left: another consumption does not raise a second request while the first one is pending.
    $this->postJson(CMMS_API."/work-orders/{$orderId}/parts/{$partId}/consume", ['quantity' => 2])->assertOk();
    expect(CmmsReorderRequest::query()->count())->toBe(1);

    $notification = $this->actor->notifications()->first();
    expect($notification)->not->toBeNull()->and($notification->data['title_key'])->toBe('CMMS.NOTIFY.TITLE_REORDER')->and($notification->data['request_number'])->toBe($request->number);
});

test('approving a request creates the draft purchase requisition', function (): void {
    cmSparePart($this, $this->assetId);
    cmLowerStockTo($this, 4);

    $created = $this->postJson(CMMS_API.'/reorder-requests/evaluate')->assertOk()->assertJsonPath('data.count', 1)->json('data.created.0');
    expect($created['trigger'])->toBe('threshold')->and($created['product']['sku'])->toBe('CM-BEARING');

    $approved = $this->postJson(CMMS_API."/reorder-requests/{$created['id']}/approve")->assertOk()->assertJsonPath('data.status', 'converted')->json('data');

    $requisition = PurchaseRequisition::query()->with('lines')->findOrFail($approved['purchase_requisition_id']);
    expect($requisition->status)->toBe('draft')
        ->and((string) $requisition->requestor_user_id)->toBe((string) $this->actor->id)
        ->and($requisition->lines)->toHaveCount(1)
        ->and((float) $requisition->lines->first()->quantity_requested)->toBe(25.0);

    $this->postJson(CMMS_API."/reorder-requests/{$created['id']}/approve")->assertStatus(422)->assertJsonPath('code', 'REORDER_NOT_PENDING');
});

test('a request can be approved without conversion or rejected', function (): void {
    $sparePartId = cmSparePart($this, $this->assetId);

    $first = (string) $this->postJson(CMMS_API.'/reorder-requests', ['spare_part_id' => $sparePartId, 'quantity' => 10, 'notes' => 'Urgent'])->assertCreated()->assertJsonPath('data.trigger', 'manual')->json('data.id');
    $this->postJson(CMMS_API.'/reorder-requests', ['spare_part_id' => $sparePartId, 'quantity' => 10])->assertStatus(422)->assertJsonPath('code', 'REORDER_ALREADY_PENDING');

    $this->postJson(CMMS_API."/reorder-requests/{$first}/approve", ['convert' => false])->assertOk()->assertJsonPath('data.status', 'approved')->assertJsonPath('data.purchase_requisition_id', null);

    $second = (string) $this->postJson(CMMS_API.'/reorder-requests', ['spare_part_id' => $sparePartId, 'quantity' => 5])->assertCreated()->json('data.id');
    $this->postJson(CMMS_API."/reorder-requests/{$second}/reject", ['reason' => 'Not needed'])->assertOk()->assertJsonPath('data.status', 'rejected');

    $this->getJson(CMMS_API.'/reorder-requests?status=rejected')->assertOk()->assertJsonPath('meta.total', 1);
});

test('the scheduled command raises the missing requests of every company', function (): void {
    cmSparePart($this, $this->assetId);
    cmLowerStockTo($this, 2);

    $this->artisan('cmms:evaluate-spare-part-reorders', ['--tenant' => (string) $this->tenant->id])->assertSuccessful();
    $this->artisan('cmms:evaluate-spare-part-reorders', ['--tenant' => (string) $this->tenant->id])->assertSuccessful();

    expect(CmmsReorderRequest::query()->count())->toBe(1);
});

test('an outbound stock movement of another module also triggers the check', function (): void {
    cmSparePart($this, $this->assetId);

    app(StockService::class)->record((string) $this->product->id, 'out', 15, null, Warehouse::query()->findOrFail((string) $this->warehouse->id));

    expect(CmmsReorderRequest::query()->count())->toBe(1)->and(CmmsReorderRequest::query()->firstOrFail()->trigger->value)->toBe('threshold');
});

test('a part without thresholds never raises a request', function (): void {
    $this->postJson(CMMS_API."/assets/{$this->assetId}/spare-parts", ['product_id' => (string) $this->product->id])->assertCreated();
    cmLowerStockTo($this, 0);

    $this->postJson(CMMS_API.'/reorder-requests/evaluate')->assertOk()->assertJsonPath('data.count', 0);
});
