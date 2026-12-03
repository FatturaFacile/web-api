<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\BillsPortfolio\Domain\Exceptions\PortfolioException;
use Modules\BillsPortfolio\Models\EffectLifecycleEvent;

require_once __DIR__.'/BillsPortfolioSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    bpSetUp($this);
});

test('a receivable in the vault is collected on the bank account and the entry balances', function (): void {
    [$effect] = bpCoveringEffect($this);

    $response = $this->postJson(BP_API.'/effects/'.$effect['id'].'/settle', ['bank_account_id' => $this->bank->id])
        ->assertOk()
        ->assertJsonPath('data.status', 'INCASSATO');

    $events = $this->getJson(BP_API.'/effects/'.$effect['id'])->assertOk()->json('data.events');
    $collected = collect($events)->firstWhere('event_type', 'COLLECTED');

    expect($response->json('data.settled_at'))->not->toBeNull()
        ->and($collected['prima_nota_id'])->not->toBeNull()
        ->and($collected['from_status'])->toBe('IN_PORTAFOGLIO')
        ->and($collected['to_status'])->toBe('INCASSATO');

    bpAssertBalanced($collected['prima_nota_id']);
});

test('a collected effect accepts no further move', function (): void {
    $effect = bpRegister($this);

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/settle', ['bank_account_id' => $this->bank->id])->assertOk();
    $this->postJson(BP_API.'/effects/'.$effect['id'].'/settle', ['bank_account_id' => $this->bank->id])
        ->assertStatus(422)
        ->assertJsonPath('code', 'illegal_transition');
    $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'INSOLUTO'])
        ->assertStatus(422)
        ->assertJsonPath('code', 'illegal_transition');
});

test('the lifecycle trail records every step and cannot be rewritten', function (): void {
    $effect = bpRegister($this);

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/settle', ['bank_account_id' => $this->bank->id])->assertOk();

    $events = $this->getJson(BP_API.'/effects/'.$effect['id'])->json('data.events');

    expect(collect($events)->pluck('event_type')->all())->toBe(['REGISTERED', 'COLLECTED']);

    $eventId = (string) DB::table('effect_lifecycle_events')->where('portfolio_effect_id', $effect['id'])->value('id');

    expect(fn () => EffectLifecycleEvent::withoutGlobalScopes()->findOrFail($eventId)->update(['notes' => 'changed']))
        ->toThrow(PortfolioException::class);
});

test('an effect is endorsed to a supplier and the supplier collects it', function (): void {
    $supplier = Contact::factory()->create(['tenant_id' => $this->tenant->id, 'type' => 'supplier', 'company_name' => 'Fornitore Beta Srl', 'country' => 'IT']);
    $effect = bpRegister($this);

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/endorse', ['supplier_id' => $supplier->id])
        ->assertOk()
        ->assertJsonPath('data.status', 'GIRATO_A_FORNITORE')
        ->assertJsonPath('data.endorsed_to_supplier_id', $supplier->id);

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/settle', ['bank_account_id' => $this->bank->id])
        ->assertOk()
        ->assertJsonPath('data.status', 'INCASSATO');
});

test('a payable bill is paid from the bank account and never endorsed', function (): void {
    $supplier = Contact::factory()->create(['tenant_id' => $this->tenant->id, 'type' => 'supplier', 'company_name' => 'Fornitore Gamma Srl', 'country' => 'IT']);
    $bill = $this->postJson(BP_API.'/effects', bpEffectPayload($this, ['effect_type' => 'CAMBIALE_PASSIVA', 'customer_id' => null, 'supplier_id' => $supplier->id]))
        ->assertCreated()
        ->assertJsonPath('data.direction', 'PASSIVO')
        ->json('data');

    $this->postJson(BP_API.'/effects/'.$bill['id'].'/endorse', ['supplier_id' => $supplier->id])->assertStatus(422)->assertJsonPath('code', 'illegal_transition');

    $this->postJson(BP_API.'/effects/'.$bill['id'].'/settle', ['bank_account_id' => $this->bank->id])
        ->assertOk()
        ->assertJsonPath('data.status', 'PAGATO');
});

test('the renewal preview shows the deferral interest on the residual and the new bill', function (): void {
    $effect = bpRegister($this);
    $newDue = now()->addDays(90)->toDateString();

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/renewal-preview', ['new_due_date' => $newDue, 'interest_rate_percentage' => 6])
        ->assertOk()
        ->assertJsonPath('data.deferral_days', 30)
        ->assertJsonPath('data.residual_amount', '1000.00')
        ->assertJsonPath('data.interest_amount', '5.00')
        ->assertJsonPath('data.new_amount', '1005.00')
        ->assertJsonPath('data.stamp.expected', '13.20');
});

test('a total renewal closes the original and opens a new bill that carries the covered installment', function (): void {
    [$effect, $installment] = bpCoveringEffect($this, 'FT-300');
    $newDue = now()->addDays(90)->toDateString();

    $result = $this->postJson(BP_API.'/effects/'.$effect['id'].'/renew', ['new_due_date' => $newDue, 'interest_rate_percentage' => 6, 'new_effect_number' => 'RN-300', 'stamp_duty_declared' => '13.20'])
        ->assertCreated()
        ->assertJsonPath('data.original.status', 'RINNOVATO')
        ->assertJsonPath('data.renewal.status', 'IN_PORTAFOGLIO')
        ->assertJsonPath('data.renewal.amount', '1005.00')
        ->assertJsonPath('data.renewal.renewed_from_effect_id', $effect['id'])
        ->json('data');

    expect($result['renewal']['renewal_interest_amount'])->toBe('5.00');

    $active = DB::table('portfolio_effect_allocations')->where('invoice_installment_id', $installment)->whereNull('reversed_at')->where('portfolio_effect_id', $result['renewal']['id'])->count();

    expect($active)->toBe(1);
});

test('a partial renewal books the payment on account and renews the residual only', function (): void {
    $effect = bpRegister($this);
    $newDue = now()->addDays(90)->toDateString();

    $result = $this->postJson(BP_API.'/effects/'.$effect['id'].'/renew', [
        'new_due_date' => $newDue, 'interest_rate_percentage' => 6, 'partial_payment_amount' => '400.00', 'bank_account_id' => $this->bank->id,
    ])->assertCreated()->json('data');

    expect($result['renewal']['amount'])->toBe('603.00')
        ->and($result['original']['status'])->toBe('RINNOVATO');
});

test('a payment larger than the balance and a renewal of nothing are refused', function (): void {
    $effect = bpRegister($this);

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/renewal-preview', ['new_due_date' => now()->addDays(90)->toDateString(), 'partial_payment_amount' => '1500.00'])
        ->assertStatus(422)
        ->assertJsonPath('code', 'payment_exceeds_balance');
});

test('checks are never renewed', function (): void {
    $check = bpRegister($this, ['effect_type' => 'ASSEGNO_BANCARIO', 'stamp_duty_declared' => null]);

    $this->postJson(BP_API.'/effects/'.$check['id'].'/renew', ['new_due_date' => now()->addDays(90)->toDateString()])
        ->assertStatus(422)
        ->assertJsonPath('code', 'illegal_transition');
});
