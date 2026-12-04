<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\EmissionFactorLibrarySeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Sustainability\Models\EsgEmissionFactor;
use Modules\Sustainability\Support\OfficialFactorLibrary;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2027-06-15 09:00:00');
    Storage::fake('local');
    $this->tenant = Tenant::create(['name' => 'Esg '.Str::random(4), 'legal_name' => 'Esg Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $this->owner = cockpitMember($this->tenant, 'owner');
    cockpitAct($this->owner, $this->tenant);
});

afterEach(fn () => app(TenantContext::class)->clear());

function cockpitMember(Tenant $tenant, string $role): User
{
    $user = User::create(['name' => ucfirst($role).' '.Str::random(4), 'email' => Str::random(10).'@cockpit-test.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $user->tenants()->attach($tenant->id, ['id' => (string) Str::uuid(), 'role' => $role]);

    return $user;
}

function cockpitAct(User $user, Tenant $tenant): void
{
    app(TenantContext::class)->setTenant($tenant);
    Sanctum::actingAs($user);
    test()->withHeaders(['X-Tenant-Id' => (string) $tenant->id]);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function cockpitPeriod(array $overrides = []): array
{
    return test()->postJson('/api/v1/sustainability/periods', [
        'name' => 'FY 2027',
        'starts_on' => '2027-01-01',
        'ends_on' => '2027-12-31',
        'revenue' => 10000000,
        'employees_fte' => 25,
        'currency' => 'EUR',
        'standard' => 'EFRAG_VSME',
        ...$overrides,
    ])->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function cockpitEntry(string $periodId, array $overrides = []): array
{
    return test()->postJson("/api/v1/sustainability/periods/{$periodId}/emission-entries", [
        'activity_type' => 'electricity_grid',
        'activity_date' => '2027-03-31',
        'quantity' => 10000,
        'unit' => 'kWh',
        'region' => 'CH',
        ...$overrides,
    ])->assertCreated()->json('data');
}

it('installs the official factor library once and filters it by database, region, scope and year', function (): void {
    $created = $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk()->json('created');
    expect($created)->toBe(count(OfficialFactorLibrary::entries()));

    $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk()->assertJsonPath('created', 0);

    $swiss = $this->getJson('/api/v1/sustainability/factors?source_database=BAFU_FOEN_CH&region=CH&scope=2&source_year=2024&per_page=100')->assertOk();
    expect($swiss->json('data'))->not->toBeEmpty();
    foreach ($swiss->json('data') as $factor) {
        expect($factor['source_database'])->toBe('BAFU_FOEN_CH')->and($factor['scope'])->toBe(2);
    }

    $electricity = collect($swiss->json('data'))->firstWhere('activity_type', 'electricity_grid');
    expect($electricity['market_based_kg_co2e_per_unit'])->not->toBeNull()
        ->and($electricity['source_reference_url'])->toStartWith('https://');

    $this->getJson('/api/v1/sustainability/factors?source_database=NOPE')->assertUnprocessable();
});

it('seeds the library for every company and registers the cockpit dictionary', function (): void {
    $this->seed(EmissionFactorLibrarySeeder::class);

    expect(EsgEmissionFactor::query()->where('tenant_id', $this->tenant->id)->where('source_database', 'ISPRA_IT')->exists())->toBeTrue();
    expect(file_get_contents(database_path('seeders/FrontendTranslationSeeder.php')))->toContain('SustainabilityCockpitFrontendTranslations::all($locale)');
    expect(file_get_contents(database_path('seeders/DatabaseSeeder.php')))->toContain('EmissionFactorLibrarySeeder::class');
});

it('records a manual Scope 2 entry with the location-based and market-based result and the audit formula', function (): void {
    $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk();
    $period = cockpitPeriod();

    $entry = cockpitEntry($period['id']);
    expect($entry['co2e_kg'])->toBe('1280.0000')
        ->and($entry['market_based_co2e_kg'])->toBe('4100.0000')
        ->and($entry['scope_code'])->toBe('Scope2_IndirectEnergy')
        ->and($entry['ghg_category'])->toBe('PurchasedElectricity')
        ->and($entry['origin'])->toBe('manual')
        ->and($entry['reporting_period_id'])->toBe($period['id'])
        ->and($entry['formula'])->toContain('x 0.12800000 kgCO2e/kWh = 1280.0000 kgCO2e');

    $green = cockpitEntry($period['id'], ['renewable_certificate' => true, 'quantity' => 5000]);
    expect($green['co2e_kg'])->toBe('640.0000')->and($green['market_based_co2e_kg'])->toBe('0.0000');

    $shown = $this->getJson('/api/v1/sustainability/emission-entries/'.$entry['id'])->assertOk()->json('data');
    expect($shown['factor']['source_database'])->toBe('BAFU_FOEN_CH')->and($shown['factor']['region'])->toBe('CH');
});

it('rejects a manual entry outside the period, with an unknown unit or without a factor', function (): void {
    $period = cockpitPeriod();

    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/emission-entries", ['activity_type' => 'fuel_diesel', 'activity_date' => '2028-02-01', 'quantity' => 10, 'unit' => 'l'])->assertUnprocessable()->assertJsonValidationErrors('activity_date');
    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/emission-entries", ['activity_type' => 'fuel_diesel', 'activity_date' => '2027-02-01', 'quantity' => 10, 'unit' => 'kWh'])->assertUnprocessable();
    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/emission-entries", ['activity_type' => 'fuel_diesel', 'activity_date' => '2027-02-01', 'quantity' => 0, 'unit' => 'l'])->assertUnprocessable()->assertJsonValidationErrors('quantity');
});

it('verifies and un-verifies an entry, freezes a verified entry and filters the ledger', function (): void {
    $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk();
    $period = cockpitPeriod();
    $entry = cockpitEntry($period['id']);
    cockpitEntry($period['id'], ['activity_type' => 'fuel_diesel', 'unit' => 'l', 'quantity' => 100, 'region' => 'IT', 'activity_date' => '2027-04-02']);

    $this->postJson("/api/v1/sustainability/emission-entries/{$entry['id']}/verify")->assertOk()->assertJsonPath('data.is_verified', true);
    $this->putJson("/api/v1/sustainability/emission-entries/{$entry['id']}", ['quantity' => 11000])->assertUnprocessable();

    $verified = $this->getJson("/api/v1/sustainability/periods/{$period['id']}/emission-entries?is_verified=1")->assertOk();
    expect($verified->json('data'))->toHaveCount(1)->and($verified->json('data.0.id'))->toBe($entry['id']);

    $diesel = $this->getJson("/api/v1/sustainability/periods/{$period['id']}/emission-entries?scope=1&category=mobile_combustion&sort=co2e_kg&direction=desc")->assertOk();
    expect($diesel->json('data'))->toHaveCount(1)->and($diesel->json('data.0.co2e_kg'))->toBe('265.0000');

    $this->postJson("/api/v1/sustainability/emission-entries/{$entry['id']}/unverify")->assertOk()->assertJsonPath('data.is_verified', false);
    $this->putJson("/api/v1/sustainability/emission-entries/{$entry['id']}", ['quantity' => 11000])->assertOk()->assertJsonPath('data.co2e_kg', '1408.0000');
});

it('reports the footprint by scope and category with Scope 2 dual reporting, intensity and trend', function (): void {
    $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk();
    $period = cockpitPeriod();
    cockpitEntry($period['id']);
    cockpitEntry($period['id'], ['activity_type' => 'natural_gas', 'unit' => 'm3', 'quantity' => 1000, 'region' => 'IT', 'activity_date' => '2027-02-10']);
    cockpitEntry($period['id'], ['activity_type' => 'business_travel_air', 'unit' => 'km', 'quantity' => 2000, 'region' => 'EU', 'activity_date' => '2027-05-10']);

    $footprint = $this->getJson("/api/v1/sustainability/periods/{$period['id']}/footprint")->assertOk()->json('data');

    expect($footprint['totals']['scope_1_tco2e'])->toBe('1.975')
        ->and($footprint['totals']['scope_2_location_tco2e'])->toBe('1.280')
        ->and($footprint['totals']['scope_2_market_tco2e'])->toBe('4.100')
        ->and($footprint['totals']['scope_3_tco2e'])->toBe('0.306')
        ->and($footprint['scope2']['delta_kg'])->toBe('2820.0000')
        ->and(array_column($footprint['categories'], 'ghg_category'))->toEqualCanonicalizing(['StationaryCombustion', 'PurchasedElectricity', 'BusinessTravelCat6'])
        ->and($footprint['intensity']['tco2e_per_million_revenue'])->not->toBeNull()
        ->and($footprint['intensity']['tco2e_per_fte'])->not->toBeNull()
        ->and($footprint['trend'])->toHaveCount(1)
        ->and($footprint['verification']['records'])->toBe(3);
});

it('imports an OCR utility bill with the guarantee of origin and replaces it when imported again', function (): void {
    $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk();
    $period = cockpitPeriod();
    $bill = [
        'supplier_name' => 'Axpo Italia',
        'document_number' => 'BOL-2027-0042',
        'meter_id' => 'IT001E12345678',
        'billing_period_start' => '2027-01-01',
        'billing_period_end' => '2027-03-31',
        'energy_type' => 'electricity',
        'quantity' => 12000,
        'unit' => 'kWh',
        'region' => 'IT',
        'guarantee_of_origin' => true,
        'ocr_confidence' => 92.5,
    ];

    $created = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/utility-bills", $bill)->assertCreated();
    $entry = $created->json('data.0');
    expect($entry['origin'])->toBe('ocr')
        ->and($entry['co2e_kg'])->toBe('3108.0000')
        ->and($entry['market_based_co2e_kg'])->toBe('0.0000')
        ->and($entry['calculation_method'])->toBe('MarketBased')
        ->and($entry['source_document_type'])->toBe('utility_bill')
        ->and($entry['audit_trail_metadata']['meter_type'])->toBe('POD')
        ->and($entry['audit_trail_metadata']['guarantee_of_origin'])->toBeTrue()
        ->and($entry['data_quality'])->toBe('measured');

    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/utility-bills", [...$bill, 'quantity' => 13000, 'ocr_confidence' => 60])->assertCreated();
    $list = $this->getJson("/api/v1/sustainability/periods/{$period['id']}/emission-entries?origin=ocr")->assertOk();
    expect($list->json('data'))->toHaveCount(1)->and($list->json('data.0.co2e_kg'))->toBe('3367.0000')->and($list->json('data.0.data_quality'))->toBe('estimated');

    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/utility-bills", [...$bill, 'billing_period_end' => '2028-01-31'])->assertUnprocessable()->assertJsonValidationErrors('billing_period_end');
    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/utility-bills", [...$bill, 'unit' => 'l'])->assertUnprocessable()->assertJsonValidationErrors('unit');
    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/utility-bills", [...$bill, 'energy_type' => 'natural_gas', 'unit' => 'Smc', 'quantity' => 500, 'guarantee_of_origin' => false, 'document_number' => 'GAS-1'])->assertCreated()->assertJsonPath('data.0.activity_unit', 'm3');
});

it('moves a period from open to verified to published and locks the data on the way', function (): void {
    $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk();
    $period = cockpitPeriod();
    $entry = cockpitEntry($period['id']);

    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/publish")->assertUnprocessable();
    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/verify")->assertOk()->assertJsonPath('data.status', 'verified');

    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/auto-calculate")->assertUnprocessable()->assertJsonValidationErrors('status');
    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/emission-entries", ['activity_type' => 'fuel_diesel', 'activity_date' => '2027-02-01', 'quantity' => 10, 'unit' => 'l'])->assertUnprocessable();

    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/publish")->assertOk()->assertJsonPath('data.status', 'published');
    $this->postJson("/api/v1/sustainability/emission-entries/{$entry['id']}/verify")->assertUnprocessable();
    $this->putJson("/api/v1/sustainability/periods/{$period['id']}", ['name' => 'Renamed'])->assertUnprocessable();

    $this->getJson('/api/v1/sustainability/periods?status=published')->assertOk()->assertJsonCount(1, 'data');
});

it('calculates the emissions of a period from the ERP data idempotently and keeps verified and manual entries', function (): void {
    $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk();
    $period = cockpitPeriod();
    $vehicle = (string) Str::uuid();
    $fuel = (string) Str::uuid();
    $now = now();

    DB::table('fleet_vehicles')->insert(['id' => $vehicle, 'tenant_id' => $this->tenant->id, 'license_plate' => 'AB123CD', 'make' => 'Fiat', 'model' => 'Ducato', 'fuel_type' => 'diesel', 'created_at' => $now, 'updated_at' => $now]);
    DB::table('fleet_fuel_entries')->insert(['id' => $fuel, 'tenant_id' => $this->tenant->id, 'vehicle_id' => $vehicle, 'entry_date' => '2027-03-10', 'energy_unit' => 'liter', 'quantity' => 100, 'total_cost' => 150, 'odometer_km' => 1000, 'created_at' => $now, 'updated_at' => $now]);

    $manual = cockpitEntry($period['id'], ['activity_type' => 'fuel_petrol', 'unit' => 'l', 'quantity' => 50, 'region' => 'IT', 'activity_date' => '2027-02-02']);

    $first = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/auto-calculate")->assertOk()->json('data');
    expect($first['created'])->toBe(1)->and($first['by_source']['fleet'])->toBe(1);

    $entries = $this->getJson("/api/v1/sustainability/periods/{$period['id']}/emission-entries?origin=auto")->assertOk()->json('data');
    expect($entries)->toHaveCount(1)
        ->and($entries[0]['co2e_kg'])->toBe('265.0000')
        ->and($entries[0]['source_document_type'])->toBe('fleet_fuel_entry')
        ->and($entries[0]['source_document_id'])->toBe($fuel)
        ->and($entries[0]['audit_trail_metadata']['fuel_type'])->toBe('diesel');

    $second = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/auto-calculate")->assertOk()->json('data');
    expect($second['created'])->toBe(0)->and($second['unchanged'])->toBe(1);

    DB::table('fleet_fuel_entries')->where('id', $fuel)->update(['quantity' => 200]);
    $third = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/auto-calculate")->assertOk()->json('data');
    expect($third['updated'])->toBe(1);
    expect($this->getJson("/api/v1/sustainability/emission-entries/{$entries[0]['id']}")->json('data.co2e_kg'))->toBe('530.0000');

    $this->postJson("/api/v1/sustainability/emission-entries/{$entries[0]['id']}/verify")->assertOk();
    DB::table('fleet_fuel_entries')->where('id', $fuel)->update(['quantity' => 300]);
    $fourth = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/auto-calculate")->assertOk()->json('data');
    expect($fourth['preserved_verified'])->toBe(1)->and($fourth['updated'])->toBe(0);
    expect($this->getJson("/api/v1/sustainability/emission-entries/{$entries[0]['id']}")->json('data.co2e_kg'))->toBe('530.0000');

    DB::table('fleet_fuel_entries')->where('id', $fuel)->delete();
    $this->postJson("/api/v1/sustainability/emission-entries/{$entries[0]['id']}/unverify")->assertOk();
    $fifth = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/auto-calculate")->assertOk()->json('data');
    expect($fifth['removed'])->toBe(1);
    $this->getJson("/api/v1/sustainability/emission-entries/{$manual['id']}")->assertOk()->assertJsonPath('data.origin', 'manual');
});

it('syncs the social and governance metrics from HR and health and safety and keeps an audit trail of overrides', function (): void {
    $period = cockpitPeriod();
    $now = now();
    $people = [['F', 30000], ['M', 40000], ['M', 40000]];

    foreach ($people as $index => [$gender, $salary]) {
        DB::table('hr_employees')->insert([
            'id' => (string) Str::uuid(), 'tenant_id' => $this->tenant->id, 'employee_number' => 'E'.$index, 'first_name' => 'N'.$index, 'last_name' => 'Test',
            'full_name' => 'N'.$index.' Test', 'work_email' => "n{$index}@cockpit-test.example", 'hire_date' => '2020-01-01', 'gender' => $gender,
            'base_annual_salary' => $salary, 'fte_ratio' => 1, 'created_at' => $now, 'updated_at' => $now,
        ]);
    }

    DB::table('hse_incident_reports')->insert([
        'id' => (string) Str::uuid(), 'tenant_id' => $this->tenant->id, 'protocol_number' => 'INC-1', 'jurisdiction' => 'IT', 'incident_date' => '2027-05-01 10:00:00',
        'reported_at' => '2027-05-01 12:00:00', 'incident_type' => 'lost_time_accident_inail_or_suva', 'description' => 'Test', 'prognosis_days' => 10, 'status' => 'closed',
        'created_at' => $now, 'updated_at' => $now,
    ]);

    $this->getJson("/api/v1/sustainability/periods/{$period['id']}/social-governance")->assertOk()->assertJsonPath('data', null);

    $synced = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/social-governance/sync")->assertCreated()->json('data');
    expect($synced['headcount'])->toBe(3)
        ->and($synced['female_count'])->toBe(1)
        ->and($synced['male_count'])->toBe(2)
        ->and($synced['gender_pay_gap_unadjusted_percent'])->toBe('25.00')
        ->and($synced['recordable_injuries'])->toBe(1)
        ->and($synced['lost_days'])->toBe(10)
        ->and($synced['ltifr'])->toBe('193.798')
        ->and($synced['whistleblowing_audit_status'])->toBe('not_available')
        ->and($synced['model_231_compliance_score'])->toBeNull()
        ->and($synced['source_summary']['hours_worked']['source'])->toBe('standard_hours_estimate');

    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/social-governance/override", ['board_female_percent' => 40])->assertUnprocessable()->assertJsonValidationErrors('reason');
    $override = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/social-governance/override", ['reason' => 'Board register of the notary', 'board_female_percent' => 40])->assertCreated()->json('data');
    expect($override['is_manual_override'])->toBeTrue()->and($override['board_female_percent'])->toBe('40.00')->and($override['headcount'])->toBe(3);

    $this->getJson("/api/v1/sustainability/periods/{$period['id']}/social-governance")->assertOk()->assertJsonPath('data.id', $override['id']);
    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/verify")->assertOk();
    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/social-governance/sync")->assertCreated();
});

it('generates the PDF, XBRL and JSON audit reports with a verifiable checksum, archives them and serves the download', function (string $standard, string $format, string $mime): void {
    $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk();
    $period = cockpitPeriod(['standard' => $standard]);
    cockpitEntry($period['id']);

    $report = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/reports", ['standard' => $standard, 'format' => $format, 'locale' => 'it'])->assertCreated()->json('data');
    expect($report['checksum_sha256'])->toHaveLength(64)->and($report['standard'])->toBe($standard)->and($report['format'])->toBe($format);

    $download = $this->get($report['download_url']);
    $download->assertOk()->assertHeader('X-Checksum-Sha256', $report['checksum_sha256']);
    expect($download->headers->get('Content-Type'))->toContain($mime)
        ->and(hash('sha256', $download->streamedContent()))->toBe($report['checksum_sha256']);

    $archive = $this->getJson("/api/v1/sustainability/periods/{$period['id']}/reports")->assertOk();
    expect($archive->json('data'))->toHaveCount(1)->and($archive->json('data.0.id'))->toBe($report['id']);
})->with([
    'VSME PDF' => ['EFRAG_VSME', 'PDF', 'application/pdf'],
    'ESRS XBRL' => ['EU_CSRD_ESRS', 'XBRL', 'xml'],
    'Swiss JSON' => ['CH_CO_964a_TCFD', 'JSON_AUDIT', 'json'],
]);

it('rejects an unknown report standard or format', function (): void {
    $period = cockpitPeriod();

    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/reports", ['standard' => 'GRI', 'format' => 'PDF'])->assertUnprocessable()->assertJsonValidationErrors('standard');
    $this->postJson("/api/v1/sustainability/periods/{$period['id']}/reports", ['standard' => 'EFRAG_VSME', 'format' => 'DOCX'])->assertUnprocessable()->assertJsonValidationErrors('format');
});

it('keeps the cockpit data of a company away from another company', function (): void {
    $this->postJson('/api/v1/sustainability/factors/install-library')->assertOk();
    $period = cockpitPeriod();
    $entry = cockpitEntry($period['id']);
    $report = $this->postJson("/api/v1/sustainability/periods/{$period['id']}/reports", ['standard' => 'EFRAG_VSME', 'format' => 'JSON_AUDIT'])->assertCreated()->json('data');

    $other = Tenant::create(['name' => 'Other '.Str::random(4), 'legal_name' => 'Other Srl', 'country' => 'CH', 'default_currency' => 'CHF']);
    cockpitAct(cockpitMember($other, 'owner'), $other);

    $this->getJson("/api/v1/sustainability/periods/{$period['id']}/footprint")->assertNotFound();
    $this->getJson("/api/v1/sustainability/emission-entries/{$entry['id']}")->assertNotFound();
    $this->getJson($report['download_url'])->assertNotFound();
    $this->getJson("/api/v1/sustainability/periods/{$period['id']}/social-governance")->assertNotFound();
    expect($this->getJson('/api/v1/sustainability/factors?source_database=ISPRA_IT')->json('data'))->toBeEmpty();
});
