<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\Invoicing\Models\CustomerCreditProfile;

require_once __DIR__.'/BillsPortfolioSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    bpSetUp($this);
});

/**
 * An effect covering an installment, endorsed to a supplier so that it can come back.
 *
 * @return array{0: array<string, mixed>, 1: string}
 */
function bpEndorsedEffect(object $test, string $invoice = 'FT-500'): array
{
    [$effect, $installment] = bpCoveringEffect($test, $invoice);
    $supplier = Contact::factory()->create(['tenant_id' => $test->tenant->id, 'type' => 'supplier', 'company_name' => 'Fornitore '.$invoice, 'country' => 'IT']);

    $test->postJson(BP_API.'/effects/'.$effect['id'].'/endorse', ['supplier_id' => $supplier->id])->assertOk();

    return [$effect, $installment];
}

test('the return preview shows the entry, the reopened installments and the credit block without posting anything', function (): void {
    [$effect, $installment] = bpEndorsedEffect($this);

    $preview = $this->postJson(BP_API.'/effects/'.$effect['id'].'/return-preview', ['kind' => 'INSOLUTO', 'bank_fees_amount' => '10.00', 'default_interest_amount' => '2.50'])
        ->assertOk()
        ->assertJsonPath('data.to_status', 'INSOLUTO')
        ->assertJsonPath('data.credit_block', true)
        ->assertJsonPath('data.accounting.balanced', true)
        ->assertJsonPath('data.reopened_installments.0.installment_id', $installment)
        ->json('data');

    expect($preview['total_recharged_amount'])->toBe('12.50');

    $this->getJson(BP_API.'/effects/'.$effect['id'])->assertOk()->assertJsonPath('data.status', 'GIRATO_A_FORNITORE');
    expect(DB::table('protest_dossiers')->count())->toBe(0);
});

test('an unpaid effect opens a case, reopens the installment, charges the costs and blocks the customer credit', function (): void {
    [$effect, $installment] = bpEndorsedEffect($this);

    $dossier = $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', [
        'kind' => 'INSOLUTO', 'reason_code' => 'AM04', 'bank_fees_amount' => '10.00', 'default_interest_amount' => '2.50',
    ])->assertCreated()
        ->assertJsonPath('data.kind', 'INSOLUTO')
        ->assertJsonPath('data.recovery_status', 'APERTO')
        ->assertJsonPath('data.credit_block_applied', true)
        ->json('data');

    expect($dossier['total_recharged_amount'])->toBe('12.50')
        ->and($dossier['case_number'])->not->toBe('')
        ->and($dossier['reopened_installment_ids'])->toHaveCount(1);

    bpAssertBalanced($dossier['journal_entry_id']);

    $this->getJson(BP_API.'/effects/'.$effect['id'])->assertOk()->assertJsonPath('data.status', 'INSOLUTO');

    expect(DB::table('collection_reopened_installments')->where('invoice_installment_id', $installment)->count())->toBe(1)
        ->and(CustomerCreditProfile::withoutGlobalScopes()->where('customer_id', $this->customer->id)->value('is_credit_hold'))->toBeTrue();
});

test('a protest after the unpaid adds the protest fees outside VAT and keeps the block', function (): void {
    [$effect] = bpEndorsedEffect($this);

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'INSOLUTO'])->assertCreated();

    $protest = $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'PROTESTATO', 'protest_fees_amount' => '25.00', 'notary_name' => 'Notaio Rossi', 'bank_fees_amount' => '5.00'])
        ->assertCreated()
        ->assertJsonPath('data.kind', 'PROTESTATO')
        ->assertJsonPath('data.fees_vat_exempt', true)
        ->assertJsonPath('data.credit_block_applied', true)
        ->json('data');

    expect($protest['total_recharged_amount'])->toBe('30.00');
    bpAssertBalanced($protest['journal_entry_id']);

    $this->getJson(BP_API.'/effects/'.$effect['id'])->assertOk()->assertJsonPath('data.status', 'PROTESTATO')->assertJsonCount(2, 'data.dossiers');
});

test('a recall carries no costs and does not block the customer', function (): void {
    [$effect] = bpEndorsedEffect($this);

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'RICHIAMO', 'protest_fees_amount' => '5.00'])
        ->assertStatus(422)
        ->assertJsonPath('code', 'recall_has_no_protest_costs');

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'RICHIAMO'])
        ->assertCreated()
        ->assertJsonPath('data.credit_block_applied', false);

    $this->getJson(BP_API.'/effects/'.$effect['id'])->assertOk()->assertJsonPath('data.status', 'RICHIAMATO');
    expect(CustomerCreditProfile::withoutGlobalScopes()->where('customer_id', $this->customer->id)->where('is_credit_hold', true)->exists())->toBeFalse();
});

test('protest fees need a protest', function (): void {
    [$effect] = bpEndorsedEffect($this);

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'INSOLUTO', 'protest_fees_amount' => '25.00'])
        ->assertStatus(422)
        ->assertJsonPath('code', 'protest_fees_require_protest');
});

test('an effect in the vault cannot be found unpaid', function (): void {
    $effect = bpRegister($this);

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'INSOLUTO'])->assertStatus(422)->assertJsonPath('code', 'illegal_transition');
});

test('an unpaid discounted effect releases the castelletto and the money received later closes the reopened receivable', function (): void {
    $this->putJson(BP_API.'/castelletto/'.$this->bank->id, ['fido_castelletto_sbf_sconto' => '5000.00'])->assertOk();
    [$effect] = bpCoveringEffect($this, 'FT-501');

    $listId = (string) $this->postJson(BP_API.'/lists', [
        'list_type' => 'DISTINTA_SCONTO', 'company_bank_account_id' => $this->bank->id, 'effect_ids' => [$effect['id']], 'presentation_date' => now()->toDateString(),
        'discount_rate_percentage' => 6, 'value_days' => 0,
    ])->assertCreated()->json('data.id');
    $this->postJson(BP_API.'/lists/'.$listId.'/present')->assertOk();
    $this->getJson(BP_API.'/castelletto')->assertOk()->assertJsonPath('data.0.used_amount', '1000.00');

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'INSOLUTO', 'bank_fees_amount' => '8.00'])->assertCreated();

    $this->getJson(BP_API.'/castelletto')->assertOk()->assertJsonPath('data.0.used_amount', '0.00');

    $this->postJson(BP_API.'/effects/'.$effect['id'].'/settle', ['bank_account_id' => $this->bank->id])
        ->assertOk()
        ->assertJsonPath('data.status', 'INCASSATO');
});

test('the costs are recharged to the customer once through a penalty debit note', function (): void {
    [$effect] = bpEndorsedEffect($this);
    $dossierId = (string) $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'INSOLUTO', 'bank_fees_amount' => '10.00'])->assertCreated()->json('data.id');

    $recharged = $this->postJson(BP_API.'/dossiers/'.$dossierId.'/recharge')
        ->assertOk()
        ->assertJsonPath('data.recovery_status', 'RIADDEBITATO')
        ->json('data');

    expect($recharged['penalty_debit_note_id'])->not->toBeNull();

    $this->postJson(BP_API.'/dossiers/'.$dossierId.'/recharge')->assertStatus(422)->assertJsonPath('code', 'recovery_transition_not_allowed');
});

test('a case without costs has nothing to recharge', function (): void {
    [$effect] = bpEndorsedEffect($this);
    $dossierId = (string) $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'INSOLUTO'])->assertCreated()->json('data.id');

    $this->postJson(BP_API.'/dossiers/'.$dossierId.'/recharge')->assertStatus(422)->assertJsonPath('code', 'nothing_to_recharge');
});

test('the recovery status follows its flow and a closed case does not reopen', function (): void {
    [$effect] = bpEndorsedEffect($this);
    $dossierId = (string) $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'INSOLUTO'])->assertCreated()->json('data.id');

    $this->putJson(BP_API.'/dossiers/'.$dossierId, ['recovery_status' => 'IN_RECUPERO_LEGALE', 'notes' => 'Lawyer appointed'])
        ->assertOk()
        ->assertJsonPath('data.recovery_status', 'IN_RECUPERO_LEGALE')
        ->assertJsonPath('data.notes', 'Lawyer appointed');

    $this->putJson(BP_API.'/dossiers/'.$dossierId, ['recovery_status' => 'CHIUSO'])->assertOk()->assertJsonPath('data.recovery_status', 'CHIUSO');
    $this->putJson(BP_API.'/dossiers/'.$dossierId, ['recovery_status' => 'APERTO'])->assertStatus(422)->assertJsonPath('code', 'recovery_transition_not_allowed');
});

test('the cases are listed with their summary and stay inside the company', function (): void {
    [$effect] = bpEndorsedEffect($this);
    $this->postJson(BP_API.'/effects/'.$effect['id'].'/return', ['kind' => 'INSOLUTO'])->assertCreated();

    $this->getJson(BP_API.'/dossiers?kind=INSOLUTO')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson(BP_API.'/dashboard')->assertOk()->assertJsonPath('data.cases.open_cases', 1)->assertJsonPath('data.dishonored_protested.count', 1);

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(BP_API.'/dossiers')->assertOk()->assertJsonCount(0, 'data');
});
