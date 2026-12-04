<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Associations\Models\AssociationSetting;
use Modules\Associations\Models\Donor;
use Modules\Associations\Models\Family;
use Modules\Associations\Models\Member;
use Modules\Associations\Models\Membership;
use Modules\Associations\Models\MembershipType;
use Modules\GeneralLedger\Models\ChartOfAccount;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    associationsSetUp($this);
    actAs($this, 'secretary');
});

afterEach(fn () => associationsTearDown());

test('the directory shows category, household, voting right and filters by them', function (): void {
    $voting = MembershipType::factory()->create(['name' => 'Active', 'has_voting_rights' => true]);
    $sponsor = MembershipType::factory()->create(['name' => 'Sponsor', 'has_voting_rights' => false]);
    $family = Family::factory()->create(['name' => 'Rossi']);
    $anna = Member::factory()->create(['family_id' => $family->id]);
    $bruno = Member::factory()->create();
    Membership::factory()->create(['member_id' => $anna->id, 'membership_type_id' => $voting->id]);
    Membership::factory()->create(['member_id' => $bruno->id, 'membership_type_id' => $sponsor->id]);

    $rows = collect($this->getJson('/api/v1/associations/nonprofit/member-directory')->assertOk()->json('data'))->keyBy('id');

    expect($rows)->toHaveCount(2)
        ->and($rows[$anna->id]['category'])->toBe('Active')
        ->and($rows[$anna->id]['household']['name'])->toBe('Rossi')
        ->and($rows[$anna->id]['voting_rights'])->toBeTrue()
        ->and($rows[$bruno->id]['voting_rights'])->toBeFalse()
        ->and($rows[$bruno->id]['household'])->toBeNull();

    $onlyVoting = $this->getJson('/api/v1/associations/nonprofit/member-directory?voting_rights=1')->json('data');
    $byFamily = $this->getJson("/api/v1/associations/nonprofit/member-directory?family_id={$family->id}")->json('data');

    expect(collect($onlyVoting)->pluck('id')->all())->toBe([$anna->id])
        ->and(collect($byFamily)->pluck('id')->all())->toBe([$anna->id]);
});

test('the voting right of a person overrides the one of the category and the household can be linked', function (): void {
    $sponsor = MembershipType::factory()->create(['has_voting_rights' => false]);
    $member = Member::factory()->create();
    Membership::factory()->create(['member_id' => $member->id, 'membership_type_id' => $sponsor->id]);
    $family = Family::factory()->create();

    $this->putJson("/api/v1/associations/nonprofit/members/{$member->id}/household", ['family_id' => $family->id, 'is_household_head' => true, 'voting_rights' => true])->assertOk()
        ->assertJsonPath('data.family_id', $family->id)->assertJsonPath('data.is_household_head', true);

    $row = $this->getJson('/api/v1/associations/nonprofit/member-directory')->json('data.0');
    $dashboard = $this->getJson('/api/v1/associations/nonprofit/dashboard')->json('data.members');

    expect($row['voting_rights'])->toBeTrue()->and($row['household']['is_head'])->toBeTrue()
        ->and($dashboard)->toBe(['active' => 1, 'voting' => 1]);
});

test('a member cannot be linked to the household of another company', function (): void {
    $member = Member::factory()->create();
    $foreign = inTenant($this->otherTenant, fn () => Family::factory()->create());

    $this->putJson("/api/v1/associations/nonprofit/members/{$member->id}/household", ['family_id' => $foreign->id])->assertUnprocessable();
});

test('the FER 21 accounts show the balance sheet, the operating statement and the capital changes with the funds', function (): void {
    $revenue = ChartOfAccount::query()->create(['account_code' => '7200', 'name' => 'Donations', 'account_class' => 'revenue', 'account_type' => 'revenue', 'normal_balance' => 'credit']);
    AssociationSetting::current()->update(['donation_revenue_account_id' => $revenue->id, 'jurisdiction' => 'CH']);
    openFiscalPeriod($this->tenant);
    $fund = $this->postJson('/api/v1/associations/nonprofit/funds', ['code' => 'ROOF', 'name' => 'Roof', 'fund_type' => 'temporarily_restricted'])->json('data');
    $this->postJson('/api/v1/associations/donations', ['donor_id' => Donor::factory()->create()->id, 'kind' => 'money', 'amount' => '500.00', 'received_on' => now()->toDateString(), 'payment_channel' => 'bank_transfer', 'fund_project_id' => $fund['id']])->assertCreated();
    $this->postJson("/api/v1/associations/nonprofit/funds/{$fund['id']}/movements", ['direction' => 'outflow', 'amount' => '120.00', 'moved_on' => now()->toDateString(), 'description' => 'Tiles'])->assertCreated();

    $year = now()->year;
    $statement = $this->getJson("/api/v1/associations/nonprofit/statements/{$year}/fer21")->assertOk()->json('data');
    $roof = collect($statement['capital_changes']['funds'])->firstWhere('code', 'ROOF');

    expect($statement['year'])->toBe($year)
        ->and($statement['currency'])->not->toBe('')
        ->and($statement['balance_sheet'])->toHaveKeys(['assets', 'liabilities', 'difference'])
        ->and($statement['operating_statement'])->toHaveKeys(['revenues', 'costs', 'operating_result', 'fund_change', 'annual_result'])
        ->and($roof)->toMatchArray(['opening' => '0.00', 'allocations' => '500.00', 'uses' => '120.00', 'closing' => '380.00'])
        ->and($statement['operating_statement']['fund_change'])->toBe('380.00')
        ->and($statement['capital_changes']['restricted_total'])->toBe('380.00');
});

test('the FER 21 accounts export as CSV and as PDF', function (): void {
    $this->app->instance(PdfGenerator::class, new class implements PdfGenerator
    {
        public function render(string $view, array $data = []): string
        {
            return '%PDF-fake '.$view;
        }
    });
    $year = now()->year;

    $csv = $this->get("/api/v1/associations/nonprofit/statements/{$year}/fer21/csv")->assertOk();
    $pdf = $this->get("/api/v1/associations/nonprofit/statements/{$year}/fer21/pdf")->assertOk();

    expect($csv->headers->get('Content-Type'))->toContain('text/csv')
        ->and($csv->getContent())->toContain('balance_sheet.assets')->toContain('operating_statement')
        ->and($pdf->headers->get('Content-Type'))->toBe('application/pdf')
        ->and($pdf->getContent())->toContain('associations::pdf.statement-fer21');
});

test('an accountant reads the accounts but a member of the association cannot', function (): void {
    $year = now()->year;

    actAs($this, 'accountant');
    $this->getJson("/api/v1/associations/nonprofit/statements/{$year}/fer21")->assertOk();

    actAs($this, 'member');
    $this->getJson("/api/v1/associations/nonprofit/statements/{$year}/fer21")->assertForbidden();
});
