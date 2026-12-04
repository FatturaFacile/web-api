<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\ReturnableTransportItems\Models\RtiCustodyMovement;
use Modules\ReturnableTransportItems\Models\RtiDemurrageBilling;
use Modules\ReturnableTransportItems\Models\RtiMovementAllocation;

require_once __DIR__.'/RtiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    rtiSetUp($this);
    $this->klt = rtiKltType($this);
});

/**
 * @return array<string, mixed>
 */
function rtiPreview(object $test, string $from, string $to): array
{
    return $test->postJson(RTI_API.'/billings/preview', ['period_start' => $from, 'period_end' => $to])->assertOk()->json('data');
}

/**
 * @return array<string, mixed>
 */
function rtiGenerate(object $test, string $from, string $to): array
{
    return $test->postJson(RTI_API.'/billings/generate', ['period_start' => $from, 'period_end' => $to])->assertCreated()->json('data');
}

test('the preview charges only the days beyond the free days, line by line, and writes nothing', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();

    $preview = rtiPreview($this, '2026-05-01', '2026-05-31');
    $line = $preview['groups'][0]['lines'][0];

    expect($preview['groups'])->toHaveCount(1)
        ->and($preview['groups'][0]['counterparty_name'])->toBe('Cliente Alfa')
        ->and($line['days_held'])->toBe(30)
        ->and($line['free_days_deducted'])->toBe(10)
        ->and($line['billable_days'])->toBe(20)
        ->and($line['quantity'])->toEqual(100)
        ->and($line['daily_rate'])->toEqual(0.5)
        ->and($line['line_total'])->toEqual(1000)
        ->and($preview['total_by_currency']['EUR'])->toEqual(1000);

    expect(RtiDemurrageBilling::query()->count())->toBe(0)->and(RtiCustodyMovement::query()->firstOrFail()->demurrage_billed_days)->toBe(0);
});

test('nothing is charged inside the free period', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-25')->assertCreated();

    expect(rtiPreview($this, '2026-05-01', '2026-06-03')['groups'])->toBe([]);
    expect(rtiPreview($this, '2026-05-01', '2026-06-04')['groups'])->toBe([]);
    expect(rtiPreview($this, '2026-05-01', '2026-06-05')['groups'][0]['lines'][0]['billable_days'])->toBe(1);
});

test('the grace days extend the free period', function (): void {
    $this->postJson(RTI_API.'/rules', ['rti_container_type_id' => $this->klt['id'], 'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'free_days' => 10, 'grace_period_days' => 5, 'daily_demurrage_rate' => 1])->assertCreated();
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 10]], [], '2026-05-01')->assertCreated();

    $line = rtiPreview($this, '2026-05-01', '2026-05-31')['groups'][0]['lines'][0];

    expect($line['free_days_deducted'])->toBe(15)->and($line['billable_days'])->toBe(15)->and($line['line_total'])->toEqual(150);
});

test('a customer specific rule changes what is charged for the movements posted after it', function (): void {
    $this->postJson(RTI_API.'/rules', ['rti_container_type_id' => $this->klt['id'], 'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'free_days' => 45, 'daily_demurrage_rate' => 0.2])->assertCreated();
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], ['counterparty_id' => (string) $this->secondCustomer->id], '2026-05-01')->assertCreated();

    $groups = collect(rtiPreview($this, '2026-05-01', '2026-06-30')['groups'])->keyBy('counterparty_id');

    expect($groups[(string) $this->customer->id]['lines'][0]['billable_days'])->toBe(15)
        ->and($groups[(string) $this->customer->id]['total'])->toEqual(300)
        ->and($groups[(string) $this->secondCustomer->id]['lines'][0]['billable_days'])->toBe(50)
        ->and($groups[(string) $this->secondCustomer->id]['total'])->toEqual(2500);
});

test('a monthly run bills the open custody, a second run bills only the days since and a day is never billed twice', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();

    $may = rtiGenerate($this, '2026-05-01', '2026-05-31');
    expect($may)->toHaveCount(1)->and($may[0]['status'])->toBe('draft')->and($may[0]['billing_type'])->toBe('monthly_demurrage_rental')
        ->and($may[0]['total_amount'])->toEqual(1000)->and($may[0]['billing_number'])->toStartWith('RTI-DEM-2026-')->and($may[0]['lines'])->toHaveCount(1);
    expect(RtiCustodyMovement::query()->firstOrFail()->demurrage_billed_days)->toBe(20);

    expect(rtiPreview($this, '2026-05-01', '2026-05-31')['groups'])->toBe([]);

    $june = rtiPreview($this, '2026-06-01', '2026-06-30')['groups'][0]['lines'][0];
    expect($june['billable_days'])->toBe(30)->and($june['line_total'])->toEqual(1500);
});

test('the slices that came back are billed once, when returned, and the rest keeps renting', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();
    rtiGenerate($this, '2026-05-01', '2026-05-31');
    rtiReturn($this, [['container_type_id' => $this->klt['id'], 'quantity' => 40]], [], '2026-06-10')->assertCreated();

    $preview = rtiPreview($this, '2026-06-01', '2026-06-30');
    $lines = collect($preview['groups'][0]['lines'])->keyBy('kind');

    expect($lines['returned']['days_held'])->toBe(40)->and($lines['returned']['billable_days'])->toBe(10)->and($lines['returned']['line_total'])->toEqual(200)
        ->and($lines['open']['quantity'])->toEqual(60)->and($lines['open']['billable_days'])->toBe(30)->and($lines['open']['line_total'])->toEqual(900)
        ->and($preview['groups'][0]['total'])->toEqual(1100);

    $june = rtiGenerate($this, '2026-06-01', '2026-06-30');
    expect($june[0]['total_amount'])->toEqual(1100);
    expect(RtiMovementAllocation::query()->firstOrFail()->billing_id)->toBe($june[0]['id']);

    expect(rtiPreview($this, '2026-06-01', '2026-06-30')['groups'])->toBe([]);
});

test('cancelling a draft billing releases what it billed so the next run bills it again', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();
    rtiGenerate($this, '2026-05-01', '2026-05-31');
    rtiReturn($this, [['container_type_id' => $this->klt['id'], 'quantity' => 40]], [], '2026-06-10')->assertCreated();
    $june = rtiGenerate($this, '2026-06-01', '2026-06-30');

    $this->postJson(RTI_API.'/billings/'.$june[0]['id'].'/cancel')->assertOk()->assertJsonPath('data.status', 'cancelled');

    expect(RtiMovementAllocation::query()->firstOrFail()->billing_id)->toBeNull()
        ->and(RtiCustodyMovement::query()->firstOrFail()->demurrage_billed_days)->toBe(20)
        ->and(rtiPreview($this, '2026-06-01', '2026-06-30')['groups'][0]['total'])->toEqual(1100);
});

test('a returned serial unit is charged for its days beyond the free period', function (): void {
    $ibc = rtiIbcType($this);
    rtiUnit($this, $ibc['id'], 'IBC-000001');
    rtiDispatch($this, [['unit' => 'IBC-000001']], [], '2026-04-01')->assertCreated();
    rtiReturn($this, [['unit' => 'IBC-000001']], [], '2026-06-10')->assertCreated();

    $line = rtiPreview($this, '2026-06-01', '2026-06-30')['groups'][0]['lines'][0];

    expect($line['kind'])->toBe('returned')->and($line['days_held'])->toBe(70)->and($line['billable_days'])->toBe(40)->and($line['line_total'])->toEqual(80)->and($line['rti_serialized_unit_id'])->not->toBeNull();
});

test('a type billed on return is not charged while it is out', function (): void {
    $type = rtiKltType($this, ['code' => 'GB', 'billing_cycle' => 'on_return']);
    rtiDispatch($this, [['container_type_id' => $type['id'], 'quantity' => 10]], [], '2026-04-01')->assertCreated();

    expect(rtiPreview($this, '2026-04-01', '2026-06-30')['groups'])->toBe([]);

    rtiReturn($this, [['container_type_id' => $type['id'], 'quantity' => 10]], [], '2026-06-10')->assertCreated();
    expect(rtiPreview($this, '2026-06-01', '2026-06-30')['groups'][0]['lines'][0]['billable_days'])->toBe(60);
});

test('the billings are split per counterparty and currency', function (): void {
    $chf = rtiKltType($this, ['code' => 'KLTCH', 'currency' => 'CHF']);
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 10], ['container_type_id' => $chf['id'], 'quantity' => 10]], [], '2026-05-01')->assertCreated();

    $groups = rtiPreview($this, '2026-05-01', '2026-05-31')['groups'];

    expect(collect($groups)->pluck('currency')->sort()->values()->all())->toBe(['CHF', 'EUR']);
    expect(rtiGenerate($this, '2026-05-01', '2026-05-31'))->toHaveCount(2);
});

test('a billing is approved once and only an approved billing becomes an invoice', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();
    $billing = rtiGenerate($this, '2026-05-01', '2026-05-31')[0];

    $this->postJson(RTI_API.'/billings/'.$billing['id'].'/invoice')->assertStatus(422)->assertJsonPath('code', 'BILLING_NOT_APPROVED');
    $this->postJson(RTI_API.'/billings/'.$billing['id'].'/approve')->assertOk()->assertJsonPath('data.status', 'approved')->assertJsonPath('data.approved_by_user_id', (string) $this->actor->id);
    $this->postJson(RTI_API.'/billings/'.$billing['id'].'/approve')->assertStatus(422)->assertJsonPath('code', 'BILLING_NOT_DRAFT');
});

test('the approved billing is converted into a draft sales invoice of the customer', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();
    $billing = rtiGenerate($this, '2026-05-01', '2026-05-31')[0];
    $this->postJson(RTI_API.'/billings/'.$billing['id'].'/approve')->assertOk();

    $invoice = new SalesInvoice;
    $invoice->forceFill(['id' => '0198f5f0-0000-7000-8000-000000000001', 'invoice_number' => 'PRO-2026-0001']);
    $captured = [];
    $this->mock(InvoicingServiceInterface::class, function ($mock) use ($invoice, &$captured): void {
        $mock->shouldReceive('createInvoice')->once()->andReturnUsing(function (array $data, array $items) use ($invoice, &$captured): SalesInvoice {
            $captured = ['data' => $data, 'items' => $items];

            return $invoice;
        });
    });

    $this->postJson(RTI_API.'/billings/'.$billing['id'].'/invoice')->assertOk()
        ->assertJsonPath('data.status', 'invoiced')
        ->assertJsonPath('data.generated_invoice_id', '0198f5f0-0000-7000-8000-000000000001')
        ->assertJsonPath('data.generated_invoice_number', 'PRO-2026-0001');

    expect($captured['data']['contact_id'])->toBe((string) $this->customer->id)
        ->and($captured['data']['currency'])->toBe('EUR')
        ->and($captured['items'])->toHaveCount(1)
        ->and($captured['items'][0]['quantity'])->toEqual(2000)
        ->and($captured['items'][0]['unit_price'])->toEqual(0.5)
        ->and($captured['items'][0]['tax_rate'])->toEqual(22);

    $this->postJson(RTI_API.'/billings/'.$billing['id'].'/cancel')->assertStatus(422)->assertJsonPath('code', 'BILLING_NOT_CANCELLABLE');
});

test('declaring a serial unit lost closes the custody, retires the unit and prepares the buyout at the replacement price', function (): void {
    $ibc = rtiIbcType($this);
    $unit = rtiUnit($this, $ibc['id'], 'IBC-000001');
    rtiDispatch($this, [['unit' => 'IBC-000001']], [], '2026-05-01')->assertCreated();

    $billings = $this->postJson(RTI_API.'/movements/lost', ['movement_date' => '2026-06-10', 'items' => [['unit' => 'IBC-000001']]])->assertCreated()->json('data');

    expect($billings)->toHaveCount(1)
        ->and($billings[0]['billing_type'])->toBe('lost_asset_buyout')
        ->and($billings[0]['status'])->toBe('draft')
        ->and($billings[0]['total_amount'])->toEqual(900)
        ->and($billings[0]['lines'][0]['quantity'])->toEqual(1)
        ->and(rtiUnitStatus($this, $unit['id']))->toBe('lost_billed');

    rtiDispatch($this, [['unit' => 'IBC-000001']])->assertStatus(422)->assertJsonPath('code', 'BLOCKED_RETIRED');

    // The 40 days of custody up to the loss (10 beyond the free days, at 2.00) stay billable in the monthly run.
    $line = rtiPreview($this, '2026-06-01', '2026-06-30')['groups'][0]['lines'][0];
    expect($line['billable_days'])->toBe(10)->and($line['line_total'])->toEqual(20);
});

test('a quantity of pool items declared lost is bought out at the frozen replacement price and closes the oldest slices', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 50]], [], '2026-05-10')->assertCreated();

    $billings = $this->postJson(RTI_API.'/movements/lost', [
        'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'movement_date' => '2026-06-10', 'items' => [['container_type_id' => $this->klt['id'], 'quantity' => 120]],
    ])->assertCreated()->json('data');

    expect($billings[0]['total_amount'])->toEqual(1440);
    expect((float) RtiCustodyMovement::query()->where('movement_type', 'outbound_to_customer')->sum('remaining_open_quantity'))->toBe(30.0);
});

test('the monthly command prepares the drafts of the previous month and buys out what passed the threshold', function (): void {
    $this->postJson(RTI_API.'/rules', ['rti_container_type_id' => $this->klt['id'], 'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'free_days' => 10, 'daily_demurrage_rate' => 0.5, 'buyout_threshold_days' => 30])->assertCreated();
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-04-01')->assertCreated();

    $this->artisan('rti:calculate-monthly-demurrage', ['--period' => '2026-05', '--tenant' => (string) $this->tenant->id])->assertSuccessful();

    $types = RtiDemurrageBilling::query()->pluck('billing_type')->map(fn ($type) => $type->value)->sort()->values()->all();
    expect($types)->toBe(['lost_asset_buyout', 'monthly_demurrage_rental']);

    $buyout = RtiDemurrageBilling::query()->where('billing_type', 'lost_asset_buyout')->firstOrFail();
    expect($buyout->total_amount)->toBe(1200.0);

    // Run again: the loss is already billed and the rented days too.
    $this->artisan('rti:calculate-monthly-demurrage', ['--period' => '2026-05', '--tenant' => (string) $this->tenant->id])->assertSuccessful();
    expect(RtiDemurrageBilling::query()->where('billing_type', 'lost_asset_buyout')->count())->toBe(1);
});

test('a cancelled buyout is billed again by the next run', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 10]], [], '2026-05-01')->assertCreated();
    $billing = $this->postJson(RTI_API.'/movements/lost', ['counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'items' => [['container_type_id' => $this->klt['id'], 'quantity' => 10]]])->assertCreated()->json('data.0');
    $this->postJson(RTI_API.'/billings/'.$billing['id'].'/cancel')->assertOk();

    $this->artisan('rti:calculate-monthly-demurrage', ['--period' => '2026-05', '--tenant' => (string) $this->tenant->id])->assertSuccessful();

    expect(RtiDemurrageBilling::query()->where('billing_type', 'lost_asset_buyout')->where('status', 'draft')->count())->toBe(1);
});

test('the billings of another company are invisible', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->klt['id'], 'quantity' => 100]], [], '2026-05-01')->assertCreated();
    $billing = rtiGenerate($this, '2026-05-01', '2026-05-31')[0];
    $other = Tenant::create(['name' => 'Rti Beta', 'legal_name' => 'Rti Beta SA', 'country' => 'CH', 'default_currency' => 'CHF']);
    logisticsUser($other, 'admin');
    app(TenantContext::class)->setTenant($other);

    $this->getJson(RTI_API.'/billings/'.$billing['id'])->assertNotFound();
    $this->getJson(RTI_API.'/billings')->assertOk()->assertJsonCount(0, 'data');
    expect(rtiPreview($this, '2026-05-01', '2026-05-31')['groups'])->toBe([]);
});
