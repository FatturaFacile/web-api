<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Transportation\Models\TmsCarrier;
use Modules\Transportation\Services\ChargeableWeightCalculator;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2027-06-15 09:00:00');
    $this->faTenant = faTenant('Spedizioni');
    faAct(faMember($this->faTenant), $this->faTenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

function faTenant(string $name): Tenant
{
    return Tenant::create(['name' => $name.' '.Str::random(4), 'legal_name' => $name.' Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
}

function faMember(Tenant $tenant): User
{
    $user = User::create(['name' => 'Owner '.Str::random(4), 'email' => Str::random(10).'@fa-test.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => 'owner']);

    return $user;
}

function faAct(User $user, Tenant $tenant): void
{
    app(TenantContext::class)->setTenant($tenant);
    Sanctum::actingAs($user);
    test()->withHeaders(['X-Tenant-Id' => (string) $tenant->id]);
}

/**
 * A carrier with one active weight tariff: a flat 100.00 for every shipment, no fuel surcharge, bands by zone when given.
 *
 * @param  array<string, mixed>  $carrier
 * @return array{carrier: array<string, mixed>, table: array<string, mixed>}
 */
function faCarrierWithTariff(array $carrier = [], string $code = 'FAC'): array
{
    $carrier = test()->postJson('/api/v1/transportation/carriers', ['code' => $code, 'name' => 'Carrier '.$code, ...$carrier])->assertCreated()->json('data');
    $table = test()->postJson('/api/v1/transportation/tariff-tables', ['carrier_id' => $carrier['id'], 'name' => 'Tariff', 'valid_from' => '2027-01-01', 'rate_basis' => 'flat'])->assertCreated()->json('data');
    test()->postJson('/api/v1/transportation/tariff-bands', ['tariff_table_id' => $table['id'], 'fixed_amount' => '100'])->assertCreated();

    return ['carrier' => $carrier, 'table' => $table];
}

/**
 * A planned order of the carrier with an explicit expected cost.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function faOrder(string $carrierId, array $overrides = []): array
{
    $order = test()->postJson('/api/v1/transportation/transport-orders', [
        'origin_name' => 'Nord', 'origin_location' => 'Via Roma 1', 'destination_name' => 'Sud', 'destination_location' => 'Via Napoli 9',
        'weight_kg' => '400', 'volume_cbm' => '2', ...$overrides,
    ])->assertCreated()->json('data');
    test()->postJson('/api/v1/transportation/transport-orders/'.$order['id'].'/plan')->assertOk();

    return test()->postJson('/api/v1/transportation/transport-orders/'.$order['id'].'/assign-carrier', ['carrier_id' => $carrierId, 'expected_cost' => '100.00'])->assertOk()->json('data');
}

/**
 * @param  array<string, mixed>  $line
 * @return array<string, mixed>
 */
function faAuditedLine(string $carrierId, array $line, string $number = 'FA-1'): array
{
    $invoice = test()->postJson('/api/v1/transportation/freight-invoices', ['carrier_id' => $carrierId, 'invoice_number' => $number, 'invoice_date' => '2027-06-30', 'lines' => [$line]])->assertCreated()->json('data');
    $audited = test()->postJson('/api/v1/transportation/freight-invoices/'.$invoice['id'].'/audit')->assertOk()->json('data');

    return ['invoice' => $audited, 'line' => $audited['lines'][0]];
}

test('the chargeable weight is the greatest of actual, volumetric and loading meter weight and ignores components the carrier does not set', function (): void {
    $calculator = new ChargeableWeightCalculator;
    $carrier = new TmsCarrier(['volumetric_kg_per_cbm' => '333.00', 'ldm_weight_kg' => '1850.00']);

    expect($calculator->chargeable($carrier, '400', '2', null))->toBe('666.000')
        ->and($calculator->chargeable($carrier, '400', '0.5', '1.5'))->toBe('2775.000')
        ->and($calculator->chargeable($carrier, '900', '2', '0.2'))->toBe('900.000')
        ->and($calculator->chargeable(new TmsCarrier, '400', '20', '3'))->toBe('400.000');
});

test('a carrier keeps its volumetric divisor, loading meter weight and weight tolerance', function (): void {
    $created = faCarrierWithTariff(['volumetric_kg_per_cbm' => '250', 'ldm_weight_kg' => '1850', 'weight_tolerance_percent' => '5'])['carrier'];

    expect($created['volumetric_kg_per_cbm'])->toBe('250.00')->and($created['weight_tolerance_percent'])->toBe('5.00');
    $this->putJson('/api/v1/transportation/carriers/'.$created['id'], ['weight_tolerance_percent' => '101'])->assertUnprocessable()->assertJsonValidationErrors(['weight_tolerance_percent']);
    $this->putJson('/api/v1/transportation/carriers/'.$created['id'], ['volumetric_kg_per_cbm' => null])->assertOk()->assertJsonPath('data.volumetric_kg_per_cbm', null);
});

test('typed surcharges apply by type: on request ones only when asked, fuel and other always, percent of the base or fixed', function (): void {
    $setup = faCarrierWithTariff();
    $carrierId = $setup['carrier']['id'];
    $this->postJson('/api/v1/transportation/tariff-surcharges', ['carrier_id' => $carrierId, 'surcharge_type' => 'adr', 'calc_mode' => 'percent', 'value' => '10'])->assertCreated();
    $this->postJson('/api/v1/transportation/tariff-surcharges', ['carrier_id' => $carrierId, 'surcharge_type' => 'toll', 'calc_mode' => 'fixed', 'value' => '7.50'])->assertCreated();
    $this->postJson('/api/v1/transportation/tariff-surcharges', ['carrier_id' => $carrierId, 'surcharge_type' => 'fuel', 'calc_mode' => 'percent', 'value' => '2.5', 'label' => 'Fuel index'])->assertCreated();

    $this->postJson('/api/v1/transportation/rates/calculate', ['carrier_id' => $carrierId, 'weight_kg' => '50'])->assertOk()
        ->assertJsonPath('data.surcharge_total', '2.50')->assertJsonPath('data.total_amount', '102.50');
    $this->postJson('/api/v1/transportation/rates/calculate', ['carrier_id' => $carrierId, 'weight_kg' => '50', 'surcharges' => ['adr', 'toll']])->assertOk()
        ->assertJsonPath('data.surcharge_total', '20.00')->assertJsonPath('data.total_amount', '120.00')->assertJsonCount(3, 'data.surcharges');
    $this->postJson('/api/v1/transportation/rates/calculate', ['carrier_id' => $carrierId, 'weight_kg' => '50', 'surcharges' => ['fuel']])->assertUnprocessable()->assertJsonValidationErrors(['surcharges.0']);
});

test('a surcharge validates its type, its percent range and the tariff table of its carrier', function (): void {
    $first = faCarrierWithTariff();
    $second = faCarrierWithTariff(code: 'FAD');

    $this->postJson('/api/v1/transportation/tariff-surcharges', ['carrier_id' => $first['carrier']['id'], 'surcharge_type' => 'teleport', 'calc_mode' => 'fixed', 'value' => '1'])->assertUnprocessable()->assertJsonValidationErrors(['surcharge_type']);
    $this->postJson('/api/v1/transportation/tariff-surcharges', ['carrier_id' => $first['carrier']['id'], 'surcharge_type' => 'other', 'calc_mode' => 'percent', 'value' => '150'])->assertUnprocessable()->assertJsonValidationErrors(['value']);
    $this->postJson('/api/v1/transportation/tariff-surcharges', ['carrier_id' => $first['carrier']['id'], 'tariff_table_id' => $second['table']['id'], 'surcharge_type' => 'other', 'calc_mode' => 'fixed', 'value' => '3'])->assertUnprocessable()->assertJsonValidationErrors(['tariff_table_id']);

    $created = $this->postJson('/api/v1/transportation/tariff-surcharges', ['carrier_id' => $first['carrier']['id'], 'tariff_table_id' => $first['table']['id'], 'surcharge_type' => 'island', 'calc_mode' => 'fixed', 'value' => '12'])->assertCreated()->json('data');
    $this->putJson('/api/v1/transportation/tariff-surcharges/'.$created['id'], ['is_active' => false])->assertOk()->assertJsonPath('data.is_active', false);
    $this->getJson('/api/v1/transportation/tariff-surcharges?carrier_id='.$first['carrier']['id'])->assertOk()->assertJsonCount(1, 'data');
    $this->deleteJson('/api/v1/transportation/tariff-surcharges/'.$created['id'])->assertNoContent();
});

test('postcodes resolve to the zone with the longest prefix, and the zone drives the band of the rate', function (): void {
    $carrier = test()->postJson('/api/v1/transportation/carriers', ['code' => 'ZON', 'name' => 'Zoned'])->assertCreated()->json('data');
    $table = test()->postJson('/api/v1/transportation/tariff-tables', ['carrier_id' => $carrier['id'], 'name' => 'Zoned', 'valid_from' => '2027-01-01', 'rate_basis' => 'flat'])->assertCreated()->json('data');

    $east = $this->postJson('/api/v1/transportation/zones', ['country' => 'ch', 'code' => 'ch-e', 'name' => 'East'])->assertCreated()->assertJsonPath('data.code', 'CH-E')->json('data');
    $city = $this->postJson('/api/v1/transportation/zones', ['country' => 'CH', 'code' => 'CH-CITY', 'name' => 'City'])->assertCreated()->json('data');
    $this->postJson('/api/v1/transportation/zones', ['country' => 'CH', 'code' => 'CH-E', 'name' => 'Again'])->assertUnprocessable()->assertJsonValidationErrors(['code']);
    $this->postJson('/api/v1/transportation/zone-prefixes', ['zone_id' => $east['id'], 'postcode_prefix' => '8'])->assertCreated();
    $this->postJson('/api/v1/transportation/zone-prefixes', ['zone_id' => $city['id'], 'postcode_prefix' => '80 0'])->assertCreated()->assertJsonPath('data.postcode_prefix', '800');
    $this->postJson('/api/v1/transportation/zone-prefixes', ['zone_id' => $city['id'], 'postcode_prefix' => '800'])->assertUnprocessable()->assertJsonValidationErrors(['postcode_prefix']);

    $this->getJson('/api/v1/transportation/zones/resolve?country=CH&postcode=8001')->assertOk()->assertJsonPath('data.zone', 'CH-CITY');
    $this->getJson('/api/v1/transportation/zones/resolve?country=CH&postcode=8400')->assertOk()->assertJsonPath('data.zone', 'CH-E');
    $this->getJson('/api/v1/transportation/zones/resolve?country=CH&postcode=3000')->assertOk()->assertJsonPath('data.zone', null);
    $this->getJson('/api/v1/transportation/zones/resolve?country=IT&postcode=8001')->assertOk()->assertJsonPath('data.zone', null);

    $this->postJson('/api/v1/transportation/tariff-bands', ['tariff_table_id' => $table['id'], 'destination_zone' => 'CH-CITY', 'fixed_amount' => '30'])->assertCreated();
    $this->postJson('/api/v1/transportation/tariff-bands', ['tariff_table_id' => $table['id'], 'destination_zone' => 'CH-E', 'fixed_amount' => '45'])->assertCreated();
    $this->postJson('/api/v1/transportation/tariff-bands', ['tariff_table_id' => $table['id'], 'destination_zone' => 'LEGACY', 'fixed_amount' => '99'])->assertCreated();

    $base = ['carrier_id' => $carrier['id'], 'weight_kg' => '10'];
    $this->postJson('/api/v1/transportation/rates/calculate', [...$base, 'destination_country' => 'CH', 'destination_postcode' => '8001'])->assertOk()->assertJsonPath('data.total_amount', '30.00');
    $this->postJson('/api/v1/transportation/rates/calculate', [...$base, 'destination_country' => 'CH', 'destination_postcode' => '8400'])->assertOk()->assertJsonPath('data.total_amount', '45.00');
    // Backwards compatible: the free-text zone still works, and a postcode without a zone falls back to it.
    $this->postJson('/api/v1/transportation/rates/calculate', [...$base, 'destination_zone' => 'LEGACY'])->assertOk()->assertJsonPath('data.total_amount', '99.00');
    $this->postJson('/api/v1/transportation/rates/calculate', [...$base, 'destination_zone' => 'LEGACY', 'destination_country' => 'CH', 'destination_postcode' => '3000'])->assertOk()->assertJsonPath('data.total_amount', '99.00');

    $this->deleteJson('/api/v1/transportation/zones/'.$east['id'])->assertUnprocessable()->assertJsonValidationErrors(['id']);
    $this->deleteJson('/api/v1/transportation/zones/'.$city['id'])->assertUnprocessable();
});

test('zones are isolated per company and the global reference zones are read only', function (): void {
    $own = $this->postJson('/api/v1/transportation/zones', ['country' => 'DE', 'code' => 'DE-X', 'name' => 'Mine'])->assertCreated()->json('data');
    $this->postJson('/api/v1/transportation/zone-prefixes', ['zone_id' => $own['id'], 'postcode_prefix' => '20'])->assertCreated();

    $globalId = (string) Str::uuid7();
    DB::table('tms_zones')->insert(['id' => $globalId, 'tenant_id' => null, 'country' => 'DE', 'code' => 'DE-G', 'name' => 'Global', 'is_active' => true, 'created_at' => now(), 'updated_at' => now()]);
    DB::table('tms_zone_prefixes')->insert(['id' => (string) Str::uuid7(), 'tenant_id' => null, 'zone_id' => $globalId, 'country' => 'DE', 'postcode_prefix' => '2', 'created_at' => now(), 'updated_at' => now()]);

    $this->getJson('/api/v1/transportation/zones/resolve?country=DE&postcode=20095')->assertOk()->assertJsonPath('data.zone', 'DE-X');
    $this->getJson('/api/v1/transportation/zones/resolve?country=DE&postcode=24000')->assertOk()->assertJsonPath('data.zone', 'DE-G');
    $this->putJson('/api/v1/transportation/zones/'.$globalId, ['name' => 'Hacked'])->assertForbidden();
    $this->deleteJson('/api/v1/transportation/zones/'.$globalId)->assertForbidden();
    $this->postJson('/api/v1/transportation/zone-prefixes', ['zone_id' => $globalId, 'postcode_prefix' => '3'])->assertUnprocessable()->assertJsonValidationErrors(['zone_id']);

    $other = faTenant('Altra');
    faAct(faMember($other), $other);
    $this->getJson('/api/v1/transportation/zones/resolve?country=DE&postcode=20095')->assertOk()->assertJsonPath('data.zone', 'DE-G');
    $this->getJson('/api/v1/transportation/zones?country=DE')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.code', 'DE-G');
    $this->putJson('/api/v1/transportation/zones/'.$own['id'], ['name' => 'Stolen'])->assertForbidden();
    $this->postJson('/api/v1/transportation/zone-prefixes', ['zone_id' => $own['id'], 'postcode_prefix' => '9'])->assertUnprocessable();
});

test('the audit flags a billed weight beyond the tolerance as a weight discrepancy on the chargeable weight of the order', function (): void {
    $carrier = faCarrierWithTariff(['volumetric_kg_per_cbm' => '333', 'weight_tolerance_percent' => '2'])['carrier'];
    $order = faOrder($carrier['id'], ['weight_kg' => '400', 'volume_cbm' => '2']);

    $result = faAuditedLine($carrier['id'], ['transport_order_id' => $order['id'], 'billed_amount' => '100.00', 'billed_weight_kg' => '700', 'delivery_note_reference' => 'DDT-77']);
    expect($result['line'])->toMatchArray([
        'chargeable_weight_kg' => '666.000', 'expected_weight_kg' => '666.000', 'billed_weight_kg' => '700.000', 'weight_variance_kg' => '34.000',
        'weight_finding' => 'overweight', 'audit_status' => 'weight_discrepancy', 'delivery_note_reference' => 'DDT-77',
    ])->and($result['invoice']['audit_status'])->toBe('weight_discrepancy');

    $this->postJson('/api/v1/transportation/freight-invoices/'.$result['invoice']['id'].'/dispute', ['reason' => 'Billed weight too high'])->assertOk()->assertJsonPath('data.dispute_status', 'open');
});

test('a billed weight inside the tolerance, or none at all, keeps the line matched; an underweight is flagged too', function (): void {
    $carrier = faCarrierWithTariff(['volumetric_kg_per_cbm' => '333', 'weight_tolerance_percent' => '2'])['carrier'];
    $order = faOrder($carrier['id']);

    $within = faAuditedLine($carrier['id'], ['transport_order_id' => $order['id'], 'billed_amount' => '100.00', 'billed_weight_kg' => '670'], 'FA-A');
    expect($within['line'])->toMatchArray(['weight_variance_kg' => '4.000', 'weight_finding' => null, 'audit_status' => 'matched']);

    $none = faAuditedLine($carrier['id'], ['transport_order_id' => $order['id'], 'billed_amount' => '100.00'], 'FA-B');
    expect($none['line'])->toMatchArray(['weight_variance_kg' => null, 'weight_finding' => null, 'audit_status' => 'matched', 'chargeable_weight_kg' => '666.000']);

    $under = faAuditedLine($carrier['id'], ['transport_order_id' => $order['id'], 'billed_amount' => '100.00', 'billed_weight_kg' => '500'], 'FA-C');
    expect($under['line'])->toMatchArray(['weight_variance_kg' => '-166.000', 'weight_finding' => 'underweight', 'audit_status' => 'weight_discrepancy']);
});

test('an amount variance outranks the weight discrepancy on the line, while the weight finding stays on it', function (): void {
    $carrier = faCarrierWithTariff(['weight_tolerance_percent' => '1'])['carrier'];
    $order = faOrder($carrier['id'], ['weight_kg' => '400', 'volume_cbm' => '0']);

    $result = faAuditedLine($carrier['id'], ['transport_order_id' => $order['id'], 'billed_amount' => '140.00', 'billed_weight_kg' => '450']);
    expect($result['line'])->toMatchArray(['audit_status' => 'over_billed', 'weight_finding' => 'overweight', 'weight_variance_kg' => '50.000']);
});

test('the expected cost of an order follows its chargeable weight, its postcode zone and the surcharges it asks for', function (): void {
    $carrier = test()->postJson('/api/v1/transportation/carriers', ['code' => 'ORD', 'name' => 'Ordered', 'volumetric_kg_per_cbm' => '300'])->assertCreated()->json('data');
    $table = test()->postJson('/api/v1/transportation/tariff-tables', ['carrier_id' => $carrier['id'], 'name' => 'T', 'valid_from' => '2027-01-01', 'rate_basis' => 'weight'])->assertCreated()->json('data');
    $zone = $this->postJson('/api/v1/transportation/zones', ['country' => 'CH', 'code' => 'CH-Z', 'name' => 'Z'])->assertCreated()->json('data');
    $this->postJson('/api/v1/transportation/zone-prefixes', ['zone_id' => $zone['id'], 'postcode_prefix' => '6'])->assertCreated();
    $this->postJson('/api/v1/transportation/tariff-bands', ['tariff_table_id' => $table['id'], 'destination_zone' => 'CH-Z', 'price_per_kg' => '0.1'])->assertCreated();
    $this->postJson('/api/v1/transportation/tariff-surcharges', ['carrier_id' => $carrier['id'], 'surcharge_type' => 'tail_lift', 'calc_mode' => 'fixed', 'value' => '15'])->assertCreated();

    $order = $this->postJson('/api/v1/transportation/transport-orders', [
        'origin_name' => 'A', 'origin_location' => 'Via 1', 'destination_name' => 'B', 'destination_location' => 'Strasse 2',
        'weight_kg' => '100', 'volume_cbm' => '2', 'destination_country' => 'CH', 'destination_postcode' => '6900', 'surcharge_types' => ['tail_lift'],
    ])->assertCreated()->assertJsonPath('data.destination_postcode', '6900')->assertJsonPath('data.surcharge_types.0', 'tail_lift')->json('data');
    $this->postJson('/api/v1/transportation/transport-orders/'.$order['id'].'/plan')->assertOk();

    // 2 cbm x 300 = 600 kg chargeable, 0.10 per kg = 60.00, plus the 15.00 tail lift.
    $this->postJson('/api/v1/transportation/transport-orders/'.$order['id'].'/assign-carrier', ['carrier_id' => $carrier['id']])->assertOk()->assertJsonPath('data.expected_cost', '75.00');
    $this->postJson('/api/v1/transportation/transport-orders', ['origin_name' => 'A', 'origin_location' => 'x', 'destination_name' => 'B', 'destination_location' => 'y', 'weight_kg' => '1', 'surcharge_types' => ['teleport']])->assertUnprocessable()->assertJsonValidationErrors(['surcharge_types.0']);
});

test('an invoice line links a purchase order of the company and rejects an unknown one', function (): void {
    $carrier = faCarrierWithTariff()['carrier'];

    $this->postJson('/api/v1/transportation/freight-invoices', [
        'carrier_id' => $carrier['id'], 'invoice_number' => 'FA-PO', 'invoice_date' => '2027-06-30',
        'lines' => [['billed_amount' => '10', 'purchase_order_id' => (string) Str::uuid()]],
    ])->assertUnprocessable()->assertJsonValidationErrors(['lines.0.purchase_order_id']);
    $this->postJson('/api/v1/transportation/freight-invoices', [
        'carrier_id' => $carrier['id'], 'invoice_number' => 'FA-PO', 'invoice_date' => '2027-06-30',
        'lines' => [['billed_amount' => '10', 'billed_weight_kg' => '-1']],
    ])->assertUnprocessable()->assertJsonValidationErrors(['lines.0.billed_weight_kg']);
});
