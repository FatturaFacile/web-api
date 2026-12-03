<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use Modules\CollectionRemittances\Models\CollectionRemittanceItem;

require_once __DIR__.'/CollectionSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    crfSetUp($this);
});

/**
 * A Ri.Ba. batch with one installment; returns [batch id, item id].
 *
 * @return array{0: string, 1: string}
 */
function crfRibaBatch(object $test, string $number = 'FT-200', string $amount = '300.00'): array
{
    [$installment] = crfInvoice($test, $number, [[now()->addDays(10)->toDateString(), $amount]]);
    $batchId = (string) $test->postJson(CRF_API.'/remittances', crfRemittancePayload($test, [$installment]))->assertCreated()->json('data.id');

    return [$batchId, (string) CollectionRemittanceItem::query()->where('batch_id', $batchId)->firstOrFail()->id];
}

test('a manual unpaid reopens the installment, charges the bank costs, drafts the penalty note and lowers the rating', function (): void {
    [$batchId, $itemId] = crfRibaBatch($this);

    $this->postJson(CRF_API.'/unpaids/process', ['entries' => [['item_id' => $itemId, 'reason_code' => '01', 'reason_source' => 'CBI', 'bank_charges' => 5, 'penalty_rebill' => 8]]])
        ->assertOk()
        ->assertJsonPath('data.processed', 1);

    $item = CollectionRemittanceItem::query()->findOrFail($itemId);

    expect($item->status->value)->toBe('UNPAID')
        ->and(DB::table('collection_reopened_installments')->count())->toBe(1)
        ->and(DB::table('collection_penalty_debit_notes')->first()->number)->toMatch('/^ND-\d{4}-000001$/')
        ->and((int) DB::table('customer_collection_ratings')->value('score'))->toBe(90)
        ->and(treasuryPostings('collection_unpaid', $itemId))->not->toBeEmpty();

    $this->getJson(CRF_API.'/unpaids/dashboard')->assertOk()->assertJsonPath('data.summary.total_unpaids', 1);

    // The reopened installment is eligible again.
    $this->getJson(CRF_API.'/eligible-installments?batch_type=CBI_RIBA&bank_account_id='.$this->bank->id)->assertOk()->assertJsonCount(1, 'data');
});

test('the preview matches the entries without writing anything', function (): void {
    [, $itemId] = crfRibaBatch($this);

    $this->postJson(CRF_API.'/unpaids/process', ['preview' => true, 'entries' => [['item_id' => $itemId, 'reason_code' => '01', 'reason_source' => 'CBI']]])->assertOk();

    expect(CollectionRemittanceItem::query()->findOrFail($itemId)->status->value)->not->toBe('UNPAID')
        ->and(DB::table('collection_unpaid_returns')->count())->toBe(0);
});

test('processing the same unpaid twice does not duplicate postings or penalties', function (): void {
    [, $itemId] = crfRibaBatch($this);
    $entry = ['entries' => [['item_id' => $itemId, 'reason_code' => '01', 'reason_source' => 'CBI']]];

    $this->postJson(CRF_API.'/unpaids/process', $entry)->assertOk();
    $this->postJson(CRF_API.'/unpaids/process', $entry)->assertOk()->assertJsonPath('data.processed', 0);

    expect(DB::table('collection_unpaid_returns')->count())->toBe(1)
        ->and(DB::table('collection_penalty_debit_notes')->count())->toBe(1);
});

test('a camt.054 return file is matched by end-to-end id', function (): void {
    [, $itemId] = crfRibaBatch($this, 'FT-201', '100.00');
    $e2e = (string) CollectionRemittanceItem::query()->findOrFail($itemId)->end_to_end_id;
    $camt = '<?xml version="1.0"?><Document xmlns="urn:iso:std:iso:20022:tech:xsd:camt.054.001.08"><BkToCstmrDbtCdtNtfctn><Ntfctn><Ntry><Amt Ccy="EUR">100.00</Amt><Sts>BOOK</Sts>'
        .'<NtryDtls><TxDtls><Refs><EndToEndId>'.$e2e.'</EndToEndId></Refs><Amt Ccy="EUR">100.00</Amt><RtrInf><Rsn><Cd>AM04</Cd></Rsn></RtrInf></TxDtls></NtryDtls></Ntry></Ntfctn></BkToCstmrDbtCdtNtfctn></Document>';

    $this->postJson(CRF_API.'/unpaids/process', ['format' => 'camt054', 'file' => UploadedFile::fake()->createWithContent('return.xml', $camt)])->assertOk()->assertJsonPath('data.processed', 1);

    expect(CollectionRemittanceItem::query()->findOrFail($itemId)->status->value)->toBe('UNPAID');
});

test('the third unpaid of a customer blocks it and a pro-soluto item cannot be returned', function (): void {
    foreach (['FT-210', 'FT-211', 'FT-212'] as $number) {
        [, $itemId] = crfRibaBatch($this, $number, '50.00');
        $this->postJson(CRF_API.'/unpaids/process', ['entries' => [['item_id' => $itemId, 'reason_code' => '01', 'reason_source' => 'CBI']]])->assertOk();
    }

    expect(DB::table('customer_collection_ratings')->value('risk_status'))->toBe('BLOCKED');

    [$batchId] = crfRibaBatch($this, 'FT-213', '50.00');
    CollectionRemittanceBatch::query()->whereKey($batchId)->update(['accounting_mode' => 'PRO_SOLUTO']);

    $this->postJson(CRF_API.'/unpaids/process', ['entries' => [['item_id' => CollectionRemittanceItem::query()->where('batch_id', $batchId)->value('id'), 'reason_code' => '01', 'reason_source' => 'CBI']]])
        ->assertStatus(422);
});
