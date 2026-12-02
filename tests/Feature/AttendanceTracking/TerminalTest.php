<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\AttendanceTracking\Models\AttendanceClockEvent;
use Modules\AttendanceTracking\Models\VirtualGeofenceSite;

require_once __DIR__.'/AttendanceSupport.php';

uses(RefreshDatabase::class);

/**
 * A company with a geofence site, a terminal token issued by the personnel office and an employee with a badge.
 *
 * @return array{tenant: Tenant, manager: User, employee: string, site: string, token: string}
 */
function atTerminal(object $test, string $badge = 'BADGE-1'): array
{
    ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee] = atCompany('CH', true, ['badge_identifier' => $badge]);
    atActAs($test, $tenant, $manager);

    $site = (string) $test->postJson(AT_API.'/geofence-sites', ['name' => 'Warehouse', 'code' => 'WH', 'country_code' => 'CH', 'latitude' => 47.3769, 'longitude' => 8.5417, 'radius_meters' => 120])
        ->assertCreated()->json('data.id');
    $token = (string) $test->postJson(AT_API."/geofence-sites/{$site}/kiosk-token")->assertOk()->json('data.kiosk_token');

    return ['tenant' => $tenant, 'manager' => $manager, 'employee' => $employee, 'site' => $site, 'token' => $token];
}

/**
 * @param  array<string, mixed>  $swipe
 * @return array<string, mixed>
 */
function atSwipe(string $id, string $at, array $swipe = []): array
{
    return array_merge(['external_id' => $id, 'badge_identifier' => 'BADGE-1', 'occurred_at' => $at], $swipe);
}

it('issues the terminal token once and never shows the secret again', function (): void {
    ['site' => $site, 'token' => $token] = atTerminal($this);

    [$siteInToken, $secret] = explode('.', $token, 2);
    $shown = $this->getJson(AT_API."/geofence-sites/{$site}")->assertOk()->assertJsonPath('data.has_kiosk_token', true);

    expect($siteInToken)->toBe($site)->and(strlen($secret))->toBe(48)
        ->and($shown->getContent())->not->toContain($secret)->not->toContain('kiosk_terminal_token')
        ->and(VirtualGeofenceSite::query()->findOrFail($site)->kiosk_terminal_token)->toBe(hash('sha256', $secret));

    // A second token replaces the first one.
    $second = (string) $this->postJson(AT_API."/geofence-sites/{$site}/kiosk-token")->assertOk()->json('data.kiosk_token');
    $this->travelTo(atLocal('2027-01-19 18:00'));
    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', ['events' => [atSwipe('a', '2027-01-19T08:00:00+01:00')]])->assertStatus(401);
    $this->withHeaders(['X-Terminal-Token' => $second])->postJson(AT_API.'/terminals/events', ['events' => [atSwipe('a', '2027-01-19T08:00:00+01:00')]])->assertOk();
});

it('ingests a batch of swipes: accepted, duplicate and rejected ones are told apart and the day is built', function (): void {
    ['employee' => $employee, 'site' => $site, 'token' => $token] = atTerminal($this);
    $this->travelTo(atLocal('2027-01-19 18:00'));

    $response = $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', ['events' => [
        atSwipe('s1', '2027-01-19T07:00:00+01:00'),
        atSwipe('s2', '2027-01-19T16:00:00+01:00'),
        atSwipe('s3', '2027-01-19T08:00:00+01:00', ['badge_identifier' => 'UNKNOWN']),
        atSwipe('s1', '2027-01-19T07:00:00+01:00'),
    ]])->assertOk()->assertJsonPath('meta', ['accepted' => 2, 'duplicates' => 1, 'rejected' => 1]);

    $results = $response->json('data');
    expect(collect($results)->pluck('status')->all())->toBe(['accepted', 'accepted', 'rejected', 'duplicate'])
        ->and($results[0]['event_type'])->toBe('clock_in')
        ->and($results[1]['event_type'])->toBe('clock_out')
        ->and($results[2]['code'])->toBe('badge_unknown')
        ->and($results[3]['event_id'])->toBe($results[0]['event_id']);

    $events = AttendanceClockEvent::query()->where('employee_id', $employee)->orderBy('occurred_at')->get();
    expect($events)->toHaveCount(2)
        ->and($events[0]->channel->value)->toBe('hardware_terminal_api')
        ->and($events[0]->virtual_geofence_site_id)->toBe($site)
        ->and($events[0]->is_within_geofence)->toBeTrue()
        ->and($events[0]->badge_or_device_identifier)->toBe('BADGE-1')
        ->and($events[0]->work_mode->value)->toBe('on_site_office');

    $sheet = atSheet($employee, '2027-01-19');
    expect($sheet->actual_worked_minutes)->toBe(540)->and($sheet->anomalyCodes())->toBe(['CH_ARG_ART15_BREAK_SHORTFALL']);

    // The whole batch can be sent again: every swipe is a duplicate.
    $again = $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', ['events' => [atSwipe('s1', '2027-01-19T07:00:00+01:00'), atSwipe('s2', '2027-01-19T16:00:00+01:00')]])->assertOk();
    expect(collect($again->json('data'))->pluck('status')->all())->toBe(['duplicate', 'duplicate'])->and(AttendanceClockEvent::query()->where('employee_id', $employee)->count())->toBe(2);
});

it('takes the direction of a swipe from the badge reader when it has one and from the shift when it has not', function (): void {
    ['employee' => $employee, 'token' => $token] = atTerminal($this);
    $this->travelTo(atLocal('2027-01-19 18:00'));

    $results = $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', ['events' => [
        atSwipe('d1', '2027-01-19T08:00:00+01:00', ['event_type' => 'clock_in', 'work_mode' => 'field_client_site']),
        atSwipe('d2', '2027-01-19T12:00:00+01:00', ['event_type' => 'break_start']),
        atSwipe('d3', '2027-01-19T12:30:00+01:00', ['event_type' => 'break_end']),
        atSwipe('d4', '2027-01-19T17:00:00+01:00'),
        atSwipe('d5', '2027-01-19T17:05:00+01:00', ['event_type' => 'break_end']),
    ]])->assertOk()->json('data');

    expect(collect($results)->pluck('event_type')->all())->toBe(['clock_in', 'break_start', 'break_end', 'clock_out', null])
        ->and($results[4]['status'])->toBe('rejected')->and($results[4]['code'])->toBe('no_open_shift')
        ->and(atSheet($employee, '2027-01-19')->work_mode?->value)->toBe('field_client_site')
        ->and(atSheet($employee, '2027-01-19')->actual_worked_minutes)->toBe(510);
});

it('refuses a terminal without a valid token', function (): void {
    ['site' => $site, 'token' => $token] = atTerminal($this);
    $this->travelTo(atLocal('2027-01-19 18:00'));
    $body = ['events' => [atSwipe('x', '2027-01-19T08:00:00+01:00')]];
    [, $secret] = explode('.', $token, 2);

    $this->postJson(AT_API.'/terminals/events', $body)->assertStatus(401)->assertJsonPath('code', 'terminal_unauthorized');
    $this->withHeaders(['X-Terminal-Token' => 'garbage'])->postJson(AT_API.'/terminals/events', $body)->assertStatus(401);
    $this->withHeaders(['X-Terminal-Token' => $site.'.wrong'])->postJson(AT_API.'/terminals/events', $body)->assertStatus(401);
    $this->withHeaders(['X-Terminal-Token' => fake()->uuid().'.'.$secret])->postJson(AT_API.'/terminals/events', $body)->assertStatus(401);
    $this->withHeaders(['X-Terminal-Token' => $site.'.'])->postJson(AT_API.'/kiosk/clock', ['badge_identifier' => 'BADGE-1'])->assertStatus(401);

    expect(AttendanceClockEvent::query()->count())->toBe(0);
});

it('stops a terminal when its token is revoked or its site is switched off', function (): void {
    ['site' => $site, 'token' => $token] = atTerminal($this);
    $this->travelTo(atLocal('2027-01-19 18:00'));
    $body = ['events' => [atSwipe('x', '2027-01-19T08:00:00+01:00')]];

    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', $body)->assertOk();

    $this->putJson(AT_API."/geofence-sites/{$site}", ['is_active' => false])->assertOk();
    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', ['events' => [atSwipe('y', '2027-01-19T09:00:00+01:00')]])->assertStatus(401);

    $this->putJson(AT_API."/geofence-sites/{$site}", ['is_active' => true])->assertOk();
    $this->deleteJson(AT_API."/geofence-sites/{$site}/kiosk-token")->assertOk()->assertJsonPath('data.has_kiosk_token', false);
    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', ['events' => [atSwipe('z', '2027-01-19T10:00:00+01:00')]])->assertStatus(401);
});

it('punches at a department kiosk with the badge and the server time', function (): void {
    ['employee' => $employee, 'token' => $token] = atTerminal($this);

    $this->travelTo(atLocal('2027-01-20 08:00'));
    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/kiosk/clock', ['badge_identifier' => 'BADGE-1'])->assertOk()
        ->assertJsonPath('data.status', 'accepted')->assertJsonPath('data.event_type', 'clock_in');

    $this->travelTo(atLocal('2027-01-20 17:00'));
    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/kiosk/clock', ['badge_identifier' => 'BADGE-1'])->assertOk()->assertJsonPath('data.event_type', 'clock_out');

    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/kiosk/clock', ['badge_identifier' => 'NOBODY'])->assertStatus(422)->assertJsonPath('title', 'badge_unknown');
    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/kiosk/clock', [])->assertStatus(422)->assertJsonValidationErrors('badge_identifier');

    $events = AttendanceClockEvent::query()->where('employee_id', $employee)->get();
    expect($events)->toHaveCount(2)->and($events->pluck('channel')->map->value->unique()->all())->toBe(['kiosk_badge_nfc_qr']);
});

it('never lets a terminal reach the badges of another company', function (): void {
    ['token' => $token] = atTerminal($this);
    ['tenant' => $other, 'employee' => $otherEmployee] = atCompany('CH', true, ['badge_identifier' => 'ONLY-B']);
    $this->travelTo(atLocal('2027-01-19 18:00'));

    $result = $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', ['events' => [atSwipe('b', '2027-01-19T08:00:00+01:00', ['badge_identifier' => 'ONLY-B'])]])
        ->assertOk()->json('data.0');

    app(TenantContext::class)->setTenant($other);
    expect($result['status'])->toBe('rejected')->and($result['code'])->toBe('badge_unknown')
        ->and(AttendanceClockEvent::query()->where('employee_id', $otherEmployee)->count())->toBe(0);
});

it('validates the body of a batch and keeps the personnel office endpoints for signed-in managers', function (): void {
    ['token' => $token, 'site' => $site, 'tenant' => $tenant] = atTerminal($this);

    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', ['events' => []])->assertStatus(422)->assertJsonValidationErrors('events');
    $this->withHeaders(['X-Terminal-Token' => $token])->postJson(AT_API.'/terminals/events', ['events' => [['badge_identifier' => 'B', 'event_type' => 'simplified_daily_entry']]])->assertStatus(422)->assertJsonValidationErrors('events.0.event_type');

    $member = atUser($tenant);
    atActAs($this, $tenant, $member);
    $this->postJson(AT_API."/geofence-sites/{$site}/kiosk-token")->assertForbidden();
    $this->deleteJson(AT_API."/geofence-sites/{$site}/kiosk-token")->assertForbidden();
});
