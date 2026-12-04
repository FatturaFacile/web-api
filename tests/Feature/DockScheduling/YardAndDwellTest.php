<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Modules\DockScheduling\Application\Services\DwellLedger;
use Modules\DockScheduling\Exceptions\DockSchedulingException;
use Modules\DockScheduling\Models\DockAppointment;
use Modules\DockScheduling\Models\DwellTimeMilestone;

require_once __DIR__.'/DockSchedulingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    dockSetUp($this);
});

/**
 * Checks the appointment in on the kiosk at the given time and signs the administrator back in.
 *
 * @param  array<string, mixed>  $appointment
 */
function dockArrive(object $test, array $appointment, string $at): void
{
    $test->travelTo($at);
    app(TenantContext::class)->clear();
    app('auth')->forgetGuards();
    $test->flushHeaders();
    dockKioskCheckIn($test, $appointment)->assertOk();
    billingActAs($test, $test->admin);
}

/**
 * Call to dock, start, complete and exit at the given times; returns the card of the exit.
 *
 * @param  array<string, mixed>  $appointment
 * @param  array{call: string, start: string, complete: string, exit: string}  $times
 * @return array<string, mixed>
 */
function dockProcess(object $test, array $appointment, string $dock, array $times): array
{
    $id = $appointment['id'];
    $test->travelTo($times['call']);
    $test->postJson(DOCK_API.'/yard/'.$id.'/call-to-dock', ['dock_id' => $dock, 'channels' => ['display']])->assertOk();
    $test->travelTo($times['start']);
    $test->postJson(DOCK_API.'/yard/'.$id.'/start-operations')->assertOk();
    $test->travelTo($times['complete']);
    $test->postJson(DOCK_API.'/yard/'.$id.'/complete-operations')->assertOk();
    $test->travelTo($times['exit']);

    return $test->postJson(DOCK_API.'/yard/'.$id.'/gate-exit')->assertOk()->json('data');
}

it('runs a truck through the yard: gate, waiting bay, call to dock, operations and exit, with the dwell time worked out', function (): void {
    $appointment = dockConfirmed($this, '09:00');
    dockArrive($this, $appointment, '2026-06-16 09:00:00');

    $board = $this->getJson(DOCK_API.'/yard/board')->assertOk()
        ->assertJsonPath('data.grace_period_minutes', 90)
        ->assertJsonPath('data.thresholds.warning', 60)
        ->assertJsonPath('data.thresholds.critical', 85)
        ->assertJsonPath('data.kpis.waiting_count', 1)
        ->assertJsonPath('data.kpis.at_dock_count', 0)
        ->json('data');
    $card = $board['waiting'][0];
    expect($card['waiting_bay'])->toBe('P01')
        ->and($card['tractor_plate'])->toBe('AB 123 CD')
        ->and($card['severity'])->toBe('ok')
        ->and($card['remaining_grace_minutes'])->toBe(90)
        ->and($card['is_carrier_out_of_window'])->toBeFalse()
        ->and($card['status'])->toBe('in_yard_queue');

    $this->travelTo('2026-06-16 09:10:00');
    $called = $this->postJson(DOCK_API.'/yard/'.$appointment['id'].'/call-to-dock', ['dock_id' => $this->dockA, 'channels' => ['display', 'whatsapp', 'sms']])->assertOk()
        ->assertJsonPath('data.status', 'called_to_dock')
        ->assertJsonPath('data.dock.code', 'D1')
        ->json('data');
    expect($called['called_to_dock_at'])->not->toBeNull();

    $log = json_decode((string) DB::table('yard_movements')->where('dock_appointment_id', $appointment['id'])->value('notification_log'), true);
    expect(collect($log)->pluck('channel')->sort()->values()->all())->toBe(['display', 'sms', 'whatsapp'])
        ->and(collect($log)->firstWhere('channel', 'display')['status'])->toBe('displayed')
        ->and(collect($log)->firstWhere('channel', 'whatsapp')['status'])->toBe('queued')
        ->and(collect($log)->firstWhere('channel', 'display')['message'])->toContain('D1')->and(collect($log)->firstWhere('channel', 'display')['message'])->toContain('AB 123 CD');

    $this->getJson(DOCK_API.'/yard-display')->assertOk()
        ->assertJsonPath('data.calls.0.tractor_plate', 'AB 123 CD')
        ->assertJsonPath('data.calls.0.dock_code', 'D1');

    $this->travelTo('2026-06-16 09:15:00');
    $this->postJson(DOCK_API.'/yard/'.$appointment['id'].'/start-operations')->assertOk()->assertJsonPath('data.status', 'loading_unloading');
    $this->getJson(DOCK_API.'/yard/board')->assertOk()->assertJsonPath('data.kpis.at_dock_count', 1)->assertJsonPath('data.at_dock.0.operations_started_at', '2026-06-16T09:15:00+00:00');

    $this->travelTo('2026-06-16 09:45:00');
    $this->postJson(DOCK_API.'/yard/'.$appointment['id'].'/complete-operations')->assertOk()->assertJsonPath('data.status', 'completed');
    // A truck that has completed but not left is still in the yard (and out of the display).
    $this->getJson(DOCK_API.'/yard/board')->assertOk()->assertJsonPath('data.kpis.at_dock_count', 1);
    $this->getJson(DOCK_API.'/yard-display')->assertOk()->assertJsonCount(0, 'data.calls');

    $this->travelTo('2026-06-16 09:50:00');
    $this->postJson(DOCK_API.'/yard/'.$appointment['id'].'/gate-exit')->assertOk();
    $this->getJson(DOCK_API.'/yard/board')->assertOk()->assertJsonPath('data.kpis.waiting_count', 0)->assertJsonPath('data.kpis.at_dock_count', 0);

    $record = $this->getJson(DOCK_API.'/dwell-records')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1)->json('data.0');
    expect($record['appointment_id'])->toBe($appointment['id'])
        ->and($record['total_yard_dwell_minutes'])->toBe(50)
        ->and($record['waiting_before_dock_minutes'])->toBe(10)
        ->and($record['active_operation_minutes'])->toBe(30)
        ->and($record['excess_dwell_minutes'])->toBe(0)
        ->and($record['grace_period_minutes'])->toBe(90)
        ->and($record['carrier_delay_minutes'])->toBe(0)
        ->and($record['is_carrier_out_of_window'])->toBeFalse()
        ->and($record['liability_classification'])->toBe('within_grace_period')
        ->and($record['chain_valid'])->toBeTrue()
        ->and(collect($record['milestones'])->filter()->count())->toBe(5)
        ->and($record['milestones']['ARRIVED_AT_GATE'])->toBe('2026-06-16T09:00:00+00:00')
        ->and($record['milestones']['EXITED_GATE'])->toBe('2026-06-16T09:50:00+00:00');

    $this->getJson(DOCK_API.'/appointments/'.$appointment['id'])->assertOk()
        ->assertJsonPath('data.yard.assigned_waiting_bay', 'P01')
        ->assertJsonPath('data.yard.gate_exit_at', '2026-06-16T09:50:00+00:00');
});

it('issues a certified dwell time certificate with the hash chain of the milestones', function (): void {
    $appointment = dockConfirmed($this, '09:00');
    dockArrive($this, $appointment, '2026-06-16 09:00:00');
    dockProcess($this, $appointment, $this->dockA, ['call' => '2026-06-16 09:05:00', 'start' => '2026-06-16 09:10:00', 'complete' => '2026-06-16 09:40:00', 'exit' => '2026-06-16 09:45:00']);

    $certificate = $this->getJson(DOCK_API.'/dwell-records/'.$appointment['id'].'/certificate')->assertOk()
        ->assertJsonPath('data.legal_basis', 'D.Lgs. 286/2005 art. 6-bis')
        ->assertJsonPath('data.grace_period_minutes', 90)
        ->assertJsonPath('data.liability_classification', 'within_grace_period')
        ->assertJsonPath('data.appointment.booking_reference', $appointment['booking_reference'])
        ->assertJsonPath('data.carrier.tractor_plate', 'AB 123 CD')
        ->assertJsonPath('data.chain_valid', true)
        ->json('data');

    expect($certificate['certificate_number'])->toStartWith('DTC-2026-')
        ->and($certificate['milestones'])->toHaveCount(5)
        ->and(collect($certificate['milestones'])->pluck('milestone')->all())->toBe(['ARRIVED_AT_GATE', 'CALLED_TO_DOCK', 'OPERATIONS_STARTED', 'OPERATIONS_COMPLETED', 'EXITED_GATE'])
        ->and(strlen($certificate['integrity_hash']))->toBe(64)
        ->and(collect($certificate['milestones'])->every(fn (array $m): bool => strlen($m['hash']) === 64))->toBeTrue()
        ->and($certificate['metrics']['total_yard_dwell_minutes'])->toBe(45);

    $chain = DB::table('dwell_time_milestones')->where('dock_appointment_id', $appointment['id'])->orderBy('sequence')->get();
    expect($chain[0]->previous_hash)->toBeNull()->and($chain[1]->previous_hash)->toBe($chain[0]->hash)->and($chain[4]->previous_hash)->toBe($chain[3]->hash);
});

it('detects a milestone that was changed behind the back of the application and refuses to change one through it', function (): void {
    $appointment = dockConfirmed($this, '09:00');
    dockArrive($this, $appointment, '2026-06-16 09:00:00');
    dockProcess($this, $appointment, $this->dockA, ['call' => '2026-06-16 09:05:00', 'start' => '2026-06-16 09:10:00', 'complete' => '2026-06-16 09:40:00', 'exit' => '2026-06-16 09:45:00']);

    $entry = DwellTimeMilestone::query()->where('dock_appointment_id', $appointment['id'])->where('milestone', 'CALLED_TO_DOCK')->firstOrFail();
    expect(fn () => $entry->update(['occurred_at' => '2026-06-16 09:01:00']))->toThrow(DockSchedulingException::class)
        ->and(fn () => $entry->delete())->toThrow(DockSchedulingException::class);

    expect(app(DwellLedger::class)->verify(DockAppointment::query()->findOrFail($appointment['id'])))->toBeTrue();

    DB::table('dwell_time_milestones')->where('id', $entry->id)->update(['occurred_at' => '2026-06-16 09:01:00']);

    $this->getJson(DOCK_API.'/dwell-records')->assertOk()->assertJsonPath('data.0.chain_valid', false);
    $this->getJson(DOCK_API.'/dwell-records/'.$appointment['id'].'/certificate')->assertOk()->assertJsonPath('data.chain_valid', false);
});

it('refuses the steps out of order and the call of a truck that is not in the yard', function (): void {
    $appointment = dockConfirmed($this, '09:00');
    $id = $appointment['id'];

    $this->postJson(DOCK_API.'/yard/'.$id.'/call-to-dock', ['dock_id' => $this->dockA])->assertStatus(409)->assertJsonPath('code', 'not_waiting_in_yard');

    dockArrive($this, $appointment, '2026-06-16 09:00:00');

    $this->postJson(DOCK_API.'/yard/'.$id.'/start-operations')->assertStatus(409)->assertJsonPath('code', 'not_called_to_dock');
    $this->postJson(DOCK_API.'/yard/'.$id.'/complete-operations')->assertStatus(409)->assertJsonPath('code', 'operations_not_started');
    $this->postJson(DOCK_API.'/yard/'.$id.'/gate-exit')->assertStatus(409)->assertJsonPath('code', 'operations_not_completed');

    $this->postJson(DOCK_API.'/yard/'.$id.'/call-to-dock', ['dock_id' => $this->dockA])->assertOk();
    $this->postJson(DOCK_API.'/yard/'.$id.'/call-to-dock', ['dock_id' => $this->dockA])->assertStatus(409)->assertJsonPath('code', 'not_waiting_in_yard');
    $this->postJson(DOCK_API.'/yard/'.$id.'/call-to-dock', ['dock_id' => 'not-a-uuid'])->assertStatus(422);
    $this->postJson(DOCK_API.'/appointments/'.$id.'/cancel')->assertStatus(409)->assertJsonPath('code', 'cannot_cancel');
    $this->postJson(DOCK_API.'/appointments/'.$id.'/reschedule', ['scheduled_start_at' => '2026-06-17T09:00:00+00:00'])->assertStatus(409)->assertJsonPath('code', 'appointment_locked');
});

it('keeps a dock to one truck at a time', function (): void {
    $first = dockConfirmed($this, '09:00');
    $second = dockConfirmed($this, '10:00', ['tractor_plate' => 'CD 456 EF']);
    dockArrive($this, $first, '2026-06-16 09:00:00');
    dockArrive($this, $second, '2026-06-16 09:02:00');

    $this->postJson(DOCK_API.'/yard/'.$first['id'].'/call-to-dock', ['dock_id' => $this->dockA])->assertOk();
    $this->postJson(DOCK_API.'/yard/'.$second['id'].'/call-to-dock', ['dock_id' => $this->dockA])->assertStatus(409)->assertJsonPath('code', 'dock_busy');
    $this->postJson(DOCK_API.'/yard/'.$second['id'].'/call-to-dock', ['dock_id' => $this->dockCold])->assertOk()->assertJsonPath('data.dock.code', 'C1');
});

it('counts down the 90 minute grace period on the board: ok, warning at 60, critical at 85, then over', function (): void {
    $appointment = dockConfirmed($this, '09:00');
    dockArrive($this, $appointment, '2026-06-16 09:00:00');

    $card = function (string $at): array {
        $this->travelTo($at);

        return $this->getJson(DOCK_API.'/yard/board')->assertOk()->json('data.waiting.0');
    };

    $ok = $card('2026-06-16 09:59:00');
    expect($ok['severity'])->toBe('ok')->and($ok['elapsed_minutes'])->toBe(59)->and($ok['remaining_grace_minutes'])->toBe(31);

    expect($card('2026-06-16 10:00:00')['severity'])->toBe('warning')
        ->and($card('2026-06-16 10:24:00')['severity'])->toBe('warning')
        ->and($card('2026-06-16 10:25:00')['severity'])->toBe('critical');

    $over = $card('2026-06-16 10:35:00');
    expect($over['remaining_grace_minutes'])->toBe(0)->and($over['liability_classification'])->toBe('facility_delay_demurrage_risk');
    $this->getJson(DOCK_API.'/yard/board')->assertOk()->assertJsonPath('data.kpis.over_grace_count', 1);
});

it('lists the trucks expected today and the late ones, and excludes the grace of a late carrier', function (): void {
    $onTime = dockConfirmed($this, '09:00');
    $late = dockConfirmed($this, '10:00', ['tractor_plate' => 'LA 111 TE']);

    $this->travelTo('2026-06-16 08:00:00');
    $this->getJson(DOCK_API.'/yard/board')->assertOk()->assertJsonPath('data.kpis.expected_today', 2)->assertJsonPath('data.kpis.late_arrivals', 0);

    $this->travelTo('2026-06-16 09:30:00');
    $board = $this->getJson(DOCK_API.'/yard/board')->assertOk()->json('data');
    expect($board['kpis']['late_arrivals'])->toBe(1)->and($board['late'][0]['booking_reference'])->toBe($onTime['booking_reference'])->and($board['expected'][0]['booking_reference'])->toBe($late['booking_reference']);

    // The late truck arrives 60 minutes after its slot and stays 150 minutes: 60 minutes over the grace, but the carrier was out of window.
    dockArrive($this, $late, '2026-06-16 11:00:00');
    $card = $this->getJson(DOCK_API.'/yard/board')->assertOk()->json('data.waiting.0');
    expect($card['is_carrier_out_of_window'])->toBeTrue()->and($card['carrier_delay_minutes'])->toBe(60);

    dockProcess($this, $late, $this->dockA, ['call' => '2026-06-16 11:30:00', 'start' => '2026-06-16 11:35:00', 'complete' => '2026-06-16 13:20:00', 'exit' => '2026-06-16 13:30:00']);

    $record = $this->getJson(DOCK_API.'/dwell-records?liability=carrier_late_arrival_excluded')->assertOk()->assertJsonCount(1, 'data')->json('data.0');
    expect($record['total_yard_dwell_minutes'])->toBe(150)
        ->and($record['excess_dwell_minutes'])->toBe(60)
        ->and($record['carrier_delay_minutes'])->toBe(60)
        ->and($record['liability_classification'])->toBe('carrier_late_arrival_excluded');

    $this->getJson(DOCK_API.'/dwell-records/kpis')->assertOk()
        ->assertJsonPath('data.total_records', 1)
        ->assertJsonPath('data.on_time_carrier_rate', 0)
        ->assertJsonPath('data.breaches_over_grace', 1)
        ->assertJsonPath('data.demurrage_claims_rejected_late_arrival', 1)
        ->assertJsonPath('data.facility_delay_count', 0);
});

it('works out the KPIs of the audit over several trucks and filters the records', function (): void {
    $a = dockConfirmed($this, '08:00');
    $b = dockConfirmed($this, '10:00', ['tractor_plate' => 'BB 222 BB', 'carrier_company_name' => 'Spedizioni Verdi']);

    dockArrive($this, $a, '2026-06-16 08:00:00');
    dockProcess($this, $a, $this->dockA, ['call' => '2026-06-16 08:10:00', 'start' => '2026-06-16 08:15:00', 'complete' => '2026-06-16 08:45:00', 'exit' => '2026-06-16 08:50:00']);

    // On time, but the facility keeps the truck 130 minutes: 40 minutes over the grace period.
    dockArrive($this, $b, '2026-06-16 10:00:00');
    dockProcess($this, $b, $this->dockA, ['call' => '2026-06-16 11:00:00', 'start' => '2026-06-16 11:10:00', 'complete' => '2026-06-16 12:05:00', 'exit' => '2026-06-16 12:10:00']);

    $kpis = $this->getJson(DOCK_API.'/dwell-records/kpis?date_from=2026-06-16&date_to=2026-06-16')->assertOk()->json('data');
    expect($kpis['total_records'])->toBe(2)
        ->and($kpis['on_time_carrier_rate'])->toBe(100)
        ->and($kpis['average_dwell_minutes'])->toBe(90)
        ->and($kpis['breaches_over_grace'])->toBe(1)
        ->and($kpis['facility_delay_count'])->toBe(1)
        ->and($kpis['demurrage_claims_rejected_late_arrival'])->toBe(0);

    $this->getJson(DOCK_API.'/dwell-records?carrier=verdi')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.excess_dwell_minutes', 40)->assertJsonPath('data.0.liability_classification', 'facility_delay_demurrage_risk');
    $this->getJson(DOCK_API.'/dwell-records?liability=within_grace_period')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(DOCK_API.'/dwell-records?date_from=2026-06-17')->assertOk()->assertJsonCount(0, 'data');
    $this->getJson(DOCK_API.'/dwell-records?liability=nonsense')->assertStatus(422);
});

it('uses the grace period of the tenant for the classification of a new stay', function (): void {
    $this->putJson(DOCK_API.'/settings', ['grace_period_minutes' => 45, 'late_arrival_tolerance_minutes' => 30])->assertOk();

    $appointment = dockConfirmed($this, '09:00');
    dockArrive($this, $appointment, '2026-06-16 09:20:00');
    dockProcess($this, $appointment, $this->dockA, ['call' => '2026-06-16 09:30:00', 'start' => '2026-06-16 09:35:00', 'complete' => '2026-06-16 10:15:00', 'exit' => '2026-06-16 10:20:00']);

    // 60 minutes of stay, 20 minutes late but inside the 30 minute tolerance, grace 45: 15 minutes over.
    $record = $this->getJson(DOCK_API.'/dwell-records')->assertOk()->json('data.0');
    expect($record['grace_period_minutes'])->toBe(45)
        ->and($record['excess_dwell_minutes'])->toBe(15)
        ->and($record['is_carrier_out_of_window'])->toBeFalse()
        ->and($record['liability_classification'])->toBe('facility_delay_demurrage_risk');
});

it('flags a stay as force majeure and shows it on the record', function (): void {
    $appointment = dockConfirmed($this, '09:00');
    dockArrive($this, $appointment, '2026-06-16 09:00:00');

    $this->postJson(DOCK_API.'/yard/'.$appointment['id'].'/force-majeure', [])->assertStatus(422);
    $this->postJson(DOCK_API.'/yard/'.$appointment['id'].'/force-majeure', ['reason' => 'Snow on the access road'])->assertOk()->assertJsonPath('data.liability_classification', 'force_majeure');

    $this->travelTo('2026-06-16 11:30:00');
    $this->getJson(DOCK_API.'/dwell-records')->assertOk()->assertJsonPath('data.0.liability_classification', 'force_majeure');
});

it('keeps the yard of a company away from the others and the read only roles away from the actions', function (): void {
    $appointment = dockConfirmed($this, '09:00');
    dockArrive($this, $appointment, '2026-06-16 09:00:00');

    billingActAs($this, billingActor($this, 'accountant_readonly'));
    $this->getJson(DOCK_API.'/yard/board')->assertOk()->assertJsonPath('data.kpis.waiting_count', 1);
    $this->postJson(DOCK_API.'/yard/'.$appointment['id'].'/call-to-dock', ['dock_id' => $this->dockA])->assertForbidden();

    billingActAs($this, billingActor($this, 'admin', $this->otherTenant), $this->otherTenant);
    $this->getJson(DOCK_API.'/yard/board')->assertOk()->assertJsonPath('data.kpis.waiting_count', 0);
    $this->getJson(DOCK_API.'/yard-display')->assertOk()->assertJsonCount(0, 'data.calls');
    $this->postJson(DOCK_API.'/yard/'.$appointment['id'].'/call-to-dock', ['dock_id' => $this->dockA])->assertStatus(422);
    $this->getJson(DOCK_API.'/dwell-records/'.$appointment['id'].'/certificate')->assertNotFound();
    $this->getJson(DOCK_API.'/dwell-records')->assertOk()->assertJsonCount(0, 'data');
});
