<?php

declare(strict_types=1);

use Carbon\CarbonImmutable;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Modules\Invoicing\Models\SalesQuote;
use Modules\SoftwareMspOperations\Application\Services\ContractService;
use Modules\SoftwareMspOperations\Application\Services\HourLedgerService;
use Modules\SoftwareMspOperations\Application\Services\MspTimeCoverage;
use Modules\SoftwareMspOperations\Application\Support\LedgerOutcome;
use Modules\SoftwareMspOperations\Domain\Enums\ContractStatus;
use Modules\SoftwareMspOperations\Domain\Enums\TicketPriority;
use Modules\SoftwareMspOperations\Domain\Exceptions\MspException;
use Modules\SoftwareMspOperations\Models\MspContract;
use Modules\SoftwareMspOperations\Models\MspRenewalProposal;
use Modules\SoftwareMspOperations\Models\TicketTimeDeduction;

require_once __DIR__.'/MspSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => mspSetUp($this));

/**
 * Books minutes worked on a ticket through the ledger service.
 */
function mspBook(MspContract $contract, int $minutes, string $at = '2027-01-18 09:00:00', ?string $entryId = null, TicketPriority $priority = TicketPriority::P3): LedgerOutcome
{
    return app(HourLedgerService::class)->deductTicketTime($contract, (string) Str::uuid(), $entryId ?? (string) Str::uuid(), $minutes, CarbonImmutable::parse($at, 'UTC'), $priority);
}

test('a contract is created as a draft with its pack in the ledger and activated', function (): void {
    $customer = mspCustomer($this);
    $id = (string) $this->postJson(MSP_API.'/contracts', mspContractPayload($customer))->assertCreated()
        ->assertJsonPath('data.status', 'draft')->assertJsonPath('data.balance_hours', 20)->assertJsonPath('data.increment_minutes', 15)
        ->assertJsonPath('data.band_multipliers.holiday', 2)->json('data.id');

    $this->postJson(MSP_API.'/contracts/'.$id.'/activate')->assertOk()->assertJsonPath('data.status', 'active');
    $this->getJson(MSP_API.'/contracts/'.$id.'/ledger')->assertOk()->assertJsonPath('data.0.kind', 'top_up')->assertJsonPath('data.0.credited_hours', 20);
});

test('one hour of holiday on-call deducts two hours and a weekend hour one and a half', function (): void {
    $contract = mspContract($this);

    $holiday = mspBook($contract, 60, '2027-01-06 09:00:00');
    $weekend = mspBook($contract->refresh(), 60, '2027-01-23 09:00:00');
    $business = mspBook($contract->refresh(), 60);

    expect($holiday->breakdown->band->value)->toBe('holiday')->and($holiday->appliedHours)->toBe('2.0000')
        ->and($weekend->breakdown->band->value)->toBe('weekend')->and($weekend->appliedHours)->toBe('1.5000')
        ->and($business->appliedHours)->toBe('1.0000');
    $this->getJson(MSP_API.'/contracts/'.$contract->id)->assertOk()->assertJsonPath('data.balance_hours', 15.5)->assertJsonPath('data.consumed_hours', 4.5);
});

test('a short call is free, the rest rounds up to the increment and the time entry is booked once', function (): void {
    $contract = mspContract($this);
    $entry = (string) Str::uuid();

    $free = mspBook($contract, 4);
    $first = mspBook($contract->refresh(), 16, entryId: $entry);
    $replay = mspBook($contract->refresh(), 16, entryId: $entry);

    expect($free->entry->grace_applied)->toBeTrue()->and($free->appliedHours)->toBe('0.0000')
        ->and($first->appliedHours)->toBe('0.5000')->and($replay->entry->id)->toBe($first->entry->id)
        ->and(TicketTimeDeduction::query()->where('kind', 'ticket_time')->count())->toBe(2);
    expect($contract->refresh()->balanceHours())->toBe('19.5000');
});

test('a balance that cannot cover the time is emptied, the contract is depleted and the rest is left to bill', function (): void {
    $contract = mspContract($this, overrides: ['purchased_hours' => 1, 'min_hours_threshold' => 0]);

    $outcome = mspBook($contract, 120);

    expect($outcome->shortfall)->toBeTrue()->and($outcome->appliedHours)->toBe('1.0000')->and($outcome->requestedHours)->toBe('2.0000')->and($outcome->coveredRatio())->toBe('0.500000');
    expect($contract->refresh()->status)->toBe(ContractStatus::DEPLETED);
    expect(fn () => mspBook($contract, 30))->toThrow(MspException::class);
});

test('the ledger is immutable: an entry can neither be changed nor deleted', function (): void {
    $contract = mspContract($this);
    $entry = mspBook($contract, 60)->entry;

    expect(fn () => $entry->update(['deducted_hours' => '0']))->toThrow(MspException::class)
        ->and(fn () => $entry->delete())->toThrow(MspException::class);
});

test('a reversal gives the hours back once and revives a depleted contract', function (): void {
    $contract = mspContract($this, overrides: ['purchased_hours' => 1, 'min_hours_threshold' => 0]);
    $entry = mspBook($contract, 60)->entry;
    expect($contract->refresh()->status)->toBe(ContractStatus::DEPLETED);

    $this->postJson(MSP_API.'/deductions/'.$entry->id.'/reverse', ['reason' => 'Booked on the wrong customer'])->assertCreated()
        ->assertJsonPath('data.kind', 'reversal')->assertJsonPath('data.credited_hours', 1)->assertJsonPath('data.balance_after', 1);
    expect($contract->refresh()->status)->toBe(ContractStatus::ACTIVE);

    $this->postJson(MSP_API.'/deductions/'.$entry->id.'/reverse', ['reason' => 'Again'])->assertStatus(422)->assertJsonPath('code', 'already_reversed');
    $this->getJson(MSP_API.'/contracts/'.$contract->id.'/ledger')->assertOk()->assertJsonFragment(['id' => (string) $entry->id, 'is_reversed' => true]);
});

test('manual adjustments and top-ups move the balance and a debit never overdraws it', function (): void {
    $contract = mspContract($this, overrides: ['purchased_hours' => 10]);

    $this->postJson(MSP_API.'/contracts/'.$contract->id.'/adjustments', ['direction' => 'debit', 'hours' => 4, 'reason' => 'Onsite visit not logged'])->assertCreated()->assertJsonPath('data.balance_after', 6);
    $this->postJson(MSP_API.'/contracts/'.$contract->id.'/adjustments', ['direction' => 'debit', 'hours' => 7, 'reason' => 'Too much'])->assertStatus(422)->assertJsonPath('code', 'balance_insufficient');
    $this->postJson(MSP_API.'/contracts/'.$contract->id.'/adjustments', ['direction' => 'credit', 'hours' => 1, 'reason' => 'Goodwill'])->assertCreated()->assertJsonPath('data.balance_after', 7);
    $this->postJson(MSP_API.'/contracts/'.$contract->id.'/top-ups', ['hours' => 10, 'reference' => 'Order 12'])->assertCreated()->assertJsonPath('data.balance_after', 17);

    $this->getJson(MSP_API.'/contracts/'.$contract->id)->assertOk()->assertJsonPath('data.purchased_hours', 20)->assertJsonPath('data.balance_hours', 17);
});

test('the simulator previews raw minutes, rounding, multiplier and net hours', function (): void {
    $contract = mspContract($this);

    $this->getJson(MSP_API.'/contracts/'.$contract->id.'/deduction-preview?minutes=50&at=2027-01-06T09:00:00Z&priority=P3')->assertOk()
        ->assertJsonPath('data.raw_minutes', 50)->assertJsonPath('data.rounded_minutes', 60)->assertJsonPath('data.time_band', 'holiday')
        ->assertJsonPath('data.multiplier', 2)->assertJsonPath('data.deducted_hours', 2)->assertJsonPath('data.balance_after', 18);
});

test('the balance falling under the threshold opens the renewal quote and alerts once', function (): void {
    $contract = mspContract($this, overrides: ['purchased_hours' => 6, 'min_hours_threshold' => 5]);

    mspBook($contract, 90);
    mspBook($contract->refresh(), 30);

    expect($contract->refresh()->low_balance_notified_at)->not->toBeNull()
        ->and(MspRenewalProposal::query()->where('msp_contract_id', $contract->id)->count())->toBe(1)
        ->and(SalesQuote::query()->count())->toBe(1);
    $this->getJson(MSP_API.'/renewal-proposals?contract_id='.$contract->id)->assertOk()->assertJsonPath('data.0.trigger', 'low_balance')->assertJsonPath('data.0.net_amount', 1600);
});

test('the renewal preview and a manual renewal quote use the pack and the hourly rate', function (): void {
    $contract = mspContract($this);

    $this->getJson(MSP_API.'/contracts/'.$contract->id.'/renewal-preview')->assertOk()->assertJsonPath('data.net_amount', 1600)->assertJsonPath('data.tax_amount', 352)->assertJsonPath('data.gross_amount', 1952);
    $this->postJson(MSP_API.'/contracts/'.$contract->id.'/renewal-proposals', ['pack_hours' => 10])->assertCreated()->assertJsonPath('data.net_amount', 800);
    $noRate = mspContract($this, overrides: ['renewal_hourly_rate' => 0]);
    $this->postJson(MSP_API.'/contracts/'.$noRate->id.'/renewal-proposals', [])->assertStatus(422)->assertJsonPath('code', 'renewal_not_configured');
});

test('a renewal rolls the unused hours over under the policy and lets the rest lapse', function (): void {
    $contract = mspContract($this, overrides: ['purchased_hours' => 10, 'rollover_policy' => 'capped', 'rollover_cap_hours' => 3]);
    mspBook($contract, 120);

    $newId = (string) $this->postJson(MSP_API.'/contracts/'.$contract->id.'/renew', ['starts_on' => '2028-01-01', 'ends_on' => '2028-12-31', 'purchased_hours' => 20])->assertCreated()
        ->assertJsonPath('data.status', 'active')->assertJsonPath('data.rollover_hours', 3)->assertJsonPath('data.balance_hours', 23)->json('data.id');

    expect($contract->refresh()->status)->toBe(ContractStatus::EXPIRED)->and($contract->balanceHours())->toBe('0.0000')
        ->and($newId)->not->toBe((string) $contract->id);
});

test('the covering contract of a ticket pays the logged time and the balance shortfall stays billable', function (): void {
    $customer = mspCustomer($this);
    $contract = mspContract($this, $customer, ['purchased_hours' => 1.5, 'min_hours_threshold' => 0]);
    $ticket = mspTicket($customer, ['priority' => 'medium']);
    $coverage = app(MspTimeCoverage::class);

    $first = $coverage->cover($ticket, (string) Str::uuid(), 60, now(), null, 'Remote session', null);
    $second = $coverage->cover($ticket, (string) Str::uuid(), 60, now(), null, 'Remote session', null);

    expect($first['covered_hours'])->toBe('1.00')->and($second['covered_hours'])->toBe('0.50');
    expect($contract->refresh()->status)->toBe(ContractStatus::DEPLETED);
    expect($coverage->cover(mspTicket(mspCustomer($this)), (string) Str::uuid(), 60, now(), null, null, null))->toBeNull();
});

test('the ticket panel previews the deduction of the contract that covers the ticket', function (): void {
    $customer = mspCustomer($this);
    mspContract($this, $customer);
    $ticket = mspTicket($customer, ['priority' => 'critical']);

    $this->getJson(MSP_API.'/tickets/'.$ticket->id.'/deduction-preview?minutes=60')->assertOk()
        ->assertJsonPath('data.covered', true)->assertJsonPath('data.priority', 'P1')->assertJsonPath('data.multiplier', 1.5)->assertJsonPath('data.deducted_hours', 1.5);
    $this->getJson(MSP_API.'/tickets/'.mspTicket(mspCustomer($this))->id.'/deduction-preview?minutes=60')->assertOk()->assertJsonPath('data.covered', false);
});

test('a company never sees the contracts of another company', function (): void {
    $foreign = mspAsTenant($this, $this->otherTenant, fn (): MspContract => MspContract::query()->create([
        'customer_id' => mspCustomer($this, tenant: $this->otherTenant)->id, 'contract_number' => 'MSP-X-1', 'name' => 'Foreign', 'status' => ContractStatus::ACTIVE, 'starts_on' => '2027-01-01',
    ]));
    mspContract($this);

    $this->getJson(MSP_API.'/contracts')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(MSP_API.'/contracts/'.$foreign->id)->assertNotFound();
    $this->postJson(MSP_API.'/contracts/'.$foreign->id.'/top-ups', ['hours' => 5])->assertNotFound();
    $this->postJson(MSP_API.'/contracts', mspContractPayload(mspCustomer($this, tenant: $this->otherTenant)))->assertUnprocessable();
});

test('only a draft contract is deleted and contract rules are validated', function (): void {
    $draft = mspContract($this, activate: false);
    $active = mspContract($this);

    $this->deleteJson(MSP_API.'/contracts/'.$active->id)->assertStatus(422)->assertJsonPath('code', 'contract_not_deletable');
    $this->deleteJson(MSP_API.'/contracts/'.$draft->id)->assertOk();
    $this->postJson(MSP_API.'/contracts', mspContractPayload(mspCustomer($this), ['ends_on' => '2026-01-01']))->assertUnprocessable()->assertJsonValidationErrors(['ends_on']);
    $this->postJson(MSP_API.'/contracts', mspContractPayload(mspCustomer($this), ['band_multipliers' => ['holiday' => 99]]))->assertUnprocessable();
});

test('expired contracts are closed by the daily housekeeping', function (): void {
    $contract = mspContract($this, overrides: ['starts_on' => '2026-01-01', 'ends_on' => '2026-12-31']);

    expect(app(ContractService::class)->expireDue())->toBe(1);
    expect($contract->refresh()->status)->toBe(ContractStatus::EXPIRED)->and(TicketTimeDeduction::query()->where('kind', 'expiry')->count())->toBe(1);
});
