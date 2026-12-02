<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\PackagingCompliance\Models\PackagingTariff;

require_once __DIR__.'/PackagingSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => pkgSetUp($this));

test('the global reference tariffs are listed, filtered and read-only', function (): void {
    $this->getJson(PKG_API.'/packaging/tariffs?scheme=CONAI&per_page=50')->assertOk()
        ->assertJsonCount(12, 'data')
        ->assertJsonPath('data.0.is_global', true)
        ->assertJsonPath('meta.total', 12);

    $this->getJson(PKG_API.'/packaging/tariffs?country_iso=CH&per_page=50')->assertOk()->assertJsonCount(17, 'data');
    $this->getJson(PKG_API.'/packaging/tariffs?q=lithium')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.tariff_code', 'INOBAT_LITHIUM');
    $this->getJson(PKG_API.'/packaging/tariffs?scheme=CONAI&active_on=2024-06-01')->assertOk()->assertJsonCount(0, 'data');

    $glass = PackagingTariff::query()->where('tariff_code', 'GLASS')->firstOrFail();

    $this->putJson(PKG_API.'/packaging/tariffs/'.$glass->id, glassTariffPayload('2026-01-01'))->assertForbidden()->assertJsonPath('code', 'tariff_global_readonly');
    $this->deleteJson(PKG_API.'/packaging/tariffs/'.$glass->id)->assertForbidden();
});

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function glassTariffPayload(string $from, ?string $to = null, string $perTon = '30', array $overrides = []): array
{
    return array_merge(['scheme' => 'CONAI', 'tariff_code' => 'GLASS', 'material' => 'GLASS', 'basis' => 'WEIGHT', 'rate_per_ton' => $perTon, 'currency' => 'EUR', 'valid_from' => $from, 'valid_to' => $to], $overrides);
}

test('a company adds its own version of a tariff and the document date picks the version in force', function (): void {
    $product = pkgProduct();
    pkgSpec($this, $product, [['level' => 'PRIMARY', 'material' => 'GLASS', 'units_per_package' => 1, 'packaging_unit_weight_kg' => 1]]);
    $customer = pkgCustomer();

    // The global tariff (24 EUR/t) is valid from 2025; the company raises glass to 30 EUR/t from the 1st of July 2026.
    $this->postJson(PKG_API.'/packaging/tariffs', glassTariffPayload('2026-07-01'))->assertCreated()
        ->assertJsonPath('data.is_global', false)
        ->assertJsonPath('data.rate_per_kg', 0.03)
        ->assertJsonPath('data.country_iso', 'IT');

    $estimate = fn (string $date) => $this->postJson(PKG_API.'/packaging/estimate', ['product_id' => $product->id, 'quantity' => 1000, 'contact_id' => $customer->id, 'date' => $date])->assertOk()->json('data.total_net');

    // 1,000 kg of glass: 24.00 before the change, 30.00 from it.
    expect($estimate('2026-06-30'))->toBe(24.0)
        ->and($estimate('2026-07-01'))->toBe(30.0)
        ->and($estimate('2027-01-01'))->toBe(30.0);
});

test('the versions of a company tariff cannot overlap and a rate is mandatory', function (): void {
    $this->postJson(PKG_API.'/packaging/tariffs', glassTariffPayload('2026-01-01', '2026-06-30'))->assertCreated();

    $this->postJson(PKG_API.'/packaging/tariffs', glassTariffPayload('2026-06-01'))->assertUnprocessable()->assertJsonPath('code', 'tariff_overlap');
    $this->postJson(PKG_API.'/packaging/tariffs', glassTariffPayload('2026-07-01'))->assertCreated();
    $this->postJson(PKG_API.'/packaging/tariffs', glassTariffPayload('2027-01-01', null, ''))->assertUnprocessable()->assertJsonPath('code', 'tariff_rate_required');
    $this->postJson(PKG_API.'/packaging/tariffs', glassTariffPayload('2027-01-01', null, '10', ['valid_to' => '2026-12-31']))->assertUnprocessable()->assertJsonValidationErrors(['valid_to']);
});

test('a company edits and deletes its own tariff versions only', function (): void {
    $id = (string) $this->postJson(PKG_API.'/packaging/tariffs', glassTariffPayload('2026-01-01'))->assertCreated()->json('data.id');

    $this->putJson(PKG_API.'/packaging/tariffs/'.$id, glassTariffPayload('2026-01-01', null, '40'))->assertOk()->assertJsonPath('data.rate_per_ton', 40.0);
    $this->putJson(PKG_API.'/packaging/tariffs/'.Str::uuid(), glassTariffPayload('2026-01-01'))->assertNotFound();
    $this->deleteJson(PKG_API.'/packaging/tariffs/'.$id)->assertOk();

    expect(PackagingTariff::query()->whereKey($id)->exists())->toBeFalse();
});

test('the Swiss tariffs are priced per unit or per kilogram', function (): void {
    $this->postJson(PKG_API.'/packaging/tariffs', [
        'scheme' => 'SWICO', 'tariff_code' => 'swico_x1', 'basis' => 'UNIT', 'rate_per_unit' => 1.5, 'currency' => 'CHF', 'valid_from' => '2026-01-01',
    ])->assertCreated()->assertJsonPath('data.tariff_code', 'SWICO_X1')->assertJsonPath('data.country_iso', 'CH')->assertJsonPath('data.rate_per_unit', 1.5);

    $this->postJson(PKG_API.'/packaging/tariffs', [
        'scheme' => 'INOBAT', 'tariff_code' => 'INOBAT_X', 'basis' => 'WEIGHT', 'rate_per_kg' => 2.5, 'currency' => 'CHF', 'valid_from' => '2026-01-01',
    ])->assertCreated()->assertJsonPath('data.rate_per_ton', 2500.0);

    $this->postJson(PKG_API.'/packaging/tariffs', [
        'scheme' => 'SENS', 'tariff_code' => 'SENS_X', 'basis' => 'UNIT', 'currency' => 'CHF', 'valid_from' => '2026-01-01',
    ])->assertUnprocessable()->assertJsonPath('code', 'tariff_rate_required');
});

test('the CONAI status of a customer defaults to a standard user and the habitual exporter states a plafond', function (): void {
    $customer = pkgCustomer();
    $url = PKG_API.'/contacts/'.$customer->id.'/environmental-profile';

    $this->getJson($url)->assertOk()->assertJsonPath('data.conai_status', 'STANDARD_UTILIZZATORE')->assertJsonPath('data.exemption_plafond_percentage', 0.0);

    $this->putJson($url, ['conai_status' => 'ESPORTATORE_ABITUALE_MOD_6_5'])->assertUnprocessable()
        ->assertJsonValidationErrors(['exemption_plafond_percentage', 'exemption_protocol_reference']);
    $this->putJson($url, ['conai_status' => 'ESPORTATORE_ABITUALE_MOD_6_5', 'exemption_plafond_percentage' => 120, 'exemption_protocol_reference' => 'X'])->assertUnprocessable()
        ->assertJsonValidationErrors(['exemption_plafond_percentage']);

    $this->putJson($url, [
        'conai_status' => 'ESPORTATORE_ABITUALE_MOD_6_5', 'exemption_plafond_percentage' => 35.5, 'exemption_protocol_reference' => 'PROT-2026/9', 'exemption_valid_until' => '2026-12-31',
    ])->assertOk()->assertJsonPath('data.exemption_plafond_percentage', 35.5)->assertJsonPath('data.exemption_valid_until', '2026-12-31');

    // Back to a standard user: the exporter data is cleared.
    $this->putJson($url, ['conai_status' => 'STANDARD_UTILIZZATORE', 'exemption_plafond_percentage' => 50, 'display_mode' => 'LEGEND'])->assertOk()
        ->assertJsonPath('data.exemption_plafond_percentage', 0.0)
        ->assertJsonPath('data.exemption_protocol_reference', null)
        ->assertJsonPath('data.display_mode', 'LEGEND');

    $this->putJson(PKG_API.'/contacts/'.Str::uuid().'/environmental-profile', ['conai_status' => 'EXEMPT'])->assertNotFound();
});

test('the options carry the enumerations, the declaration forms of each country and the container master', function (): void {
    pkgContainer($this, 'EPAL-1');

    $this->getJson(PKG_API.'/packaging/options')->assertOk()
        ->assertJsonPath('data.country', 'IT')
        ->assertJsonPath('data.currency', 'EUR')
        ->assertJsonPath('data.declaration_forms.IT', ['CONAI_MOD_6_1', 'CONAI_MOD_6_2', 'CONAI_MOD_6_5_SUMMARY', 'CONAI_MOD_6_10'])
        ->assertJsonPath('data.declaration_forms.CH', ['SWICO', 'SENS', 'INOBAT', 'VETROSWISS'])
        ->assertJsonPath('data.containers.0.code', 'EPAL-1')
        ->assertJsonPath('data.materials', ['STEEL', 'ALUMINUM', 'PAPER', 'WOOD', 'PLASTIC_A1', 'PLASTIC_A2', 'PLASTIC_B1', 'PLASTIC_B2', 'PLASTIC_C', 'GLASS', 'COMPOSITE', 'BIOPLASTIC', 'NONE'])
        ->assertJsonPath('data.tariff_codes.INOBAT.0', 'INOBAT_AUTOMOTIVE');
});

test('the container master keeps its codes unique and refuses to delete a container in use', function (): void {
    $container = pkgContainer($this, 'KEG-30', 'KEG_FUSTO', 25.0, 90);

    // The code is compared in capitals: a lower case twin is a duplicate too.
    $this->postJson(PKG_API.'/packaging/container-types', [
        'code' => 'keg-30', 'container_type' => 'KEG_FUSTO', 'name' => 'Duplicate', 'deposit_unit_value' => 1, 'currency' => 'EUR', 'max_return_days' => 10,
    ])->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson(PKG_API.'/packaging/container-types', [
        'code' => 'KEG-30', 'container_type' => 'KEG_FUSTO', 'name' => 'Duplicate', 'deposit_unit_value' => 1, 'currency' => 'EUR', 'max_return_days' => 10,
    ])->assertUnprocessable()->assertJsonValidationErrors(['code']);

    $this->putJson(PKG_API.'/packaging/container-types/'.$container->id, [
        'code' => 'KEG-30', 'container_type' => 'KEG_FUSTO', 'name' => 'Fusto 30 l', 'deposit_unit_value' => 30, 'currency' => 'EUR', 'max_return_days' => 60, 'is_active' => true,
    ])->assertOk()->assertJsonPath('data.deposit_unit_value', 30.0)->assertJsonPath('data.max_return_days', 60);

    pkgMove($this, pkgCustomer(), $container, 'DELIVERY_OUT', 3, '2026-03-01');

    $this->deleteJson(PKG_API.'/packaging/container-types/'.$container->id)->assertUnprocessable()->assertJsonPath('code', 'container_in_use');
    $this->getJson(PKG_API.'/packaging/container-types?container_type=KEG_FUSTO&q=fusto')->assertOk()->assertJsonCount(1, 'data');
});
