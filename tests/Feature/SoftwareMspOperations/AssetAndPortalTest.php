<?php

declare(strict_types=1);

use App\Models\Contact;
use App\Services\Portal\PortalTokenService;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Str;
use Modules\SoftwareMspOperations\Application\Services\AssetService;
use Modules\SoftwareMspOperations\Application\Services\CloudSubscriptionService;
use Modules\SoftwareMspOperations\Models\CustomerItAsset;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;
use Modules\SoftwareMspOperations\Notifications\MspAlertNotification;

require_once __DIR__.'/MspSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => mspSetUp($this));

/**
 * @param  array<string, mixed>  $overrides
 */
function mspAsset(object $test, Contact $customer, array $overrides = []): string
{
    return (string) $test->postJson(MSP_API.'/assets', array_merge([
        'customer_id' => (string) $customer->id, 'name' => 'Firewall sede', 'asset_type' => 'firewall', 'criticality' => 'high', 'manufacturer' => 'Fortinet', 'model' => 'FG-60F',
        'serial_number' => 'FGT60F'.Str::upper(Str::random(8)), 'hostname' => 'fw-sede', 'ip_address' => '10.0.0.1', 'warranty_expires_on' => '2027-12-31',
        'custom_attributes' => ['firmware' => '7.4.3'],
    ], $overrides))->assertCreated()->json('data.id');
}

function mspPortalToken(Contact $contact): string
{
    return app(PortalTokenService::class)->createToken($contact, PortalTokenService::SESSION_TOKEN_TYPE, expiresAt: now()->addHours(8))['token'];
}

test('an asset gets a tag, keeps its custom attributes and shows its warranty badge', function (): void {
    $customer = mspCustomer($this);
    $id = mspAsset($this, $customer);

    $this->getJson(MSP_API.'/assets/'.$id)->assertOk()->assertJsonPath('data.status', 'active')->assertJsonPath('data.warranty_state', 'valid')->assertJsonPath('data.coverage_state', 'valid')
        ->assertJsonPath('data.custom_attributes.firmware', '7.4.3')->assertJsonPath('data.tickets', [])->assertJsonPath('data.days_to_warranty_expiry', 347);
    expect(CustomerItAsset::query()->findOrFail($id)->asset_tag)->toStartWith('AST-');
    $this->postJson(MSP_API.'/assets', ['customer_id' => (string) $customer->id, 'name' => 'X', 'asset_type' => 'laptop'])->assertUnprocessable()->assertJsonValidationErrors(['asset_type']);
});

test('the inventory filters by customer, type, status and warranty state', function (): void {
    $customer = mspCustomer($this);
    $other = mspCustomer($this);
    mspAsset($this, $customer, ['name' => 'Valid', 'warranty_expires_on' => '2028-06-01']);
    mspAsset($this, $customer, ['name' => 'Expiring', 'asset_type' => 'server', 'warranty_expires_on' => '2027-02-20']);
    mspAsset($this, $customer, ['name' => 'Expired', 'asset_type' => 'server', 'warranty_expires_on' => '2026-12-31']);
    mspAsset($this, $customer, ['name' => 'Software', 'asset_type' => 'software_license', 'warranty_expires_on' => null, 'maintenance_expires_on' => '2027-03-01']);
    mspAsset($this, $other, ['name' => 'Other customer']);

    $names = fn (string $query): array => collect($this->getJson(MSP_API.'/assets?'.$query)->assertOk()->json('data'))->pluck('name')->sort()->values()->all();

    expect($names('customer_id='.$customer->id))->toHaveCount(4)
        ->and($names('asset_type=server&customer_id='.$customer->id))->toBe(['Expired', 'Expiring'])
        ->and($names('warranty_state=expired'))->toBe(['Expired'])
        ->and($names('warranty_state=expiring'))->toBe(['Expiring', 'Software'])
        ->and($names('warranty_state=valid'))->toBe(['Other customer', 'Valid'])
        ->and($names('search=expir&customer_id='.$customer->id))->toBe(['Expired', 'Expiring']);
    $this->getJson(MSP_API.'/assets/expiring?days=60')->assertOk()->assertJsonCount(3, 'data');
});

test('the life cycle refuses impossible moves and a retired asset stays retired', function (): void {
    $id = mspAsset($this, mspCustomer($this));

    $this->postJson(MSP_API.'/assets/'.$id.'/transition', ['status' => 'in_repair'])->assertOk()->assertJsonPath('data.status', 'in_repair');
    $this->postJson(MSP_API.'/assets/'.$id.'/transition', ['status' => 'retired'])->assertOk();
    $this->postJson(MSP_API.'/assets/'.$id.'/transition', ['status' => 'active'])->assertStatus(422)->assertJsonPath('code', 'asset_transition_invalid');
});

test('assets link to the tickets and contracts of their own customer only', function (): void {
    $customer = mspCustomer($this);
    $stranger = mspCustomer($this);
    $id = mspAsset($this, $customer);
    $ticket = mspTicket($customer);
    $contract = mspContract($this, $customer);

    $this->postJson(MSP_API.'/assets/'.$id.'/links', ['type' => 'ticket', 'id' => (string) $ticket->id])->assertOk()->assertJsonPath('data.tickets.0.id', (string) $ticket->id)->assertJsonPath('data.tickets_count', 1);
    $this->postJson(MSP_API.'/assets/'.$id.'/links', ['type' => 'contract', 'id' => (string) $contract->id])->assertOk()->assertJsonPath('data.contracts.0.contract_number', $contract->contract_number);
    $this->postJson(MSP_API.'/assets/'.$id.'/links', ['type' => 'ticket', 'id' => (string) mspTicket($stranger)->id])->assertStatus(422)->assertJsonPath('code', 'asset_link_invalid');
    $this->deleteJson(MSP_API.'/assets/'.$id.'/links/ticket/'.$ticket->id)->assertOk()->assertJsonPath('data.tickets', []);
});

test('the assets of a ticket are replaced as a set and shown with the ticket', function (): void {
    $customer = mspCustomer($this);
    $first = mspAsset($this, $customer, ['name' => 'NAS']);
    $second = mspAsset($this, $customer, ['name' => 'Switch']);
    $ticket = mspTicket($customer);

    $this->putJson(MSP_API.'/tickets/'.$ticket->id.'/assets', ['asset_ids' => [$first, $second]])->assertOk()->assertJsonCount(2, 'data');
    $this->putJson(MSP_API.'/tickets/'.$ticket->id.'/assets', ['asset_ids' => [$second]])->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.name', 'Switch');
    $this->getJson(MSP_API.'/tickets/'.$ticket->id)->assertOk()->assertJsonPath('data.contract', null)->assertJsonPath('data.sla', null)->assertJsonCount(1, 'data.assets');
    $this->putJson(MSP_API.'/tickets/'.$ticket->id.'/assets', ['asset_ids' => [mspAsset($this, mspCustomer($this))]])->assertStatus(422)->assertJsonPath('code', 'asset_link_invalid');
});

test('an expiring warranty alerts the responsible roles once per expiry date', function (): void {
    Notification::fake();
    $id = mspAsset($this, mspCustomer($this), ['warranty_expires_on' => '2027-02-10']);

    expect(app(AssetService::class)->scanExpiries())->toBe(1)->and(app(AssetService::class)->scanExpiries())->toBe(0);
    Notification::assertSentTo($this->actor, MspAlertNotification::class, static fn (MspAlertNotification $notice): bool => $notice->type === MspAlertNotification::AssetExpiring);

    $this->putJson(MSP_API.'/assets/'.$id, ['warranty_expires_on' => '2027-02-12'])->assertOk();
    expect(app(AssetService::class)->scanExpiries())->toBe(1);
});

test('a company never sees the assets of another company', function (): void {
    mspAsset($this, mspCustomer($this));
    $foreign = mspAsTenant($this, $this->otherTenant, fn (): CustomerItAsset => CustomerItAsset::query()->create([
        'customer_id' => mspCustomer($this, tenant: $this->otherTenant)->id, 'asset_tag' => 'AST-X', 'name' => 'Foreign', 'asset_type' => 'server', 'status' => 'active', 'criticality' => 'low',
    ]));

    $this->getJson(MSP_API.'/assets')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(MSP_API.'/assets/'.$foreign->id)->assertNotFound();
});

test('release notes are drafted, published and shown to the customers they target', function (): void {
    $customer = mspCustomer($this);
    $other = mspCustomer($this);
    $all = (string) $this->postJson(MSP_API.'/release-notes', ['product_name' => 'ERP Plus', 'version' => '2.4.0', 'title' => 'Faster ledger', 'body' => "## New\n- Faster ledger"])->assertCreated()->assertJsonPath('data.status', 'draft')->json('data.id');
    $targeted = (string) $this->postJson(MSP_API.'/release-notes', ['product_name' => 'ERP Plus', 'version' => '2.4.1', 'title' => 'Hotfix', 'body' => 'Fix', 'customer_ids' => [(string) $customer->id]])->assertCreated()->json('data.id');

    $this->postJson(MSP_API.'/release-notes/'.$all.'/publish')->assertOk()->assertJsonPath('data.status', 'published');
    $this->postJson(MSP_API.'/release-notes/'.$all.'/publish')->assertStatus(422)->assertJsonPath('code', 'release_note_not_draft');
    $this->postJson(MSP_API.'/release-notes/'.$targeted.'/publish')->assertOk();

    $versions = fn (Contact $contact): array => collect($this->withToken(mspPortalToken($contact))->getJson('/api/v1/portal/msp/release-notes')->assertOk()->json('data'))->pluck('version')->sort()->values()->all();
    expect($versions($customer))->toBe(['2.4.0', '2.4.1'])->and($versions($other))->toBe(['2.4.0']);

    $this->withToken(mspPortalToken($customer))->get('/api/v1/portal/msp/release-notes/'.$all.'/download')->assertOk()->assertHeader('Content-Disposition', 'attachment; filename="ERP-Plus-2.4.0.md"')->assertSee('# Faster ledger', false);
    $this->withToken(mspPortalToken($other))->get('/api/v1/portal/msp/release-notes/'.$targeted.'/download')->assertNotFound();
});

test('the portal shows the own hours and the ledger, never those of another customer', function (): void {
    $customer = mspCustomer($this);
    $stranger = mspCustomer($this);
    $mine = mspContract($this, $customer);
    $theirs = mspContract($this, $stranger);
    $token = mspPortalToken($customer);

    $this->withToken($token)->getJson('/api/v1/portal/msp/overview')->assertOk()->assertJsonCount(1, 'data.contracts')->assertJsonPath('data.contracts.0.id', (string) $mine->id)->assertJsonPath('data.contracts.0.balance_hours', 20);
    $this->withToken($token)->getJson('/api/v1/portal/msp/contracts/'.$mine->id.'/ledger')->assertOk()->assertJsonPath('data.0.kind', 'top_up');
    $this->withToken($token)->getJson('/api/v1/portal/msp/contracts/'.$theirs->id.'/ledger')->assertForbidden();
    $this->flushHeaders()->getJson('/api/v1/portal/msp/overview')->assertUnauthorized();
});

test('the portal customer previews and requests a seat change and answers a proposal of the staff', function (): void {
    $customer = mspCustomer($this);
    $subscription = mspSubscription($this, $customer);
    $token = mspPortalToken($customer);
    $base = '/api/v1/portal/msp/cloud-subscriptions/'.$subscription->id;

    $this->withToken($token)->getJson($base.'/seat-preview?new_quantity=15&effective_date=2027-01-16')->assertOk()->assertJsonPath('data.amount', 25.81);
    $this->withToken($token)->postJson($base.'/seat-requests', ['new_quantity' => 15, 'effective_date' => '2027-01-16', 'reason' => 'Hiring'])->assertCreated()->assertJsonPath('data.status', 'pending_approval')->assertJsonPath('data.source', 'portal');
    expect((float) $subscription->refresh()->getRawOriginal('quantity'))->toBe(10.0);

    $proposal = app(CloudSubscriptionService::class)->changeSeats((string) $subscription->id, '12', now(), 'Licence true-up', 'staff', true, null);
    $this->withToken($token)->getJson('/api/v1/portal/msp/seat-requests')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.id', (string) $proposal->id);
    $this->withToken($token)->postJson('/api/v1/portal/msp/seat-requests/'.$proposal->id.'/approve')->assertOk()->assertJsonPath('data.status', 'applied');
    expect((float) $subscription->refresh()->getRawOriginal('quantity'))->toBe(12.0);

    $stranger = mspCustomer($this);
    $this->withToken(mspPortalToken($stranger))->getJson($base.'/seat-preview?new_quantity=15&effective_date=2027-01-16')->assertForbidden();
    $this->withToken(mspPortalToken($stranger))->postJson($base.'/seat-requests', ['new_quantity' => 15, 'effective_date' => '2027-01-16'])->assertForbidden();
});

test('a support request of the portal is linked to the own assets', function (): void {
    $customer = mspCustomer($this);
    $assetId = mspAsset($this, $customer);
    $foreignAsset = mspAsset($this, mspCustomer($this));
    $token = mspPortalToken($customer);

    $response = $this->withToken($token)->postJson('/api/v1/portal/msp/tickets', ['subject' => 'Firewall does not route', 'description' => 'No traffic since this morning.', 'priority' => 'high', 'asset_ids' => [$assetId]])
        ->assertCreated();

    $this->getJson(MSP_API.'/tickets/'.$response->json('data.id'))->assertOk()->assertJsonCount(1, 'data.assets')->assertJsonPath('data.assets.0.id', $assetId);
    $this->withToken($token)->postJson('/api/v1/portal/msp/tickets', ['subject' => 'Bad', 'description' => 'Not mine', 'asset_ids' => [$foreignAsset]])->assertStatus(422)->assertJsonPath('code', 'asset_link_invalid');
});

test('the executive dashboard reports MRR, ARR, hours, SLA compliance and the expiring assets', function (): void {
    $customer = mspCustomer($this);
    mspSubscription($this, $customer);
    mspSubscription($this, $customer, ['sku' => 'BKP', 'vendor' => 'backup', 'billing_cycle' => 'annual', 'quantity' => 10, 'unit_price' => 120, 'unit_cost' => 80, 'distributor_ref' => 'bkp']);
    mspContract($this, $customer, ['monthly_fee' => 300, 'min_hours_threshold' => 25]);
    mspAsset($this, $customer, ['warranty_expires_on' => '2027-02-01']);

    // 10 seats x 10 per month + 10 x 120 per year (100 a month) + the 300 monthly fee.
    $this->getJson(MSP_API.'/dashboard')->assertOk()->assertJsonPath('data.currency', 'EUR')->assertJsonPath('data.kpis.mrr', 500)->assertJsonPath('data.kpis.arr', 6000)
        ->assertJsonPath('data.kpis.active_customers', 1)->assertJsonPath('data.kpis.sla_compliance_percent', 100)->assertJsonPath('data.kpis.hours_balance_total', 20)
        ->assertJsonPath('data.kpis.low_balance_contracts', 1)->assertJsonCount(1, 'data.expiring_assets')->assertJsonCount(1, 'data.hours_balances');

    $this->postJson(MSP_API.'/kpis/snapshot')->assertCreated()->assertJsonPath('data.mrr', 500);
    $this->postJson(MSP_API.'/kpis/snapshot')->assertCreated();
    $this->getJson(MSP_API.'/kpis/history')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.arr', 6000);
});

test('the churn indicators count a lost customer and the net movement of the seats', function (): void {
    $lost = mspCustomer($this);
    $kept = mspCustomer($this);
    mspSubscription($this, $lost, ['started_on' => '2026-11-01', 'billing_anchor' => '2026-11-01']);
    $keptSubscription = mspSubscription($this, $kept, ['started_on' => '2026-11-01', 'billing_anchor' => '2026-11-01']);
    $this->postJson(MSP_API.'/cloud-subscriptions/'.mspSubscriptionIdOf($lost).'/cancel', ['effective_date' => '2027-01-10'])->assertOk();
    $this->postJson(MSP_API.'/cloud-subscriptions/'.$keptSubscription->id.'/seat-changes', ['new_quantity' => 12, 'effective_date' => '2027-01-17'])->assertCreated();

    // Two customers a month ago, one left: 50% logo churn. Revenue: 100 lost, 20 gained on a base of 200 (the seats added are not in the base).
    $this->getJson(MSP_API.'/dashboard')->assertOk()->assertJsonPath('data.kpis.logo_churn_percent', 50)->assertJsonPath('data.kpis.active_customers', 1)->assertJsonPath('data.kpis.mrr', 120)
        ->assertJsonPath('data.kpis.net_revenue_churn_percent', 40);
});

function mspSubscriptionIdOf(Contact $customer): string
{
    return (string) MspCloudSubscription::query()->where('customer_id', $customer->id)->value('id');
}
