<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Event;
use Modules\ServiceManagement\Events\HelpdeskTicketChanged;
use Modules\SoftwareMspOperations\Application\Services\SlaService;
use Modules\SoftwareMspOperations\Domain\Enums\SlaPhase;
use Modules\SoftwareMspOperations\Domain\Enums\TargetOutcome;
use Modules\SoftwareMspOperations\Models\MspBillingLine;
use Modules\SoftwareMspOperations\Models\MspTicketSla;
use Modules\SoftwareMspOperations\Models\SlaPolicyMatrix;

require_once __DIR__.'/MspSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => mspSetUp($this));

/**
 * A 24x7 SLA matrix created through the API, so the timers run on the wall clock.
 */
function mspMatrix(object $test, array $overrides = []): string
{
    return (string) $test->postJson(MSP_API.'/sla-matrices', array_merge([
        'code' => 'GOLD', 'name' => 'Gold 24x7', 'uses_business_hours' => false, 'warning_percent' => 80, 'pause_statuses' => ['pending_customer'], 'penalty_cap_percent' => 10,
        'is_default' => true, 'tiers' => mspTiers(),
    ], $overrides))->assertCreated()->json('data.id');
}

function mspSlaAt(string $time): CarbonImmutable
{
    return CarbonImmutable::parse('2027-01-18 '.$time, 'UTC');
}

test('an SLA matrix needs the four priorities and keeps one default', function (): void {
    $first = mspMatrix($this);
    $this->getJson(MSP_API.'/sla-matrices/'.$first)->assertOk()->assertJsonPath('data.tiers.0.priority', 'P1')->assertJsonPath('data.tiers.0.frt_minutes', 30)->assertJsonCount(4, 'data.tiers');

    $this->postJson(MSP_API.'/sla-matrices', ['code' => 'BAD', 'name' => 'Bad', 'tiers' => array_slice(mspTiers(), 0, 3)])->assertUnprocessable();
    $this->postJson(MSP_API.'/sla-matrices', ['code' => 'GOLD', 'name' => 'Dup', 'tiers' => mspTiers()])->assertUnprocessable()->assertJsonValidationErrors(['code']);

    $second = mspMatrix($this, ['code' => 'SILVER', 'name' => 'Silver']);
    expect(SlaPolicyMatrix::query()->where('is_default', true)->pluck('id')->all())->toBe([$second]);
});

test('a matrix used by a contract cannot be deleted', function (): void {
    $matrix = mspMatrix($this);
    mspContract($this, overrides: ['sla_policy_matrix_id' => $matrix]);

    $this->deleteJson(MSP_API.'/sla-matrices/'.$matrix)->assertStatus(422)->assertJsonPath('code', 'matrix_in_use');
    $unused = mspMatrix($this, ['code' => 'UNUSED', 'name' => 'Unused', 'is_default' => false]);
    $this->deleteJson(MSP_API.'/sla-matrices/'.$unused)->assertOk();
});

test('the clock stops while the ticket waits for the customer and resumes on the reply', function (): void {
    $customer = mspCustomer($this);
    mspContract($this, $customer, ['sla_policy_matrix_id' => mspMatrix($this)]);
    $ticket = mspTicket($customer, ['priority' => 'critical']);
    $sla = app(SlaService::class);

    $timer = $sla->start($ticket);
    expect($timer)->not->toBeNull()->and($timer->priority->value)->toBe('P1')->and($timer->frt_target_minutes)->toBe(30);

    $sla->onStatusChanged((string) $ticket->id, 'open', 'pending_customer', mspSlaAt('09:10'));
    expect($sla->snapshot($timer->refresh(), mspSlaAt('11:00'))->phase)->toBe(SlaPhase::PAUSED);
    $sla->onStatusChanged((string) $ticket->id, 'pending_customer', 'open', mspSlaAt('10:00'));

    // 80 minutes since 09:00, 50 of them paused (09:10 to 10:00): 30 count against the 30 minute target, which is not breached yet.
    $snapshot = $sla->snapshot($timer->refresh(), mspSlaAt('10:20'));
    expect($snapshot->phase)->toBe(SlaPhase::RUNNING)->and($snapshot->frtElapsedMinutes)->toBe(30)->and($snapshot->frtOutcome)->toBe(TargetOutcome::PENDING);

    $breached = $sla->snapshot($timer->refresh(), mspSlaAt('10:21'));
    expect($breached->frtOutcome)->toBe(TargetOutcome::BREACHED);
    expect($this->getJson(MSP_API.'/sla/tickets/by-ticket/'.$ticket->id)->assertOk()->json('data.priority'))->toBe('P1');
});

test('the first public staff reply is the first response and resolving completes the timers', function (): void {
    $customer = mspCustomer($this);
    mspContract($this, $customer, ['sla_policy_matrix_id' => mspMatrix($this)]);
    $ticket = mspTicket($customer, ['priority' => 'high']);
    $sla = app(SlaService::class);
    $sla->start($ticket);

    $timer = $sla->recordFirstResponse((string) $ticket->id, mspSlaAt('09:20'));
    expect($timer->first_response_at->toDateTimeString())->toBe('2027-01-18 09:20:00')->and($timer->frt_outcome)->toBe(TargetOutcome::MET);

    $done = $sla->onStatusChanged((string) $ticket->id, 'open', 'resolved', mspSlaAt('12:00'));
    expect($done->phase)->toBe(SlaPhase::COMPLETED)->and($done->resolution_outcome)->toBe(TargetOutcome::MET);

    $reopened = $sla->onStatusChanged((string) $ticket->id, 'resolved', 'open', mspSlaAt('13:00'));
    expect($reopened->resolved_at)->toBeNull()->and($reopened->phase)->toBe(SlaPhase::RUNNING);
});

test('the helpdesk events start, pause and complete the timers of a customer with an SLA contract', function (): void {
    $customer = mspCustomer($this);
    mspContract($this, $customer, ['sla_policy_matrix_id' => mspMatrix($this)]);
    $ticket = mspTicket($customer);

    event(new HelpdeskTicketChanged((string) $ticket->id, (string) $this->tenant->id, HelpdeskTicketChanged::Created));
    expect(MspTicketSla::query()->where('ticket_id', $ticket->id)->exists())->toBeTrue();

    event(new HelpdeskTicketChanged((string) $ticket->id, (string) $this->tenant->id, HelpdeskTicketChanged::StatusChanged, null, ['from' => 'open', 'to' => 'pending_customer']));
    expect(MspTicketSla::query()->where('ticket_id', $ticket->id)->first()->phase)->toBe(SlaPhase::PAUSED);

    event(new HelpdeskTicketChanged((string) $ticket->id, (string) $this->tenant->id, HelpdeskTicketChanged::Replied, 'user', ['author_type' => 'staff', 'visibility' => 'public']));
    expect(MspTicketSla::query()->where('ticket_id', $ticket->id)->first()->first_response_at)->not->toBeNull();

    $other = mspTicket(mspCustomer($this));
    event(new HelpdeskTicketChanged((string) $other->id, (string) $this->tenant->id, HelpdeskTicketChanged::Created));
    expect(MspTicketSla::query()->where('ticket_id', $other->id)->exists())->toBeFalse();
});

test('the scan raises each warning and breach once and the breaches become a service credit', function (): void {
    $customer = mspCustomer($this);
    $contract = mspContract($this, $customer, ['sla_policy_matrix_id' => mspMatrix($this)]);
    $ticket = mspTicket($customer, ['priority' => 'critical']);
    app(SlaService::class)->start($ticket);

    Event::fake([HelpdeskTicketChanged::class]);
    // 25 of the 30 minutes: past the 80% warning share, not breached.
    $this->travelTo('2027-01-18 09:25:00');
    expect(app(SlaService::class)->scan())->toBe(['warnings' => 1, 'breaches' => 0]);
    expect(app(SlaService::class)->scan())->toBe(['warnings' => 0, 'breaches' => 0]);
    $this->travelTo('2027-01-18 09:40:00');
    expect(app(SlaService::class)->scan())->toBe(['warnings' => 0, 'breaches' => 1]);
    expect(app(SlaService::class)->scan())->toBe(['warnings' => 0, 'breaches' => 0]);
    Event::assertDispatched(HelpdeskTicketChanged::class, static fn (HelpdeskTicketChanged $event): bool => $event->type === HelpdeskTicketChanged::SlaBreached && $event->payload['target'] === 'frt');

    $credit = $this->postJson(MSP_API.'/sla/credits/compute', ['contract_id' => (string) $contract->id, 'period_start' => '2027-01-01', 'period_end' => '2027-01-31'])->assertCreated()
        ->assertJsonPath('data.breach_count', 1)->assertJsonPath('data.gross_amount', 50)->assertJsonPath('data.credit_amount', 50)->json('data.id');
    $this->postJson(MSP_API.'/sla/credits/'.$credit.'/apply')->assertOk()->assertJsonPath('data.status', 'applied');

    $line = MspBillingLine::query()->where('kind', 'sla_credit')->firstOrFail();
    expect((float) $line->getRawOriginal('net_amount'))->toBe(-50.0)->and($line->status->value)->toBe('pending');
});

test('the service credit stops at the cap of the matrix', function (): void {
    $customer = mspCustomer($this);
    $contract = mspContract($this, $customer, ['sla_policy_matrix_id' => mspMatrix($this, ['penalty_cap_percent' => 3])]);
    app(SlaService::class)->start(mspTicket($customer, ['priority' => 'critical']));
    $this->travelTo('2027-01-18 11:00:00');
    app(SlaService::class)->scan();

    $this->postJson(MSP_API.'/sla/credits/compute', ['contract_id' => (string) $contract->id, 'period_start' => '2027-01-01', 'period_end' => '2027-01-31'])->assertCreated()
        ->assertJsonPath('data.gross_amount', 50)->assertJsonPath('data.cap_amount', 30)->assertJsonPath('data.credit_amount', 30);
});

test('a company only sees its own SLA timers', function (): void {
    $customer = mspCustomer($this);
    mspContract($this, $customer, ['sla_policy_matrix_id' => mspMatrix($this)]);
    app(SlaService::class)->start(mspTicket($customer));

    $this->getJson(MSP_API.'/sla/tickets')->assertOk()->assertJsonCount(1, 'data');
    treasuryActAs($this, treasuryActor($this, 'accountant', $this->otherTenant), $this->otherTenant);
    $this->getJson(MSP_API.'/sla/tickets')->assertOk()->assertJsonCount(0, 'data');
});
