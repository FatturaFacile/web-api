<?php

declare(strict_types=1);

use App\Models\Payment;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Str;
use Illuminate\Testing\TestResponse;
use Modules\PagoPaEbillHub\Models\PagoPaFdrFlow;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

require_once __DIR__.'/HubSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => hubSetUp($this));

/**
 * @param  array<string, mixed>  $flow
 */
function hubImportFlow(object $test, PagoPaIntermediaryConfig $config, array $flow): TestResponse
{
    return $test->postJson('/api/v1/fiscal/pagopa/fdr-flows/import', ['config_id' => $config->id, 'format' => 'json', 'payload' => json_encode($flow)])->assertCreated();
}

function hubPaidPosition(object $test, PagoPaIntermediaryConfig $config, int $cents = 10000, array $overrides = [])
{
    $position = hubPosition($test, $config, ['amount_cents' => $cents] + $overrides);
    hubPublish($test, $config, $position);
    $test->postJson('/api/v1/fiscal/pagopa/rt-receipts', ['config_id' => $config->id, 'format' => 'json', 'payload' => json_encode(hubReceipt($position->iuv, $cents, 'CCP-'.$position->iuv))])->assertCreated();

    return $position->refresh();
}

test('a clean flow with its bank credit closes the positions and reconciles the ledger', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);
    $credit = hubBankCredit('100.00');

    hubImportFlow($this, $config, hubFlow([$position->iuv => 10000]))
        ->assertJsonPath('data.reconciliation_status', 'reconciled_ledger')
        ->assertJsonPath('data.matched_bank_transaction_id', $credit->id)
        ->assertJsonPath('data.discrepancy_cents', 0)
        ->assertJsonPath('data.items.0.match_status', 'matched');

    expect($position->refresh()->payment_status->value)->toBe('reconciled_fdr')
        ->and($credit->refresh()->reconciled)->toBeTrue()
        ->and($credit->reconciliation_type)->toBe('pagopa_fdr');
});

test('a bank credit different from the settled total is a discrepancy with its amount', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);
    hubBankCredit('99.00');

    hubImportFlow($this, $config, hubFlow([$position->iuv => 10000]))
        ->assertJsonPath('data.reconciliation_status', 'discrepancy')
        ->assertJsonPath('data.discrepancy_cents', -100)
        ->assertJsonPath('data.discrepancy_notes.0.code', 'bank_amount_differs');

    expect($position->refresh()->payment_status->value)->toBe('paid_rt');
});

test('a flow without its bank credit waits imported', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);

    hubImportFlow($this, $config, hubFlow([$position->iuv => 10000]))->assertJsonPath('data.reconciliation_status', 'imported')->assertJsonPath('data.matched_bank_transaction_id', null);

    expect($position->refresh()->payment_status->value)->toBe('paid_rt');
});

test('a declared total that differs from the lines is flagged', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);
    hubBankCredit('100.00');

    hubImportFlow($this, $config, hubFlow([$position->iuv => 10000], declaredTotal: 12000))
        ->assertJsonPath('data.reconciliation_status', 'matched_iur')
        ->assertJsonPath('data.discrepancy_cents', 2000)
        ->assertJsonPath('data.discrepancy_notes.0.code', 'declared_total_differs');
});

test('a payment of the flow that no position knows is reported', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);

    hubImportFlow($this, $config, hubFlow([$position->iuv => 10000, '999999999999999' => 500]))
        ->assertJsonPath('data.reconciliation_status', 'discrepancy')
        ->assertJsonPath('data.items.1.match_status', 'unmatched')
        ->assertJsonFragment(['code' => 'unknown_iuv']);
});

test('a line that differs from its receipt is a mismatch', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);

    hubImportFlow($this, $config, hubFlow([$position->iuv => 9000]))
        ->assertJsonPath('data.items.0.match_status', 'amount_mismatch')
        ->assertJsonFragment(['code' => 'line_amount_differs']);
});

test('a revoked payment is reported and does not count in the settled total', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);
    $flow = hubFlow([$position->iuv => 10000]);
    $flow['items'][0]['outcome_code'] = '9';

    hubImportFlow($this, $config, $flow)->assertJsonPath('data.items.0.match_status', 'revoked')->assertJsonFragment(['code' => 'payment_revoked']);
});

test('a payment whose receipt never arrived is booked from the flow', function (): void {
    $config = hubConfig($this);
    $invoice = ebInvoice(ebCustomer(), [], 100.0);
    $position = hubPosition($this, $config, ['invoice_id' => $invoice->id]);
    hubPublish($this, $config, $position);
    $credit = hubBankCredit('108.10');

    hubImportFlow($this, $config, hubFlow([$position->iuv => 10810]))->assertJsonPath('data.reconciliation_status', 'reconciled_ledger');

    $payment = Payment::query()->where('invoice_id', $invoice->id)->sole();

    expect($payment->reference)->toBe('PAGOPA-FDR-IUR-0001-'.$position->iuv)
        ->and($payment->bank_statement_line_id)->toBe($credit->id)
        ->and($invoice->refresh()->payment_status)->toBe('paid')
        ->and($position->refresh()->paid_amount_cents)->toBe(10810);
});

test('reconciling again never books a collection twice', function (): void {
    $config = hubConfig($this);
    $invoice = ebInvoice(ebCustomer(), [], 100.0);
    $position = hubPosition($this, $config, ['invoice_id' => $invoice->id]);
    hubPublish($this, $config, $position);
    hubBankCredit('108.10');

    $flowId = hubImportFlow($this, $config, hubFlow([$position->iuv => 10810]))->json('data.id');
    $this->postJson('/api/v1/fiscal/pagopa/fdr-flows/'.$flowId.'/reconcile', [])->assertOk();
    hubImportFlow($this, $config, hubFlow([$position->iuv => 10810]));

    expect(Payment::query()->where('invoice_id', $invoice->id)->count())->toBe(1)
        ->and(PagoPaFdrFlow::query()->count())->toBe(1)
        ->and($position->refresh()->paid_amount_cents)->toBe(10810);
});

test('the user can link a flow to the bank credit the automatic match did not find', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);
    $credit = hubBankCredit('100.00', 'BONIFICO PSP SENZA RIFERIMENTO');

    $flowId = hubImportFlow($this, $config, hubFlow([$position->iuv => 10000]))->assertJsonPath('data.reconciliation_status', 'imported')->json('data.id');

    $this->postJson('/api/v1/fiscal/pagopa/reconciliation/manual', ['fdr_flow_id' => $flowId, 'bank_statement_line_id' => $credit->id])
        ->assertOk()->assertJsonPath('data.reconciliation_status', 'reconciled_ledger')->assertJsonPath('data.matched_bank_transaction_id', $credit->id);

    expect($position->refresh()->payment_status->value)->toBe('reconciled_fdr');
});

test('a bank credit of another company cannot be linked', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);
    $flowId = hubImportFlow($this, $config, hubFlow([$position->iuv => 10000]))->json('data.id');

    $this->postJson('/api/v1/fiscal/pagopa/fdr-flows/'.$flowId.'/reconcile', ['bank_statement_line_id' => (string) Str::uuid()])->assertStatus(422);
});

test('the cockpit links every notice to its receipt, its flow and its credit', function (): void {
    $config = hubConfig($this);
    $reconciled = hubPaidPosition($this, $config, 10000, ['debtor_full_name' => 'Alpha']);
    $paidOnly = hubPaidPosition($this, $config, 5000, ['debtor_full_name' => 'Beta']);
    $open = hubPosition($this, $config, ['debtor_full_name' => 'Gamma']);
    hubPublish($this, $config, $open);
    $credit = hubBankCredit('100.00');
    $flowId = hubImportFlow($this, $config, hubFlow([$reconciled->iuv => 10000]))->json('data.id');

    $board = $this->getJson('/api/v1/fiscal/pagopa/reconciliation/board?config_id='.$config->id)->assertOk();
    $links = collect($board->json('data.links'))->keyBy('debt_position_id');

    expect($board->json('data.notices'))->toHaveCount(3)
        ->and($links[$reconciled->id]['state'])->toBe('reconciled')
        ->and($links[$reconciled->id]['flow_id'])->toBe($flowId)
        ->and($links[$reconciled->id]['credit_id'])->toBe($credit->id)
        ->and($links[$paidOnly->id]['state'])->toBe('partial')
        ->and($links[$open->id]['state'])->toBe('open')
        ->and($board->json('data.summary.reconciled'))->toBe(1)
        ->and($board->json('data.summary.reconciled_cents'))->toBe(10000)
        ->and($board->json('data.credits.0.id'))->toBe($credit->id)
        ->and($board->json('data.credits.0.amount_cents'))->toBe(10000);
});

test('the flows are listed and shown with their lines', function (): void {
    $config = hubConfig($this);
    $position = hubPaidPosition($this, $config);
    $flowId = hubImportFlow($this, $config, hubFlow([$position->iuv => 10000]))->json('data.id');

    $this->getJson('/api/v1/fiscal/pagopa/fdr-flows?reconciliation_status=imported')->assertOk()->assertJsonCount(1, 'data');
    $this->getJson('/api/v1/fiscal/pagopa/fdr-flows/'.$flowId)->assertOk()->assertJsonPath('data.iur', 'IUR-0001')->assertJsonCount(1, 'data.items');
    $this->getJson('/api/v1/fiscal/pagopa/rt-receipts?config_id='.$config->id)->assertOk()->assertJsonCount(1, 'data');
});

test('a document that is not a reporting flow is refused', function (): void {
    $config = hubConfig($this);

    $this->postJson('/api/v1/fiscal/pagopa/fdr-flows/import', ['config_id' => $config->id, 'format' => 'json', 'payload' => '{"foo":"bar"}'])
        ->assertStatus(422)->assertJsonPath('code', 'payload_invalid');
});

test('the technical partner pushes receipts through the signed webhook', function (): void {
    $config = hubConfig($this);
    $position = hubPosition($this, $config);
    $body = (string) json_encode(hubReceipt($position->iuv, 10000, 'CCP-HOOK'));
    $send = fn (string $slug, string $signature) => $this->call('POST', '/api/v1/webhooks/pagopa/'.$slug, [], [], [], [
        'CONTENT_TYPE' => 'application/json', 'HTTP_ACCEPT' => 'application/json', 'HTTP_X_PAGOPA_SIGNATURE' => 'sha256='.$signature,
    ], $body);

    $send($config->webhook_slug, 'bad')->assertStatus(401);
    $send('unknown-slug-0123456789', 'bad')->assertStatus(404);
    expect($position->refresh()->payment_status->value)->toBe('unpaid');

    $send($config->webhook_slug, hash_hmac('sha256', $body, 'webhook-secret-0123456789'))->assertOk()->assertJsonPath('data.ccp', 'CCP-HOOK');

    expect($position->refresh()->payment_status->value)->toBe('paid_rt');
});
