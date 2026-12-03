<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Associations\Models\AssociationSetting;
use Modules\Associations\Models\Donation;
use Modules\Associations\Models\Donor;
use Modules\Associations\Models\FundProject;
use Modules\Associations\Support\DonationTaxRule;
use Modules\GeneralLedger\Models\ChartOfAccount;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    associationsSetUp($this);
    openFiscalPeriod($this->tenant);
    $revenue = ChartOfAccount::query()->create(['account_code' => '7200', 'name' => 'Donations', 'account_class' => 'revenue', 'account_type' => 'revenue', 'normal_balance' => 'credit']);
    AssociationSetting::current()->update(['donation_revenue_account_id' => $revenue->id]);
    actAs($this, 'secretary');
});

afterEach(fn () => associationsTearDown());

function openFund(object $test, string $code = 'BUILDING', string $type = 'temporarily_restricted', ?string $target = '1000.00'): array
{
    return $test->postJson('/api/v1/associations/nonprofit/funds', ['code' => $code, 'name' => "Fund {$code}", 'fund_type' => $type, 'target_amount' => $target])
        ->assertCreated()->json('data');
}

function donate(object $test, array $attributes): array
{
    return $test->postJson('/api/v1/associations/donations', [
        'donor_id' => Donor::factory()->create()->id,
        'kind' => 'money',
        'amount' => '100.00',
        'received_on' => now()->toDateString(),
        'payment_channel' => 'bank_transfer',
        ...$attributes,
    ])->assertCreated()->json('data');
}

test('a restricted fund is opened with a unique code per company', function (): void {
    openFund($this);

    $this->postJson('/api/v1/associations/nonprofit/funds', ['code' => 'BUILDING', 'name' => 'Again', 'fund_type' => 'board_designated'])->assertUnprocessable();
    $this->postJson('/api/v1/associations/nonprofit/funds', ['code' => 'X', 'name' => 'Bad type', 'fund_type' => 'whatever'])->assertUnprocessable();
});

test('a donation earmarked for a fund adds to its balance and the rest goes to the unrestricted fund', function (): void {
    $fund = openFund($this);
    donate($this, ['fund_project_id' => $fund['id'], 'amount' => '400.00']);
    donate($this, ['amount' => '50.00']);

    $balances = $this->getJson('/api/v1/associations/nonprofit/fund-balances')->assertOk()->json('data');
    $restricted = collect($balances['funds'])->firstWhere('code', 'BUILDING');
    $free = collect($balances['funds'])->firstWhere('code', 'FREE');

    expect($restricted['balance'])->toBe('400.00')
        ->and($restricted['progress_percent'])->toEqual(40)
        ->and($free['balance'])->toBe('50.00')
        ->and($balances['totals'])->toBe(['restricted' => '400.00', 'unrestricted' => '50.00', 'total' => '450.00']);
});

test('a release cannot take a restricted fund below zero', function (): void {
    $fund = openFund($this);
    donate($this, ['fund_project_id' => $fund['id'], 'amount' => '100.00']);

    $this->postJson("/api/v1/associations/nonprofit/funds/{$fund['id']}/movements", ['direction' => 'outflow', 'amount' => '60.00', 'moved_on' => now()->toDateString(), 'description' => 'Roof repair'])->assertCreated();
    $this->postJson("/api/v1/associations/nonprofit/funds/{$fund['id']}/movements", ['direction' => 'outflow', 'amount' => '60.00', 'moved_on' => now()->toDateString(), 'description' => 'More repair'])->assertUnprocessable();

    $balance = collect($this->getJson('/api/v1/associations/nonprofit/fund-balances')->json('data.funds'))->firstWhere('code', 'BUILDING');

    expect($balance['balance'])->toBe('40.00')->and($balance['released'])->toBe('60.00');
});

test('cash in an Italian body is recorded as income but flagged as not deductible', function (): void {
    $donation = donate($this, ['payment_channel' => 'cash', 'amount' => '80.00']);

    expect($donation['is_tax_deductible'])->toBeFalse()
        ->and($donation['non_deductible_reason'])->toBe(DonationTaxRule::CashNotTraceable)
        ->and($donation['payment_method'])->toBe('cash')
        ->and($donation['journal_entry_id'])->not->toBeNull();

    expect(donate($this, ['payment_channel' => 'sepa_sdd'])['is_tax_deductible'])->toBeTrue();
});

test('the legacy payment method still works and cash keeps its rule', function (): void {
    $donation = $this->postJson('/api/v1/associations/donations', ['kind' => 'money', 'amount' => '20.00', 'received_on' => now()->toDateString(), 'payment_method' => 'cash'])->assertCreated()->json('data');

    expect($donation['payment_channel'])->toBe('cash')->and($donation['is_tax_deductible'])->toBeFalse();
});

test('in Switzerland cash is deductible and a gift in kind is not', function (): void {
    AssociationSetting::current()->update(['jurisdiction' => 'CH']);

    $cash = donate($this, ['payment_channel' => 'cash']);
    $inKind = $this->postJson('/api/v1/associations/donations', ['kind' => 'in_kind', 'amount' => '120.00', 'in_kind_description' => 'Tables', 'received_on' => now()->toDateString()])->assertCreated()->json('data');

    expect($cash['is_tax_deductible'])->toBeTrue()
        ->and($inKind['is_tax_deductible'])->toBeFalse()
        ->and($inKind['non_deductible_reason'])->toBe(DonationTaxRule::InKindNotDeductibleInSwitzerland);
});

test('a donation cannot point at the fund of another company', function (): void {
    $foreign = inTenant($this->otherTenant, fn () => FundProject::create(['code' => 'OTHER', 'name' => 'Other', 'fund_type' => 'board_designated']));

    $this->postJson('/api/v1/associations/donations', ['kind' => 'money', 'amount' => '10.00', 'received_on' => now()->toDateString(), 'payment_channel' => 'card', 'fund_project_id' => $foreign->id])->assertUnprocessable();
});

test('the dashboard counts members, the deductible donations of the year and the funds', function (): void {
    $fund = openFund($this);
    donate($this, ['fund_project_id' => $fund['id'], 'amount' => '300.00']);
    donate($this, ['payment_channel' => 'cash', 'amount' => '25.00']);

    $dashboard = $this->getJson('/api/v1/associations/nonprofit/dashboard?year='.now()->year)->assertOk()->json('data');

    expect($dashboard['jurisdiction'])->toBe('IT')
        ->and($dashboard['donations'])->toBe(['deductible' => '300.00', 'non_deductible' => '25.00', 'count' => 2])
        ->and($dashboard['funds']['restricted'])->toBe('300.00')
        ->and($dashboard['funds']['unrestricted'])->toBe('25.00');
});

test('reading needs a role of the module and writing a finance role', function (): void {
    actAs($this, 'member');

    $this->getJson('/api/v1/associations/nonprofit/fund-balances')->assertForbidden();
    $this->postJson('/api/v1/associations/nonprofit/funds', ['code' => 'Z', 'name' => 'Z', 'fund_type' => 'board_designated'])->assertForbidden();
    expect(Donation::query()->count())->toBe(0);
});

test('the default categories are created once with their voting right', function (): void {
    $payload = ['amounts' => ['ACTIVE' => '120.00', 'HONORARY' => '50.00'], 'family_discount_percentage' => '25', 'fund_templates' => true];

    $first = $this->postJson('/api/v1/associations/nonprofit/defaults', $payload)->assertCreated()->json('data');
    $second = $this->postJson('/api/v1/associations/nonprofit/defaults', $payload)->assertCreated()->json('data');

    expect($first)->toBe(['membership_types' => 5, 'fee_plans' => 1, 'family_discount' => true, 'funds' => 3])
        ->and($second)->toBe(['membership_types' => 0, 'fee_plans' => 0, 'family_discount' => false, 'funds' => 0]);

    $this->postJson('/api/v1/associations/nonprofit/defaults', ['amounts' => ['UNKNOWN' => '10.00']])->assertUnprocessable();
});
