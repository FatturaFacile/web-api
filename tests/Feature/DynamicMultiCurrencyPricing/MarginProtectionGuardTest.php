<?php

declare(strict_types=1);

use App\Models\ProductCategory;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\DynamicMultiCurrencyPricing\Application\Services\FxSpotRateProvider;
use Modules\DynamicMultiCurrencyPricing\Application\Services\MarginProtectionGuardService;
use Modules\DynamicMultiCurrencyPricing\Domain\Enums\FxSource;
use Modules\DynamicMultiCurrencyPricing\Domain\Exceptions\FxPricingException;
use Modules\DynamicMultiCurrencyPricing\Models\CurrencyPriceListItem;
use Modules\DynamicMultiCurrencyPricing\Models\MarginGuardAlert;
use Modules\Invoicing\Contracts\SalesOrderServiceInterface;
use Modules\Invoicing\Contracts\SalesQuoteServiceInterface;
use Modules\Invoicing\Models\SalesQuote;
use Modules\Pricing\Models\MarginPolicy;
use Modules\Pricing\Services\MarginGuardrail;
use Modules\Quoting\Infrastructure\Models\CpqQuote;

require_once __DIR__.'/FxPricingSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    fxpSetUp($this);
    // A part bought at 80 EUR, sold in CHF; the SNB rate of the day is 0.95, so the cost is 76.00 CHF.
    $this->product = fxpProduct($this, 'M1', '0');
    fxpPurchase($this, $this->product, '80', 'EUR');
    fxpRate('EUR', 'CHF', '0.9500', '2027-03-01');
    $this->list = fxpList($this, ['min_margin_percentage' => '10']);
    $this->guard = app(MarginProtectionGuardService::class);
});

/**
 * @return array<string, mixed>
 */
function fxpLine(object $test, string $price, string $discount = '0', ?string $currency = 'CHF'): array
{
    return $test->guard->evaluateLine($test->product, (string) $currency, $price, $discount)->toArray();
}

it('converts the purchase cost at the spot rate and measures the margin against the net selling price', function (): void {
    expect(fxpLine($this, '85'))->toMatchArray([
        'margin_status' => 'OK',
        'currency' => 'CHF',
        'net_selling_price' => '85.0000',
        'purchase_cost_original' => '80.0000',
        'purchase_currency' => 'EUR',
        'spot_fx_rate' => '0.950000',
        'spot_fx_rate_date' => '2027-03-01',
        'spot_fx_rate_source' => 'snb',
        'converted_purchase_cost' => '76.0000',
        'calculated_margin_pct' => '10.5882',
        'required_min_margin_pct' => '10.0000',
        'threshold_source' => 'PRICE_LIST',
        'cost_basis' => 'LAST_PURCHASE_COST',
    ]);
});

it('flags a line below the minimum margin', function (): void {
    expect(fxpLine($this, '82'))->toMatchArray(['margin_status' => 'BREACHED', 'calculated_margin_pct' => '7.3171', 'required_min_margin_pct' => '10.0000']);
});

it('measures the margin on the price after the line discount', function (): void {
    expect(fxpLine($this, '90', '10'))->toMatchArray(['margin_status' => 'BREACHED', 'net_selling_price' => '81.0000', 'calculated_margin_pct' => '6.1728'])
        ->and(fxpLine($this, '90', '5'))->toMatchArray(['margin_status' => 'OK', 'net_selling_price' => '85.5000', 'calculated_margin_pct' => '11.1111']);
});

it('draws the line at the minimum margin', function (): void {
    // 76 / (1 - 0.10) = 84.4444...: 84.45 earns 10.0059 %, 84.44 earns 9.9953 %.
    expect(fxpLine($this, '84.45')['margin_status'])->toBe('OK')->and(fxpLine($this, '84.44')['margin_status'])->toBe('BREACHED');
});

it('follows the rate of the day: the same price is fine at a cheaper franc and breached at a dearer one', function (): void {
    expect(fxpLine($this, '85')['margin_status'])->toBe('OK');

    $this->travelTo('2027-03-02 09:00:00');
    fxpRate('EUR', 'CHF', '1.0000', '2027-03-02');

    expect(fxpLine($this, '85'))->toMatchArray(['margin_status' => 'BREACHED', 'spot_fx_rate' => '1.000000', 'converted_purchase_cost' => '80.0000', 'calculated_margin_pct' => '5.8824']);
});

it('prefers the SNB rate and falls back to the ECB when the SNB publishes no rate for the pair', function (): void {
    fxpRate('EUR', 'CHF', '0.9700', '2027-03-01', 'ecb');

    expect(fxpLine($this, '85'))->toMatchArray(['spot_fx_rate' => '0.950000', 'spot_fx_rate_source' => 'snb']);

    $sterling = fxpProduct($this, 'M6', '0');
    fxpPurchase($this, $sterling, '50', 'GBP');
    fxpRate('GBP', 'CHF', '1.1500', '2027-03-01', 'ecb');

    expect($this->guard->evaluateLine($sterling, 'CHF', '100')->toArray())->toMatchArray(['spot_fx_rate' => '1.150000', 'spot_fx_rate_source' => 'ecb', 'converted_purchase_cost' => '57.5000']);

    $only = app(FxSpotRateProvider::class)->spot('EUR', 'CHF', [FxSource::ECB_BCE]);

    expect($only?->rate)->toBe('0.970000')->and($only?->source)->toBe('ecb');
});

it('reports the margin as unavailable instead of guessing when the cost or the rate is missing', function (): void {
    $bare = fxpProduct($this, 'M2', '0');
    $dollar = fxpProduct($this, 'M3', '0');
    fxpPurchase($this, $dollar, '100', 'USD');

    $noCost = $this->guard->evaluateLine($bare, 'CHF', '50')->toArray();
    $noRate = $this->guard->evaluateLine($dollar, 'CHF', '150')->toArray();
    $noProduct = $this->guard->evaluateLine(null, 'CHF', '150')->toArray();

    expect($noCost)->toMatchArray(['margin_status' => 'UNAVAILABLE', 'reason' => 'no_cost', 'calculated_margin_pct' => null])
        ->and($noRate)->toMatchArray(['margin_status' => 'UNAVAILABLE', 'reason' => 'no_rate', 'purchase_cost_original' => '100.0000', 'purchase_currency' => 'USD'])
        ->and($noProduct)->toMatchArray(['margin_status' => 'UNAVAILABLE', 'reason' => 'no_product']);

    // A rate older than the configured age (5 days) prices nothing.
    $this->travelTo('2027-03-20 09:00:00');
    expect(fxpLine($this, '85')['reason'])->toBe('no_rate');
});

it('falls back to the standard cost of the product, in the currency of the company', function (): void {
    $standard = fxpProduct($this, 'M4', '70');

    expect($this->guard->evaluateLine($standard, 'CHF', '100')->toArray())
        ->toMatchArray(['margin_status' => 'OK', 'cost_basis' => 'STANDARD_COST', 'purchase_currency' => 'CHF', 'spot_fx_rate' => '1.000000', 'converted_purchase_cost' => '70.0000', 'calculated_margin_pct' => '30.0000']);
});

it('converts a cost through a cross rate when the pair is not quoted', function (): void {
    $dollar = fxpProduct($this, 'M5', '0');
    fxpPurchase($this, $dollar, '110', 'USD');
    fxpRate('EUR', 'USD', '1.1000', '2027-03-01');

    $line = $this->guard->evaluateLine($dollar, 'CHF', '120')->toArray();

    expect($line)->toMatchArray(['margin_status' => 'OK', 'spot_fx_rate' => '0.863636', 'converted_purchase_cost' => '95.0000', 'calculated_margin_pct' => '20.8333']);
});

it('resolves the minimum margin from the line, the product, the category, the price list, the company and the system', function (): void {
    $category = ProductCategory::create(['tenant_id' => $this->tenant->id, 'name' => 'Gears']);
    $this->product->update(['category_id' => $category->id]);
    $threshold = fn (): array => array_intersect_key(fxpLine($this, '85'), array_flip(['required_min_margin_pct', 'threshold_source']));
    $policy = fn (string $scope, ?string $scopeId, string $minimum): MarginPolicy => MarginPolicy::query()->create(['scope' => $scope, 'scope_id' => $scopeId, 'min_margin_percent' => $minimum, 'block_on_violation' => false]);

    // No list minimum, no policy: the system default of the configuration.
    $this->putJson(FXP_API.'/price-lists/'.$this->list->id, fxpListPayload(['min_margin_percentage' => null]))->assertOk();
    expect($threshold())->toBe(['required_min_margin_pct' => '10.0000', 'threshold_source' => 'SYSTEM_DEFAULT']);

    $policy(MarginPolicy::Global, null, '9');
    expect($threshold())->toBe(['required_min_margin_pct' => '9.0000', 'threshold_source' => 'TENANT_DEFAULT']);

    $this->putJson(FXP_API.'/price-lists/'.$this->list->id, fxpListPayload(['min_margin_percentage' => '12']))->assertOk();
    expect($threshold())->toBe(['required_min_margin_pct' => '12.0000', 'threshold_source' => 'PRICE_LIST']);

    $policy(MarginPolicy::Category, (string) $category->id, '14');
    expect($threshold())->toBe(['required_min_margin_pct' => '14.0000', 'threshold_source' => 'CATEGORY_POLICY']);

    $policy(MarginPolicy::Product, (string) $this->product->id, '16');
    expect($threshold())->toBe(['required_min_margin_pct' => '16.0000', 'threshold_source' => 'PRODUCT_POLICY']);

    $this->postJson(FXP_API.'/price-lists/'.$this->list->id.'/items', ['product_id' => (string) $this->product->id, 'unit_price' => '90', 'min_margin_override_pct' => '18'])->assertCreated();
    expect($threshold())->toBe(['required_min_margin_pct' => '18.0000', 'threshold_source' => 'LINE_OVERRIDE']);
    expect(CurrencyPriceListItem::query()->count())->toBe(1);
});

it('previews the margin of a line being typed without storing anything', function (): void {
    $this->postJson(FXP_API.'/margin-guard/preview-line', ['product_id' => (string) $this->product->id, 'currency' => 'CHF', 'unit_price' => '82', 'discount_percentage' => '0'])->assertOk()
        ->assertJsonPath('data.margin_status', 'BREACHED')->assertJsonPath('data.calculated_margin_pct', '7.3171')->assertJsonPath('data.spot_fx_rate', '0.950000');

    expect(MarginGuardAlert::query()->count())->toBe(0);
    $this->postJson(FXP_API.'/margin-guard/preview-line', ['product_id' => (string) $this->product->id, 'currency' => 'JPY', 'unit_price' => '82'])->assertUnprocessable()->assertJsonValidationErrors('currency');
});

/**
 * A quote in CHF with one line of the product (and optionally a second, free text line).
 */
function fxpQuote(object $test, string $price = '82', string $number = 'Q-FX-1'): SalesQuote
{
    $customer = tfrCustomer((string) $test->tenant->id, 'Kunde AG');

    return app(SalesQuoteServiceInterface::class)->createQuote(
        ['tenant_id' => (string) $test->tenant->id, 'contact_id' => (string) $customer->id, 'quote_number' => $number, 'currency' => 'CHF'],
        [['product_id' => (string) $test->product->id, 'description' => 'Gearbox', 'quantity' => 2, 'unit_price' => $price, 'discount_percentage' => '0', 'tax_rate' => 8.1]],
    );
}

it('blocks a breached quote with an alert that carries the whole conversion', function (): void {
    $quote = fxpQuote($this);

    $response = $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk()
        ->assertJsonPath('data.status', 'BREACHED')
        ->assertJsonPath('data.blocking_alerts', 1)
        ->assertJsonPath('data.lines.0.margin_status', 'BREACHED')
        ->assertJsonPath('data.lines.0.alert_status', 'BLOCKED')
        ->assertJsonPath('data.lines.0.calculated_margin_pct', '7.3171')
        ->assertJsonPath('data.lines.0.required_min_margin_pct', '10.0000')
        ->assertJsonPath('data.lines.0.spot_fx_rate', '0.950000');

    $alert = MarginGuardAlert::query()->sole();

    expect($alert->document_type->value)->toBe('QUOTE')
        ->and($alert->document_id)->toBe((string) $quote->id)
        ->and($alert->document_line_id)->toBe($response->json('data.lines.0.line_id'))
        ->and($alert->selling_unit_price)->toBe('82.0000')
        ->and($alert->purchase_cost_original)->toBe('80.0000')
        ->and($alert->purchase_currency_code)->toBe('EUR')
        ->and($alert->spot_fx_rate_used)->toBe('0.950000')
        ->and($alert->converted_purchase_cost)->toBe('76.0000')
        ->and($alert->calculated_margin_pct)->toBe('7.3171')
        ->and($alert->required_min_margin_pct)->toBe('10.0000')
        ->and($alert->status->value)->toBe('BLOCKED');

    // Evaluating again keeps the one alert.
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk();
    expect(MarginGuardAlert::query()->count())->toBe(1);
    $this->getJson(FXP_API.'/margin-guard/alerts?document_id='.$quote->id.'&status=BLOCKED')->assertOk()->assertJsonPath('meta.total', 1);
});

it('refuses to approve a quote with an unresolved margin alert until a manager unlocks it with a reason', function (): void {
    $quote = fxpQuote($this);
    $service = app(SalesQuoteServiceInterface::class);
    $service->submitForApproval($quote, (string) $this->actor->id);

    expect(fn () => $service->approveWithoutWorkflow($quote->refresh(), (string) $this->actor->id))->toThrow(FxPricingException::class)
        ->and($quote->refresh()->status)->toBe('pending_approval');

    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk();
    $url = FXP_API.'/margin-guard/documents/QUOTE/'.$quote->id.'/unlock';

    // The accountant of the tests does not hold the approval permission; neither does a short reason pass.
    $this->postJson($url, ['override_reason' => 'Key account, agreed with the CEO'])->assertForbidden();

    treasuryActor($this, 'sales_manager');
    $this->postJson($url, ['override_reason' => 'short'])->assertUnprocessable()->assertJsonValidationErrors('override_reason');
    $this->postJson($url, [])->assertUnprocessable()->assertJsonValidationErrors('override_reason');

    $manager = $this->postJson($url, ['override_reason' => 'Key account, agreed with the CEO'])->assertOk()
        ->assertJsonPath('data.unlocked', 1)->assertJsonPath('data.alerts.0.status', 'APPROVED_OVERRIDE')->assertJsonPath('data.alerts.0.override_reason', 'Key account, agreed with the CEO');

    $alert = MarginGuardAlert::query()->sole();
    expect($alert->resolved_by_user_id)->not->toBeNull()->and($alert->resolved_at)->not->toBeNull()->and($manager->json('data.alerts.0.resolved_by_user_id'))->toBe($alert->resolved_by_user_id);

    $service->approveWithoutWorkflow($quote->refresh(), (string) $this->actor->id);
    expect($quote->refresh()->status)->toBe('approved');
});

it('lets a member granted approve-margin-override unlock one alert', function (): void {
    $quote = fxpQuote($this);
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk();
    $alertId = (string) MarginGuardAlert::query()->sole()->id;

    treasuryActAs($this, fxpUser($this, 'sales', ['approve-margin-override']));
    $this->postJson(FXP_API.'/margin-guard/alerts/'.$alertId.'/unlock', ['override_reason' => 'Clearance of a discontinued part'])->assertOk()->assertJsonPath('data.status', 'APPROVED_OVERRIDE');

    treasuryActAs($this, fxpUser($this, 'sales'));
    $this->postJson(FXP_API.'/margin-guard/alerts/'.$alertId.'/reject', ['override_reason' => 'Not without a manager'])->assertForbidden();
});

it('keeps the document blocked when a manager rejects the alert', function (): void {
    $quote = fxpQuote($this);
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk();
    $alertId = (string) MarginGuardAlert::query()->sole()->id;

    treasuryActor($this, 'owner');
    $this->postJson(FXP_API.'/margin-guard/alerts/'.$alertId.'/reject', ['override_reason' => 'Raise the price, no discount here'])->assertOk()->assertJsonPath('data.status', 'REJECTED');

    expect(fn () => app(MarginGuardrail::class)->assertForeignCurrencyAllowed('sales_quote', $quote->load('items')))->toThrow(FxPricingException::class);

    // Still breached on the next evaluation: the rejection stands.
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk()->assertJsonPath('data.blocking_alerts', 1)->assertJsonPath('data.lines.0.alert_status', 'REJECTED');
});

it('drops the alert when the line is repriced above the minimum', function (): void {
    $quote = fxpQuote($this);
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk();
    expect(MarginGuardAlert::query()->count())->toBe(1);

    $quote->items()->update(['unit_price' => '95']);

    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk()
        ->assertJsonPath('data.status', 'OK')->assertJsonPath('data.blocking_alerts', 0)->assertJsonPath('data.lines.0.margin_status', 'OK')->assertJsonPath('data.lines.0.alert_id', null);
    expect(MarginGuardAlert::query()->count())->toBe(0);
    app(MarginGuardrail::class)->assertForeignCurrencyAllowed('sales_quote', $quote->load('items'));
});

it('does not cover a worse margin with the approval given for a better one', function (): void {
    $quote = fxpQuote($this);
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk();
    treasuryActor($this, 'admin');
    $this->postJson(FXP_API.'/margin-guard/documents/QUOTE/'.$quote->id.'/unlock', ['override_reason' => 'Agreed margin of 7.3 percent'])->assertOk();

    app(MarginGuardrail::class)->assertForeignCurrencyAllowed('sales_quote', $quote->load('items'));

    // A dearer purchase arrives: 90 EUR = 85.50 CHF, a loss at 82, far below the 7.3 % that was approved.
    fxpPurchase($this, $this->product, '90', 'EUR', '2027-03-02');

    expect(fn () => app(MarginGuardrail::class)->assertForeignCurrencyAllowed('sales_quote', $quote->load('items')))->toThrow(FxPricingException::class);
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk()
        ->assertJsonPath('data.blocking_alerts', 1)->assertJsonPath('data.lines.0.alert_status', 'BLOCKED');
});

it('guards a sales order the same way before it is confirmed', function (): void {
    $customer = tfrCustomer((string) $this->tenant->id, 'Kunde AG');
    $orders = app(SalesOrderServiceInterface::class);
    $order = $orders->createOrder(
        ['tenant_id' => (string) $this->tenant->id, 'contact_id' => (string) $customer->id, 'order_number' => 'SO-FX-1', 'currency' => 'CHF'],
        [['product_id' => (string) $this->product->id, 'description' => 'Gearbox', 'quantity' => 1, 'unit_price' => '82', 'tax_rate' => 8.1]],
    );

    // The confirmation of the order (SalesOrderService::submitOrder) asks this guardrail before the credit check.
    expect(fn () => app(MarginGuardrail::class)->assertDocumentAllowed('sales_order', $order->load('items')))->toThrow(FxPricingException::class);

    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'SALES_ORDER', 'document_id' => (string) $order->id])->assertOk()
        ->assertJsonPath('data.blocking_alerts', 1)->assertJsonPath('data.lines.0.alert_status', 'BLOCKED');

    treasuryActor($this, 'owner');
    $this->postJson(FXP_API.'/margin-guard/documents/SALES_ORDER/'.$order->id.'/unlock', ['override_reason' => 'Framework agreement signed last year'])->assertOk()->assertJsonPath('data.unlocked', 1);

    app(MarginGuardrail::class)->assertDocumentAllowed('sales_order', $order->load('items'));
});

it('shows the problem of a refused approval with the figures and the translated detail', function (): void {
    $quote = fxpQuote($this);
    $guard = app(MarginGuardrail::class);

    try {
        $guard->assertForeignCurrencyAllowed('sales_quote', $quote->load('items'));
        $this->fail('The quote should have been refused.');
    } catch (FxPricingException $exception) {
        expect($exception->errorCode())->toBe('margin_below_minimum')->and($exception->context())->toMatchArray(['lines' => 1, 'margin' => '7.3171', 'minimum' => '10.0000', 'rate' => '0.950000']);
        $response = $exception->render(request());
        expect($response->getStatusCode())->toBe(422)->and($response->getData(true)['detail'])->toContain('7.3171%')->toContain('10.0000%');
    }
});

it('leaves lines without a product and documents in other types alone', function (): void {
    $customer = tfrCustomer((string) $this->tenant->id, 'Kunde AG');
    $quote = app(SalesQuoteServiceInterface::class)->createQuote(
        ['tenant_id' => (string) $this->tenant->id, 'contact_id' => (string) $customer->id, 'quote_number' => 'Q-FX-TEXT', 'currency' => 'CHF'],
        [['description' => 'Consulting hours', 'quantity' => 4, 'unit_price' => '150', 'discount_percentage' => '0', 'tax_rate' => 8.1]],
    );

    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk()
        ->assertJsonPath('data.status', 'OK')->assertJsonPath('data.lines.0.margin_status', 'UNAVAILABLE')->assertJsonPath('data.lines.0.reason', 'no_product');
    app(MarginGuardrail::class)->assertForeignCurrencyAllowed('sales_quote', $quote->load('items'));
    app(MarginGuardrail::class)->assertForeignCurrencyAllowed('delivery_note', $quote);
});

it('keeps the alerts of a company away from the other companies and from roles without access', function (): void {
    $quote = fxpQuote($this);
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk();

    treasuryActor($this, 'accountant', $this->otherTenant);
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertNotFound();
    $this->getJson(FXP_API.'/margin-guard/alerts')->assertOk()->assertJsonPath('meta.total', 0);

    treasuryActor($this, 'member');
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertForbidden();
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'INVOICE', 'document_id' => (string) $quote->id])->assertForbidden();
});

it('lets the sales role evaluate margins but not unlock them', function (): void {
    $quote = fxpQuote($this);

    treasuryActor($this, 'sales');
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => (string) $quote->id])->assertOk()->assertJsonPath('data.blocking_alerts', 1);
    $this->postJson(FXP_API.'/margin-guard/documents/QUOTE/'.$quote->id.'/unlock', ['override_reason' => 'I would like to sell this'])->assertForbidden();
    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'INVOICE', 'document_id' => (string) $quote->id])->assertUnprocessable()->assertJsonValidationErrors('document_type');
});

it('refuses to issue a CPQ proposal below the minimum margin and lets it through once a manager unlocks the line', function (): void {
    treasuryActor($this, 'owner');
    $customer = tfrCustomer((string) $this->tenant->id, 'Kunde AG');
    $payload = [
        'customer_name' => 'Kunde AG', 'customer_email' => 'buyer@kunde.test', 'contact_id' => (string) $customer->id, 'currency' => 'CHF', 'jurisdiction' => 'CH',
        'sections' => [['key' => 's1', 'title' => 'Parts']],
        'lines' => [['section_key' => 's1', 'line_type' => 'product', 'product_id' => (string) $this->product->id, 'description' => 'Gearbox', 'quantity' => 1, 'unit_price' => 82, 'unit_cost' => 76, 'tax_rate' => 8.1]],
    ];

    $id = (string) $this->postJson('/api/v1/cpq/quotes', $payload)->assertCreated()->json('data.id');

    // 82 CHF against a cost of 76 CHF at the spot rate is a margin of 7.3171 %, below the 10 % minimum.
    $this->postJson("/api/v1/cpq/quotes/{$id}/issue", [])->assertUnprocessable();
    expect(CpqQuote::query()->find($id)->status->value)->toBe('draft');

    $this->postJson(FXP_API.'/margin-guard/evaluate', ['document_type' => 'QUOTE', 'document_id' => $id])->assertOk()->assertJsonPath('data.blocking_alerts', 1);
    $this->postJson(FXP_API.'/margin-guard/documents/QUOTE/'.$id.'/unlock', ['override_reason' => 'Strategic customer, agreed by the board'])->assertOk()->assertJsonPath('data.unlocked', 1);

    $this->postJson("/api/v1/cpq/quotes/{$id}/issue", [])->assertOk();
});
