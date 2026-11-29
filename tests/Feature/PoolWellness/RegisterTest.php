<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\PoolWellness\Models\Installation;

require_once __DIR__.'/PoolSupport.php';

uses(RefreshDatabase::class);

/**
 * A hotel pool under UNI 10637 class A with two water tests (one sound, one out of spec), a backwash, a make-up, a sanitization and a corrective action.
 */
function poolRegisterFixture(object $test): Installation
{
    $hotel = poolInstallation($test, ['name' => 'Hotel Lago', 'installation_type' => 'PUBLIC_HOTEL_POOL', 'standard_profile' => 'UNI_10637_CLASS_A', 'volume_cubic_meters' => 180]);
    $sound = poolReadings(['ph' => 7.2, 'free_chlorine_mg_l' => 1.0, 'total_chlorine_mg_l' => 1.2, 'redox_potential_mv' => 760, 'water_temperature_celsius' => 27]);
    $bad = poolReadings(['ph' => 7.9, 'free_chlorine_mg_l' => 1.0, 'total_chlorine_mg_l' => 1.2, 'redox_potential_mv' => 700, 'water_temperature_celsius' => 27]);

    $test->postJson(POOL_API.'/chemistry/logs', ['installation_id' => (string) $hotel->id, 'source' => 'MANUAL', 'logged_at' => '2027-02-27 08:00:00', 'readings' => $sound])->assertCreated();
    $test->postJson(POOL_API.'/chemistry/logs', ['installation_id' => (string) $hotel->id, 'source' => 'TELEMETRY', 'logged_at' => '2027-02-28 08:00:00', 'readings' => $bad])->assertCreated();
    $test->postJson(POOL_API.'/register/entries', ['installation_id' => (string) $hotel->id, 'entry_type' => 'FILTER_BACKWASH', 'recorded_at' => '2027-02-26 10:00:00'])->assertCreated();
    $test->postJson(POOL_API.'/register/entries', ['installation_id' => (string) $hotel->id, 'entry_type' => 'WATER_MAKEUP', 'recorded_at' => '2027-02-25 10:00:00', 'quantity_m3' => 3.5])->assertCreated();
    $test->postJson(POOL_API.'/register/entries', ['installation_id' => (string) $hotel->id, 'entry_type' => 'BALANCE_TANK_SANITIZATION', 'recorded_at' => '2027-02-24 10:00:00', 'notes' => '=1+1'])->assertCreated();
    $test->postJson(POOL_API.'/register/entries', ['installation_id' => (string) $hotel->id, 'entry_type' => 'CORRECTIVE_ACTION', 'recorded_at' => '2027-02-28 09:00:00', 'corrective_action_code' => 'ADJUST_PH_DOWN'])->assertCreated();

    return $hotel;
}

test('the register lists water tests, backwashes, make-up and corrective actions newest first with a summary', function (): void {
    poolSetUp($this);
    $hotel = poolRegisterFixture($this);

    $register = $this->getJson(POOL_API.'/register?installation_id='.$hotel->id)->assertOk();
    $entries = collect($register->json('data.entries'));

    expect($entries->pluck('entry_type')->all())->toBe(['CORRECTIVE_ACTION', 'WATER_TEST', 'WATER_TEST', 'FILTER_BACKWASH', 'WATER_MAKEUP', 'BALANCE_TANK_SANITIZATION'])
        ->and($register->json('data.summary.entries_total'))->toBe(6)
        ->and($register->json('data.summary.out_of_spec_total'))->toBe(1)
        ->and($register->json('data.summary.backwash_total'))->toBe(1)
        ->and($register->json('data.summary.water_makeup_m3_total'))->toBe(3.5)
        ->and($register->json('data.summary.standard_profile'))->toBe('UNI_10637_CLASS_A')
        ->and($register->json('meta.total'))->toBe(6);

    $bad = $entries->firstWhere('entry_type', 'WATER_TEST');

    expect($bad['origin'])->toBe('CHEMISTRY_LOG')
        ->and($bad['compliance_status'])->toBe('WARNING')
        ->and($bad['out_of_spec_parameters'])->toBe(['ph', 'redox_potential_mv'])
        ->and($bad['operator_name'])->toBe('Accountant')
        ->and(collect($bad['corrective_actions'])->pluck('code')->all())->toContain('ADJUST_PH_DOWN', 'CHECK_REDOX_PROBE')
        ->and($entries->firstWhere('entry_type', 'WATER_MAKEUP')['quantity_m3'])->toBe(3.5)
        ->and($entries->firstWhere('entry_type', 'CORRECTIVE_ACTION')['corrective_actions'][0]['code'])->toBe('ADJUST_PH_DOWN');
});

test('the register is filtered by entry type, compliance, out-of-spec and window and paginated', function (): void {
    poolSetUp($this);
    $hotel = poolRegisterFixture($this);
    $this->postJson(POOL_API.'/chemistry/logs', ['installation_id' => (string) $hotel->id, 'source' => 'MANUAL', 'logged_at' => '2026-01-01 08:00:00', 'readings' => poolReadings()])->assertCreated();

    expect($this->getJson(POOL_API.'/register')->json('data.summary.entries_total'))->toBe(6)
        ->and($this->getJson(POOL_API.'/register?entry_type=WATER_TEST')->json('data.summary.entries_total'))->toBe(2)
        ->and($this->getJson(POOL_API.'/register?entry_type=FILTER_BACKWASH')->json('data.summary.entries_total'))->toBe(1)
        ->and($this->getJson(POOL_API.'/register?out_of_spec_only=1')->json('data.summary.entries_total'))->toBe(1)
        ->and($this->getJson(POOL_API.'/register?compliance_status=WARNING')->json('data.summary.entries_total'))->toBe(1)
        ->and($this->getJson(POOL_API.'/register?compliance_status=COMPLIANT')->json('data.summary.entries_total'))->toBe(1)
        ->and($this->getJson(POOL_API.'/register?from=2026-01-01&to=2026-12-31')->json('data.summary.entries_total'))->toBe(1)
        ->and($this->getJson(POOL_API.'/register?standard_profile=SIA_385_9')->json('data.summary.entries_total'))->toBe(0);

    $page = $this->getJson(POOL_API.'/register?per_page=2&page=3')->assertOk();

    expect($page->json('meta.last_page'))->toBe(3)
        ->and($page->json('data.entries'))->toHaveCount(2);
});

test('the register is exported as CSV for the inspection authority and formula cells are neutralised', function (): void {
    poolSetUp($this);
    $hotel = poolRegisterFixture($this);

    $response = $this->withHeader('Accept-Language', 'en')->get(POOL_API.'/register/export?installation_id='.$hotel->id)->assertOk();
    $rows = array_map(static fn (string $line): array => str_getcsv($line, ';'), array_values(array_filter(explode("\n", $response->streamedContent()))));

    expect($response->headers->get('Content-Type'))->toContain('text/csv')
        ->and($rows)->toHaveCount(7)
        ->and($rows[0][0])->toBe('Date and time')
        ->and($rows[0][2])->toBe('Entry type')
        ->and($rows[1][2])->toBe('Corrective action')
        ->and($rows[2][2])->toBe('Water test')
        ->and(collect($rows)->pluck(count($rows[0]) - 1)->all())->toContain("'=1+1");
});

test('manual register entries are validated', function (): void {
    poolSetUp($this);
    $hotel = poolInstallation($this);

    $this->postJson(POOL_API.'/register/entries', ['installation_id' => (string) $hotel->id, 'entry_type' => 'WATER_TEST', 'recorded_at' => '2027-03-01 10:00:00'])->assertUnprocessable()->assertJsonValidationErrors(['entry_type']);
    $this->postJson(POOL_API.'/register/entries', ['installation_id' => (string) $hotel->id, 'entry_type' => 'WATER_MAKEUP', 'recorded_at' => '2027-03-01 10:00:00'])->assertUnprocessable()->assertJsonValidationErrors(['quantity_m3']);
    $this->postJson(POOL_API.'/register/entries', ['installation_id' => (string) $hotel->id, 'entry_type' => 'INSPECTION', 'recorded_at' => '2027-03-01 10:00:00', 'corrective_action_code' => 'WRONG'])->assertUnprocessable()->assertJsonValidationErrors(['corrective_action_code']);
});

test('a company only sees and writes the register of its own installations', function (): void {
    poolSetUp($this);
    $hotel = poolRegisterFixture($this);

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(POOL_API.'/register')->assertOk()->assertJsonPath('data.summary.entries_total', 0);
    $this->postJson(POOL_API.'/register/entries', ['installation_id' => (string) $hotel->id, 'entry_type' => 'INSPECTION', 'recorded_at' => '2027-03-01 10:00:00'])->assertUnprocessable()->assertJsonValidationErrors(['installation_id']);
    $this->getJson(POOL_API.'/chemistry/logs')->assertOk()->assertJsonCount(0, 'data');
});
