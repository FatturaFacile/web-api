<?php

declare(strict_types=1);

use App\Models\Attachment;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsWorkOrder;

require_once __DIR__.'/CmmsSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    cmmsSetUp($this);
    $this->assetId = cmAsset($this, 'ACC-1', 'machine');
});

test('a plain member reads the module but writes nothing', function (): void {
    logisticsUser($this->tenant, 'member');

    $this->getJson(CMMS_API.'/assets')->assertOk();
    $this->getJson(CMMS_API.'/assets/tree')->assertOk();
    $this->getJson(CMMS_API.'/work-orders')->assertOk();
    $this->getJson(CMMS_API.'/reports/dashboard')->assertOk();

    $this->postJson(CMMS_API.'/assets', ['code' => 'NO', 'name' => 'No', 'asset_level' => 'plant'])->assertForbidden();
    $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'No'])->assertForbidden();
    $this->postJson(CMMS_API.'/telemetry/readings', ['asset_code' => 'ACC-1', 'reading_value' => 1])->assertForbidden();
    $this->postJson(CMMS_API.'/reorder-requests/evaluate')->assertForbidden();
});

test('a technician reports breakdowns and works on the orders', function (): void {
    logisticsUser($this->tenant, 'technician');

    $id = (string) $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'Found it down'])->assertCreated()->json('data.id');
    $this->postJson(CMMS_API."/work-orders/{$id}/transition", ['to' => 'in_progress'])->assertOk();
});

test('the registry is not shared between companies', function (): void {
    $other = logisticsTenant('Altra Spa');
    app(TenantContext::class)->setTenant($other);
    logisticsUser($other);

    $this->postJson(CMMS_API.'/assets', ['code' => 'ACC-1', 'name' => 'Same code, other company', 'asset_level' => 'plant'])->assertCreated();
    $this->postJson(CMMS_API.'/work-orders/breakdown', ['asset_id' => $this->assetId, 'title' => 'Foreign asset'])->assertStatus(422)->assertJsonValidationErrors(['asset_id']);

    expect(CmmsAsset::query()->withoutGlobalScopes()->where('code', 'ACC-1')->count())->toBe(2);
});

test('the attachments of the module resolve to its records', function (): void {
    expect(Attachment::TARGET_TYPES['cmms_asset'])->toBe(CmmsAsset::class)
        ->and(Attachment::TARGET_TYPES['cmms_work_order'])->toBe(CmmsWorkOrder::class);
});
