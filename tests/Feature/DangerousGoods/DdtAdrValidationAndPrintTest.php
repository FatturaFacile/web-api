<?php

declare(strict_types=1);

use App\Contracts\DeliveryNoteAnnexProvider;
use App\Models\Product;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\DangerousGoods\Domain\Services\Adr1000PointsCalculator;
use Modules\DangerousGoods\Models\DeliveryNoteAdrSummary;

require_once __DIR__.'/DangerousGoodsSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => dgSetUp($this));

/**
 * ADR simulation of the lines [product, quantity, unit].
 *
 * @param  list<array{0: Product, 1: int|float, 2?: string}>  $lines
 * @param  array<string, mixed>  $extra
 */
function dgSimulate(object $test, array $lines, array $extra = []): TestResponse
{
    return $test->postJson(DG_API.'/adr/calculate-simulation', array_merge([
        'items' => array_map(static fn (array $line): array => ['product_id' => $line[0]->id, 'quantity' => $line[1], 'unit' => $line[2] ?? 'PZ'], $lines),
    ], $extra));
}

/** @return list<string> */
function dgCodes(TestResponse $response, string $path = 'data.warnings'): array
{
    return array_column($response->json($path), 'code');
}

function dgDriver(object $test, string $expiry, array $classes = ['base'], string $name = 'Mario Rossi'): string
{
    return (string) $test->postJson(DG_API.'/adr/drivers', ['driver_name' => $name, 'cfp_adr_number' => 'CFP-'.Str::random(5), 'cfp_adr_classes' => $classes, 'cfp_adr_expiry_date' => $expiry])
        ->assertCreated()->json('data.id');
}

function dgVehicle(object $test, array $fields = []): string
{
    return (string) $test->postJson(DG_API.'/adr/vehicles', array_merge(['license_plate' => 'AB'.random_int(100, 999).'CD'], $fields))->assertCreated()->json('data.id');
}

test('a load of 750 points is exempt and carries the 1.1.3.6 statement and the official description in the language of the origin', function (): void {
    $paint = dgProduct($this, '1263-II');

    $response = dgSimulate($this, [[$paint, 50]])->assertOk()
        ->assertJsonPath('data.language', 'it')
        ->assertJsonPath('data.points.total_points', 750)
        ->assertJsonPath('data.points.is_1000_points_exempt', true)
        ->assertJsonPath('data.points.requires_full_adr', false)
        ->assertJsonPath('data.points.restrictive_tunnel_code', 'D/E')
        ->assertJsonPath('data.points.category_breakdown.2.net_quantity', 250)
        ->assertJsonPath('data.points.category_breakdown.2.points', 750)
        ->assertJsonPath('data.lines.0.official_description', 'UN 1263 VERNICI, 3, II, (D/E)')
        ->assertJsonPath('data.statements.0', 'Trasporto secondo 1.1.3.6 ADR — Totale punti: 750/1000')
        ->assertJsonPath('data.requirements', [])
        ->assertJsonPath('data.blocked', false)
        ->assertJsonPath('data.driver.checked', false);

    expect(dgCodes($response))->toBe([]);
});

test('above 1000 points the full ADR applies with its requirements and the warning in the language of the user', function (): void {
    $paint = dgProduct($this, '1263-II');

    $response = dgSimulate($this, [[$paint, 100]])->assertOk()
        ->assertJsonPath('data.points.total_points', 1500)
        ->assertJsonPath('data.points.requires_full_adr', true)
        ->assertJsonPath('data.points.is_1000_points_exempt', false)
        ->assertJsonPath('data.statements', []);

    expect(array_column($response->json('data.requirements'), 'code'))->toBe(['ORANGE_PLATES', 'ADR_EQUIPMENT_KIT', 'WRITTEN_INSTRUCTIONS', 'DRIVER_CFP_ADR'])
        ->and($response->json('data.requirements.0.text'))->toBe('Pannelli arancioni sul veicolo')
        ->and(collect($response->json('data.warnings'))->firstWhere('code', 'FULL_ADR_REQUIRED')['text'])->toBe('Totale 1500 punti (soglia 1000): si applica l’ADR completo.');
});

test('the boundary is exact: 1000 points are exempt, 1001 are not', function (): void {
    $paint = dgProduct($this, '1263-II');
    $oxidiser = dgProduct($this, '1942-III', ['content_per_unit' => 25, 'content_unit' => 'kg', 'density_kg_l' => null], 'Nitrato');

    dgSimulate($this, [[$paint, 333, 'L']])->assertOk()->assertJsonPath('data.points.total_points', 999)->assertJsonPath('data.points.requires_full_adr', false);
    dgSimulate($this, [[$paint, 334, 'L']])->assertOk()->assertJsonPath('data.points.total_points', 1002)->assertJsonPath('data.points.requires_full_adr', true);
    dgSimulate($this, [[$oxidiser, 1000, 'KG']])->assertOk()->assertJsonPath('data.points.total_points', 1000)->assertJsonPath('data.points.requires_full_adr', false);
    dgSimulate($this, [[$oxidiser, 1001, 'KG']])->assertOk()->assertJsonPath('data.points.total_points', 1001)->assertJsonPath('data.points.requires_full_adr', true);
    dgSimulate($this, [[$oxidiser, 40, 'PZ']])->assertOk()->assertJsonPath('data.points.total_points', 1000);
});

test('category 0 goods trigger the full ADR with any quantity', function (): void {
    $infectious = dgProduct($this, '2814-X', ['content_per_unit' => 1, 'content_unit' => 'kg', 'density_kg_l' => null], 'Campione biologico');

    $response = dgSimulate($this, [[$infectious, 0.01, 'KG']])->assertOk()
        ->assertJsonPath('data.points.requires_full_adr', true)
        ->assertJsonPath('data.points.has_category_zero', true)
        ->assertJsonPath('data.points.total_points', 0)
        ->assertJsonPath('data.points.restrictive_tunnel_code', 'C/E');

    expect(dgCodes($response))->toContain('CATEGORY_ZERO_PRESENT', 'FULL_ADR_REQUIRED');
});

test('limited quantities stay out of the points and report their gross mass, with the alert above 8 tonnes', function (): void {
    $limited = dgProduct($this, '1263-II', ['is_limited_quantity' => true]);

    dgSimulate($this, [[$limited, 100]])->assertOk()
        ->assertJsonPath('data.points.total_points', 0)
        ->assertJsonPath('data.points.limited_quantity_gross_kg', 600)
        ->assertJsonPath('data.points.limited_quantity_limit_exceeded', false)
        ->assertJsonPath('data.statements.0', 'Quantità limitate (LQ): 600 kg lordi');

    $response = dgSimulate($this, [[$limited, 7000]])->assertOk()
        ->assertJsonPath('data.points.limited_quantity_limit_exceeded', true)
        ->assertJsonPath('data.points.requires_full_adr', false);

    expect(dgCodes($response))->toBe(['LQ_GROSS_MASS_EXCEEDED'])
        ->and(array_column($response->json('data.requirements'), 'code'))->toBe(['ORANGE_PLATES']);
});

test('the restrictive tunnel code is the most restrictive of the load', function (): void {
    $paint = dgProduct($this, '1263-II');
    $gas = dgProduct($this, '1978-X', ['content_per_unit' => 10, 'content_unit' => 'kg', 'density_kg_l' => null], 'Propano');
    $acid = dgProduct($this, '1830-II', [], 'Acido');

    dgSimulate($this, [[$paint, 1], [$acid, 1]])->assertOk()->assertJsonPath('data.points.restrictive_tunnel_code', 'D/E');
    dgSimulate($this, [[$paint, 1], [$gas, 1], [$acid, 1]])->assertOk()->assertJsonPath('data.points.restrictive_tunnel_code', 'B/D');
});

test('products without dangerous goods profile leave the transport out of the ADR', function (): void {
    $plain = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Carta', 'unit_measure' => 'PZ']);

    dgSimulate($this, [[$plain, 10]])->assertOk()
        ->assertJsonPath('data.has_dangerous_goods', false)
        ->assertJsonPath('data.lines', [])
        ->assertJsonPath('data.points.total_points', 0)
        ->assertJsonPath('data.blocked', false);
});

test('a prohibited mixed loading is reported with the ADR 7.5.2 reason and blocks', function (): void {
    $paint = dgProduct($this, '1263-II');
    $oxidiser = dgProduct($this, '1942-III', ['content_per_unit' => 25, 'content_unit' => 'kg', 'density_kg_l' => null], 'Nitrato');

    $response = dgSimulate($this, [[$paint, 1], [$oxidiser, 1]])->assertOk()
        ->assertJsonPath('data.blocked', true)
        ->assertJsonPath('data.mixed_loading.has_prohibited', true)
        ->assertJsonPath('data.mixed_loading.violations.0.class_a', '3')
        ->assertJsonPath('data.mixed_loading.violations.0.class_b', '5.1')
        ->assertJsonPath('data.mixed_loading.violations.0.reason_code', 'OXIDISER_FLAMMABLE_LIQUID')
        ->assertJsonPath('data.mixed_loading.violations.0.reason', 'Comburenti (5.1) e liquidi infiammabili (3): carico in comune vietato.');

    expect($response->json('data.mixed_loading.violations'))->toHaveCount(1);
});

test('a delivery note that mixes prohibited classes cannot be confirmed', function (): void {
    $paint = dgProduct($this, '1263-II');
    $oxidiser = dgProduct($this, '1942-III', ['content_per_unit' => 25, 'content_unit' => 'kg', 'density_kg_l' => null], 'Nitrato');
    $note = dgNote(dgCustomer(), [[$paint, 1], [$oxidiser, 1]]);
    $this->actor->forceFill(['locale' => 'it'])->save();

    $this->postJson(DG_API.'/invoicing/delivery-notes/'.$note->id.'/dispatch')
        ->assertStatus(422)
        ->assertJsonPath('code', 'MIXED_LOADING_PROHIBITED')
        ->assertJsonPath('context.violations.0.rule', 'prohibited')
        ->assertJsonPath('detail', 'Carico misto vietato (ADR 7.5.2): nel documento sono presenti merci che non possono essere caricate insieme.');

    expect($note->refresh()->status)->toBe('draft')
        ->and($note->shipping_status)->toBe('draft')
        ->and(DeliveryNoteAdrSummary::query()->where('delivery_note_id', $note->id)->exists())->toBeFalse();

    // Removing the oxidiser line lets the delivery note go out.
    $note->items()->where('product_id', $oxidiser->id)->delete();

    $this->postJson(DG_API.'/invoicing/delivery-notes/'.$note->id.'/dispatch')->assertSuccessful();
    expect($note->refresh()->status)->toBe('issued');
});

test('a conditional mixed loading does not block the dispatch and is stored with the delivery note', function (): void {
    $paint = dgProduct($this, '1263-II');
    $acid = dgProduct($this, '1830-II', [], 'Acido');
    $note = dgNote(dgCustomer(), [[$paint, 2], [$acid, 2]]);

    $this->postJson(DG_API.'/invoicing/delivery-notes/'.$note->id.'/dispatch')->assertSuccessful();

    $summary = DeliveryNoteAdrSummary::query()->where('delivery_note_id', $note->id)->sole();

    expect($summary->has_mixed_loading_violation)->toBeTrue()
        ->and(array_column($summary->adr_validation_warnings_json, 'code'))->toContain('MIXED_LOADING_SEGREGATION');

    $this->getJson(DG_API.'/ddt/'.$note->id.'/adr-summary')->assertOk()
        ->assertJsonPath('data.blocked', false)
        ->assertJsonPath('data.mixed_loading.has_conditional', true);
});

test('the ADR snapshot of a dispatched delivery note keeps the points, the tunnel code and the category breakdown', function (): void {
    $paint = dgProduct($this, '1263-II');
    $note = dgNote(dgCustomer(), [[$paint, 50]]);

    $this->postJson(DG_API.'/invoicing/delivery-notes/'.$note->id.'/dispatch')->assertSuccessful();

    $summary = DeliveryNoteAdrSummary::query()->where('delivery_note_id', $note->id)->sole();

    expect((float) $summary->total_adr_points)->toEqual(750.0)
        ->and($summary->is_1000_points_exempt)->toBeTrue()
        ->and($summary->has_mixed_loading_violation)->toBeFalse()
        ->and($summary->restrictive_tunnel_code)->toBe('D/E')
        ->and($summary->driver_adr_valid)->toBeNull()
        ->and($summary->category_breakdown_json[2]['points'])->toEqual(750.0)
        ->and($summary->calculated_at)->not->toBeNull()
        ->and(DB::table('delivery_note_adr_summaries')->where('delivery_note_id', $note->id)->count())->toBe(1);
});

test('a delivery note without dangerous goods has no snapshot and dispatches as before', function (): void {
    $plain = Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Carta', 'unit_measure' => 'PZ']);
    $note = dgNote(dgCustomer(), [[$plain, 3]]);

    $this->postJson(DG_API.'/invoicing/delivery-notes/'.$note->id.'/dispatch')->assertSuccessful();

    expect(DeliveryNoteAdrSummary::query()->count())->toBe(0);
});

test('an expired driver certificate and a poorly equipped vehicle are reported above 1000 points', function (): void {
    $paint = dgProduct($this, '1263-II');
    $driver = dgDriver($this, now()->subDay()->toDateString());
    $vehicle = dgVehicle($this, ['has_orange_plates' => false, 'has_adr_equipment_kit' => false, 'tunnel_permit_category' => 'E']);

    $response = dgSimulate($this, [[$paint, 100]], ['driver_certificate_id' => $driver, 'vehicle_profile_id' => $vehicle])->assertOk()
        ->assertJsonPath('data.driver.checked', true)
        ->assertJsonPath('data.driver.valid', false)
        ->assertJsonPath('data.vehicle.valid', false);

    expect(dgCodes($response))->toContain('DRIVER_CFP_EXPIRED', 'ORANGE_PLATES_MISSING', 'ADR_KIT_MISSING', 'TUNNEL_CATEGORY_FORBIDDEN');
    expect(collect($response->json('data.warnings'))->firstWhere('code', 'DRIVER_CFP_EXPIRED')['text'])->toContain('Mario Rossi')->toContain(now()->subDay()->toDateString());
});

test('a valid certificate on the day of the shipment and an equipped vehicle pass the check', function (): void {
    $paint = dgProduct($this, '1263-II');
    $driver = dgDriver($this, now()->toDateString());
    $vehicle = dgVehicle($this, ['has_orange_plates' => true, 'has_adr_equipment_kit' => true, 'tunnel_permit_category' => 'D', 'adr_vehicle_certificate_expiry' => now()->addYear()->toDateString()]);

    $response = dgSimulate($this, [[$paint, 100]], ['driver_certificate_id' => $driver, 'vehicle_profile_id' => $vehicle])->assertOk()
        ->assertJsonPath('data.driver.valid', true)
        ->assertJsonPath('data.vehicle.valid', true);

    expect(collect($response->json('data.warnings'))->where('severity', 'error')->all())->toBe([]);

    // The same certificate is expired for a shipment planned the day after.
    $late = dgSimulate($this, [[$paint, 100]], ['driver_certificate_id' => $driver, 'vehicle_profile_id' => $vehicle, 'date' => now()->addDay()->toDateString()])->assertOk();

    expect(dgCodes($late))->toContain('DRIVER_CFP_EXPIRED')->and($late->json('data.driver.valid'))->toBeFalse();
});

test('a missing driver or vehicle is reported when the full ADR applies and ignored when it does not', function (): void {
    $paint = dgProduct($this, '1263-II');

    expect(dgCodes(dgSimulate($this, [[$paint, 100]])->assertOk()))->toContain('DRIVER_CERTIFICATE_MISSING', 'VEHICLE_PROFILE_MISSING');
    expect(dgCodes(dgSimulate($this, [[$paint, 10]], ['driver_certificate_id' => dgDriver($this, now()->subYear()->toDateString())])->assertOk()))->toBe([]);
});

test('the certificate must cover the classes loaded: class 1 and 7 need their own specialisation', function (): void {
    $acid = dgProduct($this, '1830-II', [], 'Acido');
    $driver = dgDriver($this, now()->addYear()->toDateString(), ['3']);

    $response = dgSimulate($this, [[$acid, 100]], ['driver_certificate_id' => $driver])->assertOk()->assertJsonPath('data.driver.valid', false);

    expect(collect($response->json('data.warnings'))->firstWhere('code', 'DRIVER_CFP_CLASS_NOT_COVERED')['text'])->toContain('8');

    $explosive = dgProduct($this, '0012-X', ['content_per_unit' => 1, 'content_unit' => 'kg', 'density_kg_l' => null, 'net_explosive_mass_kg' => 0.5], 'Cartucce');
    $base = dgDriver($this, now()->addYear()->toDateString(), ['base'], 'Luigi Bianchi');
    $specialist = dgDriver($this, now()->addYear()->toDateString(), ['base', '1'], 'Anna Verdi');

    // Category 4 (multiplier 0) never reaches the threshold: the class 1 check runs with a category 0 load next to it.
    $infectious = dgProduct($this, '2814-X', ['content_per_unit' => 1, 'content_unit' => 'kg', 'density_kg_l' => null], 'Campione');

    expect(dgCodes(dgSimulate($this, [[$explosive, 1], [$infectious, 1]], ['driver_certificate_id' => $base])->assertOk()))->toContain('DRIVER_CFP_CLASS_NOT_COVERED')
        ->and(dgCodes(dgSimulate($this, [[$explosive, 1], [$infectious, 1]], ['driver_certificate_id' => $specialist])->assertOk()))->not->toContain('DRIVER_CFP_CLASS_NOT_COVERED');
});

test('the driver and the vehicle assigned to a delivery note are used by its checks and kept in the snapshot', function (): void {
    $paint = dgProduct($this, '1263-II');
    $note = dgNote(dgCustomer(), [[$paint, 100]]);
    $driver = dgDriver($this, now()->addMonths(6)->toDateString());
    $vehicle = dgVehicle($this, ['has_orange_plates' => true, 'has_adr_equipment_kit' => true]);

    $this->getJson(DG_API.'/ddt/'.$note->id.'/adr-summary')->assertOk()->assertJsonPath('data.driver.valid', false);

    $this->putJson(DG_API.'/ddt/'.$note->id.'/adr-assignment', ['driver_certificate_id' => $driver, 'vehicle_profile_id' => $vehicle])->assertOk()
        ->assertJsonPath('data.driver.valid', true)
        ->assertJsonPath('data.vehicle.valid', true);

    $summary = DeliveryNoteAdrSummary::query()->where('delivery_note_id', $note->id)->sole();

    expect($summary->driver_certificate_id)->toBe($driver)->and($summary->vehicle_profile_id)->toBe($vehicle)->and($summary->driver_adr_valid)->toBeTrue()
        ->and((float) $summary->total_adr_points)->toEqual(1500.0)->and($summary->is_1000_points_exempt)->toBeFalse();

    $this->putJson(DG_API.'/ddt/'.$note->id.'/adr-assignment', ['driver_certificate_id' => (string) Str::uuid()])->assertStatus(422)->assertJsonValidationErrors('driver_certificate_id');
});

test('the vehicle of the delivery note is found by its licence plate when none is assigned', function (): void {
    $paint = dgProduct($this, '1263-II');
    dgVehicle($this, ['license_plate' => 'ZZ999AA', 'has_orange_plates' => true, 'has_adr_equipment_kit' => true]);
    $note = dgNote(dgCustomer(), [[$paint, 100]]);
    $note->forceFill(['carrier_license_plate' => 'ZZ999AA'])->save();

    $this->getJson(DG_API.'/ddt/'.$note->id.'/adr-summary')->assertOk()->assertJsonPath('data.vehicle.valid', true);
});

test('the summary of a delivery note prints the official descriptions in the language asked for', function (): void {
    $paint = dgProduct($this, '1263-II');
    $note = dgNote(dgCustomer(), [[$paint, 50]]);

    foreach (['it' => 'VERNICI', 'de' => 'FARBE', 'fr' => 'PEINTURE', 'en' => 'PAINT'] as $language => $name) {
        $this->getJson(DG_API.'/ddt/'.$note->id.'/adr-summary?language='.$language)->assertOk()
            ->assertJsonPath('data.language', $language)
            ->assertJsonPath('data.lines.0.official_description', 'UN 1263 '.$name.', 3, II, (D/E)');
    }

    $this->getJson(DG_API.'/ddt/'.$note->id.'/adr-summary?language=es')->assertStatus(422);
    $this->getJson(DG_API.'/ddt/'.(string) Str::uuid().'/adr-summary')->assertStatus(404)->assertJsonPath('code', 'DELIVERY_NOTE_NOT_FOUND');
});

test('the environmental hazard suffix is printed in the language of the document', function (): void {
    $diesel = dgProduct($this, '1202-III', [], 'Gasolio');

    dgSimulate($this, [[$diesel, 1]], ['language' => 'de'])->assertOk()->assertJsonPath('data.lines.0.official_description', 'UN 1202 DIESELKRAFTSTOFF, 3, III, (D/E), UMWELTGEFÄHRDEND');
    dgSimulate($this, [[$diesel, 1]], ['language' => 'en'])->assertOk()->assertJsonPath('data.lines.0.official_description', 'UN 1202 DIESEL FUEL, 3, III, (D/E), ENVIRONMENTALLY HAZARDOUS');
});

test('the N.O.S. technical name is printed after the proper shipping name', function (): void {
    $nos = dgProduct($this, '1993-II', ['custom_technical_name_it' => 'toluene', 'custom_technical_name_en' => 'toluene'], 'Diluente');

    dgSimulate($this, [[$nos, 1]])->assertOk()->assertJsonPath('data.lines.0.official_description', 'UN 1993 LIQUIDO INFIAMMABILE, N.A.S. (toluene), 3, II, (D/E)');
});

test('the written instructions of ADR 5.4.3 are generated as a PDF for a delivery note with dangerous goods only', function (): void {
    $paint = dgProduct($this, '1263-II');
    $note = dgNote(dgCustomer(), [[$paint, 100]]);
    $plain = dgNote(dgCustomer(), [[Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Carta', 'unit_measure' => 'PZ']), 1]]);

    $response = $this->get(DG_API.'/ddt/'.$note->id.'/adr-instructions-pdf?language=fr');

    $response->assertOk();

    expect((string) $response->headers->get('Content-Type'))->toContain('application/pdf')
        ->and((string) $response->headers->get('Content-Disposition'))->toContain('adr-instructions-'.$note->ddt_number)
        ->and(substr((string) $response->getContent(), 0, 4))->toBe('%PDF');

    $this->getJson(DG_API.'/ddt/'.$plain->id.'/adr-instructions-pdf')->assertStatus(422)->assertJsonPath('code', 'NO_DANGEROUS_GOODS');
});

test('the delivery note print carries the ADR block with the descriptions, the category table and the exemption statement', function (): void {
    $paint = dgProduct($this, '1263-II');
    $note = dgNote(dgCustomer(), [[$paint, 50]]);

    $annex = app(DeliveryNoteAnnexProvider::class)->annexFor((string) $note->id, 'it');

    expect($annex)->not->toBeNull()->and($annex['evaluation']['lines'][0]['official_description'])->toBe('UN 1263 VERNICI, 3, II, (D/E)');

    $html = view('dangerous-goods::partials.delivery-note-adr', ['adr' => $annex])->render();

    expect($html)->toContain('Merci pericolose (ADR 5.4.1.1.1)')
        ->toContain('UN 1263 VERNICI, 3, II, (D/E)')
        ->toContain('Riepilogo ADR per categoria di trasporto')
        ->toContain('Trasporto secondo 1.1.3.6 ADR — Totale punti: 750/1000')
        ->toContain('(D/E)');

    $german = app(DeliveryNoteAnnexProvider::class)->annexFor((string) $note->id, 'de');

    expect($german['evaluation']['lines'][0]['official_description'])->toBe('UN 1263 FARBE, 3, II, (D/E)');
    expect(trim(view('dangerous-goods::partials.delivery-note-adr', ['adr' => null])->render()))->toBe('');

    $plain = dgNote(dgCustomer(), [[Product::create(['sku' => 'P-'.Str::random(6), 'name' => 'Carta', 'unit_measure' => 'PZ']), 1]]);

    expect(app(DeliveryNoteAnnexProvider::class)->annexFor((string) $plain->id, 'it'))->toBeNull()
        ->and(app(DeliveryNoteAnnexProvider::class)->annexFor((string) Str::uuid(), 'it'))->toBeNull();
});

test('the simulation validates its payload and only reaches the products of the company', function (): void {
    $paint = dgProduct($this, '1263-II');
    $foreign = app(TenantContext::class)->runWithTenant($this->otherTenant, fn (): Product => Product::create(['sku' => 'F-'.Str::random(6), 'name' => 'Estraneo']));

    $this->postJson(DG_API.'/adr/calculate-simulation', [])->assertStatus(422)->assertJsonValidationErrors('items');
    $this->postJson(DG_API.'/adr/calculate-simulation', ['items' => [['product_id' => $paint->id, 'quantity' => -1]]])->assertStatus(422)->assertJsonValidationErrors('items.0.quantity');
    $this->postJson(DG_API.'/adr/calculate-simulation', ['items' => [['product_id' => $foreign->id, 'quantity' => 1]]])->assertStatus(422)->assertJsonValidationErrors('items.0.product_id');
    $this->postJson(DG_API.'/adr/calculate-simulation', ['items' => [['product_id' => $paint->id, 'quantity' => 1]], 'language' => 'es'])->assertStatus(422)->assertJsonValidationErrors('language');
});

test('the delivery note of another company is not reachable', function (): void {
    $paint = dgProduct($this, '1263-II');
    $note = dgNote(dgCustomer(), [[$paint, 100]]);

    logisticsUser($this->otherTenant);

    $this->getJson(DG_API.'/ddt/'.$note->id.'/adr-summary')->assertStatus(404);
    $this->get(DG_API.'/ddt/'.$note->id.'/adr-instructions-pdf')->assertStatus(404);
    $this->putJson(DG_API.'/ddt/'.$note->id.'/adr-assignment', [])->assertStatus(404);
});

test('drivers and vehicles are managed through the API', function (): void {
    $driverId = dgDriver($this, now()->addYear()->toDateString(), ['base', 'tank']);
    $vehicleId = dgVehicle($this, ['license_plate' => 'AA111BB', 'tunnel_permit_category' => 'C']);

    $this->getJson(DG_API.'/adr/drivers')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.cfp_adr_classes', ['base', 'tank'])->assertJsonPath('data.0.is_expired', false);
    $this->putJson(DG_API.'/adr/drivers/'.$driverId, ['cfp_adr_expiry_date' => now()->subDay()->toDateString()])->assertOk()->assertJsonPath('data.is_expired', true);
    $this->postJson(DG_API.'/adr/drivers', ['driver_name' => 'X', 'cfp_adr_number' => '1', 'cfp_adr_classes' => ['nonsense'], 'cfp_adr_expiry_date' => '2030-01-01'])->assertStatus(422)->assertJsonValidationErrors('cfp_adr_classes.0');

    $this->postJson(DG_API.'/adr/vehicles', ['license_plate' => 'AA111BB'])->assertStatus(422)->assertJsonValidationErrors('license_plate');
    $this->putJson(DG_API.'/adr/vehicles/'.$vehicleId, ['has_orange_plates' => true, 'tunnel_permit_category' => 'Z'])->assertStatus(422)->assertJsonValidationErrors('tunnel_permit_category');
    $this->putJson(DG_API.'/adr/vehicles/'.$vehicleId, ['has_orange_plates' => true])->assertOk()->assertJsonPath('data.has_orange_plates', true)->assertJsonPath('data.license_plate', 'AA111BB');

    $this->deleteJson(DG_API.'/adr/drivers/'.$driverId)->assertOk();
    $this->deleteJson(DG_API.'/adr/vehicles/'.$vehicleId)->assertOk();
    $this->getJson(DG_API.'/adr/drivers')->assertOk()->assertJsonCount(0, 'data');
    $this->deleteJson(DG_API.'/adr/vehicles/'.$vehicleId)->assertStatus(404)->assertJsonPath('code', 'VEHICLE_NOT_FOUND');
});

test('the calculation reads the multipliers from the configuration', function (): void {
    config(['dangerous_goods.points.multipliers' => [1 => 50, 2 => 6, 3 => 1, 4 => 0], 'dangerous_goods.points.threshold' => 2000]);
    app()->forgetInstance(Adr1000PointsCalculator::class);

    $paint = dgProduct($this, '1263-II');

    dgSimulate($this, [[$paint, 100]])->assertOk()
        ->assertJsonPath('data.points.total_points', 3000)
        ->assertJsonPath('data.points.threshold', 2000)
        ->assertJsonPath('data.points.requires_full_adr', true);
});
