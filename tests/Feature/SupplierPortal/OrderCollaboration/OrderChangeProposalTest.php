<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Routing\Middleware\ThrottleRequests;
use Illuminate\Support\Facades\Mail;
use Illuminate\Support\Facades\Notification;
use Illuminate\Support\Facades\Storage;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderConfirmation;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\SupplierPortal\Models\OrderChangeProposal;
use Modules\SupplierPortal\Notifications\OrderChangeDecidedNotification;
use Modules\SupplierPortal\Notifications\OrderChangeProposedNotification;

require_once __DIR__.'/Support.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Mail::fake();
    Storage::fake('local');
    $this->withoutMiddleware(ThrottleRequests::class);
    $this->travelTo('2027-06-10 08:00:00');
    $this->tenant = ocTenant();
    $this->buyer = ocMember($this->tenant, 'purchasing', 'it');
    $this->supplier = ocSupplier($this->tenant);
    $this->token = ocToken($this->tenant, $this->buyer, $this->supplier);
    Notification::fake();
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An order of the supplier: line 1 is 100 x 2.5000 due 2027-07-01, line 2 is 50 x 10.0000 due 2027-07-01 (net 750.00).
 *
 * @param  array<string, mixed>  $attributes
 */
function ocProposalOrder(string $status = 'sent', array $attributes = []): PurchaseOrder
{
    return ocOrder(test()->supplier, [['qty' => '100', 'price' => '2.5000'], ['qty' => '50', 'price' => '10.0000']], $status, ['created_by' => test()->buyer->id, ...$attributes]);
}

/**
 * @return array<string, mixed>
 */
function ocProposalPayload(PurchaseOrder $order): array
{
    [$first, $second] = ocLines($order);

    return [
        'header_note' => 'Raw material price update',
        'lines' => [
            ['purchase_order_line_id' => $first->id, 'quantity' => '120', 'unit_price' => '2.75', 'note' => 'Larger batch, new price'],
            ['purchase_order_line_id' => $second->id, 'delivery_date' => '2027-07-20', 'note' => 'Press maintenance'],
        ],
    ];
}

function ocPropose(PurchaseOrder $order, ?array $payload = null): mixed
{
    return ocPortal(test()->token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order->id}/change-proposals", $payload ?? ocProposalPayload($order));
}

test('the order workspace shows open quantities and what the supplier can do, and never another supplier\'s order', function (): void {
    $order = ocProposalOrder();
    $other = ocOrder(ocSupplier($this->tenant), [['qty' => '5', 'price' => '1']]);
    $draft = ocProposalOrder('draft');

    $workspace = ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$order->id}/workspace")->assertOk()->json('data');

    expect($workspace['order_number'])->toBe($order->order_number)
        ->and($workspace['lines'])->toHaveCount(2)
        ->and($workspace['lines'][0]['quantity_ordered'])->toBe('100.0000')
        ->and($workspace['lines'][0]['open_quantity'])->toBe('100.0000')
        ->and($workspace['lines'][0]['shippable_quantity'])->toBe('100.0000')
        ->and($workspace['collaboration']['confirmation_state'])->toBe('not_confirmed')
        ->and($workspace['collaboration']['can_confirm'])->toBeTrue()
        ->and($workspace['collaboration']['can_propose_change'])->toBeTrue()
        ->and($workspace['collaboration']['can_create_asn'])->toBeTrue();

    ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$other->id}/workspace")->assertNotFound();
    ocPortal($this->token)->getJson("/api/v1/supplier-self-service/purchase-orders/{$draft->id}/workspace")->assertNotFound();
});

test('confirming as it is writes the procurement confirmation and refuses a second confirmation', function (): void {
    $order = ocProposalOrder();

    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order->id}/confirm", ['confirmation_number' => 'OC-77'])
        ->assertOk()
        ->assertJsonPath('data.status', 'confirmed')
        ->assertJsonPath('data.collaboration.confirmation_state', 'confirmed')
        ->assertJsonPath('data.confirmation.confirmation_number', 'OC-77');

    $fresh = ocFreshOrder($order);
    expect($fresh->supplier_confirmation_number)->toBe('OC-77')
        ->and($fresh->promised_delivery_date?->toDateString())->toBe('2027-07-01');

    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order->id}/confirm")->assertStatus(422)->assertJsonPath('code', 'ORDER_ALREADY_CONFIRMED');
});

test('an order cannot be confirmed as it is while a change proposal is open', function (): void {
    $order = ocProposalOrder();
    ocPropose($order)->assertCreated();

    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order->id}/confirm")->assertStatus(422)->assertJsonPath('code', 'CONFIRM_BLOCKED_BY_PROPOSAL');
});

test('a proposal stores the original and the proposed values with exact variances and tells the buyer', function (): void {
    $order = ocProposalOrder();

    $data = ocPropose($order)->assertCreated()->json('data');

    expect($data['status'])->toBe('PENDING')
        ->and($data['original_total_net'])->toBe('750.00')
        ->and($data['proposed_total_net'])->toBe('830.00')
        ->and($data['lines'])->toHaveCount(2)
        ->and($data['lines'][0]['original'])->toBe(['quantity' => '100.0000', 'unit_price' => '2.5000', 'delivery_date' => '2027-07-01'])
        ->and($data['lines'][0]['proposed'])->toBe(['quantity' => '120.0000', 'unit_price' => '2.7500', 'delivery_date' => null])
        ->and($data['lines'][0]['variance'])->toBe(['quantity_percent' => '20.0000', 'price_percent' => '10.0000', 'delivery_days' => null])
        ->and($data['lines'][1]['proposed'])->toBe(['quantity' => null, 'unit_price' => null, 'delivery_date' => '2027-07-20'])
        ->and($data['lines'][1]['variance']['delivery_days'])->toBe(19);

    Notification::assertSentTo($this->buyer, OrderChangeProposedNotification::class, static fn (OrderChangeProposedNotification $notification): bool => $notification->orderNumber === $order->order_number && $notification->locale === 'it');

    // The order itself does not change until the buyer decides.
    expect((string) ocFreshLine(ocLines($order)[0]->id)->quantity_ordered)->toBe('100.0000');
});

test('a proposal is refused when it breaks the rules: no change, bad numbers, past dates, foreign or repeated lines, received quantity', function (): void {
    $order = ocProposalOrder();
    [$first, $second] = ocLines($order);
    $line = static fn (array $extra): array => ['lines' => [['purchase_order_line_id' => $first->id, ...$extra]]];

    ocPropose($order, $line(['quantity' => '100']))->assertStatus(422)->assertJsonPath('code', 'PROPOSAL_NO_CHANGES');
    ocPropose($order, $line(['quantity' => '0']))->assertStatus(422)->assertJsonValidationErrors('lines.0.quantity');
    ocPropose($order, $line(['quantity' => '-3']))->assertStatus(422)->assertJsonValidationErrors('lines.0.quantity');
    ocPropose($order, $line(['unit_price' => '-1']))->assertStatus(422)->assertJsonValidationErrors('lines.0.unit_price');
    ocPropose($order, $line(['unit_price' => '2.12345']))->assertStatus(422)->assertJsonValidationErrors('lines.0.unit_price');
    ocPropose($order, $line(['delivery_date' => '2027-06-09']))->assertStatus(422)->assertJsonValidationErrors('lines.0.delivery_date');
    ocPropose($order, ['lines' => []])->assertStatus(422)->assertJsonValidationErrors('lines');
    ocPropose($order, ['lines' => [['purchase_order_line_id' => (string) \Illuminate\Support\Str::uuid(), 'quantity' => '5']]])->assertStatus(422)->assertJsonPath('code', 'PROPOSAL_LINE_NOT_IN_ORDER');
    ocPropose($order, ['lines' => [['purchase_order_line_id' => $first->id, 'quantity' => '5'], ['purchase_order_line_id' => $first->id, 'quantity' => '6']]])->assertStatus(422)->assertJsonValidationErrors('lines.1.purchase_order_line_id');

    expect(OrderChangeProposal::query()->withoutGlobalScopes()->count())->toBe(0);
    expect($second->id)->not->toBe($first->id);
});

test('a quantity below what was already received is refused', function (): void {
    $order = ocOrder($this->supplier, [['qty' => '100', 'price' => '2.5000', 'received' => '40']], 'partially_received', ['created_by' => $this->buyer->id]);
    [$line] = ocLines($order);

    ocPropose($order, ['lines' => [['purchase_order_line_id' => $line->id, 'quantity' => '30']]])->assertStatus(422)->assertJsonPath('code', 'PROPOSAL_QUANTITY_BELOW_RECEIVED');
    ocPropose($order, ['lines' => [['purchase_order_line_id' => $line->id, 'quantity' => '40']]])->assertCreated();
});

test('proposals are only possible on orders that are open to collaboration, and one at a time', function (): void {
    $closed = ocProposalOrder('closed');
    ocPropose($closed)->assertStatus(422)->assertJsonPath('code', 'ORDER_STATUS_NOT_ALLOWED');

    $order = ocProposalOrder();
    ocPropose($order)->assertCreated();
    ocPropose($order)->assertStatus(422)->assertJsonPath('code', 'PROPOSAL_ALREADY_OPEN');
});

test('the supplier lists, shows and withdraws its own proposals and can propose again afterwards', function (): void {
    $order = ocProposalOrder();
    $id = ocPropose($order)->assertCreated()->json('data.id');

    ocPortal($this->token)->getJson('/api/v1/supplier-self-service/change-proposals')->assertOk()->assertJsonCount(1, 'data');
    ocPortal($this->token)->getJson('/api/v1/supplier-self-service/change-proposals?status=APPROVED')->assertOk()->assertJsonCount(0, 'data');
    ocPortal($this->token)->getJson('/api/v1/supplier-self-service/change-proposals?status=NONSENSE')->assertStatus(422);
    ocPortal($this->token)->getJson("/api/v1/supplier-self-service/change-proposals/{$id}")->assertOk()->assertJsonPath('data.can_withdraw', true);

    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/change-proposals/{$id}/withdraw")->assertOk()->assertJsonPath('data.status', 'WITHDRAWN');
    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/change-proposals/{$id}/withdraw")->assertStatus(422)->assertJsonPath('code', 'PROPOSAL_NOT_PENDING');

    ocPropose($order)->assertCreated();
});

test('a supplier never reaches the proposals of another supplier', function (): void {
    $order = ocProposalOrder();
    $id = ocPropose($order)->assertCreated()->json('data.id');

    $otherSupplier = ocSupplier($this->tenant);
    $otherToken = ocToken($this->tenant, $this->buyer, $otherSupplier);

    ocPortal($otherToken)->getJson('/api/v1/supplier-self-service/change-proposals')->assertOk()->assertJsonCount(0, 'data');
    ocPortal($otherToken)->getJson("/api/v1/supplier-self-service/change-proposals/{$id}")->assertNotFound();
    ocPortal($otherToken)->postJson("/api/v1/supplier-self-service/change-proposals/{$id}/withdraw")->assertNotFound();
    ocPortal($otherToken)->postJson("/api/v1/supplier-self-service/purchase-orders/{$order->id}/change-proposals", ocProposalPayload($order))->assertNotFound();
});

test('the buyer queue filters by status, supplier and order and shows the proposal side by side', function (): void {
    $order = ocProposalOrder();
    $id = ocPropose($order)->assertCreated()->json('data.id');

    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/change-proposals')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.supplier_name', $this->supplier->company_name);
    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/change-proposals?status=PENDING&supplier_id='.$this->supplier->id.'&purchase_order_id='.$order->id)->assertOk()->assertJsonCount(1, 'data');
    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/change-proposals?status=REJECTED')->assertOk()->assertJsonCount(0, 'data');
    ocActAs($this->buyer, $this->tenant)->getJson('/api/v1/supplier-portal/change-proposals?supplier_id='.(string) \Illuminate\Support\Str::uuid())->assertOk()->assertJsonCount(0, 'data');

    $shown = ocActAs($this->buyer, $this->tenant)->getJson("/api/v1/supplier-portal/change-proposals/{$id}")->assertOk()->json('data');
    expect($shown['lines'][0]['original']['quantity'])->toBe('100.0000')->and($shown['lines'][0]['proposed']['quantity'])->toBe('120.0000')->and($shown['purchase_order']['order_number'])->toBe($order->order_number);
});

test('another company never sees or decides the proposal', function (): void {
    $order = ocProposalOrder();
    $id = ocPropose($order)->assertCreated()->json('data.id');

    $otherTenant = ocTenant('Altra Azienda');
    $stranger = ocMember($otherTenant, 'admin');

    ocActAs($stranger, $otherTenant)->getJson('/api/v1/supplier-portal/change-proposals')->assertOk()->assertJsonCount(0, 'data');
    ocActAs($stranger, $otherTenant)->getJson("/api/v1/supplier-portal/change-proposals/{$id}")->assertNotFound();
    ocActAs($stranger, $otherTenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/approve")->assertNotFound();
    ocActAs($stranger, $otherTenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/reject", ['reason' => 'No'])->assertNotFound();
});

test('approving applies quantity, price and dates to the order, writes the confirmation and tells the supplier', function (): void {
    $order = ocProposalOrder();
    [$first, $second] = ocLines($order);
    $id = ocPropose($order)->assertCreated()->json('data.id');

    $approved = ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/approve")->assertOk()->json('data');

    expect($approved['status'])->toBe('APPROVED')->and($approved['confirmation_id'])->not->toBeNull()->and($approved['decided_by'])->toBe($this->buyer->id);

    $line1 = ocFreshLine($first->id);
    $line2 = ocFreshLine($second->id);
    expect((string) $line1->quantity_ordered)->toBe('120.0000')
        ->and((string) $line1->unit_price)->toBe('2.7500')
        ->and((string) $line1->line_net_amount)->toBe('330.00')
        ->and((string) $line1->line_tax_amount)->toBe('72.60')
        ->and((string) $line1->line_total_amount)->toBe('402.60')
        ->and((string) $line1->quantity_base_ordered)->toBe('120.0000')
        ->and((string) $line2->quantity_ordered)->toBe('50.0000')
        ->and($line2->expected_delivery_date?->toDateString())->toBe('2027-07-20');

    $fresh = ocFreshOrder($order);
    expect($fresh->status)->toBe('confirmed')
        ->and((string) $fresh->total_net)->toBe('830.00')
        ->and((string) $fresh->total_tax)->toBe('182.60')
        ->and((string) $fresh->total_gross)->toBe('1012.60')
        ->and((string) $fresh->total_amount)->toBe('1012.60')
        ->and($fresh->promised_delivery_date?->toDateString())->toBe('2027-07-20')
        ->and($fresh->delivery_due_date?->toDateString())->toBe('2027-07-20');

    $confirmation = app(TenantContext::class)->runWithTenant($this->tenant, static fn (): PurchaseOrderConfirmation => PurchaseOrderConfirmation::query()->where('purchase_order_id', $order->id)->with('lines')->firstOrFail());
    expect($confirmation->has_variance)->toBeTrue()->and($confirmation->lines)->toHaveCount(2)->and($confirmation->id)->toBe($approved['confirmation_id']);

    Notification::assertSentOnDemand(OrderChangeDecidedNotification::class, static fn (OrderChangeDecidedNotification $notification): bool => $notification->approved && $notification->locale === 'de');
});

test('approving is reserved to the people who may decide on orders', function (): void {
    $order = ocProposalOrder();
    $id = ocPropose($order)->assertCreated()->json('data.id');
    $accountant = ocMember($this->tenant, 'accountant');
    $member = ocMember($this->tenant, 'member');

    ocActAs($accountant, $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/approve")->assertForbidden();
    ocActAs($member, $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/approve")->assertForbidden();
    ocActAs($accountant, $this->tenant)->getJson('/api/v1/supplier-portal/change-proposals')->assertOk();
    ocActAs(ocMember($this->tenant, 'admin'), $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/approve")->assertOk();
});

test('a proposal is stale, and cannot be approved, once the order lines changed after it was sent', function (): void {
    $order = ocProposalOrder();
    [$first] = ocLines($order);
    $id = ocPropose($order)->assertCreated()->json('data.id');

    app(TenantContext::class)->runWithTenant($this->tenant, static fn () => PurchaseOrderLine::query()->whereKey($first->id)->update(['unit_price' => '3.0000']));

    ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/approve")->assertStatus(422)->assertJsonPath('code', 'PROPOSAL_STALE');
    expect((string) ocFreshLine($first->id)->quantity_ordered)->toBe('100.0000');
});

test('rejecting needs a reason, leaves the order untouched and frees the supplier to propose again', function (): void {
    $order = ocProposalOrder();
    [$first] = ocLines($order);
    $id = ocPropose($order)->assertCreated()->json('data.id');

    ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/reject")->assertStatus(422)->assertJsonValidationErrors('reason');
    $rejected = ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/reject", ['reason' => 'Price not acceptable'])->assertOk()->json('data');

    expect($rejected['status'])->toBe('REJECTED')->and($rejected['decision_reason'])->toBe('Price not acceptable');
    expect((string) ocFreshLine($first->id)->unit_price)->toBe('2.5000')->and(ocFreshOrder($order)->status)->toBe('sent');
    Notification::assertSentOnDemand(OrderChangeDecidedNotification::class, static fn (OrderChangeDecidedNotification $notification): bool => ! $notification->approved && $notification->reason === 'Price not acceptable');

    ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/approve")->assertStatus(422)->assertJsonPath('code', 'PROPOSAL_NOT_PENDING');
    ocPropose($order)->assertCreated();
});

test('a withdrawn proposal cannot be decided', function (): void {
    $order = ocProposalOrder();
    $id = ocPropose($order)->assertCreated()->json('data.id');
    ocPortal($this->token)->postJson("/api/v1/supplier-self-service/change-proposals/{$id}/withdraw")->assertOk();

    ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/approve")->assertStatus(422)->assertJsonPath('code', 'PROPOSAL_NOT_PENDING');
});

test('approving on an order that is already partially received amends the lines without a new confirmation', function (): void {
    $order = ocOrder($this->supplier, [['qty' => '100', 'price' => '2.5000', 'received' => '40']], 'partially_received', ['created_by' => $this->buyer->id]);
    [$line] = ocLines($order);
    $id = ocPropose($order, ['lines' => [['purchase_order_line_id' => $line->id, 'quantity' => '40', 'delivery_date' => '2027-08-01']]])->assertCreated()->json('data.id');

    $approved = ocActAs($this->buyer, $this->tenant)->postJson("/api/v1/supplier-portal/change-proposals/{$id}/approve")->assertOk()->json('data');

    expect($approved['confirmation_id'])->toBeNull();
    $fresh = ocFreshLine($line->id);
    expect((string) $fresh->quantity_ordered)->toBe('40.0000')->and($fresh->is_closed)->toBeTrue()->and($fresh->expected_delivery_date?->toDateString())->toBe('2027-08-01');
    expect(ocFreshOrder($order)->status)->toBe('received');
});

test('the error response carries a stable code and the parameters, in the language of the request', function (): void {
    $order = ocProposalOrder('closed');

    $response = ocPropose($order)->assertStatus(422);

    expect($response->json('code'))->toBe('ORDER_STATUS_NOT_ALLOWED')->and($response->json('params.status'))->toBe('closed')->and($response->json('detail'))->toContain('closed');
});

test('the buyer notification is stored with translation keys so that every reader sees it in their language', function (): void {
    $order = ocProposalOrder();
    ocPropose($order)->assertCreated();

    Notification::assertSentTo($this->buyer, OrderChangeProposedNotification::class, function (OrderChangeProposedNotification $notification) use ($order): bool {
        $payload = $notification->toArray($this->buyer);

        return $payload['message_key'] === 'SUPPLIER_ORDERS.NOTIFICATION.PROPOSAL_SUBMITTED_BODY'
            && $payload['params']['order'] === $order->order_number
            && $payload['params']['lines'] === 2
            && in_array('mail', $notification->via($this->buyer), true);
    });
});

test('without a creator the purchasing staff of the company is notified', function (): void {
    $manager = ocMember($this->tenant, 'procurement_manager', 'de');
    $order = ocOrder($this->supplier, [['qty' => '10', 'price' => '1.0000']], 'sent', ['created_by' => null]);
    [$line] = ocLines($order);

    ocPropose($order, ['lines' => [['purchase_order_line_id' => $line->id, 'quantity' => '12']]])->assertCreated();

    Notification::assertSentTo($manager, OrderChangeProposedNotification::class, static fn (OrderChangeProposedNotification $notification): bool => $notification->locale === 'de');
    Notification::assertSentTo($this->buyer, OrderChangeProposedNotification::class);
});
