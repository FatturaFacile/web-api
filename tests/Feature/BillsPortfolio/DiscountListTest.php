<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Facades\Storage;

require_once __DIR__.'/BillsPortfolioSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    bpSetUp($this);
});

/**
 * @return array{0: array<string, mixed>, 1: array<string, mixed>}
 */
function bpTwoBills(object $test): array
{
    return [bpRegister($test, ['amount' => '1000.00', 'stamp_duty_declared' => '12.00']), bpRegister($test, ['amount' => '2000.00', 'stamp_duty_declared' => '24.00'])];
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function bpListPayload(object $test, array $effects, array $overrides = []): array
{
    return array_merge([
        'list_type' => 'DISTINTA_SCONTO', 'company_bank_account_id' => $test->bank->id, 'effect_ids' => array_column($effects, 'id'),
        'presentation_date' => now()->toDateString(), 'discount_rate_percentage' => 6, 'value_days' => 0, 'commission_percentage' => 0.1, 'commission_fixed_per_effect' => 0,
    ], $overrides);
}

function bpCeiling(object $test, string $amount): void
{
    $test->putJson(BP_API.'/castelletto/'.$test->bank->id, ['fido_castelletto_sbf_sconto' => $amount])->assertOk();
}

test('the castelletto ceiling of a bank is set and the traffic light follows the utilisation', function (): void {
    bpCeiling($this, '5000.00');

    $this->getJson(BP_API.'/castelletto')
        ->assertOk()
        ->assertJsonPath('data.0.bank_account_id', $this->bank->id)
        ->assertJsonPath('data.0.ceiling_amount', '5000.00')
        ->assertJsonPath('data.0.used_amount', '0.00')
        ->assertJsonPath('data.0.available_amount', '5000.00')
        ->assertJsonPath('data.0.traffic_light', 'GREEN');
});

test('the quote of a discount list charges the interest on the nominal for the bank days and the commission', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);

    $this->postJson(BP_API.'/lists/quote', bpListPayload($this, $effects))
        ->assertOk()
        ->assertJsonPath('data.totals.nominal', '3000.00')
        ->assertJsonPath('data.totals.interest', '30.00')
        ->assertJsonPath('data.totals.commission', '3.00')
        ->assertJsonPath('data.totals.net', '2967.00')
        ->assertJsonPath('data.castelletto.fits', true);
});

test('the SBF list advances the advance percentage of the nominal only', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);

    $this->postJson(BP_API.'/lists/quote', bpListPayload($this, $effects, ['list_type' => 'DISTINTA_SBF', 'advance_percentage' => 80, 'commission_percentage' => 0]))
        ->assertOk()
        ->assertJsonPath('data.totals.exposure', '2400.00')
        ->assertJsonPath('data.totals.interest', '24.00')
        ->assertJsonPath('data.totals.net', '2376.00');
});

test('a presented discount list draws the castelletto, moves the effects to the bank and posts a balanced entry', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);

    $listId = (string) $this->postJson(BP_API.'/lists', bpListPayload($this, $effects))->assertCreated()->assertJsonPath('data.status', 'BOZZA')->json('data.id');

    $presented = $this->postJson(BP_API.'/lists/'.$listId.'/present')
        ->assertOk()
        ->assertJsonPath('data.status', 'PRESENTATA')
        ->assertJsonPath('data.effects_count', 2)
        ->json('data');

    bpAssertBalanced($presented['presentation_journal_entry_id']);

    $this->getJson(BP_API.'/effects/'.$effects[0]['id'])->assertOk()->assertJsonPath('data.status', 'PRESENTATO_ALLO_SCONTO')->assertJsonPath('data.current_list_id', $listId);
    $this->getJson(BP_API.'/castelletto')->assertOk()->assertJsonPath('data.0.used_amount', '3000.00')->assertJsonPath('data.0.available_amount', '2000.00');
});

test('a list that exceeds the available castelletto cannot be presented', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);
    $listId = (string) $this->postJson(BP_API.'/lists', bpListPayload($this, $effects))->assertCreated()->json('data.id');

    bpCeiling($this, '2000.00');

    $this->postJson(BP_API.'/lists/'.$listId.'/present')->assertStatus(422)->assertJsonPath('code', 'castelletto_exceeded');
    $this->postJson(BP_API.'/lists/quote', bpListPayload($this, $effects))->assertOk()->assertJsonPath('data.castelletto.fits', false);
});

test('the ceiling cannot drop below what is in use', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);
    $listId = (string) $this->postJson(BP_API.'/lists', bpListPayload($this, $effects))->assertCreated()->json('data.id');
    $this->postJson(BP_API.'/lists/'.$listId.'/present')->assertOk();

    $this->putJson(BP_API.'/castelletto/'.$this->bank->id, ['fido_castelletto_sbf_sconto' => '1000.00'])->assertStatus(422)->assertJsonPath('code', 'ceiling_below_utilization');
});

test('the bank credit is recorded and the settlement at maturity collects the effects and releases the castelletto', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);
    $listId = (string) $this->postJson(BP_API.'/lists', bpListPayload($this, $effects))->assertCreated()->json('data.id');
    $this->postJson(BP_API.'/lists/'.$listId.'/present')->assertOk();

    $this->postJson(BP_API.'/lists/'.$listId.'/credit', [])->assertOk()->assertJsonPath('data.status', 'ACCREDITATA');

    $settled = $this->postJson(BP_API.'/lists/'.$listId.'/settle', ['settled_at' => now()->addDays(60)->toDateString()])
        ->assertOk()
        ->assertJsonPath('data.status', 'CHIUSA')
        ->json('data');

    bpAssertBalanced($settled['settlement_journal_entry_id']);

    $this->getJson(BP_API.'/effects/'.$effects[1]['id'])->assertOk()->assertJsonPath('data.status', 'INCASSATO');
    $this->getJson(BP_API.'/castelletto')->assertOk()->assertJsonPath('data.0.used_amount', '0.00');
});

test('only a draft list is deleted and an effect joins one list at a time', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);
    $listId = (string) $this->postJson(BP_API.'/lists', bpListPayload($this, $effects))->assertCreated()->json('data.id');

    $this->postJson(BP_API.'/lists', bpListPayload($this, [$effects[0]]))->assertStatus(422)->assertJsonPath('code', 'effect_in_other_list');

    $this->postJson(BP_API.'/lists/'.$listId.'/present')->assertOk();
    $this->deleteJson(BP_API.'/lists/'.$listId)->assertStatus(422)->assertJsonPath('code', 'list_not_draft');
});

test('a draft list is deleted and frees its effects', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);
    $listId = (string) $this->postJson(BP_API.'/lists', bpListPayload($this, $effects))->assertCreated()->json('data.id');

    $this->deleteJson(BP_API.'/lists/'.$listId)->assertOk();
    $this->getJson(BP_API.'/effects/'.$effects[0]['id'])->assertOk()->assertJsonPath('data.current_list_id', null);
});

test('checks go into a deposit list, bills do not, and cheques are never discounted', function (): void {
    $check = bpRegister($this, ['effect_type' => 'ASSEGNO_BANCARIO', 'amount' => '800.00', 'stamp_duty_declared' => null]);
    $bill = bpRegister($this);

    $this->postJson(BP_API.'/check-deposits', ['company_bank_account_id' => $this->bank->id, 'effect_ids' => [$bill['id']], 'presentation_date' => now()->toDateString(), 'value_days' => 2])
        ->assertStatus(422)
        ->assertJsonPath('code', 'effect_type_not_accepted');

    $this->postJson(BP_API.'/lists', bpListPayload($this, [$check]))->assertStatus(422)->assertJsonPath('code', 'effect_type_not_accepted');

    $deposit = $this->postJson(BP_API.'/check-deposits', ['company_bank_account_id' => $this->bank->id, 'effect_ids' => [$check['id']], 'presentation_date' => now()->toDateString(), 'value_days' => 2])
        ->assertCreated()
        ->assertJsonPath('data.list_type', 'DISTINTA_VERSAMENTO_ASSEGNI')
        ->json('data');

    expect($deposit['value_date'])->toBe(now()->addDays(2)->toDateString());

    $this->getJson(BP_API.'/effects/'.$check['id'])->assertOk()->assertJsonPath('data.status', 'VERSATO_IN_BANCA');
    $this->postJson(BP_API.'/lists/'.$deposit['id'].'/settle', [])->assertStatus(422)->assertJsonPath('code', 'value_date_not_reached');
    $this->postJson(BP_API.'/lists/'.$deposit['id'].'/settle', ['settled_at' => now()->addDays(2)->toDateString()])->assertOk()->assertJsonPath('data.status', 'CHIUSA');
    $this->getJson(BP_API.'/effects/'.$check['id'])->assertOk()->assertJsonPath('data.status', 'INCASSATO');
});

test('the list is printed as a PDF and exported as CSV', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);
    $listId = (string) $this->postJson(BP_API.'/lists', bpListPayload($this, $effects))->assertCreated()->json('data.id');

    $this->get(BP_API.'/lists/'.$listId.'/pdf')->assertOk()->assertHeader('Content-Type', 'application/pdf');
    $this->get(BP_API.'/lists/'.$listId.'/export')->assertOk();
});

test('the lists of another company are invisible', function (): void {
    bpCeiling($this, '5000.00');
    $effects = bpTwoBills($this);
    $listId = (string) $this->postJson(BP_API.'/lists', bpListPayload($this, $effects))->assertCreated()->json('data.id');

    treasuryActor($this, 'accountant', $this->otherTenant);

    $this->getJson(BP_API.'/lists/'.$listId)->assertNotFound();
    $this->getJson(BP_API.'/lists')->assertOk()->assertJsonCount(0, 'data');
});
