<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Queue;
use Modules\Associations\Enums\FeeFrequency;
use Modules\Associations\Jobs\RunFeeCampaignJob;
use Modules\Associations\Models\AssociationSetting;
use Modules\Associations\Models\Family;
use Modules\Associations\Models\FamilyDiscount;
use Modules\Associations\Models\FeeCampaign;
use Modules\Associations\Models\FeeCampaignItem;
use Modules\Associations\Models\FeePlan;
use Modules\Associations\Models\Member;
use Modules\Associations\Models\Membership;
use Modules\Associations\Models\MembershipType;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    associationsSetUp($this);
    actAs($this, 'secretary');
    $this->plan = FeePlan::factory()->create(['frequency' => FeeFrequency::Annual, 'amount' => '100.00', 'code' => 'ANNUAL']);
    $this->active = MembershipType::factory()->create(['code' => 'ACTIVE', 'name' => 'Active', 'fee_plan_id' => $this->plan->id]);
    $this->honorary = MembershipType::factory()->create(['code' => 'HONORARY', 'name' => 'Honorary', 'fee_plan_id' => $this->plan->id]);
    FamilyDiscount::factory()->create(['from_position' => 2, 'percentage' => '20.00', 'is_active' => true]);
});

afterEach(fn () => associationsTearDown());

function feeEnrol(MembershipType $type, ?Family $family = null, string $joined = '2020-01-01'): Member
{
    $member = Member::factory()->create(['family_id' => $family?->id, 'joined_on' => $joined]);
    Membership::factory()->create(['member_id' => $member->id, 'membership_type_id' => $type->id]);

    return $member;
}

function campaignPayload(array $overrides = []): array
{
    return ['fiscal_year' => 2026, 'campaign_name' => 'Fees 2026', 'billing_date' => '2026-03-01', 'due_date' => '2026-03-31', ...$overrides];
}

function makeSwiss(object $test): void
{
    $test->tenant->update([
        'country' => 'CH',
        'default_currency' => 'CHF',
        'iban' => 'CH9300762011623852957',
        'qr_iban' => 'CH4431999123000889012',
        'settings' => ['preferences' => ['company' => ['street' => 'Bahnhofstrasse', 'house_number' => '1', 'postal_code' => '6900', 'city' => 'Lugano', 'country' => 'CH']]],
    ]);
}

test('the preview applies the household discount from the second member and waives honorary members', function (): void {
    $family = Family::factory()->create();
    feeEnrol($this->active, $family, '2019-01-01');
    feeEnrol($this->active, $family, '2021-01-01');
    feeEnrol($this->honorary);

    $response = $this->postJson('/api/v1/associations/nonprofit/fee-campaigns/preview', ['fiscal_year' => 2026, 'due_date' => '2026-03-31'])->assertOk();
    $rows = collect($response->json('data'));

    expect($rows)->toHaveCount(3)
        ->and($rows->where('status', 'waived')->first()['waive_reason'])->toBe('honorary')
        ->and($rows->where('position', 1)->first()['final_amount'])->toBe('100.00')
        ->and($rows->where('position', 2)->first()['discount_amount'])->toBe('20.00')
        ->and($rows->where('position', 2)->first()['final_amount'])->toBe('80.00')
        ->and($response->json('meta.total'))->toBe('180.00');
});

test('running a small campaign charges every member once and tracks the totals', function (): void {
    $family = Family::factory()->create();
    feeEnrol($this->active, $family, '2019-01-01');
    feeEnrol($this->active, $family, '2021-01-01');
    feeEnrol($this->honorary);

    $campaign = $this->postJson('/api/v1/associations/nonprofit/fee-campaigns', campaignPayload(['payment_channel' => 'manual']))->assertCreated()->json('data');
    $this->postJson("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/start")->assertOk()->assertJsonPath('data.status', 'completed');
    $this->postJson("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/start")->assertConflict();

    $summary = $this->getJson("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}")->assertOk()->json('data');

    expect($summary['campaign']['members_count'])->toBe(3)
        ->and($summary['campaign']['generated_invoices_count'])->toBe(2)
        ->and($summary['campaign']['total_billed_amount'])->toBe('180.00')
        ->and($summary['campaign']['total_collected_amount'])->toBe('0.00')
        ->and($summary['items_by_status'])->toBe(['invoiced' => 2, 'waived' => 1])
        ->and($summary['progress_percent'])->toBe(100)
        ->and(FeeCampaignItem::query()->where('campaign_id', $campaign['id'])->whereNotNull('fee_assignment_id')->count())->toBe(2);
});

test('a large register is charged on the queue and the campaign stays in processing', function (): void {
    Queue::fake();
    AssociationSetting::current()->update(['fee_campaign_queue_threshold' => 1]);
    feeEnrol($this->active);
    feeEnrol($this->active);

    $campaign = $this->postJson('/api/v1/associations/nonprofit/fee-campaigns', campaignPayload(['payment_channel' => 'manual']))->json('data');
    $this->postJson("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/start")->assertAccepted()->assertJsonPath('data.status', 'processing');

    Queue::assertPushed(RunFeeCampaignJob::class, fn (RunFeeCampaignJob $job): bool => $job->campaignId === $campaign['id'] && $job->tenantId === $this->tenant->id);

    app()->call([new RunFeeCampaignJob($this->tenant->id, $campaign['id']), 'handle']);

    expect(FeeCampaign::query()->findOrFail($campaign['id'])->status->value)->toBe('completed');
});

test('a campaign without members is refused and a channel of another country too', function (): void {
    $campaign = $this->postJson('/api/v1/associations/nonprofit/fee-campaigns', campaignPayload(['payment_channel' => 'manual']))->assertCreated()->json('data');
    $this->postJson("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/start")->assertUnprocessable();

    $this->postJson('/api/v1/associations/nonprofit/fee-campaigns', campaignPayload(['payment_channel' => 'swiss_qr_bill']))->assertUnprocessable();
    $this->postJson('/api/v1/associations/nonprofit/fee-campaigns', campaignPayload(['include_open_amount_donation_slip' => true]))->assertUnprocessable();
    $this->postJson('/api/v1/associations/nonprofit/fee-campaigns', campaignPayload(['due_date' => '2026-02-01']))->assertUnprocessable();
});

test('the Italian notices are letters with the instructions of the channel', function (): void {
    feeEnrol($this->active);
    $this->app->instance(PdfGenerator::class, new class implements PdfGenerator
    {
        public function render(string $view, array $data = []): string
        {
            return '%PDF-letters '.$view.' '.count($data['notices'] ?? []);
        }
    });

    $campaign = $this->postJson('/api/v1/associations/nonprofit/fee-campaigns', campaignPayload(['payment_channel' => 'sepa_sdd']))->json('data');
    $this->postJson("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/start")->assertOk();

    $response = $this->get("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/notices")->assertOk();

    expect($response->headers->get('Content-Type'))->toBe('application/pdf')
        ->and($response->getContent())->toContain('associations::pdf.fee-notice 1');
});

test('the Swiss notices are QR-bills, with a second slip without amount when the campaign asks for it', function (): void {
    makeSwiss($this);
    feeEnrol($this->active);
    feeEnrol($this->active);

    $campaign = $this->postJson('/api/v1/associations/nonprofit/fee-campaigns', campaignPayload(['include_open_amount_donation_slip' => true]))->assertCreated()->json('data');

    expect($campaign['payment_channel'])->toBe('swiss_qr_bill')->and($campaign['jurisdiction'])->toBe('CH');

    $this->postJson("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/start")->assertOk();
    $items = collect($this->getJson("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/items")->json('data.items'));

    expect($items)->toHaveCount(2)->and(FeeCampaignItem::query()->whereNotNull('payment_reference')->count())->toBe(2);

    $all = $this->get("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/notices")->assertOk();
    $one = $this->get("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}/items/{$items->first()['id']}/notice")->assertOk();

    expect($all->headers->get('Content-Type'))->toBe('application/pdf')
        ->and($all->getContent())->toStartWith('%PDF')
        ->and(strlen((string) $all->getContent()))->toBeGreaterThan(strlen((string) $one->getContent()));
});

test('the open-amount slip is a valid QR-bill with no amount', function (): void {
    makeSwiss($this);

    $response = $this->get('/api/v1/associations/nonprofit/donation-slip?message=Spende')->assertOk();

    expect($response->headers->get('Content-Type'))->toBe('application/pdf')->and($response->getContent())->toStartWith('%PDF');
});

test('another company never sees the campaigns of this one', function (): void {
    feeEnrol($this->active);
    $campaign = $this->postJson('/api/v1/associations/nonprofit/fee-campaigns', campaignPayload(['payment_channel' => 'manual']))->json('data');

    actAs($this, 'secretary', [], $this->otherTenant);

    $this->getJson("/api/v1/associations/nonprofit/fee-campaigns/{$campaign['id']}")->assertNotFound();
    expect($this->getJson('/api/v1/associations/nonprofit/fee-campaigns')->json('data'))->toBe([]);
});
