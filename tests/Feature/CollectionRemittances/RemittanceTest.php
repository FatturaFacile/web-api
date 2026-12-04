<?php

declare(strict_types=1);

use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\Storage;
use Modules\CollectionRemittances\Models\BankCreditLine;
use Modules\CollectionRemittances\Models\CollectionRemittanceBatch;
use Modules\CollectionRemittances\Models\DirectDebitMandate;

require_once __DIR__.'/CollectionSupport.php';

uses(RefreshDatabase::class);

beforeEach(function (): void {
    Storage::fake('local');
    crfSetUp($this);
});

test('a Ri.Ba. batch after collection moves the receivable to the transitory account, stores the CBI file and blocks the installments from a second remittance', function (): void {
    [$first, $second] = crfInvoice($this, 'FT-001', [[now()->addDays(30)->toDateString(), '600.00'], [now()->addDays(60)->toDateString(), '400.00']]);

    $batchId = $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$first, $second]))->assertCreated()
        ->assertJsonPath('data.batch_number', 1)
        ->assertJsonPath('data.status', 'FILE_GENERATED')
        ->assertJsonPath('data.accounting_mode', 'AFTER_COLLECTION')
        ->assertJsonPath('data.total_amount', '1000.00')
        ->assertJsonPath('data.files.main', true)
        ->json('data.id');

    $batch = CollectionRemittanceBatch::query()->findOrFail($batchId);

    expect(treasuryPostings('collection_remittance', $batchId))->toBe([['1250', '1000.00', '0.00'], ['1200', '0.00', '1000.00']])
        ->and($batch->presentation_journal_entry_id)->not->toBeNull();

    $file = $this->get(CRF_API.'/remittances/'.$batchId.'/download')->assertOk()->getContent();
    $rows = preg_split('/\r\n/', rtrim((string) $file, "\r\n"));

    expect(substr($rows[0], 1, 2))->toBe('IB')
        ->and(substr((string) end($rows), 1, 2))->toBe('EF')
        ->and(array_unique(array_map('strlen', $rows)))->toBe([120]);

    $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$first]))->assertStatus(422)->assertJsonPath('code', 'installment_not_eligible');
    $this->getJson(CRF_API.'/eligible-installments?batch_type=CBI_RIBA&bank_account_id='.$this->bank->id)->assertOk()->assertJsonCount(0, 'data');
});

test('a receivable of a customer without ABI and CAB cannot go into a Ri.Ba. batch', function (): void {
    $this->customer->update(['iban' => CRF_IBAN_DE]);
    [$installment] = crfInvoice($this, 'FT-002', [[now()->addDays(30)->toDateString(), '100.00']]);

    $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$installment]))->assertStatus(422)
        ->assertJsonPath('code', 'remittance_validation_failed')
        ->assertJsonPath('context.errors.'.$installment.'.0', 'missing_debtor_bank_coordinates');

    expect(CollectionRemittanceBatch::query()->count())->toBe(0);
});

test('a SBF batch draws the advance on the castelletto, opens the advance account and refuses what exceeds the granted limit', function (): void {
    $this->postJson(CRF_API.'/credit-lines', crfCreditLinePayload($this))->assertCreated()->assertJsonPath('data.available_amount', '1000.00');
    [$small, $big] = crfInvoice($this, 'FT-003', [[now()->addDays(30)->toDateString(), '500.00'], [now()->addDays(40)->toDateString(), '700.00']]);

    $batchId = $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$small], ['accounting_mode' => 'SUBJECT_TO_COLLECTION']))->assertCreated()
        ->assertJsonPath('data.advance_amount', '400.00')
        ->assertJsonPath('data.accounting_mode', 'SUBJECT_TO_COLLECTION')
        ->json('data.id');

    $line = BankCreditLine::query()->firstOrFail();

    expect((string) $line->utilized_amount)->toBe('400.00')
        ->and((string) $line->available_amount)->toBe('600.00')
        ->and(treasuryPostings('collection_remittance', $batchId))->toBe([
            ['1260', '500.00', '0.00'], ['1200', '0.00', '500.00'], ['1001', '400.00', '0.00'], ['2250', '0.00', '400.00'],
        ]);

    // 700 x 80% = 560 does not fit in the 600 left of the 1000 granted... it does; 700 + another 700 would not.
    $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$big], ['accounting_mode' => 'SUBJECT_TO_COLLECTION', 'advance_percentage' => 100]))->assertStatus(422)
        ->assertJsonPath('code', 'credit_line_exceeded');

    expect((string) BankCreditLine::query()->firstOrFail()->utilized_amount)->toBe('400.00')
        ->and(CollectionRemittanceBatch::query()->count())->toBe(1);

    $dashboard = $this->getJson(CRF_API.'/credit-lines/dashboard')->assertOk()->json('data.0');

    expect($dashboard['lines'][0]['utilization_percentage'])->toBe(40.0)
        ->and($dashboard['lines'][0]['traffic_light'])->toBe('GREEN')
        ->and($dashboard['active_batches'])->toHaveCount(1);
});

test('the simulation shows the advance, the interest and the traffic light of the castelletto without writing', function (): void {
    $this->postJson(CRF_API.'/credit-lines', crfCreditLinePayload($this, ['granted_limit_amount' => 1000]))->assertCreated();
    [$installment] = crfInvoice($this, 'FT-004', [[now()->addDays(63)->toDateString(), '1000.00']]);

    $response = $this->postJson(CRF_API.'/remittances/simulate', crfRemittancePayload($this, [$installment], ['accounting_mode' => 'SUBJECT_TO_COLLECTION', 'advance_percentage' => 95]))->assertOk()
        ->assertJsonPath('data.advance_amount', '950.00')
        ->assertJsonPath('data.credit_line.utilized_after', '950.00')
        ->assertJsonPath('data.credit_line.traffic_light', 'RED')
        ->assertJsonPath('data.credit_line.exceeds', false)
        ->assertJsonPath('data.valid', true);

    expect((float) $response->json('data.accrued_interest_estimate'))->toBeGreaterThan(0.0)
        ->and(CollectionRemittanceBatch::query()->count())->toBe(0)
        ->and((string) BankCreditLine::query()->firstOrFail()->utilized_amount)->toBe('0.00');
});

test('a SEPA SDD batch needs an active signed mandate, moves FRST to RCUR, tracks the 8-week refund window of Core and stores a pain.008 file', function (): void {
    [$installment] = crfInvoice($this, 'FT-005', [[now()->addDays(20)->toDateString(), '250.00']], ['payment_method' => 'sdd']);
    $payload = crfRemittancePayload($this, [$installment], ['batch_type' => 'SEPA_SDD_PAIN_008']);

    $this->postJson(CRF_API.'/remittances', $payload)->assertStatus(422)->assertJsonPath('context.errors.'.$installment.'.0', 'missing_active_mandate');

    $mandateId = crfActiveMandate($this);

    $batchId = $this->postJson(CRF_API.'/remittances', $payload)->assertCreated()->assertJsonPath('data.status', 'FILE_GENERATED')->json('data.id');

    $mandate = DirectDebitMandate::query()->findOrFail($mandateId);

    expect($mandate->sequence_type->value)->toBe('RCUR')
        ->and($mandate->last_collection_date?->toDateString())->toBe(now()->addDays(3)->toDateString());

    $xml = $this->get(CRF_API.'/remittances/'.$batchId.'/download')->assertOk()->getContent();
    $document = new DOMDocument;
    $document->loadXML((string) $xml);

    expect($document->getElementsByTagName('DrctDbtTxInf')->length)->toBe(1)
        ->and($document->getElementsByTagName('SeqTp')->item(0)?->textContent)->toBe('FRST')
        ->and($document->getElementsByTagName('MndtId')->item(0)?->textContent)->toBe($mandate->unique_mandate_reference);

    $item = $this->getJson(CRF_API.'/remittances/'.$batchId)->assertOk()->json('data.items.0');

    expect($item['sequence_type'])->toBe('FRST')
        ->and($item['refund_window_ends_at'])->toBe(now()->addDays(3)->addWeeks(8)->toDateString());
});

test('a one-off mandate closes after its collection and an eBill direct debit blocks LSV+ for a Swiss company', function (): void {
    [$a, $b] = crfInvoice($this, 'FT-006', [[now()->addDays(20)->toDateString(), '100.00'], [now()->addDays(25)->toDateString(), '100.00']]);
    $mandateId = crfActiveMandate($this, ['sequence_type' => 'OOFF']);

    $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$a, $b], ['batch_type' => 'SEPA_SDD_PAIN_008']))->assertStatus(422)
        ->assertJsonPath('context.errors.'.$b.'.0', 'mandate_single_use');

    $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$a], ['batch_type' => 'SEPA_SDD_PAIN_008']))->assertCreated();

    expect(DirectDebitMandate::query()->findOrFail($mandateId)->status->value)->toBe('EXPIRED');

    $this->tenant->update(['country' => 'CH']);
    $this->customer->update(['iban' => CRF_IBAN_CH]);
    [$swiss] = crfInvoice($this, 'FT-007', [[now()->addDays(20)->toDateString(), '100.00']]);
    crfActiveMandate($this, ['scheme_type' => 'CH_LSV_PLUS', 'creditor_identifier' => 'LSV12345', 'debtor_iban' => CRF_IBAN_CH, 'debtor_bic' => null, 'ebill_direct_debit_active' => true]);

    $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$swiss], ['batch_type' => 'CH_LSV_PLUS']))->assertStatus(422)
        ->assertJsonPath('context.errors.'.$swiss.'.0', 'ebill_direct_debit_active');
});

test('factoring without recourse derecognises the credit and writes the Assifact flow and the FatturaPA cession notice', function (): void {
    $this->postJson(CRF_API.'/credit-lines', crfCreditLinePayload($this, ['facility_type' => 'FACTORING_PRO_SOLUTO', 'granted_limit_amount' => 5000, 'commission_fee_amount' => 20, 'advance_percentage' => 90]))->assertCreated();
    [$installment] = crfInvoice($this, 'FT-008', [[now()->addDays(60)->toDateString(), '1000.00']]);

    $this->postJson(CRF_API.'/remittances/advance-factoring', crfRemittancePayload($this, [$installment], ['batch_type' => 'FACTORING_PRO_SOLUTO']))->assertStatus(422)->assertJsonPath('errors.factor_name.0', fn ($message) => is_string($message));

    $response = $this->postJson(CRF_API.'/remittances/advance-factoring', crfRemittancePayload($this, [$installment], ['batch_type' => 'FACTORING_PRO_SOLUTO', 'factor_name' => 'Factor Spa', 'factor_iban' => CRF_IBAN_IT]))->assertCreated()
        ->assertJsonPath('data.accounting_mode', 'PRO_SOLUTO')
        ->assertJsonPath('data.advance_amount', '900.00')
        ->assertJsonPath('data.files.assifact', true)
        ->assertJsonPath('data.files.fatturapa_cession', true);

    $batchId = (string) $response->json('data.id');
    $postings = treasuryPostings('collection_remittance', $batchId);

    // Credit out of the customer ledger, advance on the bank, costs (commission + estimated interest) and the residual due from the factor.
    expect($postings[0])->toBe(['1200', '0.00', '1000.00'])
        ->and($postings[1])->toBe(['1001', '900.00', '0.00'])
        ->and(collect($postings)->pluck(0)->all())->toContain('6540', '1280');

    expect($this->get(CRF_API.'/remittances/'.$batchId.'/download?kind=assifact')->assertOk()->getContent())->toContain('<TipoOperazione>PRO_SOLUTO</TipoOperazione>')
        ->and($this->get(CRF_API.'/remittances/'.$batchId.'/download?kind=fatturapa_cession')->assertOk()->getContent())->toContain('<Beneficiario>Factor Spa</Beneficiario>');
});

test('an accounting mode that the batch type does not allow and a currency that differs from the bank are refused', function (): void {
    [$installment] = crfInvoice($this, 'FT-009', [[now()->addDays(30)->toDateString(), '100.00']]);

    $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$installment], ['accounting_mode' => 'PRO_SOLUTO']))->assertStatus(422)->assertJsonPath('code', 'invalid_accounting_mode');

    [$chf] = crfInvoice($this, 'FT-010', [[now()->addDays(30)->toDateString(), '100.00']], ['currency' => 'CHF']);

    $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$chf]))->assertStatus(422)->assertJsonPath('context.errors.'.$chf.'.0', 'currency_mismatch');
});

test('the batch is submitted to the bank once and its file can be generated again identically', function (): void {
    [$installment] = crfInvoice($this, 'FT-011', [[now()->addDays(30)->toDateString(), '100.00']]);
    $batchId = $this->postJson(CRF_API.'/remittances', crfRemittancePayload($this, [$installment]))->assertCreated()->json('data.id');
    $first = $this->get(CRF_API.'/remittances/'.$batchId.'/download')->getContent();

    $this->postJson(CRF_API.'/remittances/'.$batchId.'/submit')->assertOk()->assertJsonPath('data.status', 'SUBMITTED_TO_BANK');
    $this->postJson(CRF_API.'/remittances/'.$batchId.'/submit')->assertStatus(422)->assertJsonPath('code', 'batch_not_submittable');

    Storage::disk('local')->delete(CollectionRemittanceBatch::query()->findOrFail($batchId)->generated_file_path);
    $this->postJson(CRF_API.'/remittances/'.$batchId.'/generate-file')->assertOk();

    // The creation date of the header is the only part that depends on the day; the receipts are identical.
    $second = $this->get(CRF_API.'/remittances/'.$batchId.'/download')->getContent();

    expect(substr((string) $second, 120))->toBe(substr((string) $first, 120));
});

test('the uploaded signed mandate is stored privately', function (): void {
    $id = (string) $this->postJson(CRF_API.'/mandates', ['customer_id' => $this->customer->id, 'scheme_type' => 'SEPA_SDD_CORE', 'creditor_identifier' => CRF_CREDITOR_ID, 'debtor_iban' => CRF_IBAN_DE, 'debtor_name' => 'Cliente'])->json('data.id');
    $this->postJson(CRF_API.'/mandates/'.$id.'/document', ['document' => UploadedFile::fake()->create('signed.pdf', 10, 'application/pdf')])->assertOk();

    Storage::disk('local')->assertExists((string) DirectDebitMandate::query()->findOrFail($id)->signed_mandate_document_path);
});
