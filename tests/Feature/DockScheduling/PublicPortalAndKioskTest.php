<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;

require_once __DIR__.'/DockSchedulingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    dockSetUp($this);
});

/**
 * The next requests come from a driver without an account: no user, no tenant header, no tenant in the process.
 */
function dockAnonymous(object $test): void
{
    app(TenantContext::class)->clear();
    app('auth')->forgetGuards();
    $test->flushHeaders();
}

it('serves the dictionary of the portal and of the kiosk in the six languages without sign-in', function (): void {
    dockAnonymous($this);

    foreach (['it', 'de', 'fr', 'en', 'pl', 'ro'] as $locale) {
        foreach (['portal', 'kiosk'] as $scope) {
            $data = $this->getJson(DOCK_PUBLIC.'/dock-scheduling/dictionary?locale='.$locale.'&scope='.$scope)->assertOk()
                ->assertJsonPath('data.locale', $locale)
                ->assertJsonPath('data.scope', $scope)
                ->assertJsonPath('data.version', config('dock_scheduling.safety_rules_version'))
                ->json('data');

            expect($data['texts'])->not->toBeEmpty();

            foreach ($data['texts'] as $key => $text) {
                expect($key)->toStartWith('DOCK_SCHEDULING.'.strtoupper($scope).'.')->and(trim((string) $text))->not->toBe('');
            }
        }
    }

    $this->getJson(DOCK_PUBLIC.'/dock-scheduling/dictionary?locale=xx')->assertStatus(422);
});

it('shows the carrier the appointment, the warehouse and the free slots of the day', function (): void {
    $data = dockAppointment($this, ['driver_language' => 'de'])->assertCreated()->json('data');
    dockAnonymous($this);

    $page = $this->getJson(DOCK_PUBLIC.'/dock-booking/'.$data['booking_link']['token'].'?date=2026-06-16&locale=de')->assertOk()
        ->assertJsonPath('data.appointment.booking_reference', $data['booking_reference'])
        ->assertJsonPath('data.appointment.calculated_duration_minutes', 45)
        ->assertJsonPath('data.appointment.status', 'pending_carrier')
        ->assertJsonPath('data.warehouse.name', 'Magazzino Milano')
        ->assertJsonPath('data.date', '2026-06-16')
        ->assertJsonPath('data.confirmed', false)
        ->json('data');

    expect($page['languages'])->toBe(['it', 'de', 'fr', 'en', 'pl', 'ro'])
        ->and(substr($page['slots'][0]['start'], 11, 5))->toBe('07:00')
        ->and(substr($page['slots'][0]['end'], 11, 5))->toBe('07:45')
        ->and(collect($page['slots'])->pluck('start')->unique()->count())->toBe(count($page['slots']))
        ->and(array_keys($page['appointment']))->not->toContain('id');

    // Without a date the portal opens on the first day that has a slot: today.
    $this->getJson(DOCK_PUBLIC.'/dock-booking/'.$data['booking_link']['token'])->assertOk()->assertJsonPath('data.date', '2026-06-15');
});

it('confirms the slot with the plates and the driver and hands out the yard pass with the QR code', function (): void {
    $data = dockAppointment($this, ['tractor_plate' => null, 'driver_name' => null, 'driver_phone' => null])->assertCreated()->json('data');
    $token = $data['booking_link']['token'];
    dockAnonymous($this);

    $this->getJson(DOCK_PUBLIC.'/dock-booking/'.$token.'/pass')->assertStatus(409)->assertJsonPath('code', 'booking_not_confirmed');

    $pass = $this->postJson(DOCK_PUBLIC.'/dock-booking/'.$token.'/confirm', [
        'slot_start' => '2026-06-16T09:00:00+00:00',
        'tractor_plate' => 'XY 987 ZW',
        'trailer_plate' => 'TR 111 AA',
        'driver_name' => 'Jan Kowalski',
        'driver_phone' => '+48600100200',
        'driver_email' => 'jan@example.pl',
        'driver_language' => 'pl',
        'carrier_company_name' => 'Trans Polska',
    ])->assertOk()->json('data');

    expect($pass['booking_reference'])->toBe($data['booking_reference'])
        ->and($pass['status'])->toBe('confirmed')
        ->and($pass['qr_access_code'])->toStartWith($data['booking_reference'].'.')
        ->and($pass['qr_svg'])->toContain('<svg')
        ->and($pass['qr_data_uri'])->toStartWith('data:image/svg+xml')
        ->and($pass['tractor_plate'])->toBe('XY 987 ZW')
        ->and($pass['dock'])->not->toBeNull()
        ->and(substr($pass['scheduled_start_at'], 11, 5))->toBe('09:00')
        ->and($pass['instructions'])->toHaveCount(3);

    foreach ($pass['instructions'] as $text) {
        expect(trim($text))->not->toBe('')->and($text)->not->toStartWith('DOCK_SCHEDULING');
    }

    $again = $this->getJson(DOCK_PUBLIC.'/dock-booking/'.$token.'/pass')->assertOk()->json('data');
    expect($again['qr_access_code'])->toBe($pass['qr_access_code']);

    $row = DB::table('dock_appointments')->where('id', $data['id'])->first();
    expect($row->status)->toBe('confirmed')
        ->and($row->driver_language)->toBe('pl')
        ->and($row->carrier_company_name)->toBe('Trans Polska')
        ->and($row->tenant_id)->toBe($this->tenant->id);
});

it('never gives the same slot twice: the last of three trucks asking for it is refused', function (): void {
    $links = [];

    for ($i = 0; $i < 3; $i++) {
        $links[] = dockAppointment($this)->assertCreated()->json('data.booking_link.token');
    }

    dockAnonymous($this);
    $payload = ['slot_start' => '2026-06-16T09:00:00+00:00', 'tractor_plate' => 'AA111AA', 'driver_name' => 'Driver', 'driver_phone' => '+393331112222', 'driver_language' => 'it'];

    // Two compatible docks: the first two trucks get one each.
    $this->postJson(DOCK_PUBLIC.'/dock-booking/'.$links[0].'/confirm', $payload)->assertOk();
    $this->postJson(DOCK_PUBLIC.'/dock-booking/'.$links[1].'/confirm', $payload)->assertOk();
    $this->postJson(DOCK_PUBLIC.'/dock-booking/'.$links[2].'/confirm', $payload)->assertStatus(409)->assertJsonPath('code', 'slot_unavailable');

    expect(DB::table('dock_appointments')->where('status', 'confirmed')->distinct()->count('loading_dock_id'))->toBe(2);
});

it('refuses a made-up slot, missing driver data, an unknown or an expired link', function (): void {
    $data = dockAppointment($this)->assertCreated()->json('data');
    $token = $data['booking_link']['token'];
    dockAnonymous($this);
    $payload = ['slot_start' => '2026-06-16T09:00:00+00:00', 'tractor_plate' => 'AA111AA', 'driver_name' => 'Driver', 'driver_phone' => '+393331112222', 'driver_language' => 'it'];

    $this->postJson(DOCK_PUBLIC.'/dock-booking/'.$token.'/confirm', array_merge($payload, ['slot_start' => '2026-06-16T09:07:00+00:00']))->assertStatus(409)->assertJsonPath('code', 'slot_unavailable');
    $this->postJson(DOCK_PUBLIC.'/dock-booking/'.$token.'/confirm', array_merge($payload, ['slot_start' => '2026-06-16T12:15:00+00:00']))->assertStatus(409);
    $this->postJson(DOCK_PUBLIC.'/dock-booking/'.$token.'/confirm', array_diff_key($payload, ['tractor_plate' => 1]))->assertStatus(422);
    $this->postJson(DOCK_PUBLIC.'/dock-booking/'.$token.'/confirm', array_merge($payload, ['driver_language' => 'xx']))->assertStatus(422);
    $this->getJson(DOCK_PUBLIC.'/dock-booking/'.str_repeat('a', 48))->assertNotFound()->assertJsonPath('code', 'link_invalid');

    $this->travelTo('2026-06-19 09:00:00');
    $this->getJson(DOCK_PUBLIC.'/dock-booking/'.$token)->assertStatus(410)->assertJsonPath('code', 'link_expired');
    $this->postJson(DOCK_PUBLIC.'/dock-booking/'.$token.'/confirm', $payload)->assertStatus(410);
});

it('finds a booking on the kiosk from the QR code or from reference and plate, and refuses anything else', function (): void {
    $confirmed = dockConfirmed($this, '09:00');
    $pending = dockAppointment($this, ['tractor_plate' => 'PE 000 ND'])->assertCreated()->json('data');
    dockAnonymous($this);

    $found = $this->postJson(DOCK_PUBLIC.'/dock-kiosk/lookup', ['qr_code' => $confirmed['qr_access_code']])->assertOk()
        ->assertJsonPath('data.booking_reference', $confirmed['booking_reference'])
        ->assertJsonPath('data.can_check_in', true)
        ->assertJsonPath('data.already_checked_in', false)
        ->assertJsonPath('data.is_early', true)
        ->assertJsonPath('data.dock.code', 'D1')
        ->assertJsonPath('data.driver_language', 'it')
        ->json('data');
    expect(array_keys($found))->not->toContain('id')->and($found)->not->toHaveKey('appointment_id');

    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/lookup', ['reference' => strtolower($confirmed['booking_reference']), 'plate' => 'ab-123-cd'])->assertOk()->assertJsonPath('data.booking_reference', $confirmed['booking_reference']);
    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/lookup', ['reference' => $pending['booking_reference'], 'plate' => 'PE000ND'])->assertOk()->assertJsonPath('data.can_check_in', false);

    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/lookup', ['reference' => $confirmed['booking_reference'], 'plate' => 'WRONG1'])->assertNotFound()->assertJsonPath('code', 'booking_not_found');
    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/lookup', ['qr_code' => $confirmed['booking_reference'].'.0000000000000000'])->assertNotFound();
    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/lookup', ['qr_code' => 'DK-AAAA-BBBB.1234'])->assertNotFound();
    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/lookup', ['reference' => $confirmed['booking_reference']])->assertStatus(422);
    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/lookup', [])->assertStatus(422);
});

it('checks a truck in on the kiosk: signed safety rules, PPE, waiting bay and the ARRIVED_AT_GATE milestone', function (): void {
    $first = dockConfirmed($this, '09:00');
    $second = dockConfirmed($this, '10:00', ['tractor_plate' => 'CD 456 EF']);
    dockAnonymous($this);
    $this->travelTo('2026-06-16 09:05:00');

    $result = dockKioskCheckIn($this, $first)->assertOk()
        ->assertJsonPath('data.waiting_bay', 'P01')
        ->assertJsonPath('data.status', 'in_yard_queue')
        ->assertJsonPath('data.booking_reference', $first['booking_reference'])
        ->json();

    // The message comes from the seeded dictionary in the language of the kiosk (German here).
    expect($result['message'])->toContain('P01')->and($result['message'])->not->toStartWith('DOCK_SCHEDULING');

    $movement = DB::table('yard_movements')->where('dock_appointment_id', $first['id'])->first();
    $signature = json_decode((string) $movement->safety_signature_data, true);
    expect($movement->tenant_id)->toBe($this->tenant->id)
        ->and($movement->assigned_waiting_bay)->toBe('P01')
        ->and($movement->kiosk_locale)->toBe('de')
        ->and($movement->safety_rules_accepted_at)->not->toBeNull()
        ->and($movement->gate_check_in_at)->toBe('2026-06-16 09:05:00')
        ->and(json_decode((string) $movement->ppe_verified, true))->toBe(['hi_vis_vest' => true, 'safety_shoes' => true, 'helmet' => true])
        ->and($signature['signature_hash'])->toBe(hash('sha256', dockCheckInPayload()['signature_data']))
        ->and($signature['kiosk_id'])->toBe('gate-1')
        ->and($signature['rules_version'])->toBe(config('dock_scheduling.safety_rules_version'))
        ->and($signature['ip'])->not->toBeNull();

    $milestone = DB::table('dwell_time_milestones')->where('dock_appointment_id', $first['id'])->first();
    expect($milestone->milestone)->toBe('ARRIVED_AT_GATE')->and($milestone->occurred_at)->toBe('2026-06-16 09:05:00')->and($milestone->previous_hash)->toBeNull()->and(strlen((string) $milestone->hash))->toBe(64);

    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/lookup', ['qr_code' => $first['qr_access_code']])->assertOk()->assertJsonPath('data.already_checked_in', true)->assertJsonPath('data.can_check_in', false);
    dockKioskCheckIn($this, $first)->assertStatus(409)->assertJsonPath('code', 'already_checked_in');

    // The next truck gets the next waiting bay.
    dockKioskCheckIn($this, $second)->assertOk()->assertJsonPath('data.waiting_bay', 'P02');
});

it('refuses a check-in with an incomplete PPE, no signature, outdated rules or an unconfirmed booking', function (): void {
    $confirmed = dockConfirmed($this, '09:00');
    $pending = dockAppointment($this, ['tractor_plate' => 'PE 000 ND'])->assertCreated()->json('data');
    dockAnonymous($this);

    $incomplete = dockKioskCheckIn($this, $confirmed, ['ppe' => ['hi_vis_vest' => true, 'safety_shoes' => true, 'helmet' => false]])->assertStatus(422)->assertJsonPath('code', 'ppe_incomplete');
    // German message from the dictionary.
    expect($incomplete->json('message'))->toContain('Schutzausrüstung');

    dockKioskCheckIn($this, $confirmed, ['signature_data' => ''])->assertStatus(422);
    dockKioskCheckIn($this, $confirmed, ['safety_rules_version' => 'old'])->assertStatus(422)->assertJsonPath('code', 'safety_rules_outdated');
    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/check-in', array_merge(dockCheckInPayload(), ['reference' => $pending['booking_reference'], 'plate' => 'PE000ND']))->assertStatus(409)->assertJsonPath('code', 'booking_not_confirmed');
    $this->postJson(DOCK_PUBLIC.'/dock-kiosk/check-in', array_merge(dockCheckInPayload(), ['reference' => $confirmed['booking_reference'], 'plate' => 'NOPE']))->assertNotFound();

    expect(DB::table('yard_movements')->count())->toBe(0)->and(DB::table('dwell_time_milestones')->count())->toBe(0);
});

it('keeps the public endpoints open without credentials but closed to the authenticated API', function (): void {
    dockAnonymous($this);

    $this->getJson(DOCK_API.'/docks')->assertUnauthorized();
    $this->getJson(DOCK_API.'/yard-display')->assertUnauthorized();
    $this->getJson(DOCK_PUBLIC.'/dock-scheduling/dictionary')->assertOk();
});
