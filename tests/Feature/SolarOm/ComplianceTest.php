<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\SolarOm\Models\ComplianceSchedule;

require_once __DIR__.'/SolarOmSupport.php';

uses(RefreshDatabase::class);

/**
 * @return array<string, array<string, mixed>> the open obligations of the plant by type
 */
function soObligations(object $test, string $plantId, string $query = ''): array
{
    return collect($test->getJson(SO_API.'/compliance?plant_id='.$plantId.$query)->assertOk()->json('data'))->keyBy('compliance_type')->all();
}

beforeEach(function (): void {
    soSetUp($this);
});

it('derives the Italian calendar of a plant with the officina elettrica licence', function (): void {
    $plant = soPlant($this, ['adm_officina_elettrica' => true]);

    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk()->assertJsonPath('data.created', 5);

    $items = soObligations($this, (string) $plant->id);

    expect(array_keys($items))->toEqualCanonicalizing(['spi_relay_test_5years_cei016_021', 'annual_customs_declaration_adm', 'customs_license_fee_adm', 'customs_fiscal_meter_calibration_3years_adm', 'gse_fuel_mix_and_incentive_compliance'])
        ->and($items['spi_relay_test_5years_cei016_021']['due_date'])->toBe('2027-03-15')
        ->and($items['spi_relay_test_5years_cei016_021']['status'])->toBe('compliant')
        ->and($items['annual_customs_declaration_adm']['due_date'])->toBe('2026-03-31')
        ->and($items['annual_customs_declaration_adm']['status'])->toBe('overdue')
        ->and($items['annual_customs_declaration_adm']['days_left'])->toBe(-242)
        ->and($items['customs_license_fee_adm']['due_date'])->toBe('2026-12-16')
        ->and($items['customs_license_fee_adm']['status'])->toBe('expiring_soon')
        ->and($items['customs_license_fee_adm']['days_left'])->toBe(18)
        ->and($items['customs_fiscal_meter_calibration_3years_adm']['due_date'])->toBe('2025-03-15')
        ->and($items['customs_fiscal_meter_calibration_3years_adm']['status'])->toBe('overdue');
});

it('generates the calendar once and without the ADM duties for a plant without the licence', function (): void {
    $plant = soPlant($this);

    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk()->assertJsonPath('data.created', 2);
    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk()->assertJsonPath('data.created', 0);

    expect(array_keys(soObligations($this, (string) $plant->id)))->toEqualCanonicalizing(['spi_relay_test_5years_cei016_021', 'gse_fuel_mix_and_incentive_compliance']);
});

it('derives the Swiss calendar with the OIBT / ESTI inspection and the Pronovo compliance', function (): void {
    $plant = soPlant($this, ['code' => 'CH-PV-1', 'country' => 'CH', 'currency' => 'CHF', 'adm_officina_elettrica' => true]);

    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk()->assertJsonPath('data.created', 2);

    $items = soObligations($this, (string) $plant->id);

    expect(array_keys($items))->toEqualCanonicalizing(['ch_oibt_esti_periodic_inspection', 'ch_pronovo_ric_ru_compliance'])
        ->and($items['ch_oibt_esti_periodic_inspection']['due_date'])->toBe('2027-03-15')
        ->and($items['ch_pronovo_ric_ru_compliance']['due_date'])->toBe('2026-12-31')
        ->and($items['ch_pronovo_ric_ru_compliance']['status'])->toBe('expiring_soon');
});

it('filters the obligations by status and counts the overdue ones on the portfolio', function (): void {
    $plant = soPlant($this, ['adm_officina_elettrica' => true]);
    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk();

    expect($this->getJson(SO_API.'/compliance?status=overdue')->assertOk()->json('data'))->toHaveCount(3);

    $portfolio = $this->getJson(SO_API.'/portfolio')->assertOk()->json('data');

    expect($portfolio['kpis']['critical_deadlines'])->toBe(4)
        ->and($portfolio['deadlines'])->toHaveCount(4)
        ->and($portfolio['deadlines'][0]['status'])->toBe('overdue');
});

it('records the certificate of an obligation and opens its next cycle', function (): void {
    $plant = soPlant($this, ['adm_officina_elettrica' => true]);
    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk();
    $items = soObligations($this, (string) $plant->id);

    $this->postJson(SO_API.'/compliance/'.$items['customs_license_fee_adm']['id'].'/complete', ['completed_on' => '2026-11-20', 'certificate_number' => 'ADM-77', 'assigned_technician' => 'Crew 2'])
        ->assertOk()
        ->assertJsonPath('data.completed_on', '2026-11-20')
        ->assertJsonPath('data.certificate_number', 'ADM-77');
    $this->postJson(SO_API.'/compliance/'.$items['spi_relay_test_5years_cei016_021']['id'].'/complete', ['completed_on' => '2026-11-10', 'certificate_number' => 'SPI-2026-1'])->assertOk();

    $open = soObligations($this, (string) $plant->id);

    expect($open['customs_license_fee_adm']['due_date'])->toBe('2027-12-16')
        ->and($open['customs_license_fee_adm']['last_completed_date'])->toBe('2026-11-20')
        ->and($open['customs_license_fee_adm']['status'])->toBe('compliant')
        ->and($open['spi_relay_test_5years_cei016_021']['due_date'])->toBe('2031-11-10')
        ->and($open['spi_relay_test_5years_cei016_021']['last_completed_date'])->toBe('2026-11-10');

    $history = soObligations($this, (string) $plant->id, '&include_completed=1&compliance_type=customs_license_fee_adm');

    expect(treasuryInTenant($this->tenant, fn (): int => ComplianceSchedule::query()->where('compliance_type', 'customs_license_fee_adm')->count()))->toBe(2)
        ->and($history)->not->toBeEmpty();
});

it('does not skip a cycle when the annual declaration is filed late', function (): void {
    $plant = soPlant($this, ['adm_officina_elettrica' => true]);
    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk();
    $declaration = soObligations($this, (string) $plant->id)['annual_customs_declaration_adm'];

    $this->postJson(SO_API.'/compliance/'.$declaration['id'].'/complete', ['completed_on' => '2026-04-17', 'certificate_number' => 'ADM-DECL-2025'])->assertOk();

    expect(soObligations($this, (string) $plant->id)['annual_customs_declaration_adm']['due_date'])->toBe('2027-03-31');
});

it('refuses to complete an obligation twice, in the future or without a certificate', function (): void {
    $plant = soPlant($this);
    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk();
    $item = soObligations($this, (string) $plant->id)['spi_relay_test_5years_cei016_021'];

    $this->postJson(SO_API.'/compliance/'.$item['id'].'/complete', ['completed_on' => '2027-01-01', 'certificate_number' => 'X'])->assertUnprocessable()->assertJsonValidationErrors(['completed_on']);
    $this->postJson(SO_API.'/compliance/'.$item['id'].'/complete', ['completed_on' => '2026-11-10'])->assertUnprocessable()->assertJsonValidationErrors(['certificate_number']);
    $this->postJson(SO_API.'/compliance/'.$item['id'].'/complete', ['completed_on' => '2026-11-10', 'certificate_number' => 'SPI-1'])->assertOk();
    $this->postJson(SO_API.'/compliance/'.$item['id'].'/complete', ['completed_on' => '2026-11-11', 'certificate_number' => 'SPI-2'])->assertUnprocessable()->assertJsonPath('code', 'schedule_already_completed');
});

it('tracks the upload to the DSO and GAUDI portal', function (): void {
    $plant = soPlant($this);
    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk();
    $item = soObligations($this, (string) $plant->id)['spi_relay_test_5years_cei016_021'];

    $this->postJson(SO_API.'/compliance/'.$item['id'].'/submit', ['portal_reference' => 'GAUDI-2026-889'])
        ->assertOk()
        ->assertJsonPath('data.status', 'submitted')
        ->assertJsonPath('data.portal_reference', 'GAUDI-2026-889');

    expect(soObligations($this, (string) $plant->id)['spi_relay_test_5years_cei016_021']['status'])->toBe('submitted');
});

it('pre-fills the ADM annual declaration with the produced, self-consumed and injected energy of the year', function (): void {
    $plant = soPlant($this, ['adm_officina_elettrica' => true]);
    $this->postJson(SO_API.'/plants/'.$plant->id.'/telemetry', ['days' => [
        ['metric_date' => '2025-06-01', 'h_poa_kwh_m2' => 5, 'actual_ac_energy_kwh' => 1000, 'self_consumed_kwh' => 300, 'total_sunlight_hours' => 8],
        ['metric_date' => '2025-06-02', 'h_poa_kwh_m2' => 5, 'actual_ac_energy_kwh' => 2000, 'self_consumed_kwh' => 500, 'total_sunlight_hours' => 8],
    ]])->assertOk();

    $declaration = $this->getJson(SO_API.'/plants/'.$plant->id.'/compliance/adm-declaration?year=2025')->assertOk()->json('data');

    expect($declaration['plant_code'])->toBe('IT-PV-001')
        ->and($declaration['year'])->toBe(2025)
        ->and($declaration['produced_kwh'])->toEqual(3000.0)
        ->and($declaration['self_consumed_kwh'])->toEqual(800.0)
        ->and($declaration['grid_injected_kwh'])->toEqual(2200.0)
        ->and($declaration['days_with_data'])->toBe(2)
        ->and($declaration['officina_elettrica'])->toBeTrue()
        ->and($declaration['due_date'])->toBe('2026-03-31');

    $csv = $this->get(SO_API.'/plants/'.$plant->id.'/compliance/adm-declaration/csv?year=2025')->assertOk();

    expect($csv->headers->get('content-type'))->toContain('text/csv')
        ->and($csv->getContent())->toContain('plant_code;year;produced_kwh')
        ->and($csv->getContent())->toContain('IT-PV-001;2025;3000;800;2200;2;2026-03-31');
});

it('keeps the regulatory register of another company out of reach', function (): void {
    $plant = soPlant($this);
    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertOk();
    $item = soObligations($this, (string) $plant->id)['spi_relay_test_5years_cei016_021'];

    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);

    $this->postJson(SO_API.'/plants/'.$plant->id.'/compliance/generate', [])->assertNotFound();
    $this->postJson(SO_API.'/compliance/'.$item['id'].'/complete', ['completed_on' => '2026-11-10', 'certificate_number' => 'X'])->assertNotFound();
    $this->postJson(SO_API.'/compliance/'.$item['id'].'/submit', [])->assertNotFound();
    expect($this->getJson(SO_API.'/compliance')->assertOk()->json('data'))->toBe([]);
});
