<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;

require_once __DIR__.'/AttendanceSupport.php';

uses(RefreshDatabase::class);

it('manages geofence sites: create, read, change, filter and delete', function (): void {
    ['tenant' => $tenant, 'manager' => $manager] = atCompany('CH');
    atActAs($this, $tenant, $manager);

    $id = (string) $this->postJson(AT_API.'/geofence-sites', [
        'name' => 'Head office', 'code' => 'HQ-1', 'country_code' => 'CH', 'latitude' => 47.3769, 'longitude' => 8.5417, 'radius_meters' => 150, 'allowed_wifi_ssids' => ['Corp-WiFi'],
    ])->assertCreated()->assertJsonPath('data.code', 'HQ-1')->assertJsonPath('data.has_kiosk_token', false)->assertJsonPath('data.allowed_wifi_ssids', ['Corp-WiFi'])->json('data.id');

    $this->postJson(AT_API.'/geofence-sites', ['name' => 'Milan', 'code' => 'MI-1', 'country_code' => 'IT', 'latitude' => 45.4642, 'longitude' => 9.19])->assertCreated();

    $this->getJson(AT_API."/geofence-sites/{$id}")->assertOk()->assertJsonPath('data.name', 'Head office');
    $this->putJson(AT_API."/geofence-sites/{$id}", ['name' => 'Head office Zurich', 'radius_meters' => 300])->assertOk()
        ->assertJsonPath('data.name', 'Head office Zurich')->assertJsonPath('data.radius_meters', 300)->assertJsonPath('data.code', 'HQ-1');

    expect($this->getJson(AT_API.'/geofence-sites')->assertOk()->json('data'))->toHaveCount(2)
        ->and($this->getJson(AT_API.'/geofence-sites?country_code=IT')->assertOk()->json('data'))->toHaveCount(1);

    $this->deleteJson(AT_API."/geofence-sites/{$id}")->assertOk();
    $this->getJson(AT_API."/geofence-sites/{$id}")->assertStatus(404);
    expect(VirtualGeofenceSite::withTrashed()->find($id)?->trashed())->toBeTrue();
});

it('validates the site and keeps its code unique inside the company only', function (): void {
    ['tenant' => $tenant, 'manager' => $manager] = atCompany('CH');
    atActAs($this, $tenant, $manager);
    $body = ['name' => 'Head office', 'code' => 'HQ-1', 'country_code' => 'CH', 'latitude' => 47.3, 'longitude' => 8.5];

    $this->postJson(AT_API.'/geofence-sites', $body)->assertCreated();
    $this->postJson(AT_API.'/geofence-sites', $body)->assertStatus(422)->assertJsonValidationErrors('code');
    $this->postJson(AT_API.'/geofence-sites', array_merge($body, ['code' => 'bad code!']))->assertStatus(422)->assertJsonValidationErrors('code');
    $this->postJson(AT_API.'/geofence-sites', array_merge($body, ['code' => 'X', 'latitude' => 120]))->assertStatus(422)->assertJsonValidationErrors('latitude');
    $this->postJson(AT_API.'/geofence-sites', array_merge($body, ['code' => 'X', 'radius_meters' => 5]))->assertStatus(422)->assertJsonValidationErrors('radius_meters');
    $this->postJson(AT_API.'/geofence-sites', array_merge($body, ['code' => 'X', 'country_code' => 'DE']))->assertStatus(422)->assertJsonValidationErrors('country_code');
    $this->postJson(AT_API.'/geofence-sites', [])->assertStatus(422)->assertJsonValidationErrors(['name', 'code', 'country_code', 'latitude', 'longitude']);

    // The same code is free in another company.
    ['tenant' => $other, 'manager' => $otherManager] = atCompany('CH');
    atActAs($this, $other, $otherManager);
    $this->postJson(AT_API.'/geofence-sites', $body)->assertCreated();
});

it('never shows the sites of another company', function (): void {
    ['tenant' => $tenant, 'manager' => $manager] = atCompany('CH');
    $site = atSite($tenant);
    ['tenant' => $other, 'manager' => $otherManager] = atCompany('CH');

    atActAs($this, $other, $otherManager);
    expect($this->getJson(AT_API.'/geofence-sites')->assertOk()->json('data'))->toHaveCount(0);
    $this->getJson(AT_API."/geofence-sites/{$site->id}")->assertStatus(404);
    $this->putJson(AT_API."/geofence-sites/{$site->id}", ['name' => 'Taken'])->assertStatus(404);
    $this->deleteJson(AT_API."/geofence-sites/{$site->id}")->assertStatus(404);

    atActAs($this, $tenant, $manager);
    $this->getJson(AT_API."/geofence-sites/{$site->id}")->assertOk();
});

it('keeps site and profile management for the personnel office', function (): void {
    ['tenant' => $tenant, 'user' => $user, 'employee' => $employee] = atCompany('CH', true);
    $site = atSite($tenant);
    atActAs($this, $tenant, $user);

    $this->getJson(AT_API.'/geofence-sites')->assertForbidden();
    $this->postJson(AT_API.'/geofence-sites', ['name' => 'X', 'code' => 'X', 'country_code' => 'CH', 'latitude' => 1, 'longitude' => 1])->assertForbidden();
    $this->deleteJson(AT_API."/geofence-sites/{$site->id}")->assertForbidden();
    $this->getJson(AT_API.'/profiles')->assertForbidden();
    $this->putJson(AT_API."/profiles/{$employee}", ['weekly_contractual_minutes' => 600])->assertForbidden();
    $this->getJson(AT_API.'/approvals')->assertForbidden();
    $this->getJson(AT_API.'/audit-export?jurisdiction=CH&from=2027-01-01&to=2027-01-31')->assertForbidden();
});

it('saves the profile of an employee and returns the default of the establishment until then', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $manager);

    $this->getJson(AT_API."/profiles/{$employee}")->assertOk()->assertJsonPath('data.is_default', true)->assertJsonPath('data.jurisdiction', 'CH')->assertJsonPath('data.employee_id', $employee);

    $this->putJson(AT_API."/profiles/{$employee}", ['weekly_contractual_minutes' => 2400, 'swiss_max_weekly_legal_minutes' => 3000, 'badge_identifier' => 'BADGE-9', 'is_cross_border_commuter' => true, 'telework_max_percentage' => 25])
        ->assertOk()->assertJsonPath('data.is_default', false)->assertJsonPath('data.weekly_contractual_minutes', 2400)->assertJsonPath('data.swiss_max_weekly_legal_minutes', 3000)
        ->assertJsonPath('data.badge_identifier', 'BADGE-9')->assertJsonPath('data.is_cross_border_commuter', true);

    $this->getJson(AT_API."/profiles/{$employee}")->assertOk()->assertJsonPath('data.is_default', false)->assertJsonPath('data.badge_identifier', 'BADGE-9');
    expect($this->getJson(AT_API.'/profiles')->assertOk()->json('data'))->toHaveCount(1)
        ->and($this->getJson(AT_API.'/profiles?jurisdiction=IT')->assertOk()->json('data'))->toHaveCount(0);

    $this->putJson(AT_API."/profiles/{$employee}", ['swiss_max_weekly_legal_minutes' => 2800])->assertStatus(422)->assertJsonValidationErrors('swiss_max_weekly_legal_minutes');
    $this->putJson(AT_API.'/profiles/'.fake()->uuid(), ['weekly_contractual_minutes' => 2400])->assertStatus(404);
});

it('allows the waiver of the time recording only above CHF 120,000 with a signed waiver', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atCompany('CH');
    atActAs($this, $tenant, $manager);

    $this->putJson(AT_API."/profiles/{$employee}", ['swiss_seco_regime' => 'waiver_art_73a', 'annual_gross_salary_chf' => 90000, 'individual_waiver_signed' => true])
        ->assertStatus(422)->assertJsonPath('code', 'waiver_requirements_not_met');
    $this->putJson(AT_API."/profiles/{$employee}", ['swiss_seco_regime' => 'waiver_art_73a', 'annual_gross_salary_chf' => 150000, 'individual_waiver_signed' => false])
        ->assertStatus(422)->assertJsonPath('code', 'waiver_requirements_not_met');
    $this->putJson(AT_API."/profiles/{$employee}", ['swiss_seco_regime' => 'waiver_art_73a', 'annual_gross_salary_chf' => 150000, 'individual_waiver_signed' => true])
        ->assertOk()->assertJsonPath('data.swiss_seco_regime', 'waiver_art_73a')->assertJsonPath('data.effective_regime', 'waiver_art_73a');
});

it('clears the SECO regime of an Italian employee and keeps the badge unique inside the company', function (): void {
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atCompany('CH', true, ['badge_identifier' => 'DUP']);
    $second = atEmployee($tenant, 'Carla Verdi');
    atActAs($this, $tenant, $manager);

    $this->putJson(AT_API."/profiles/{$second}", ['badge_identifier' => 'DUP'])->assertStatus(422)->assertJsonValidationErrors('badge_identifier');
    $this->putJson(AT_API."/profiles/{$employee}", ['badge_identifier' => 'DUP'])->assertOk();

    $this->putJson(AT_API."/profiles/{$second}", ['jurisdiction' => 'IT', 'swiss_seco_regime' => 'simplified_art_73b', 'weekly_contractual_minutes' => 2400])
        ->assertOk()->assertJsonPath('data.jurisdiction', 'IT')->assertJsonPath('data.swiss_seco_regime', null)->assertJsonPath('data.timezone', 'Europe/Rome');
});
