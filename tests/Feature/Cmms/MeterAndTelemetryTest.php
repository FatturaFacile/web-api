<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Cmms\Models\CmmsAsset;
use Modules\Cmms\Models\CmmsMeterReading;

require_once __DIR__.'/CmmsSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    cmmsSetUp($this);
    $this->assetId = cmAsset($this, 'COMP-01', 'machine', null, ['barcode' => 'QR-COMP-01', 'meter_type' => 'operating_hours']);
});

test('a manual reading updates the counter and the history with the delta', function (): void {
    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 100])->assertCreated()->assertJsonPath('data.source', 'manual');
    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 130.5])->assertCreated()->assertJsonPath('data.delta', 30.5);

    $asset = CmmsAsset::query()->findOrFail($this->assetId);
    expect((float) $asset->current_reading)->toBe(130.5)->and($asset->last_reading_at)->not->toBeNull();

    $this->getJson(CMMS_API."/assets/{$this->assetId}/meter-readings")->assertOk()->assertJsonPath('meta.total', 2)->assertJsonPath('data.0.reading_value', 130.5);
});

test('a meter cannot go down', function (): void {
    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 100])->assertCreated();

    $this->postJson(CMMS_API."/assets/{$this->assetId}/meter-readings", ['reading_value' => 90])
        ->assertStatus(422)
        ->assertJsonPath('code', 'READING_DECREASING');
});

test('the telemetry endpoint finds the asset by code, barcode or id and stores the source', function (): void {
    $this->postJson(CMMS_API.'/telemetry/readings', ['asset_code' => 'COMP-01', 'reading_value' => 10, 'source' => 'iot'])->assertCreated()->assertJsonPath('data.source', 'iot');
    $this->postJson(CMMS_API.'/telemetry/readings', ['barcode' => 'QR-COMP-01', 'reading_value' => 20, 'source' => 'mes'])->assertCreated()->assertJsonPath('data.source', 'mes');
    $this->postJson(CMMS_API.'/telemetry/readings', ['asset_id' => $this->assetId, 'reading_value' => 30])->assertCreated()->assertJsonPath('data.source', 'iot');

    expect((float) CmmsAsset::query()->findOrFail($this->assetId)->current_reading)->toBe(30.0);
});

test('a telemetry message needs an identifier and a known asset', function (): void {
    $this->postJson(CMMS_API.'/telemetry/readings', ['reading_value' => 10])->assertStatus(422)->assertJsonValidationErrors(['asset_id']);
    $this->postJson(CMMS_API.'/telemetry/readings', ['asset_code' => 'UNKNOWN', 'reading_value' => 10])->assertNotFound()->assertJsonPath('code', 'ASSET_NOT_FOUND');
});

test('a retried message with the same external reference is stored once', function (): void {
    $message = ['asset_code' => 'COMP-01', 'reading_value' => 50, 'external_ref' => 'gw-1-0001'];

    $first = $this->postJson(CMMS_API.'/telemetry/readings', $message)->assertCreated()->json('data.id');
    $second = $this->postJson(CMMS_API.'/telemetry/readings', $message)->assertCreated()->json('data.id');

    expect($second)->toBe($first)->and(CmmsMeterReading::query()->count())->toBe(1);
});

test('a batch accepts the good messages and rejects the others one by one', function (): void {
    $response = $this->postJson(CMMS_API.'/telemetry/readings/batch', ['readings' => [
        ['asset_code' => 'COMP-01', 'reading_value' => 10, 'recorded_at' => now()->subHours(3)->toIso8601String()],
        ['asset_code' => 'COMP-01', 'reading_value' => 25, 'recorded_at' => now()->subHours(2)->toIso8601String()],
        ['asset_code' => 'NOPE', 'reading_value' => 5],
        ['asset_code' => 'COMP-01', 'reading_value' => 12, 'recorded_at' => now()->subHour()->toIso8601String()],
    ]])->assertOk();

    $response->assertJsonPath('data.accepted', 2)->assertJsonPath('data.rejected', 2)
        ->assertJsonPath('data.results.2.status', 'rejected')
        ->assertJsonPath('data.results.2.code', 'ASSET_NOT_FOUND')
        ->assertJsonPath('data.results.3.code', 'READING_DECREASING');

    expect((float) CmmsAsset::query()->findOrFail($this->assetId)->current_reading)->toBe(25.0);
});

test('a reading in the future is refused', function (): void {
    $this->postJson(CMMS_API.'/telemetry/readings', ['asset_code' => 'COMP-01', 'reading_value' => 10, 'recorded_at' => now()->addDays(2)->toIso8601String()])
        ->assertStatus(422)
        ->assertJsonPath('code', 'READING_IN_FUTURE');
});
