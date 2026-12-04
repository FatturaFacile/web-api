<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\DangerousGoods\Models\AdrUnCatalogEntry;

require_once __DIR__.'/DangerousGoodsSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => dgSetUp($this));

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function dgCatalogPayload(array $overrides = []): array
{
    return array_merge([
        'un_number' => '1993', 'proper_shipping_name_it' => 'LIQUIDO INFIAMMABILE, N.A.S.', 'proper_shipping_name_de' => 'ENTZÜNDBARER FLÜSSIGER STOFF, N.A.G.',
        'proper_shipping_name_fr' => 'LIQUIDE INFLAMMABLE, N.S.A.', 'proper_shipping_name_en' => 'FLAMMABLE LIQUID, N.O.S.',
        'hazard_class' => '3', 'packing_group' => 'III', 'labels' => ['3'], 'tunnel_restriction_code' => '(D/E)', 'transport_category' => 3, 'quantity_basis' => 'l',
    ], $overrides);
}

test('a catalogue entry is created, read, changed and deleted through the API', function (): void {
    $id = (string) $this->postJson(DG_API.'/adr/un-catalog', dgCatalogPayload())->assertCreated()
        ->assertJsonPath('data.un_number', '1993')
        ->assertJsonPath('data.is_global', false)
        ->json('data.id');

    $this->getJson(DG_API.'/adr/un-catalog/'.$id)->assertOk()->assertJsonPath('data.proper_shipping_name_en', 'FLAMMABLE LIQUID, N.O.S.');

    $this->putJson(DG_API.'/adr/un-catalog/'.$id, ['transport_category' => 2, 'packing_group' => 'II'])->assertOk()
        ->assertJsonPath('data.transport_category', 2)
        ->assertJsonPath('data.packing_group', 'II');

    $this->deleteJson(DG_API.'/adr/un-catalog/'.$id)->assertOk();

    expect(AdrUnCatalogEntry::query()->whereKey($id)->exists())->toBeFalse();
});

test('the payload is validated', function (): void {
    $this->postJson(DG_API.'/adr/un-catalog', [])->assertStatus(422)->assertJsonValidationErrors(['un_number', 'hazard_class', 'labels', 'transport_category', 'quantity_basis']);
    $this->postJson(DG_API.'/adr/un-catalog', dgCatalogPayload(['un_number' => '12']))->assertStatus(422)->assertJsonValidationErrors('un_number');
    $this->postJson(DG_API.'/adr/un-catalog', dgCatalogPayload(['hazard_class' => '42']))->assertStatus(422)->assertJsonValidationErrors('hazard_class');
    $this->postJson(DG_API.'/adr/un-catalog', dgCatalogPayload(['packing_group' => 'IV']))->assertStatus(422)->assertJsonValidationErrors('packing_group');
    $this->postJson(DG_API.'/adr/un-catalog', dgCatalogPayload(['transport_category' => 9]))->assertStatus(422)->assertJsonValidationErrors('transport_category');
    $this->postJson(DG_API.'/adr/un-catalog', dgCatalogPayload(['eq_code' => 'E9']))->assertStatus(422)->assertJsonValidationErrors('eq_code');
});

test('the reference entries can be read but never changed or deleted', function (): void {
    $global = dgCatalogId('1263-II');

    $this->getJson(DG_API.'/adr/un-catalog/'.$global)->assertOk()->assertJsonPath('data.is_global', true)->assertJsonPath('data.un_number', '1263');
    $this->putJson(DG_API.'/adr/un-catalog/'.$global, ['transport_category' => 3])->assertForbidden()->assertJsonPath('code', 'CATALOG_ENTRY_READ_ONLY');
    $this->deleteJson(DG_API.'/adr/un-catalog/'.$global)->assertForbidden();

    expect(AdrUnCatalogEntry::query()->withoutGlobalScopes()->whereKey($global)->exists())->toBeTrue();
});

test('an entry of another company cannot be read, changed or deleted', function (): void {
    $id = (string) $this->postJson(DG_API.'/adr/un-catalog', dgCatalogPayload())->assertCreated()->json('data.id');

    logisticsUser($this->otherTenant);

    $this->getJson(DG_API.'/adr/un-catalog/'.$id)->assertStatus(404);
    $this->putJson(DG_API.'/adr/un-catalog/'.$id, ['transport_category' => 1])->assertStatus(404);
    $this->deleteJson(DG_API.'/adr/un-catalog/'.$id)->assertStatus(404);

    expect(AdrUnCatalogEntry::query()->withoutGlobalScopes()->whereKey($id)->exists())->toBeTrue();
});

test('the read-only roles cannot write the catalogue', function (): void {
    logisticsUser($this->tenant, 'member');

    $this->getJson(DG_API.'/adr/un-catalog')->assertOk();
    $this->postJson(DG_API.'/adr/un-catalog', dgCatalogPayload())->assertForbidden();
    $this->putJson(DG_API.'/adr/un-catalog/'.dgCatalogId('1263-II'), ['transport_category' => 3])->assertForbidden();
    $this->deleteJson(DG_API.'/adr/un-catalog/'.dgCatalogId('1263-II'))->assertForbidden();
});
