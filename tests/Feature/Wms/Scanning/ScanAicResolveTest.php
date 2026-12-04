<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;

require_once __DIR__.'/scanning_fixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    scanningSetUp();
});

test('a Code 39 bollino resolves to the item stored under its nine digits', function (): void {
    $item = logisticsItem(['barcode_custom' => '012745139']);

    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => 'A012745139'])
        ->assertOk()
        ->assertJsonPath('data.decoded.kind', 'aic')
        ->assertJsonPath('data.decoded.attributes.aic', '012745139')
        ->assertJsonPath('data.resolution.resolved', true)
        ->assertJsonPath('data.resolution.item.id', (string) $item->id)
        ->assertJsonPath('data.resolution.matched_by.0', 'aic');
});

test('the GS1 DataMatrix of a pack resolves through its AIC to an item stored with the Code 39 form', function (): void {
    $item = logisticsItem(['barcode_custom' => 'A012745139']);

    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => ']d20103800127451399'.'17271231'.'10LOT9'])
        ->assertOk()
        ->assertJsonPath('data.decoded.attributes.aic', '012745139')
        ->assertJsonPath('data.resolution.item.id', (string) $item->id)
        ->assertJsonPath('data.resolution.lot.lot_number', 'LOT9');
});

test('the EAN-13 form of an AIC resolves to an item whose EAN-13 is stored', function (): void {
    $item = logisticsItem(['barcode_ean13' => '3800127451399']);

    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => '03800127451399'])
        ->assertOk()
        ->assertJsonPath('data.resolution.item.id', (string) $item->id);
});

test('a bollino with a wrong check character is not resolved and the AIC of another company is never matched', function (): void {
    logisticsItem(['barcode_custom' => '012745138']);

    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => ']A0A012745138'])
        ->assertOk()
        ->assertJsonPath('data.decoded.valid', false)
        ->assertJsonPath('data.decoded.errors.0', 'check_digit:aic')
        ->assertJsonPath('data.resolution.resolved', false);

    logisticsItem(['barcode_custom' => '012745139']);
    logisticsUser(logisticsTenant('Other company'));
    $this->postJson('/api/v1/wms/scanning/resolve', ['scan' => 'A012745139'])
        ->assertOk()
        ->assertJsonPath('data.resolution.resolved', false);
});
