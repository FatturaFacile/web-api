<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Modules\ReturnableTransportItems\Models\RtiDemurrageBilling;
use Modules\ReturnableTransportItems\Models\RtiDepositEntry;

require_once __DIR__.'/RtiSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    rtiSetUp($this);
    // An EPAL EUR 1 pallet, pool tracked, 25.00 deposit and 60.00 replacement value per piece.
    $this->epal = rtiType($this, [
        'code' => 'EPAL1',
        'name' => 'EPAL EUR 1',
        'category' => 'epal_eur1',
        'replacement_value' => 60,
        'deposit_amount' => 25,
        'default_free_days' => 10,
        'default_daily_demurrage_rate' => 0.5,
    ]);
});

/**
 * @return list<array<string, mixed>>
 */
function rtiDeposits(object $test, string $query = ''): array
{
    return $test->getJson(RTI_API.'/deposits'.$query)->assertOk()->json('data');
}

test('the EPAL pallet categories and the deposit of the type are accepted and returned', function (): void {
    expect($this->epal['category'])->toBe('epal_eur1')
        ->and($this->epal['deposit_amount'])->toEqual(25);

    foreach (['epal_eur2', 'epal_eur3', 'epal_eur6', 'stillage'] as $category) {
        rtiType($this, ['code' => strtoupper($category), 'category' => $category])['category'];
    }

    $this->postJson(RTI_API.'/container-types', ['code' => 'BAD1', 'name' => 'Bad', 'category' => 'epal_eur9', 'tracking_mode' => 'pool_quantitative'])->assertStatus(422)->assertJsonValidationErrors('category');
    $this->putJson(RTI_API.'/container-types/'.$this->epal['id'], ['deposit_amount' => 30])->assertOk()->assertJsonPath('data.deposit_amount', 30);
});

test('a dispatch charges the deposit with the regime of the Italian company (art. 15 DPR 633/72, nature N1, no VAT)', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->epal['id'], 'quantity' => 10]], [], '2026-05-01')->assertCreated();

    $entries = rtiDeposits($this);

    expect($entries)->toHaveCount(1)
        ->and($entries[0]['entry_type'])->toBe('charge')
        ->and($entries[0]['quantity'])->toEqual(10)
        ->and($entries[0]['amount'])->toEqual(250)
        ->and($entries[0]['vat_regime'])->toBe('IT_ART_15_N1')
        ->and($entries[0]['vat_nature'])->toBe('N1')
        ->and($entries[0]['vat_rate'])->toEqual(0)
        ->and($entries[0]['vat_amount'])->toEqual(0)
        ->and($entries[0]['counterparty_id'])->toBe((string) $this->customer->id)
        ->and($entries[0]['container_type']['code'])->toBe('EPAL1');
});

test('a type without deposit charges nothing', function (): void {
    $plain = rtiKltType($this);
    rtiDispatch($this, [['container_type_id' => $plain['id'], 'quantity' => 5]], [], '2026-05-01')->assertCreated();

    expect(rtiDeposits($this))->toBe([]);
});

test('a return refunds the deposit oldest charge first and the balance shows what is still held', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->epal['id'], 'quantity' => 10]], [], '2026-05-01')->assertCreated();
    rtiDispatch($this, [['container_type_id' => $this->epal['id'], 'quantity' => 5]], [], '2026-05-10')->assertCreated();
    rtiReturn($this, [['container_type_id' => $this->epal['id'], 'quantity' => 12]], [], '2026-06-01')->assertCreated();

    $refunds = rtiDeposits($this, '?entry_type=refund');
    $quantities = collect($refunds)->sortBy('entry_date')->pluck('quantity')->map(fn ($q) => (float) $q)->all();

    expect($refunds)->toHaveCount(2)
        ->and($quantities)->toBe([10.0, 2.0])
        ->and(collect($refunds)->sum('amount'))->toEqual(300)
        ->and(collect($refunds)->every(fn (array $row): bool => $row['settles_entry_id'] !== null && $row['vat_nature'] === 'N1'))->toBeTrue();

    $balance = $this->getJson(RTI_API.'/deposits/balances')->assertOk()->json('data');

    expect($balance)->toHaveCount(1)
        ->and($balance[0]['charged_amount'])->toEqual(375)
        ->and($balance[0]['refunded_amount'])->toEqual(300)
        ->and($balance[0]['open_amount'])->toEqual(75)
        ->and($balance[0]['open_quantity'])->toEqual(3)
        ->and($balance[0]['counterparty_name'])->toBe('Cliente Alfa')
        ->and($balance[0]['container_type_code'])->toBe('EPAL1');
});

test('a return larger than the open deposits refunds only what was charged', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->epal['id'], 'quantity' => 4]], [], '2026-05-01')->assertCreated();
    rtiReturn($this, [['container_type_id' => $this->epal['id'], 'quantity' => 4]], [], '2026-05-20')->assertCreated();

    $balance = $this->getJson(RTI_API.'/deposits/balances')->json('data');

    expect($balance[0]['open_amount'])->toEqual(0)
        ->and($balance[0]['open_quantity'])->toEqual(0)
        ->and(RtiDepositEntry::query()->where('entry_type', 'refund')->count())->toBe(1);
});

test('containers declared lost forfeit the deposit at the ordinary VAT rate and the buyout deducts it without VAT', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->epal['id'], 'quantity' => 10]], [], '2026-05-01')->assertCreated();

    $billings = $this->postJson(RTI_API.'/movements/lost', [
        'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'movement_date' => '2026-06-10',
        'items' => [['container_type_id' => $this->epal['id'], 'quantity' => 4]],
    ])->assertCreated()->json('data');

    $forfeit = rtiDeposits($this, '?entry_type=forfeit')[0];

    expect($forfeit['amount'])->toEqual(100)
        ->and($forfeit['vat_rate'])->toEqual(22)
        ->and($forfeit['vat_amount'])->toEqual(22)
        ->and($forfeit['vat_nature'])->toBeNull()
        ->and($forfeit['billing_id'])->toBe($billings[0]['id']);

    // The replacement price (4 x 60.00) is taxed at the rate of the regime; the deposit already paid comes off without VAT.
    $billing = $this->getJson(RTI_API.'/billings/'.$billings[0]['id'])->assertOk()->json('data');
    $totals = collect($billing['lines'])->map(fn (array $line): float => (float) $line['line_total'])->sort()->values()->all();

    expect((float) $billing['tax_rate'])->toBe(22.0)
        ->and($totals)->toBe([-100.0, 240.0])
        ->and((float) $billing['total_amount'])->toBe(140.0);

    $balance = $this->getJson(RTI_API.'/deposits/balances')->json('data')[0];
    expect($balance['forfeited_amount'])->toEqual(100)->and($balance['open_amount'])->toEqual(150);
});

test('cancelling the buyout frees the forfeited deposit for the next buyout', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->epal['id'], 'quantity' => 10]], [], '2026-05-01')->assertCreated();
    $billing = $this->postJson(RTI_API.'/movements/lost', [
        'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'movement_date' => '2026-06-10',
        'items' => [['container_type_id' => $this->epal['id'], 'quantity' => 2]],
    ])->assertCreated()->json('data.0');

    $this->postJson(RTI_API.'/billings/'.$billing['id'].'/cancel')->assertOk();

    expect(RtiDepositEntry::query()->where('entry_type', 'forfeit')->value('billing_id'))->toBeNull()
        ->and(RtiDemurrageBilling::query()->where('status', 'cancelled')->count())->toBe(1);
});

test('a Swiss company gets the art. 18 LIVA regime without an SDI nature and the Swiss rate', function (): void {
    $this->tenant->update(['country' => 'CH', 'default_currency' => 'CHF']);
    app(TenantContext::class)->setTenant($this->tenant->refresh());

    rtiDispatch($this, [['container_type_id' => $this->epal['id'], 'quantity' => 2]], [], '2026-05-01')->assertCreated();
    $charge = rtiDeposits($this)[0];

    expect($charge['vat_regime'])->toBe('CH_ART_18_LIVA_INFO04')
        ->and($charge['vat_nature'])->toBeNull();

    $billing = $this->postJson(RTI_API.'/movements/lost', [
        'counterparty_type' => 'customer', 'counterparty_id' => (string) $this->customer->id, 'movement_date' => '2026-06-10',
        'items' => [['container_type_id' => $this->epal['id'], 'quantity' => 2]],
    ])->assertCreated()->json('data.0');

    expect((float) $billing['tax_rate'])->toBe(8.1);
});

test('the deposits of another company are invisible and the filters are validated', function (): void {
    rtiDispatch($this, [['container_type_id' => $this->epal['id'], 'quantity' => 3]], [], '2026-05-01')->assertCreated();
    $this->getJson(RTI_API.'/deposits?entry_type=bogus')->assertStatus(422)->assertJsonValidationErrors('entry_type');

    $other = Tenant::create(['name' => 'Rti Gamma', 'legal_name' => 'Rti Gamma Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    logisticsUser($other, 'admin');
    app(TenantContext::class)->setTenant($other);

    expect(rtiDeposits($this))->toBe([])
        ->and($this->getJson(RTI_API.'/deposits/balances')->json('data'))->toBe([]);
});
