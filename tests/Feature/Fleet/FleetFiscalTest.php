<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Models\PassiveInvoice;
use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Database\Seeders\FleetReferenceSeeder;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Laravel\Sanctum\Sanctum;
use Modules\Fleet\Models\FleetDeadline;
use Modules\Fleet\Models\FleetExpenseLog;
use Modules\Fleet\Models\FleetFringeBenefitResult;
use Modules\Fleet\Models\FleetVehicle;
use Modules\Fleet\Notifications\FleetAlertNotification;
use Modules\Fleet\Services\FleetFringeFeed;
use Modules\HumanResources\Models\Employee;
use Modules\Payroll\Models\PayrollInput;
use Modules\Sustainability\Services\EmissionFactorService;
use Modules\SwissVat\Models\SwissVatInputTaxAdjustment;

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->travelTo('2027-06-15 09:00:00');
    $this->tenant = Tenant::create(['name' => 'Flotta '.Str::random(4), 'legal_name' => 'Flotta Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $this->owner = User::create(['name' => 'Owner', 'email' => Str::random(10).'@fleet-fiscal.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $this->owner->tenants()->attach($this->tenant->id, ['id' => (string) Str::uuid(), 'role' => 'owner']);
    app(TenantContext::class)->setTenant($this->tenant);
    Sanctum::actingAs($this->owner);
    test()->withHeaders(['X-Tenant-Id' => (string) $this->tenant->id]);
    (new FleetReferenceSeeder)->run();
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function mfxVehicle(array $overrides = []): array
{
    return test()->postJson('/api/v1/fleet/vehicles', [
        'license_plate' => 'xx'.random_int(100, 999).'yy',
        'make' => 'Fiat',
        'model' => 'Panda',
        'vehicle_type' => 'car',
        'fuel_type' => 'diesel',
        'odometer_km' => 10000,
        'powertrain_type' => 'ice',
        'usage_classification' => 'unassigned_business',
        ...$overrides,
    ])->assertCreated()->json('data');
}

function mfxEmployee(): Employee
{
    return Employee::factory()->create(['tenant_id' => test()->tenant->id]);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function mfxAssign(string $vehicleId, string $employeeId, array $overrides = []): array
{
    return test()->postJson("/api/v1/fleet/vehicles/{$vehicleId}/assign", [
        'employee_id' => $employeeId,
        'effective_date' => '2027-06-01',
        'usage_classification' => 'mixed_employee_assigned',
        'employee_monthly_withholding_gross' => '0',
        ...$overrides,
    ])->assertCreated()->json('data');
}

test('a vehicle stores its fiscal profile and exposes the lease mileage projection', function (): void {
    $vehicle = mfxVehicle([
        'powertrain_type' => 'bev', 'co2_emissions_g_per_km' => 0, 'aci_annual_tariff_per_km' => '0.4100', 'acquisition_type' => 'long_term_rental_nlt',
        'purchase_or_catalog_price_gross' => '45000.00', 'purchase_price_net_vat' => '36885.25', 'registration_date' => '2027-01-10',
        'contract_start_date' => '2027-01-01', 'contract_ends_on' => '2028-01-01', 'contract_mileage_limit_km' => 30000, 'odometer_km' => 0,
    ]);

    expect($vehicle)->toMatchArray(['powertrain_type' => 'bev', 'acquisition_type' => 'long_term_rental_nlt', 'fiscal_jurisdiction' => 'IT', 'contract_mileage_limit_km' => 30000]);

    $this->putJson('/api/v1/fleet/vehicles/'.$vehicle['id'], ['odometer_km' => 20000])->assertOk();
    $lease = $this->getJson('/api/v1/fleet/vehicles/'.$vehicle['id'])->assertOk()->json('data.lease_cap');

    expect($lease['driven_km'])->toBe(20000)->and($lease['limit_km'])->toBe(30000)->and($lease['status'])->toBe('projected_overrun')
        ->and($lease['projected_end_mileage_km'])->toBeGreaterThan(30000);
    $this->getJson('/api/v1/fleet/vehicles?powertrain_type=bev')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/fleet/vehicles?powertrain_type=ice')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson('/api/v1/fleet/vehicles', ['license_plate' => 'ZZ999ZZ', 'make' => 'A', 'model' => 'B', 'powertrain_type' => 'steam'])->assertUnprocessable()->assertJsonValidationErrors(['powertrain_type']);
});

test('assigning a vehicle ends the previous assignment, keeps the history and sets the fiscal usage', function (): void {
    $vehicle = mfxVehicle();
    $anna = mfxEmployee();
    $luca = mfxEmployee();

    $first = mfxAssign($vehicle['id'], $anna->id, ['employee_monthly_withholding_gross' => '80.00']);
    $second = mfxAssign($vehicle['id'], $luca->id, ['effective_date' => '2027-06-10', 'employee_monthly_withholding_gross' => '50.00']);

    expect($first['usage_classification'])->toBe('mixed_employee_assigned')->and($second['employee_id'])->toBe($luca->id);
    $history = $this->getJson('/api/v1/fleet/assignments?vehicle_id='.$vehicle['id'])->assertOk()->json('data');
    $ended = collect($history)->firstWhere('id', $first['id']);

    expect($ended['ends_on'])->toBe('2027-06-10')->and($ended['employee_monthly_withholding_gross'])->toBe('80.00');
    $this->getJson('/api/v1/fleet/vehicles/'.$vehicle['id'])->assertJsonPath('data.employee_monthly_withholding_gross', '50.00')->assertJsonPath('data.assignment_date', '2027-06-10');

    $this->postJson("/api/v1/fleet/vehicles/{$vehicle['id']}/assign", ['driver_label' => 'External', 'effective_date' => '2027-06-12', 'usage_classification' => 'mixed_employee_assigned'])
        ->assertUnprocessable()->assertJsonValidationErrors(['employee_id']);
    $this->postJson("/api/v1/fleet/vehicles/{$vehicle['id']}/assign", ['employee_id' => $anna->id, 'effective_date' => '2027-06-10', 'usage_classification' => 'unassigned_business'])
        ->assertUnprocessable()->assertJsonValidationErrors(['effective_date']);
});

test('an Italian expense is split by the usage of the vehicle and a Swiss one recovers the VAT in full', function (): void {
    $mixed = mfxVehicle();
    mfxAssign($mixed['id'], mfxEmployee()->id);
    $swiss = mfxVehicle(['fiscal_jurisdiction' => 'CH', 'currency' => 'CHF', 'usage_classification' => 'unassigned_business']);

    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $mixed['id'], 'transaction_date' => '2027-06-10', 'expense_category' => 'maintenance', 'net_amount' => '100.00', 'vat_amount' => '22.00'])
        ->assertCreated()
        ->assertJsonPath('data.gross_amount', '122.00')->assertJsonPath('data.deductible_vat_percent', '40.00')->assertJsonPath('data.non_deductible_vat_amount', '13.20')
        ->assertJsonPath('data.deductible_vat_amount', '8.80')->assertJsonPath('data.deductible_cost_percent', '70.00')->assertJsonPath('data.deductible_cost_amount', '79.24');
    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $mixed['id'], 'transaction_date' => '2027-06-10', 'expense_category' => 'insurance', 'gross_amount' => '500.00'])
        ->assertCreated()->assertJsonPath('data.net_amount', '500.00')->assertJsonPath('data.vat_amount', '0.00');
    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $swiss['id'], 'transaction_date' => '2027-06-10', 'expense_category' => 'maintenance', 'gross_amount' => '108.10', 'vat_amount' => '8.10'])
        ->assertCreated()->assertJsonPath('data.net_amount', '100.00')->assertJsonPath('data.currency', 'CHF')->assertJsonPath('data.non_deductible_vat_amount', '0.00')->assertJsonPath('data.deductible_cost_amount', '100.00');

    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $mixed['id'], 'transaction_date' => '2027-06-10', 'expense_category' => 'maintenance', 'net_amount' => '100', 'vat_amount' => '22', 'gross_amount' => '130'])
        ->assertUnprocessable()->assertJsonValidationErrors(['gross_amount']);
    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $mixed['id'], 'transaction_date' => '2027-06-10', 'expense_category' => 'fuel_or_ev_charging', 'gross_amount' => '50'])
        ->assertUnprocessable()->assertJsonValidationErrors(['fuel_type']);
});

test('an expense linked to a supplier invoice takes its totals and recalculates the split', function (): void {
    $vehicle = mfxVehicle();
    $supplier = Contact::create(['tenant_id' => $this->tenant->id, 'company_name' => 'Officina', 'type' => 'supplier', 'country' => 'IT']);
    $invoice = PassiveInvoice::create(['tenant_id' => $this->tenant->id, 'supplier_id' => $supplier->id, 'invoice_number' => 'F-77', 'date' => '2027-06-02', 'total_net' => 200, 'total_tax' => 44, 'total_amount' => 244, 'currency' => 'EUR']);

    $created = $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $vehicle['id'], 'expense_category' => 'maintenance', 'vendor_invoice_id' => $invoice->id])
        ->assertCreated()->assertJsonPath('data.source', 'invoice')->assertJsonPath('data.transaction_date', '2027-06-02')->assertJsonPath('data.net_amount', '200.00')
        ->assertJsonPath('data.non_deductible_vat_amount', '26.40')->json('data');
    $manual = $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $vehicle['id'], 'transaction_date' => '2027-06-03', 'expense_category' => 'maintenance', 'net_amount' => '50', 'vat_amount' => '11'])->assertCreated()->json('data');

    $this->postJson("/api/v1/fleet/expenses/{$manual['id']}/link-invoice", ['vendor_invoice_id' => $invoice->id, 'use_invoice_amounts' => true])
        ->assertOk()->assertJsonPath('data.vendor_invoice_id', $invoice->id)->assertJsonPath('data.gross_amount', '244.00');
    $this->postJson("/api/v1/fleet/expenses/{$manual['id']}/link-invoice", ['vendor_invoice_id' => (string) Str::uuid()])->assertUnprocessable()->assertJsonValidationErrors(['vendor_invoice_id']);
    $this->getJson('/api/v1/fleet/expenses?linked=1')->assertOk()->assertJsonCount(2, 'data');
    expect($created['vendor_invoice_id'])->toBe($invoice->id);
});

test('a fuel expense raises the odometer and books its energy in the carbon footprint', function (): void {
    $vehicle = mfxVehicle(['fuel_type' => 'diesel']);
    $first = $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $vehicle['id'], 'transaction_date' => '2027-06-01', 'expense_category' => 'fuel_or_ev_charging', 'fuel_type' => 'diesel', 'fuel_liters_or_kwh' => '40', 'gross_amount' => '80', 'odometer_km' => 10500])
        ->assertCreated()->assertJsonPath('data.esg_status', 'no_factor')->json('data');
    expect($first['esg_co2e_kg'])->toBeNull();

    app(EmissionFactorService::class)->installExamples((string) $this->tenant->id);
    $second = $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $vehicle['id'], 'transaction_date' => '2027-06-08', 'expense_category' => 'fuel_or_ev_charging', 'fuel_type' => 'diesel', 'fuel_liters_or_kwh' => '40', 'gross_amount' => '80', 'odometer_km' => 11100])
        ->assertCreated()->assertJsonPath('data.esg_status', 'synced')->assertJsonPath('data.distance_km', 600)->json('data');

    expect((float) $second['esg_co2e_kg'])->toBe(106.8);
    $this->getJson('/api/v1/fleet/vehicles/'.$vehicle['id'])->assertJsonPath('data.odometer_km', 11100);
    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $vehicle['id'], 'transaction_date' => '2027-06-09', 'expense_category' => 'fuel_or_ev_charging', 'fuel_type' => 'diesel', 'fuel_liters_or_kwh' => '10', 'gross_amount' => '20', 'odometer_km' => 10000])
        ->assertUnprocessable()->assertJsonValidationErrors(['odometer_km']);

    $electric = mfxVehicle(['fuel_type' => 'electric', 'powertrain_type' => 'bev']);
    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $electric['id'], 'transaction_date' => '2027-06-08', 'expense_category' => 'fuel_or_ev_charging', 'fuel_type' => 'electricity_kwh', 'fuel_liters_or_kwh' => '50', 'gross_amount' => '25'])
        ->assertCreated()->assertJsonPath('data.esg_status', 'synced');
    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $electric['id'], 'transaction_date' => '2027-06-09', 'expense_category' => 'fuel_or_ev_charging', 'fuel_type' => 'lpg', 'fuel_liters_or_kwh' => '5', 'gross_amount' => '5'])
        ->assertCreated()->assertJsonPath('data.esg_status', 'unsupported');

    $this->deleteJson('/api/v1/fleet/expenses/'.$second['id'])->assertNoContent();
    expect(FleetExpenseLog::query()->count())->toBe(3);
});

test('a fuel card file is imported once, with a preview, duplicates and rejected rows', function (): void {
    $vehicle = mfxVehicle(['license_plate' => 'AB123CD']);
    $csv = "Data;Targa;Prodotto;Litri;Importo;Km;Numero transazione;Località\n"
        ."15/05/2027 10:00:00;AB-123 CD;Gasolio;45,5;91,00;10600;T-1;Milano\n"
        ."16/05/2027 11:00:00;AB123CD;Benzina;30,0;66,00;10900;T-2;Como\n"
        ."17/05/2027;ZZ000ZZ;Gasolio;10;20;;T-3;Roma\n"
        ."18/05/2027;AB123CD;Lavaggio;1;5;;T-4;Roma\n";

    $preview = $this->postJson('/api/v1/fleet/expenses/import', ['csv_content' => $csv, 'provider' => 'eni', 'dry_run' => true])->assertOk()->json('data');
    expect($preview['dry_run'])->toBeTrue()->and($preview['imported_rows'])->toBe(2)->and($preview['error_rows'])->toBe(2)->and($preview['batch_id'])->toBeNull();
    expect(FleetExpenseLog::query()->count())->toBe(0);

    $done = $this->postJson('/api/v1/fleet/expenses/import', ['csv_content' => $csv, 'provider' => 'eni'])->assertOk()->json('data');
    expect($done['imported_rows'])->toBe(2)->and($done['duplicate_rows'])->toBe(0)->and($done['error_rows'])->toBe(2)->and($done['errors'])->toHaveCount(2);
    $this->getJson('/api/v1/fleet/vehicles/'.$vehicle['id'])->assertJsonPath('data.odometer_km', 10900);

    $again = $this->postJson('/api/v1/fleet/expenses/import', ['csv_content' => $csv, 'provider' => 'eni'])->assertOk()->json('data');
    expect($again['imported_rows'])->toBe(0)->and($again['duplicate_rows'])->toBe(2);
    expect(FleetExpenseLog::query()->count())->toBe(2);
    $this->getJson('/api/v1/fleet/import-batches')->assertOk()->assertJsonCount(2, 'data');
    // 22% VAT is taken out of the gross amount of the card: 66.00 = 54.10 + 11.90.
    $this->getJson('/api/v1/fleet/expenses?source=csv&expense_category=fuel_or_ev_charging')->assertOk()->assertJsonCount(2, 'data')->assertJsonPath('data.0.gross_amount', '66.00')->assertJsonPath('data.0.vat_amount', '11.90');

    $this->postJson('/api/v1/fleet/expenses/import', ['csv_content' => "Data;Importo\n15/05/2027;10\n"])->assertUnprocessable()->assertJsonValidationErrors(['file']);
});

test('a Telepass file books tolls with the default VAT of the vehicle country', function (): void {
    mfxVehicle(['license_plate' => 'TP111AA']);
    mfxVehicle(['license_plate' => 'CH222BB', 'fiscal_jurisdiction' => 'CH', 'currency' => 'CHF']);
    $csv = "Data uscita,Targa,Casello uscita,Importo totale,Numero transazione\n15/05/2027,TP111AA,Milano Nord,12.20,X1\n15/05/2027,CH222BB,Chiasso,10.81,X2\n";

    $summary = $this->postJson('/api/v1/fleet/expenses/import', ['csv_content' => $csv])->assertOk()->json('data');
    $tolls = FleetExpenseLog::query()->where('expense_category', 'highway_toll')->orderBy('external_reference')->get();

    expect($summary['provider'])->toBe('telepass')->and($summary['imported_rows'])->toBe(2)->and($tolls)->toHaveCount(2)
        ->and($tolls[0]->net_amount)->toBe('10.00')->and($tolls[0]->vat_amount)->toBe('2.20')
        ->and($tolls[1]->net_amount)->toBe('10.00')->and($tolls[1]->vat_amount)->toBe('0.81');
});

test('the Italian fringe benefit is calculated by powertrain, prorated, and available to the Italian payroll', function (): void {
    $vehicle = mfxVehicle(['powertrain_type' => 'phev', 'make' => 'Volvo', 'model' => 'XC60']);
    $employee = mfxEmployee();
    mfxAssign($vehicle['id'], $employee->id, ['effective_date' => '2027-06-16', 'employee_monthly_withholding_gross' => '30.00']);

    $result = $this->postJson('/api/v1/fleet/fringe-benefits/calculate', ['period' => '2027-06'])->assertOk()->assertJsonCount(1, 'data.results')->assertJsonCount(0, 'data.skipped')->json('data.results.0');

    // 15,000 km x 0.52 / 12 = 650.00 x 20% = 130.00, 15 of 30 days = 65.00, less 15.00 of the contribution.
    expect($result)->toMatchArray(['jurisdiction' => 'IT', 'regime' => 'it_powertrain_2025', 'assigned_days' => 15, 'gross_benefit' => '65.00', 'employee_withholding' => '15.00', 'net_benefit' => '50.00', 'payroll_status' => 'ready']);
    $this->getJson('/api/v1/fleet/fringe-benefits?period=2027-06')->assertOk()->assertJsonPath('meta.totals.IT.net_benefit', '50.00');

    expect(app(FleetFringeFeed::class)->forPeriod((string) $this->tenant->id, 2027, 6, null))->toBe([(string) $employee->id => '50.00']);
    app(FleetFringeFeed::class)->markSynced((string) $this->tenant->id, 2027, 6, null);
    expect(FleetFringeBenefitResult::query()->first()->payroll_status)->toBe('synced');

    $this->postJson('/api/v1/fleet/fringe-benefits/calculate', ['period' => '2027-13'])->assertUnprocessable()->assertJsonValidationErrors(['period']);
});

test('a vehicle without tariff or emissions is reported and the others are still calculated', function (): void {
    DB::table('fleet_aci_tariffs')->delete();
    $noTariff = mfxVehicle(['make' => 'Fiat']);
    $legacy = mfxVehicle(['make' => 'Audi', 'aci_annual_tariff_per_km' => '0.5000', 'co2_emissions_g_per_km' => null]);
    $ok = mfxVehicle(['make' => 'Audi', 'aci_annual_tariff_per_km' => '0.6000']);
    mfxAssign($noTariff['id'], mfxEmployee()->id, ['effective_date' => '2027-06-01']);
    mfxAssign($legacy['id'], mfxEmployee()->id, ['effective_date' => '2024-03-01']);
    mfxAssign($ok['id'], mfxEmployee()->id, ['effective_date' => '2027-06-01']);

    $data = $this->postJson('/api/v1/fleet/fringe-benefits/calculate', ['period' => '2027-06'])->assertOk()->json('data');

    expect(collect($data['results'])->pluck('vehicle_id')->all())->toBe([$ok['id']])
        ->and(collect($data['skipped'])->pluck('reason')->sort()->values()->all())->toBe(['aci_tariff_missing', 'co2_missing']);
});

test('the Swiss private share goes to the salary certificate wage type and the VAT adjustment of the year', function (): void {
    $vehicle = mfxVehicle(['fiscal_jurisdiction' => 'CH', 'currency' => 'CHF', 'purchase_price_net_vat' => '50000.00']);
    $employee = mfxEmployee();
    mfxAssign($vehicle['id'], $employee->id, ['effective_date' => '2027-01-01', 'employee_monthly_withholding_gross' => '50.00']);

    $result = $this->postJson('/api/v1/fleet/fringe-benefits/calculate', ['period' => '2027-03'])->assertOk()->json('data.results.0');
    expect($result)->toMatchArray(['jurisdiction' => 'CH', 'currency' => 'CHF', 'gross_benefit' => '450.00', 'net_benefit' => '400.00', 'vat_private_share' => '33.72', 'payroll_status' => 'synced']);

    $input = PayrollInput::query()->where('employee_id', $employee->id)->first();
    expect($input->wage_type_code)->toBe('4010')->and($input->amount)->toBe('400.00')->and($input->month)->toBe(3);

    $this->postJson('/api/v1/fleet/fringe-benefits/calculate', ['period' => '2027-03'])->assertOk();
    expect(PayrollInput::query()->where('employee_id', $employee->id)->count())->toBe(1);

    $this->postJson('/api/v1/fleet/fringe-benefits/calculate', ['period' => '2027-04'])->assertOk();
    $registered = $this->postJson('/api/v1/fleet/fringe-benefits/swiss-vat', ['year' => 2027])->assertOk()->assertJsonPath('data.amount_chf', '67.44')->assertJsonPath('data.status', 'created')->json('data');
    $adjustment = SwissVatInputTaxAdjustment::query()->find($registered['adjustment_id']);

    expect($adjustment->adjustment_type)->toBe('autoconsumo')->and($adjustment->afc_box)->toBe('415')->and($adjustment->reference_document)->toBe('fleet-private-use:2027');
    $this->postJson('/api/v1/fleet/fringe-benefits/swiss-vat', ['year' => 2027])->assertOk()->assertJsonPath('data.status', 'updated');
    expect(SwissVatInputTaxAdjustment::query()->count())->toBe(1);
    $this->postJson('/api/v1/fleet/fringe-benefits/swiss-vat', ['year' => 2030])->assertOk()->assertJsonPath('data.status', 'nothing_to_register');
});

test('pool vehicles cannot be double booked and the odometer follows the booking', function (): void {
    $pool = mfxVehicle(['status' => 'pool']);
    $private = mfxVehicle();
    $anna = mfxEmployee();
    $luca = mfxEmployee();
    $book = fn (string $vehicleId, string $employeeId, string $start, string $end) => $this->postJson('/api/v1/fleet/pool-bookings', ['vehicle_id' => $vehicleId, 'employee_id' => $employeeId, 'start_datetime' => $start, 'end_datetime' => $end, 'purpose' => 'Client visit']);

    $booking = $book($pool['id'], $anna->id, '2027-06-20 08:00:00', '2027-06-20 18:00:00')->assertCreated()->assertJsonPath('data.status', 'booked')->json('data');
    $book($pool['id'], $luca->id, '2027-06-20 17:00:00', '2027-06-21 09:00:00')->assertUnprocessable()->assertJsonValidationErrors(['start_datetime']);
    $book($pool['id'], $luca->id, '2027-06-20 18:00:00', '2027-06-21 09:00:00')->assertCreated();
    $book($private['id'], $luca->id, '2027-06-25 08:00:00', '2027-06-25 18:00:00')->assertUnprocessable()->assertJsonValidationErrors(['vehicle_id']);
    $book($pool['id'], $luca->id, '2027-06-26 18:00:00', '2027-06-26 09:00:00')->assertUnprocessable()->assertJsonValidationErrors(['end_datetime']);

    $free = $this->getJson('/api/v1/fleet/pool-bookings/availability?from=2027-06-22%2008:00:00&to=2027-06-22%2018:00:00')->assertOk()->json('data');
    $busy = $this->getJson('/api/v1/fleet/pool-bookings/availability?from=2027-06-20%2009:00:00&to=2027-06-20%2010:00:00')->assertOk()->json('data');
    expect($free[0]['is_available'])->toBeTrue()->and($busy[0]['is_available'])->toBeFalse()->and($busy[0]['bookings'])->toHaveCount(1);

    $this->postJson("/api/v1/fleet/pool-bookings/{$booking['id']}/start", ['start_odometer_km' => 10050, 'damage_check_notes' => 'Scratch on the rear bumper'])
        ->assertOk()->assertJsonPath('data.status', 'in_progress')->assertJsonPath('data.start_odometer_km', 10050);
    $this->postJson("/api/v1/fleet/pool-bookings/{$booking['id']}/cancel")->assertUnprocessable();
    $this->postJson("/api/v1/fleet/pool-bookings/{$booking['id']}/complete", ['end_odometer_km' => 10000])->assertUnprocessable()->assertJsonValidationErrors(['end_odometer_km']);
    $this->postJson("/api/v1/fleet/pool-bookings/{$booking['id']}/complete", ['end_odometer_km' => 10180, 'damage_check_notes' => 'No new damage'])
        ->assertOk()->assertJsonPath('data.status', 'completed')->assertJsonPath('data.distance_km', 130);
    $this->getJson('/api/v1/fleet/vehicles/'.$pool['id'])->assertJsonPath('data.odometer_km', 10180);
    $this->getJson('/api/v1/fleet/pool-bookings?status=completed')->assertOk()->assertJsonCount(1, 'data');
});

test('a booking that was not started needs the start odometer to be completed and a booked one can be cancelled', function (): void {
    $pool = mfxVehicle(['status' => 'pool']);
    $employee = mfxEmployee();
    $booking = $this->postJson('/api/v1/fleet/pool-bookings', ['vehicle_id' => $pool['id'], 'employee_id' => $employee->id, 'start_datetime' => '2027-07-01 08:00:00', 'end_datetime' => '2027-07-01 18:00:00'])->assertCreated()->json('data');

    $this->postJson("/api/v1/fleet/pool-bookings/{$booking['id']}/complete", ['end_odometer_km' => 10100])->assertUnprocessable()->assertJsonValidationErrors(['start_odometer_km']);
    $this->postJson("/api/v1/fleet/pool-bookings/{$booking['id']}/complete", ['end_odometer_km' => 10100, 'start_odometer_km' => 10000])->assertOk()->assertJsonPath('data.status', 'completed');
    $other = $this->postJson('/api/v1/fleet/pool-bookings', ['vehicle_id' => $pool['id'], 'employee_id' => $employee->id, 'start_datetime' => '2027-07-02 08:00:00', 'end_datetime' => '2027-07-02 18:00:00'])->assertCreated()->json('data');
    $this->postJson("/api/v1/fleet/pool-bookings/{$other['id']}/cancel")->assertOk()->assertJsonPath('data.status', 'cancelled');
    $this->postJson('/api/v1/fleet/pool-bookings', ['vehicle_id' => $pool['id'], 'employee_id' => $employee->id, 'start_datetime' => '2027-07-02 08:00:00', 'end_datetime' => '2027-07-02 18:00:00'])->assertCreated();
});

test('the deadline alerts go out once per stage and a lease cap alert once per level', function (): void {
    Notification::fake();
    $vehicle = mfxVehicle(['contract_start_date' => '2027-01-01', 'contract_ends_on' => '2028-01-01', 'contract_mileage_limit_km' => 15000, 'odometer_km' => 0]);
    $deadline = $this->postJson('/api/v1/fleet/deadlines', ['vehicle_id' => $vehicle['id'], 'deadline_type' => 'insurance', 'expires_on' => '2027-08-01'])->assertCreated()->json('data');
    $this->postJson('/api/v1/fleet/deadlines', ['vehicle_id' => $vehicle['id'], 'deadline_type' => 'tire_swap', 'expires_on' => '2027-12-01'])->assertCreated();

    $this->artisan('fleet:evaluate-deadlines')->assertExitCode(0);
    Notification::assertSentToTimes($this->owner, FleetAlertNotification::class, 1);
    expect(FleetDeadline::query()->find($deadline['id'])->alert_stage)->toBe('60');

    $this->artisan('fleet:evaluate-deadlines')->assertExitCode(0);
    Notification::assertSentToTimes($this->owner, FleetAlertNotification::class, 1);

    $this->travelTo('2027-07-10 09:00:00');
    $this->artisan('fleet:evaluate-deadlines')->assertExitCode(0);
    expect(FleetDeadline::query()->find($deadline['id'])->alert_stage)->toBe('30');
    Notification::assertSentToTimes($this->owner, FleetAlertNotification::class, 2);

    $this->putJson('/api/v1/fleet/vehicles/'.$vehicle['id'], ['odometer_km' => 9000])->assertOk();
    $this->artisan('fleet:evaluate-deadlines')->assertExitCode(0);
    expect(FleetVehicle::query()->find($vehicle['id'])->lease_cap_alert_stage)->toBe('projected');
    Notification::assertSentToTimes($this->owner, FleetAlertNotification::class, 3);

    $this->artisan('fleet:evaluate-deadlines')->assertExitCode(0);
    Notification::assertSentToTimes($this->owner, FleetAlertNotification::class, 3);

    $this->travelTo('2027-08-05 09:00:00');
    $this->putJson('/api/v1/fleet/vehicles/'.$vehicle['id'], ['odometer_km' => 16000])->assertOk();
    $this->artisan('fleet:evaluate-deadlines')->assertExitCode(0);
    expect(FleetDeadline::query()->find($deadline['id'])->alert_stage)->toBe('overdue')->and(FleetVehicle::query()->find($vehicle['id'])->lease_cap_alert_stage)->toBe('exceeded');
    $this->getJson('/api/v1/fleet/deadlines?status=open')->assertOk()->assertJsonPath('data.0.compliance_status', 'overdue');
});

test('the upcoming deadlines are bucketed at 60, 30 and 7 days and a deadline can be completed or renewed', function (): void {
    $vehicle = mfxVehicle(['contract_start_date' => '2027-01-01', 'contract_ends_on' => '2027-12-31', 'contract_mileage_limit_km' => 10000, 'odometer_km' => 0]);
    $create = fn (string $type, string $date) => $this->postJson('/api/v1/fleet/deadlines', ['vehicle_id' => $vehicle['id'], 'deadline_type' => $type, 'expires_on' => $date])->assertCreated()->json('data');
    $create('insurance', '2027-06-10');
    $create('road_tax', '2027-06-20');
    $inspection = $create('inspection', '2027-07-10');
    $create('service_maintenance', '2027-08-05');
    $create('lease_expiration', '2027-12-31');
    $this->putJson('/api/v1/fleet/vehicles/'.$vehicle['id'], ['odometer_km' => 9500])->assertOk();

    $upcoming = $this->getJson('/api/v1/fleet/compliance/upcoming')->assertOk()->json('data');
    expect($upcoming['summary'])->toBe(['days_60' => 1, 'days_30' => 1, 'days_7' => 1, 'overdue' => 1, 'lease_cap_warnings' => 1])
        ->and($upcoming['deadlines'])->toHaveCount(4)
        ->and(collect($upcoming['deadlines'])->pluck('stage')->all())->toBe(['overdue', '7', '30', '60'])
        ->and($upcoming['lease_caps'][0]['status'])->toBe('projected_overrun');
    $this->postJson("/api/v1/fleet/deadlines/{$inspection['id']}/complete", ['notes' => 'Vehicle sold'])->assertOk()->assertJsonPath('data.status', 'completed')->assertJsonPath('data.compliance_status', 'completed');
    $this->postJson("/api/v1/fleet/deadlines/{$inspection['id']}/complete")->assertUnprocessable();
    expect($this->getJson('/api/v1/fleet/compliance/upcoming')->json('data.summary.days_30'))->toBe(0);
});

test('the analytics give the cost per km, the total cost of ownership and the fuel efficiency', function (): void {
    $vehicle = mfxVehicle(['purchase_value' => '20000', 'odometer_km' => 1000]);
    $expense = fn (string $date, int $km, string $liters, string $gross) => $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $vehicle['id'], 'transaction_date' => $date, 'expense_category' => 'fuel_or_ev_charging', 'fuel_type' => 'diesel', 'fuel_liters_or_kwh' => $liters, 'gross_amount' => $gross, 'vat_amount' => '0', 'odometer_km' => $km])->assertCreated();
    $expense('2027-05-01', 1400, '40', '100');
    $expense('2027-05-20', 2000, '50', '120');
    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $vehicle['id'], 'transaction_date' => '2027-05-25', 'expense_category' => 'highway_toll', 'gross_amount' => '30', 'vat_amount' => '0'])->assertCreated();

    $row = $this->getJson('/api/v1/fleet/analytics/cost-per-km?vehicle_id='.$vehicle['id'])->assertOk()->assertJsonPath('data.period.to', '2027-06-15')->json('data.per_vehicle.0');

    // Fuel 220 + toll 30 over 1,000 km (1,000 to 2,000); litres per 100 km: the first fill is left out, 50 l over 600 km.
    expect($row['running_cost'])->toBe('250.00')->and($row['distance_km'])->toBe(1000)->and($row['cost_per_km'])->toBe('0.2500')
        ->and($row['total_cost_of_ownership'])->toBe('20250.00')->and($row['fuel_efficiency'])->toBe(['unit' => 'l_per_100km', 'value' => '8.333']);
});

test('the preview shows the fringe benefit and the deductibility of a vehicle without saving it, and the tariff table is the company own', function (): void {
    $this->postJson('/api/v1/fleet/fiscal/preview', ['fiscal_jurisdiction' => 'IT', 'powertrain_type' => 'bev', 'usage_classification' => 'mixed_employee_assigned', 'make' => 'Tesla', 'model' => 'Model 3', 'period' => '2027-06', 'assignment_date' => '2027-01-01', 'employee_monthly_withholding_gross' => '20'])
        ->assertOk()->assertJsonPath('data.aci_tariff_per_km', '0.4200')->assertJsonPath('data.fringe_benefit.gross_benefit', '52.50')->assertJsonPath('data.fringe_benefit.net_benefit', '32.50')
        ->assertJsonPath('data.deductibility.deductible_vat_percent', '40.00')->assertJsonPath('data.deductibility.deductible_cost_percent', '70.00');
    $this->postJson('/api/v1/fleet/fiscal/preview', ['fiscal_jurisdiction' => 'CH', 'powertrain_type' => 'ice', 'usage_classification' => 'mixed_employee_assigned', 'purchase_price_net_vat' => '20000', 'period' => '2027-06'])
        ->assertOk()->assertJsonPath('data.fringe_benefit.gross_benefit', '180.00')->assertJsonPath('data.deductibility.deductible_vat_percent', '100.00');
    $this->postJson('/api/v1/fleet/fiscal/preview', ['fiscal_jurisdiction' => 'IT', 'powertrain_type' => 'ice', 'usage_classification' => 'mixed_employee_assigned', 'make' => 'Nobody', 'period' => '2027-06', 'aci_annual_tariff_per_km' => '0'])
        ->assertOk()->assertJsonPath('data.fringe_benefit', null)->assertJsonPath('data.fringe_benefit_error.reason', 'aci_tariff_missing');

    $own = $this->postJson('/api/v1/fleet/aci-tariffs', ['make' => 'Tesla', 'model' => 'Model 3', 'powertrain_type' => 'bev', 'tariff_year' => 2027, 'tariff_per_km' => '0.3900', 'source' => 'ACI 2027'])->assertCreated()->assertJsonPath('data.is_global', false)->json('data');
    $this->postJson('/api/v1/fleet/fiscal/preview', ['fiscal_jurisdiction' => 'IT', 'powertrain_type' => 'bev', 'usage_classification' => 'mixed_employee_assigned', 'make' => 'Tesla', 'model' => 'Model 3', 'period' => '2027-06'])->assertJsonPath('data.aci_tariff_per_km', '0.3900');
    $this->getJson('/api/v1/fleet/aci-tariffs?powertrain_type=bev')->assertOk()->assertJsonCount(3, 'data');
    $this->deleteJson('/api/v1/fleet/aci-tariffs/'.$own['id'])->assertNoContent();
    $this->postJson('/api/v1/fleet/aci-tariffs', ['make' => 'Tesla', 'powertrain_type' => 'bev', 'tariff_year' => 2027, 'tariff_per_km' => '0'])->assertUnprocessable()->assertJsonValidationErrors(['tariff_per_km']);
});

test('the fleet records of another company stay invisible', function (): void {
    $vehicle = mfxVehicle(['status' => 'pool']);
    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $vehicle['id'], 'transaction_date' => '2027-06-01', 'expense_category' => 'insurance', 'gross_amount' => '100'])->assertCreated();

    $other = Tenant::create(['name' => 'Altra '.Str::random(4), 'legal_name' => 'Altra Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    $stranger = User::create(['name' => 'Stranger', 'email' => Str::random(10).'@other-fleet.example', 'password' => bcrypt(Str::random(32)), 'locale' => 'en']);
    $stranger->tenants()->attach($other->id, ['id' => (string) Str::uuid(), 'role' => 'owner']);
    app(TenantContext::class)->setTenant($other);
    Sanctum::actingAs($stranger);
    test()->withHeaders(['X-Tenant-Id' => (string) $other->id]);

    $this->getJson('/api/v1/fleet/expenses')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson('/api/v1/fleet/expenses', ['vehicle_id' => $vehicle['id'], 'transaction_date' => '2027-06-01', 'expense_category' => 'insurance', 'gross_amount' => '100'])->assertUnprocessable()->assertJsonValidationErrors(['vehicle_id']);
    $this->getJson('/api/v1/fleet/pool-bookings/availability?from=2027-06-20&to=2027-06-21')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson('/api/v1/fleet/aci-tariffs')->assertOk()->assertJsonCount(6, 'data');
});
