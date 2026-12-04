<?php

declare(strict_types=1);

use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Testing\TestResponse;
use Modules\Procurement\Models\PurchaseOrder;
use Modules\Procurement\Models\PurchaseOrderConfirmation;
use Modules\Procurement\Models\PurchaseOrderLine;
use Modules\Procurement\Notifications\ConfirmationRejectedNotification;

require_once __DIR__.'/ProcurementEnterpriseFixtures.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    $this->tenant = procTenant('Revisione Conferme Alfa');
    $this->otherTenant = procTenant('Revisione Conferme Beta');
    $this->buyer = procMember($this->tenant, 'admin');
    procActAs($this->buyer, $this->tenant);
    $this->supplierId = procSupplier();
    $this->stock = procStockedCatalog($this->tenant, $this->supplierId, 'REV-1');
});

afterEach(fn () => app(TenantContext::class)->clear());

/**
 * An approved order of 10 pieces at 100.00 (no discount), the supplier price tolerance set in percent.
 */
function confReviewOrder(string $tolerance = '2'): string
{
    DB::table('suppliers')->where('id', test()->supplierId)->update(['price_tolerance_percent' => $tolerance]);

    $order = procOrder(test()->supplierId, [['quantity_ordered' => '10', 'unit_price' => '100', 'tax_rate' => '22', 'supplier_catalog_id' => test()->stock['catalog_id']]]);
    test()->postJson("/api/v1/procurement/purchase-orders/{$order}/submit-approval")->assertOk()->assertJsonPath('status', 'approved');

    return $order;
}

/**
 * @param  array<string, mixed>  $line
 */
function confReviewConfirm(string $orderId, string $number, array $line = [], ?string $date = null): TestResponse
{
    $orderLine = PurchaseOrderLine::query()->where('purchase_order_id', $orderId)->firstOrFail();

    return test()->postJson("/api/v1/procurement/purchase-orders/{$orderId}/confirmations", [
        'confirmation_number' => $number,
        'lines' => [['purchase_order_line_id' => $orderLine->id, 'confirmed_delivery_date' => $date, ...$line]],
    ])->assertCreated();
}

function confReviewApiBase(string $orderId, string $confirmationId): string
{
    return "/api/v1/procurement/purchase-orders/{$orderId}/confirmations/{$confirmationId}";
}

it('accepts a confirmation within the tolerance automatically and applies its date', function (): void {
    $id = confReviewOrder('2');
    $date = now()->addDays(15)->toDateString();

    $confirmation = confReviewConfirm($id, 'C-OK', ['confirmed_unit_price' => '101'], $date)
        ->assertJsonPath('review_status', 'auto_accepted')
        ->assertJsonPath('requires_review', false);

    test()->getJson("/api/v1/procurement/purchase-orders/{$id}")->assertOk()
        ->assertJsonPath('status', 'confirmed')
        ->assertJsonPath('promised_delivery_date', $date);

    expect(PurchaseOrderConfirmation::query()->findOrFail($confirmation->json('id'))->applied_at)->not->toBeNull();
});

it('keeps the order untouched while a confirmation beyond the price tolerance waits for review', function (): void {
    $id = confReviewOrder('2');
    $before = PurchaseOrder::query()->findOrFail($id);
    $date = now()->addDays(30)->toDateString();

    confReviewConfirm($id, 'C-PRICE', ['confirmed_unit_price' => '110'], $date)
        ->assertJsonPath('review_status', 'pending')
        ->assertJsonPath('requires_review', true)
        ->assertJsonPath('promised_delivery_date', $date);

    $after = PurchaseOrder::query()->findOrFail($id);
    $line = PurchaseOrderLine::query()->where('purchase_order_id', $id)->firstOrFail();

    expect($after->status)->toBe('approved')
        ->and($after->promised_delivery_date)->toBeNull()
        ->and($after->supplier_confirmation_number)->toBeNull()
        ->and($after->getRawOriginal('delivery_due_date'))->toBe($before->getRawOriginal('delivery_due_date'))
        ->and($line->promised_delivery_date)->toBeNull()
        ->and($line->quantity_confirmed)->toBeNull()
        ->and((string) $line->unit_price)->toBe('100.0000');
});

it('keeps the order untouched while a confirmation with a quantity variance waits for review', function (): void {
    $id = confReviewOrder('50');

    confReviewConfirm($id, 'C-QTY', ['confirmed_quantity' => '8'], now()->addDays(12)->toDateString())->assertJsonPath('review_status', 'pending');

    test()->getJson("/api/v1/procurement/purchase-orders/{$id}")->assertOk()->assertJsonPath('status', 'approved')->assertJsonPath('promised_delivery_date', null);
});

it('approves a pending confirmation: quantities and dates reach the order, prices only when asked', function (): void {
    $id = confReviewOrder('2');
    $date = now()->addDays(25)->toDateString();
    $confirmationId = confReviewConfirm($id, 'C-APP', ['confirmed_unit_price' => '110', 'confirmed_quantity' => '9'], $date)->json('id');

    test()->postJson(confReviewApiBase($id, $confirmationId).'/approve', ['apply_price' => false, 'notes' => 'Agreed by phone'])->assertOk()
        ->assertJsonPath('review_status', 'approved')
        ->assertJsonPath('price_applied', false)
        ->assertJsonPath('review_notes', 'Agreed by phone');

    $line = PurchaseOrderLine::query()->where('purchase_order_id', $id)->firstOrFail();
    test()->getJson("/api/v1/procurement/purchase-orders/{$id}")->assertOk()->assertJsonPath('status', 'confirmed')->assertJsonPath('promised_delivery_date', $date);
    expect((string) $line->quantity_confirmed)->toBe('9.0000')
        ->and((string) $line->unit_price)->toBe('100.0000')
        ->and(PurchaseOrderConfirmation::query()->findOrFail($confirmationId)->reviewed_by)->toBe((string) $this->buyer->id);
});

it('applies the confirmed price to the order lines and totals when the approval asks for it', function (): void {
    $id = confReviewOrder('2');
    $confirmationId = confReviewConfirm($id, 'C-PRICE-APP', ['confirmed_unit_price' => '110'], now()->addDays(25)->toDateString())->json('id');

    test()->postJson(confReviewApiBase($id, $confirmationId).'/approve', ['apply_price' => true])->assertOk()->assertJsonPath('price_applied', true);

    $line = PurchaseOrderLine::query()->where('purchase_order_id', $id)->firstOrFail();
    $order = PurchaseOrder::query()->findOrFail($id);

    expect((string) $line->unit_price)->toBe('110.0000')
        ->and((string) $line->line_net_amount)->toBe('1100.00')
        ->and((string) $line->line_tax_amount)->toBe('242.00')
        ->and((string) $line->line_total_amount)->toBe('1342.00')
        ->and((string) $order->total_net)->toBe('1100.00')
        ->and((string) $order->total_tax)->toBe('242.00')
        ->and((string) $order->total_gross)->toBe('1342.00');
});

it('rejects a pending confirmation with a reason, keeps the order untouched and notifies the buyer', function (): void {
    $id = confReviewOrder('2');
    $order = PurchaseOrder::query()->findOrFail($id);
    $confirmationId = confReviewConfirm($id, 'C-REJ', ['confirmed_unit_price' => '120'], now()->addDays(40)->toDateString())->json('id');

    test()->postJson(confReviewApiBase($id, $confirmationId).'/reject', ['reason' => 'Surcharge not agreed'])->assertOk()
        ->assertJsonPath('review_status', 'rejected')
        ->assertJsonPath('rejection_reason', 'Surcharge not agreed');

    expect(PurchaseOrder::query()->findOrFail($id)->status)->toBe('approved')
        ->and(PurchaseOrder::query()->findOrFail($id)->promised_delivery_date)->toBeNull();

    $creator = User::query()->find($order->created_by);
    $notification = $creator?->notifications()->where('type', ConfirmationRejectedNotification::class)->first();

    expect($notification)->not->toBeNull()
        ->and($notification->data['reason'])->toBe('Surcharge not agreed')
        ->and($notification->data['confirmation_number'])->toBe('C-REJ')
        ->and($notification->data['title_key'])->toBe(ConfirmationRejectedNotification::TitleKey);
});

it('requires a reason to reject', function (): void {
    $id = confReviewOrder('2');
    $confirmationId = confReviewConfirm($id, 'C-REJ2', ['confirmed_unit_price' => '120'])->json('id');

    test()->postJson(confReviewApiBase($id, $confirmationId).'/reject', [])->assertUnprocessable()->assertJsonValidationErrors('reason');
    test()->postJson(confReviewApiBase($id, $confirmationId).'/reject', ['reason' => 'x'])->assertUnprocessable()->assertJsonValidationErrors('reason');
    expect(PurchaseOrderConfirmation::query()->findOrFail($confirmationId)->review_status->value)->toBe('pending');
});

it('refuses to review a confirmation twice or one that was auto accepted', function (): void {
    $id = confReviewOrder('2');
    $pending = confReviewConfirm($id, 'C-1', ['confirmed_unit_price' => '120'])->json('id');
    $auto = confReviewConfirm($id, 'C-2')->json('id');

    test()->postJson(confReviewApiBase($id, $pending).'/approve', [])->assertOk();
    test()->postJson(confReviewApiBase($id, $pending).'/approve', [])->assertUnprocessable()->assertJsonValidationErrors('review_status');
    test()->postJson(confReviewApiBase($id, $pending).'/reject', ['reason' => 'too late'])->assertUnprocessable()->assertJsonValidationErrors('review_status');
    test()->postJson(confReviewApiBase($id, $auto).'/reject', ['reason' => 'too late'])->assertUnprocessable()->assertJsonValidationErrors('review_status');
});

it('replaces the confirmations still waiting when the supplier sends a newer one', function (): void {
    $id = confReviewOrder('2');
    $first = confReviewConfirm($id, 'C-OLD', ['confirmed_unit_price' => '120'])->json('id');
    confReviewConfirm($id, 'C-NEW', ['confirmed_unit_price' => '115'])->assertJsonPath('review_status', 'pending');

    $old = PurchaseOrderConfirmation::query()->findOrFail($first);

    expect($old->review_status->value)->toBe('rejected')
        ->and($old->rejection_reason)->toContain('C-NEW');
    test()->getJson("/api/v1/procurement/purchase-orders/{$id}/confirmations")->assertOk()->assertJsonCount(2, 'data');
});

it('does not let a rejected or foreign confirmation reach the order, and isolates the tenants', function (): void {
    $id = confReviewOrder('2');
    $confirmationId = confReviewConfirm($id, 'C-ISO', ['confirmed_unit_price' => '120'])->json('id');

    procActAs(procMember($this->otherTenant, 'admin'), $this->otherTenant);
    test()->postJson(confReviewApiBase($id, $confirmationId).'/approve', [])->assertNotFound();
    test()->postJson(confReviewApiBase($id, $confirmationId).'/reject', ['reason' => 'not mine'])->assertNotFound();

    procActAs($this->buyer, $this->tenant);
    expect(PurchaseOrderConfirmation::query()->findOrFail($confirmationId)->review_status->value)->toBe('pending');
});

it('restricts the review to the buyers in charge', function (): void {
    $id = confReviewOrder('2');
    $confirmationId = confReviewConfirm($id, 'C-ROLE', ['confirmed_unit_price' => '120'])->json('id');

    procActAs(procMember($this->tenant, 'warehouse'), $this->tenant);
    test()->postJson(confReviewApiBase($id, $confirmationId).'/approve', [])->assertForbidden();
    test()->postJson(confReviewApiBase($id, $confirmationId).'/reject', ['reason' => 'no way'])->assertForbidden();

    procActAs(procMember($this->tenant, 'procurement_manager'), $this->tenant);
    test()->postJson(confReviewApiBase($id, $confirmationId).'/approve', [])->assertOk();
});

it('refuses the review of a confirmation whose order was cancelled', function (): void {
    $id = confReviewOrder('2');
    $confirmationId = confReviewConfirm($id, 'C-CAN', ['confirmed_unit_price' => '120'])->json('id');
    DB::table('purchase_orders')->where('id', $id)->update(['status' => 'cancelled']);

    test()->postJson(confReviewApiBase($id, $confirmationId).'/approve', [])->assertForbidden();
});
