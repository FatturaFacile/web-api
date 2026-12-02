<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\SoftwareMspOperations\Models\MspCloudSubscription;

require_once __DIR__.'/MspSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => mspSetUp($this));

/**
 * A distributor bill of the Microsoft CSP, one line per customer given as [customer, sku, quantity, unit cost].
 *
 * @param  list<array{0: Contact|null, 1: string, 2: int|float, 3: int|float}>  $lines
 * @return array<string, mixed>
 */
function mspBillPayload(array $lines, string $number = 'CSP-2027-01'): array
{
    return [
        'vendor' => 'microsoft_csp', 'distributor_name' => 'Distributor SpA', 'invoice_number' => $number, 'period_start' => '2027-01-01', 'period_end' => '2027-01-31', 'currency' => 'EUR',
        'lines' => array_map(static fn (array $line): array => ['customer_id' => $line[0]?->id !== null ? (string) $line[0]->id : null, 'sku' => $line[1], 'quantity' => $line[2], 'unit_cost' => $line[3], 'description' => 'Line '.$line[1]], $lines),
    ];
}

test('the bill is stored with the cost of every line and a duplicate is refused', function (): void {
    $customer = mspCustomer($this);

    $id = (string) $this->postJson(MSP_API.'/distributor-invoices', mspBillPayload([[$customer, 'M365-BP', 10, 6], [$customer, 'M365-E3', 2, 20.5]]))->assertCreated()
        ->assertJsonPath('data.total_cost', 101)->assertJsonPath('data.lines_count', 2)->assertJsonCount(2, 'data.lines')->json('data.id');

    $this->postJson(MSP_API.'/distributor-invoices', mspBillPayload([[$customer, 'M365-BP', 1, 6]]))->assertStatus(422)->assertJsonPath('code', 'distributor_invoice_duplicate');
    $this->getJson(MSP_API.'/distributor-invoices/'.$id)->assertOk()->assertJsonPath('data.lines.0.sku', 'M365-BP');
});

test('a line without a customer is mapped through the distributor reference of a subscription', function (): void {
    $customer = mspCustomer($this);
    $subscription = mspSubscription($this, $customer, ['distributor_ref' => 'ms-tenant-77']);
    $payload = mspBillPayload([[null, 'M365-BP', 10, 6]]);
    $payload['lines'][0]['customer_ref'] = 'ms-tenant-77';

    $bill = $this->postJson(MSP_API.'/distributor-invoices', $payload)->assertCreated()->assertJsonPath('data.lines.0.customer_id', (string) $customer->id)->assertJsonPath('data.lines.0.cloud_subscription_id', (string) $subscription->id);
    $unknown = mspBillPayload([[null, 'M365-BP', 3, 6]], 'CSP-2');
    $unknown['lines'][0]['customer_ref'] = 'nobody';
    $line = $this->postJson(MSP_API.'/distributor-invoices', $unknown)->assertCreated()->assertJsonPath('data.lines.0.customer_id', null)->json('data.lines.0.id');

    $this->putJson(MSP_API.'/distributor-lines/'.$line, ['customer_id' => (string) $customer->id])->assertOk()->assertJsonPath('data.customer_id', (string) $customer->id);
    expect($bill->json('data.id'))->not->toBeNull();
});

test('the reconciliation flags unbilled customers and seats, over-billing and margin leaks', function (): void {
    $billed = mspCustomer($this);
    $unbilled = mspCustomer($this);
    $short = mspCustomer($this);
    $cheap = mspCustomer($this);
    mspSubscription($this, $billed, ['quantity' => 10, 'unit_price' => 10, 'unit_cost' => 6]);
    mspSubscription($this, $short, ['quantity' => 5, 'unit_price' => 10, 'unit_cost' => 6]);
    mspSubscription($this, $cheap, ['quantity' => 4, 'unit_price' => 6.2, 'unit_cost' => 6]);

    $bill = (string) $this->postJson(MSP_API.'/distributor-invoices', mspBillPayload([[$billed, 'M365-BP', 10, 6], [$unbilled, 'M365-BP', 5, 6], [$short, 'M365-BP', 8, 6], [$cheap, 'M365-BP', 4, 6], [null, 'M365-BP', 1, 6]]))
        ->assertCreated()->json('data.id');

    $run = $this->postJson(MSP_API.'/reconciliation/runs', ['distributor_invoice_id' => $bill, 'min_margin_percent' => 10])->assertCreated()
        ->assertJsonPath('data.summary.total', 5)->assertJsonPath('data.summary.matched', 1)->assertJsonPath('data.summary.unbilled_customer', 1)->assertJsonPath('data.summary.unbilled_seats', 1)
        ->assertJsonPath('data.summary.margin_leak', 1)->assertJsonPath('data.summary.unmapped', 1)->assertJsonPath('data.summary.leakage_total', 49.87);

    $flags = collect($run->json('data.findings'))->keyBy('flag');
    expect($flags['unbilled_customer']['leakage_amount'])->toEqual(30)->and($flags['unbilled_customer']['suggested_action'])->toBe('create_subscription')
        ->and($flags['unbilled_seats']['leakage_amount'])->toEqual(18)->and($flags['unbilled_seats']['suggested_action'])->toBe('add_seats')
        ->and($flags['margin_leak']['suggested_action'])->toBe('reprice')->and($flags['unmapped']['suggested_action'])->toBe('map_customer');
    $this->getJson(MSP_API.'/reconciliation/runs')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(MSP_API.'/dashboard')->assertOk()->assertJsonPath('data.kpis.unbilled_leakage', 49.87);
});

test('the quick fixes add the missing seats, open the missing subscription or dismiss', function (): void {
    $unbilled = mspCustomer($this);
    $short = mspCustomer($this);
    $subscription = mspSubscription($this, $short, ['quantity' => 5]);
    $bill = (string) $this->postJson(MSP_API.'/distributor-invoices', mspBillPayload([[$unbilled, 'M365-BP', 5, 6], [$short, 'M365-BP', 8, 6]]))->assertCreated()->json('data.id');
    $findings = collect($this->postJson(MSP_API.'/reconciliation/runs', ['distributor_invoice_id' => $bill, 'min_margin_percent' => 10])->assertCreated()->json('data.findings'))->keyBy('flag');

    $this->postJson(MSP_API.'/reconciliation/findings/'.$findings['unbilled_seats']['id'].'/fix', ['action' => 'add_seats'])->assertOk()->assertJsonPath('data.resolution', 'add_seats');
    expect((float) $subscription->refresh()->getRawOriginal('quantity'))->toBe(8.0);

    $this->postJson(MSP_API.'/reconciliation/findings/'.$findings['unbilled_customer']['id'].'/fix', ['action' => 'create_subscription', 'unit_price' => 9])->assertOk()->assertJsonPath('data.resolution', 'create_subscription');
    $created = MspCloudSubscription::query()->where('customer_id', $unbilled->id)->firstOrFail();
    expect((float) $created->getRawOriginal('quantity'))->toBe(5.0)->and((float) $created->getRawOriginal('unit_price'))->toBe(9.0)->and((float) $created->getRawOriginal('unit_cost'))->toBe(6.0);

    $this->postJson(MSP_API.'/reconciliation/findings/'.$findings['unbilled_seats']['id'].'/fix', ['action' => 'dismiss'])->assertStatus(422)->assertJsonPath('code', 'finding_not_actionable');
    $this->postJson(MSP_API.'/reconciliation/findings/'.$findings['unbilled_customer']['id'].'/fix', ['action' => 'launch'])->assertUnprocessable();
});

test('an action that does not fit the finding is refused', function (): void {
    $customer = mspCustomer($this);
    mspSubscription($this, $customer, ['quantity' => 10]);
    $bill = (string) $this->postJson(MSP_API.'/distributor-invoices', mspBillPayload([[$customer, 'M365-BP', 10, 6]]))->assertCreated()->json('data.id');
    $matched = collect($this->postJson(MSP_API.'/reconciliation/runs', ['distributor_invoice_id' => $bill])->assertCreated()->json('data.findings'))->first();

    $this->postJson(MSP_API.'/reconciliation/findings/'.$matched['id'].'/fix', ['action' => 'add_seats'])->assertStatus(422)->assertJsonPath('code', 'finding_not_actionable');
});
