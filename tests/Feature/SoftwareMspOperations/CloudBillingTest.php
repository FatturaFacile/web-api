<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\SoftwareMspOperations\Application\Services\CloudSubscriptionService;
use Modules\SoftwareMspOperations\Models\MspBillingLine;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;
use Modules\SoftwareMspOperations\Models\SubscriptionSeatEvent;

require_once __DIR__.'/MspSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => mspSetUp($this));

test('a subscription starts on its anchor and shows the current billing period', function (): void {
    $subscription = mspSubscription($this);

    $this->getJson(MSP_API.'/cloud-subscriptions/'.$subscription->id)->assertOk()->assertJsonPath('data.current_period.start', '2027-01-01')->assertJsonPath('data.current_period.end', '2027-01-31')
        ->assertJsonPath('data.monthly_equivalent', 100)->assertJsonPath('data.margin_percent', 40)->assertJsonPath('data.tax_rate', 22);
    $this->getJson(MSP_API.'/cloud-subscriptions/'.$subscription->id.'/seat-events')->assertOk()->assertJsonPath('data.0.event_type', 'initial');
});

test('the live preview prorates a mid-period upgrade by the days left', function (): void {
    $subscription = mspSubscription($this);

    $this->getJson(MSP_API.'/cloud-subscriptions/'.$subscription->id.'/seat-preview?new_quantity=15&effective_date=2027-01-16')->assertOk()
        ->assertJsonPath('data.event_type', 'upgrade')->assertJsonPath('data.period_days', 31)->assertJsonPath('data.active_days', 16)->assertJsonPath('data.amount', 25.81)
        ->assertJsonPath('data.tax_amount', 5.68)->assertJsonPath('data.gross_amount', 31.49)->assertJsonPath('data.next_period_amount', 150);
    $this->getJson(MSP_API.'/cloud-subscriptions/'.$subscription->id.'/seat-preview?new_quantity=8&effective_date=2027-01-16')->assertOk()->assertJsonPath('data.event_type', 'downgrade')->assertJsonPath('data.amount', -10.32);
    $this->getJson(MSP_API.'/cloud-subscriptions/'.$subscription->id.'/seat-preview?new_quantity=10&effective_date=2027-01-16')->assertStatus(422)->assertJsonPath('code', 'quantity_unchanged');
    $this->getJson(MSP_API.'/cloud-subscriptions/'.$subscription->id.'/seat-preview?new_quantity=12&effective_date=2027-02-02')->assertStatus(422)->assertJsonPath('code', 'effective_date_outside_period');
});

test('the recurring fee of the period is staged once and a seat change adds its pro rata adjustment', function (): void {
    $subscription = mspSubscription($this);

    $this->postJson(MSP_API.'/billing/generate-recurring', ['as_of' => '2027-01-18'])->assertOk()->assertJsonPath('data.staged', 1);
    $this->postJson(MSP_API.'/billing/generate-recurring', ['as_of' => '2027-01-18'])->assertOk()->assertJsonPath('data.staged', 0);

    $this->postJson(MSP_API.'/cloud-subscriptions/'.$subscription->id.'/seat-changes', ['new_quantity' => 15, 'effective_date' => '2027-01-16', 'reason' => 'New hires'])->assertCreated()
        ->assertJsonPath('data.status', 'applied')->assertJsonPath('data.prorata_amount', 25.81);
    $this->postJson(MSP_API.'/cloud-subscriptions/'.$subscription->id.'/seat-changes', ['new_quantity' => 13, 'effective_date' => '2027-01-17'])->assertCreated()->assertJsonPath('data.event_type', 'downgrade');

    expect((float) $subscription->refresh()->getRawOriginal('quantity'))->toBe(13.0);
    expect(MspBillingLine::query()->count())->toBe(3);
    $fee = MspBillingLine::query()->where('kind', 'seat_recurring')->firstOrFail();
    $adjustments = MspBillingLine::query()->where('kind', 'prorata_adjustment')->get()->map(static fn (MspBillingLine $line): float => (float) $line->getRawOriginal('net_amount'))->sort()->values()->all();
    expect((float) $fee->getRawOriginal('net_amount'))->toBe(100.0)->and($adjustments)->toBe([-9.68, 25.81]);

    $this->getJson(MSP_API.'/billing/pending-lines')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.currency', 'EUR');
});

test('a subscription started mid-period is billed pro rata for its first period', function (): void {
    mspSubscription($this, null, ['started_on' => '2027-01-16', 'billing_anchor' => '2027-01-01']);

    $this->postJson(MSP_API.'/billing/generate-recurring', ['as_of' => '2027-01-18'])->assertOk()->assertJsonPath('data.staged', 1);
    expect((float) MspBillingLine::query()->firstOrFail()->getRawOriginal('net_amount'))->toBe(51.61);
});

test('a seat change asked in the portal waits for the staff and applies on approval', function (): void {
    $subscription = mspSubscription($this);
    $event = app(CloudSubscriptionService::class)->changeSeats((string) $subscription->id, '20', now(), 'Growing', 'portal', true, null, (string) $subscription->customer_id);

    expect($event->status->value)->toBe('pending_approval')->and((float) $subscription->refresh()->getRawOriginal('quantity'))->toBe(10.0);
    $this->getJson(MSP_API.'/seat-events?status=pending_approval')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('data.0.source', 'portal');
    $this->getJson(MSP_API.'/cloud-subscriptions/'.$subscription->id)->assertOk()->assertJsonPath('data.pending_events', 1);

    $this->postJson(MSP_API.'/seat-events/'.$event->id.'/approve')->assertOk()->assertJsonPath('data.status', 'applied');
    expect((float) $subscription->refresh()->getRawOriginal('quantity'))->toBe(20.0);
    $this->postJson(MSP_API.'/seat-events/'.$event->id.'/approve')->assertStatus(422)->assertJsonPath('code', 'seat_event_not_pending');

    $second = app(CloudSubscriptionService::class)->changeSeats((string) $subscription->id, '5', now(), null, 'portal', true, null);
    $this->postJson(MSP_API.'/seat-events/'.$second->id.'/reject')->assertOk()->assertJsonPath('data.status', 'rejected');
    expect(SubscriptionSeatEvent::query()->where('status', 'applied')->count())->toBe(2);
});

test('the pending lines become one draft invoice per customer through the invoicing module', function (): void {
    $customer = mspCustomer($this);
    mspSubscription($this, $customer);
    $this->postJson(MSP_API.'/billing/generate-recurring', ['as_of' => '2027-01-18'])->assertOk();

    $response = $this->postJson(MSP_API.'/billing/invoices', ['customer_id' => (string) $customer->id])->assertCreated()->assertJsonPath('data.lines', 1)->assertJsonPath('data.net_total', 100);

    expect(MspBillingLine::query()->where('status', 'invoiced')->where('invoice_id', $response->json('data.invoice_id'))->count())->toBe(1);
    $this->postJson(MSP_API.'/billing/invoices', ['customer_id' => (string) $customer->id])->assertStatus(422)->assertJsonPath('code', 'no_pending_lines');
});

test('cancelling a subscription credits the unused part of the period already staged', function (): void {
    $subscription = mspSubscription($this);
    $this->postJson(MSP_API.'/billing/generate-recurring', ['as_of' => '2027-01-18'])->assertOk();

    $this->postJson(MSP_API.'/cloud-subscriptions/'.$subscription->id.'/cancel', ['effective_date' => '2027-01-15'])->assertOk()->assertJsonPath('data.status', 'cancelled');

    $credit = MspBillingLine::query()->where('kind', 'prorata_adjustment')->firstOrFail();
    expect((float) $credit->getRawOriginal('net_amount'))->toBe(-51.61);
    $this->postJson(MSP_API.'/cloud-subscriptions/'.$subscription->id.'/seat-changes', ['new_quantity' => 12, 'effective_date' => '2027-01-18'])->assertStatus(422)->assertJsonPath('code', 'subscription_not_active');
});

test('a company never reaches the subscriptions of another company', function (): void {
    $foreign = mspAsTenant($this, $this->otherTenant, fn (): MspCloudSubscription => MspCloudSubscription::query()->create([
        'customer_id' => mspCustomer($this, tenant: $this->otherTenant)->id, 'vendor' => 'backup', 'sku' => 'BKP', 'product_name' => 'Backup', 'unit' => 'gb', 'quantity' => 100, 'unit_price' => 1,
        'unit_cost' => 0.5, 'billing_cycle' => 'monthly', 'billing_anchor' => '2027-01-01', 'started_on' => '2027-01-01',
    ]));
    mspSubscription($this);

    $this->getJson(MSP_API.'/cloud-subscriptions')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(MSP_API.'/cloud-subscriptions/'.$foreign->id)->assertNotFound();
    $this->postJson(MSP_API.'/cloud-subscriptions/'.$foreign->id.'/seat-changes', ['new_quantity' => 5, 'effective_date' => '2027-01-18'])->assertNotFound();
});
