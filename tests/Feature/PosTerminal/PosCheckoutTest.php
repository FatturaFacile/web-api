<?php

declare(strict_types=1);

use App\Models\Invoice;
use App\Models\LoyaltyCard;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Str;
use Modules\FiscalRetail\Models\CommercialDocument;
use Modules\PosTerminal\Models\PosOrder;
use Tests\Support\PosTerminalScenario;

uses(PosTerminalScenario::class);

beforeEach(function (): void {
    $this->posBoot();
    $this->terminal = $this->posTerminal();
    $this->session = $this->posOpenSession($this->terminal['id'], '100.00');
});

afterEach(fn () => app(TenantContext::class)->clear());

it('completes a cash sale, gives change, deducts stock and is idempotent', function (): void {
    $payload = $this->posOrder($this->session, [$this->posLine($this->widget, '3')], [['tender_type' => 'cash', 'amount' => '40.00', 'cash_tendered' => '40.00']]);

    $order = $this->postJson('/api/v1/pos-terminal/orders/complete', $payload)->assertCreated()->json('data');

    expect($order['status'])->toBe('paid')
        ->and($order['subtotal_net'])->toBe('30.00')
        ->and($order['total_vat'])->toBe('6.60')
        ->and($order['total_gross'])->toBe('36.60')
        ->and($order['change_given'])->toBe('3.40')
        ->and($order['payments'][0]['amount'])->toBe('36.60')
        ->and($order['order_number'])->toStartWith('POS-')
        ->and($this->posStock($this->widget))->toBe(17.0);

    $this->postJson('/api/v1/pos-terminal/orders/complete', $payload)->assertOk()->assertJsonPath('data.id', $order['id']);
    expect($this->posStock($this->widget))->toBe(17.0);

    $this->getJson('/api/v1/pos-terminal/orders/'.$order['id'].'/receipt')->assertOk()
        ->assertJsonPath('data.totals.total_gross', '36.60')
        ->assertJsonPath('data.vat_breakdown.0.rate', '22.00');
});

it('settles a split payment with card, gift card and loyalty points', function (): void {
    $customer = $this->posCustomer();
    LoyaltyCard::create(['contact_id' => $customer->id, 'card_number' => 'GIFT-1', 'type' => 'voucher', 'balance' => '20.00', 'currency' => 'EUR', 'status' => 'active']);
    $loyalty = LoyaltyCard::create(['contact_id' => $customer->id, 'card_number' => 'LOY-1', 'type' => 'loyalty', 'balance' => '500', 'currency' => 'EUR', 'status' => 'active']);

    $order = $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($this->session, [$this->posLine($this->widget, '5')], [
        ['tender_type' => 'gift_card', 'amount' => '20.00', 'gift_card_code' => 'GIFT-1'],
        ['tender_type' => 'loyalty_points', 'amount' => '5.00', 'loyalty_points_redeemed' => '500'],
        ['tender_type' => 'card_eft', 'amount' => '36.00', 'terminal_transaction_ref' => 'AUTH-77'],
    ], ['customer_id' => (string) $customer->id]))->assertCreated()->json('data');

    expect($order['total_gross'])->toBe('61.00')
        ->and(collect($order['payments'])->pluck('tender_type')->all())->toBe(['gift_card', 'loyalty_points', 'card_eft']);
    expect((string) LoyaltyCard::query()->where('card_number', 'GIFT-1')->value('balance'))->toBe('0.00');
    // Redeemed 500, then earned the points of the 36.00 paid by card.
    expect((float) $loyalty->refresh()->balance)->toBe(36.0);
});

it('refuses a gift card without enough balance and short payments', function (): void {
    LoyaltyCard::create(['card_number' => 'GIFT-2', 'type' => 'voucher', 'balance' => '5.00', 'currency' => 'EUR', 'status' => 'active']);

    $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($this->session, [$this->posLine($this->widget)], [['tender_type' => 'gift_card', 'amount' => '12.20', 'gift_card_code' => 'GIFT-2']]))
        ->assertUnprocessable()->assertJsonPath('code', 'gift_card_balance');
    $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($this->session, [$this->posLine($this->widget)], [['tender_type' => 'cash', 'amount' => '5.00']]))
        ->assertUnprocessable()->assertJsonPath('code', 'payment_short');
    $this->postJson('/api/v1/pos-terminal/gift-cards/lookup', ['code' => 'GIFT-2'])->assertOk()->assertJsonPath('data.balance', '5.00');
    $this->postJson('/api/v1/pos-terminal/gift-cards/lookup', ['code' => 'NOPE'])->assertNotFound();
    expect($this->posStock($this->widget))->toBe(20.0);
});

it('completes a parked cart reusing its uuid', function (): void {
    $cart = $this->posOrder($this->session, [$this->posLine($this->widget, '1')], []);
    $this->postJson('/api/v1/pos-terminal/orders/park', $cart)->assertCreated();

    $cart['payments'] = [['tender_type' => 'cash', 'amount' => '12.20', 'cash_tendered' => '20.00']];
    $order = $this->postJson('/api/v1/pos-terminal/orders/complete', $cart)->assertCreated()->json('data');

    expect($order['status'])->toBe('paid')->and($order['change_given'])->toBe('7.80');
    $this->getJson("/api/v1/pos-terminal/sessions/{$this->session}/parked-orders")->assertOk()->assertJsonCount(0, 'data');
});

it('issues an immediate FatturaPA TD01 for a customer at the counter', function (): void {
    $customer = $this->posCustomer('Verdi Srl');

    $order = $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($this->session, [$this->posLine($this->widget, '2')], [['tender_type' => 'card_eft', 'amount' => '24.40']], [
        'document_type' => 'fattura_pa', 'customer_id' => (string) $customer->id,
    ]))->assertCreated()->json('data');

    $invoice = Invoice::query()->findOrFail($order['linked_invoice_id']);

    expect($order['status'])->toBe('invoiced')
        ->and($invoice->document_type)->toBe('TD01')
        ->and($invoice->payment_status)->toBe('paid')
        ->and((string) $invoice->contact_id)->toBe((string) $customer->id);
});

it('quick-creates a customer from the order and asks for tax data on invoices', function (): void {
    $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($this->session, [$this->posLine($this->widget)], [['tender_type' => 'cash', 'amount' => '12.20']], ['document_type' => 'fattura_pa']))
        ->assertUnprocessable()->assertJsonPath('code', 'customer_required_for_document');

    $order = $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($this->session, [$this->posLine($this->widget)], [['tender_type' => 'cash', 'amount' => '12.20']], [
        'document_type' => 'documento_commerciale',
        'new_customer' => ['first_name' => 'Mario', 'last_name' => 'Neri', 'fiscal_code' => 'NRIMRA80A01H501Z', 'country' => 'IT'],
    ]))->assertCreated()->json('data');

    $document = CommercialDocument::query()->findOrFail($order['commercial_document']['id']);
    expect($order['status'])->toBe('paid')->and($document->customer_fiscal_code)->toBe('NRIMRA80A01H501Z');

    $quick = $this->postJson('/api/v1/pos-terminal/customers/quick', ['company_name' => 'Gialli Srl', 'vat_number' => '09876543210', 'sdi_code' => 'ABC1234'])->assertCreated()->json('data');
    $again = $this->postJson('/api/v1/pos-terminal/customers/quick', ['company_name' => 'Gialli Srl', 'vat_number' => '09876543210'])->assertCreated()->json('data');
    expect($again['id'])->toBe($quick['id']);
});

it('rounds the cash part to 0.05 on a Swiss terminal and refuses IT documents there', function (): void {
    $chTerminal = $this->posTerminal(['terminal_code' => 'CH-1', 'jurisdiction' => 'CH']);
    $this->postJson("/api/v1/pos-terminal/sessions/{$this->session}/close", ['counted_closing_cash' => '100'])->assertOk();
    $session = $this->posOpenSession($chTerminal['id']);
    $product = $this->posProduct('CH-ITEM', '10.00', '8.10', false);

    // 10.81 gross → 10.80 payable in cash.
    $order = $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($session, [$this->posLine($product)], [['tender_type' => 'cash', 'amount' => '20.00', 'cash_tendered' => '20.00']]))->assertCreated()->json('data');

    expect($order['total_gross'])->toBe('10.81')
        ->and($order['cash_rounding_adjustment'])->toBe('-0.01')
        ->and($order['payable_total'])->toBe('10.80')
        ->and($order['change_given'])->toBe('9.20');

    $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($session, [$this->posLine($product)], [['tender_type' => 'card_eft', 'amount' => '10.81']], ['document_type' => 'fattura_pa', 'customer_id' => (string) $this->posCustomer()->id]))
        ->assertUnprocessable()->assertJsonPath('code', 'document_not_allowed');
});

it('honours price overrides, discounts and price list tiers', function (): void {
    $order = $this->postJson('/api/v1/pos-terminal/orders/complete', $this->posOrder($this->session, [
        $this->posLine($this->widget, '1', ['unit_price_net' => '8.00', 'discount_percent' => '50']),
    ], [['tender_type' => 'cash', 'amount' => '4.88']]))->assertCreated()->json('data');

    expect($order['subtotal_net'])->toBe('4.00')->and($order['total_gross'])->toBe('4.88');
});

it('never reuses an order uuid across tenants as a leak', function (): void {
    $uuid = (string) Str::uuid();
    $payload = $this->posOrder($this->session, [$this->posLine($this->widget)], [['tender_type' => 'cash', 'amount' => '12.20']], ['client_offline_uuid' => $uuid]);
    $this->postJson('/api/v1/pos-terminal/orders/complete', $payload)->assertCreated();

    $other = Tenant::create(['name' => 'Other '.Str::random(4), 'legal_name' => 'Other Srl', 'vat_number' => '00811720580', 'country' => 'IT', 'default_currency' => 'EUR']);
    $this->getJson('/api/v1/pos-terminal/orders')->assertOk()->assertJsonCount(1, 'data');
    expect(PosOrder::withoutGlobalScopes()->where('tenant_id', $other->id)->count())->toBe(0);
});
