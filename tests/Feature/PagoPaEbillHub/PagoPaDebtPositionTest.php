<?php

declare(strict_types=1);

use App\Models\Payment;
use App\Services\Tenancy\TenantContext;
use Illuminate\Foundation\Testing\RefreshDatabase;
use Illuminate\Support\Carbon;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Storage;
use Modules\PagoPaEbillHub\Application\Services\DebtPositionService;
use Modules\PagoPaEbillHub\Domain\Services\SanpCodes;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;
use Modules\PagoPaEbillHub\Models\PagoPaRtReceipt;

require_once __DIR__.'/HubSupport.php';

uses(RefreshDatabase::class);

beforeEach(fn () => hubSetUp($this));

test('a creditor institution is saved without ever echoing its secrets', function (): void {
    $config = hubConfig($this);

    $this->getJson('/api/v1/fiscal/pagopa/configs/'.$config->id)->assertOk()
        ->assertJsonPath('data.creditor_fiscal_code', '00000000019')
        ->assertJsonPath('data.aux_digit', '3')
        ->assertJsonPath('data.has_credentials', true)
        ->assertJsonPath('data.split_rules.0.kind', 'tefa')
        ->assertJsonMissingPath('data.api_key')
        ->assertJsonMissingPath('data.webhook_secret');

    expect($this->getJson('/api/v1/fiscal/pagopa/configs/'.$config->id)->json('data.webhook_path'))->toStartWith('/api/v1/webhooks/pagopa/');
    // The secret is encrypted at rest.
    expect(PagoPaIntermediaryConfig::query()->findOrFail($config->id)->api_key)->toBe('secret-api-key')
        ->and((string) DB::table('pagopa_intermediary_configs')->where('id', $config->id)->value('api_key'))->not->toBe('secret-api-key');
});

test('changing a configuration without sending the secrets keeps them', function (): void {
    $config = hubConfig($this);

    $this->putJson('/api/v1/fiscal/pagopa/configs/'.$config->id, ['creditor_name' => 'Comune Nuovo', 'cbill_code' => 'BBBBB'])
        ->assertOk()->assertJsonPath('data.creditor_name', 'Comune Nuovo')->assertJsonPath('data.has_credentials', true);

    expect(PagoPaIntermediaryConfig::query()->findOrFail($config->id)->api_key)->toBe('secret-api-key');
});

test('the auxiliary digit 3 requires the segregation code and a station is registered once', function (): void {
    $this->postJson('/api/v1/fiscal/pagopa/configs', [
        'creditor_fiscal_code' => '00000000019', 'creditor_name' => 'X', 'station_id' => 'ST_X', 'intermediary_id' => '1', 'aux_digit' => '3',
    ])->assertStatus(422)->assertJsonValidationErrors(['segregation_code']);

    hubConfig($this);

    $this->postJson('/api/v1/fiscal/pagopa/configs', [
        'creditor_fiscal_code' => '00000000019', 'creditor_name' => 'X', 'station_id' => 'ST_01', 'intermediary_id' => '1', 'aux_digit' => '1',
    ])->assertStatus(422)->assertJsonValidationErrors(['station_id']);
});

test('a debt position gets valid SANP identifiers and a split with the TEFA beneficiary', function (): void {
    $config = hubConfig($this);
    $position = hubPosition($this, $config, ['amount_cents' => 10000]);

    expect(strlen($position->iuv))->toBe(15)
        ->and(SanpCodes::isValidNotice($position->notice_number, null, '01'))->toBeTrue()
        ->and($position->gpd_sync_status->value)->toBe('draft')
        ->and($position->payment_status->value)->toBe('unpaid')
        ->and($position->cbill_code)->toBe('AAAAA');

    $response = $this->getJson('/api/v1/fiscal/pagopa/debt-positions/'.$position->id)->assertOk();
    $splits = $response->json('data.multi_beneficiary_splits');

    expect($splits)->toHaveCount(2)
        ->and(array_sum(array_column($splits, 'amount_cents')))->toBe(10000)
        ->and($splits[1]['kind'])->toBe('tefa')
        ->and($splits[1]['amount_cents'])->toBe(500)
        ->and($response->json('data.qr_payload'))->toBe(SanpCodes::qrPayload($position->notice_number, '00000000019', 10000));
});

test('every position of a creditor gets its own identifiers', function (): void {
    $config = hubConfig($this);
    $codes = [];

    foreach (range(1, 6) as $ignored) {
        $position = hubPosition($this, $config);
        $codes[] = $position->iuv;
        $codes[] = $position->notice_number;
    }

    expect(array_unique($codes))->toHaveCount(12);
});

test('an installment plan opens a position with an IUV and a notice per installment', function (): void {
    $config = hubConfig($this);
    $position = hubPosition($this, $config, ['amount_cents' => 10000, 'installments' => [
        ['amount_cents' => 3000, 'due_date' => '2026-04-30'], ['amount_cents' => 3000, 'due_date' => '2026-05-30'], ['amount_cents' => 4000, 'due_date' => '2026-06-30'],
    ]]);

    $installments = $this->getJson('/api/v1/fiscal/pagopa/debt-positions/'.$position->id)->assertOk()->assertJsonPath('data.is_installment_plan', true)->json('data.installments');

    expect($installments)->toHaveCount(3)
        ->and(array_unique(array_column($installments, 'iuv')))->toHaveCount(3)
        ->and(array_sum(array_column($installments, 'amount_cents')))->toBe(10000)
        ->and($installments[2]['transfer_breakdown'])->toHaveCount(2);
});

test('installments that do not add up to the amount are refused', function (): void {
    $config = hubConfig($this);

    $this->postJson('/api/v1/fiscal/pagopa/debt-positions', [
        'config_id' => $config->id, 'debtor_full_name' => 'Mario Rossi', 'amount_cents' => 10000, 'due_date' => '2026-04-30',
        'installments' => [['amount_cents' => 3000, 'due_date' => '2026-04-30'], ['amount_cents' => 3000, 'due_date' => '2026-05-30']],
    ])->assertStatus(422)->assertJsonPath('code', 'installments_mismatch');
});

test('publishing a batch sends the positions to the node and stores the payment notice', function (): void {
    $config = hubConfig($this);
    $one = hubPosition($this, $config);
    $two = hubPosition($this, $config, ['debtor_full_name' => 'Giulia Bianchi']);

    $this->postJson('/api/v1/fiscal/pagopa/debt-positions/publish-batch', ['config_id' => $config->id, 'ids' => [$one->id, $two->id]])
        ->assertOk()->assertJsonPath('data.published', 2)->assertJsonPath('data.failed', []);

    $one->refresh();

    expect($one->gpd_sync_status->value)->toBe('published')
        ->and($one->aca_external_id)->toStartWith('SBX-')
        ->and($one->notice_pdf_path)->not->toBeNull();

    Storage::disk('local')->assertExists($one->notice_pdf_path);

    $this->get('/api/v1/fiscal/pagopa/debt-positions/'.$one->id.'/notice')->assertOk()->assertHeader('Content-Type', 'application/pdf');
});

test('publishing again marks the position as updated', function (): void {
    $config = hubConfig($this);
    $position = hubPosition($this, $config);

    hubPublish($this, $config, $position);
    hubPublish($this, $config, $position);

    expect($position->refresh()->gpd_sync_status->value)->toBe('updated');
});

test('a batch reports the failing position and publishes the others', function (): void {
    $config = hubConfig($this);
    $good = hubPosition($this, $config);
    $cancelled = hubPosition($this, $config, ['debtor_full_name' => 'Cancelled']);
    $this->postJson('/api/v1/fiscal/pagopa/debt-positions/'.$cancelled->id.'/cancel')->assertOk();

    $response = $this->postJson('/api/v1/fiscal/pagopa/debt-positions/publish-batch', ['config_id' => $config->id, 'ids' => [$good->id, $cancelled->id]])->assertOk();

    expect($response->json('data.published'))->toBe(1)
        ->and($response->json('data.failed.0.code'))->toBe('position_not_publishable')
        ->and($response->json('data.failed.0.id'))->toBe($cancelled->id);
});

test('a position is opened and published for an invoice, taking the amount and the debtor from it', function (): void {
    $config = hubConfig($this);
    $invoice = ebInvoice(ebCustomer(['company_name' => 'Kunde Test AG']), [], 100.0);

    $response = $this->postJson('/api/v1/fiscal/pagopa/debt-positions/publish-batch', ['config_id' => $config->id, 'invoice_ids' => [$invoice->id]])
        ->assertOk()->assertJsonPath('data.published', 1);

    expect($response->json('data.items.0.amount_cents'))->toBe(10810)
        ->and($response->json('data.items.0.debtor_full_name'))->toBe('Kunde Test AG')
        ->and($response->json('data.items.0.invoice_id'))->toBe($invoice->id);

    $this->getJson('/api/v1/fiscal/pagopa/debt-positions/by-invoice/'.$invoice->id)->assertOk()->assertJsonPath('data.invoice_number', $invoice->invoice_number);
    $this->postJson('/api/v1/fiscal/pagopa/debt-positions', ['config_id' => $config->id, 'invoice_id' => $invoice->id])->assertStatus(409)->assertJsonPath('code', 'invoice_already_has_position');
});

test('a receipt marks the position paid and is stored once', function (): void {
    $config = hubConfig($this);
    $position = hubPosition($this, $config);
    hubPublish($this, $config, $position);
    $body = ['config_id' => $config->id, 'format' => 'json', 'payload' => json_encode(hubReceipt($position->iuv, 10000))];

    $first = $this->postJson('/api/v1/fiscal/pagopa/rt-receipts', $body)->assertCreated()->assertJsonPath('data.reconciliation_status', 'matched')->json('data.id');
    $second = $this->postJson('/api/v1/fiscal/pagopa/rt-receipts', $body)->assertCreated()->json('data.id');

    $position->refresh();

    expect($second)->toBe($first)
        ->and($position->payment_status->value)->toBe('paid_rt')
        ->and($position->paid_amount_cents)->toBe(10000)
        ->and(PagoPaRtReceipt::query()->count())->toBe(1);
});

test('a receipt in XML is read like one in JSON', function (): void {
    $config = hubConfig($this);
    $position = hubPosition($this, $config, ['amount_cents' => 12550]);

    $xml = '<?xml version="1.0"?><RT><identificativoUnivocoVersamento>'.$position->iuv.'</identificativoUnivocoVersamento><codiceContestoPagamento>CCP-X</codiceContestoPagamento>'
        .'<importoTotalePagato>125.50</importoTotalePagato><denominazioneAttestante>Banca</denominazioneAttestante></RT>';

    $this->postJson('/api/v1/fiscal/pagopa/rt-receipts', ['config_id' => $config->id, 'payload' => $xml])
        ->assertCreated()->assertJsonPath('data.paid_amount_cents', 12550)->assertJsonPath('data.psp_name', 'Banca');

    expect($position->refresh()->payment_status->value)->toBe('paid_rt');
});

test('a receipt above the open amount is kept as a discrepancy and books nothing', function (): void {
    $config = hubConfig($this);
    $position = hubPosition($this, $config);

    $this->postJson('/api/v1/fiscal/pagopa/rt-receipts', ['config_id' => $config->id, 'format' => 'json', 'payload' => json_encode(hubReceipt($position->iuv, 99999))])
        ->assertCreated()->assertJsonPath('data.reconciliation_status', 'discrepancy');

    expect($position->refresh()->payment_status->value)->toBe('unpaid')->and($position->paid_amount_cents)->toBe(0);
});

test('a receipt of an unknown IUV is stored as pending for review', function (): void {
    $config = hubConfig($this);

    $this->postJson('/api/v1/fiscal/pagopa/rt-receipts', ['config_id' => $config->id, 'format' => 'json', 'payload' => json_encode(hubReceipt('999999999999999', 500))])
        ->assertCreated()->assertJsonPath('data.reconciliation_status', 'pending')->assertJsonPath('data.debt_position_id', null);
});

test('paying the installments one by one moves the position from partially paid to paid', function (): void {
    $config = hubConfig($this);
    $position = hubPosition($this, $config, ['amount_cents' => 10000, 'installments' => [
        ['amount_cents' => 6000, 'due_date' => '2026-04-30'], ['amount_cents' => 4000, 'due_date' => '2026-05-30'],
    ]]);
    $installments = $position->installments;

    $this->postJson('/api/v1/fiscal/pagopa/rt-receipts', ['config_id' => $config->id, 'format' => 'json', 'payload' => json_encode(hubReceipt($installments[0]->iuv, 6000, 'CCP-A'))])->assertCreated();

    expect($position->refresh()->payment_status->value)->toBe('partially_paid')
        ->and($installments[0]->refresh()->status->value)->toBe('paid')
        ->and($installments[1]->refresh()->status->value)->toBe('unpaid');

    $this->postJson('/api/v1/fiscal/pagopa/rt-receipts', ['config_id' => $config->id, 'format' => 'json', 'payload' => json_encode(hubReceipt($installments[1]->iuv, 4000, 'CCP-B'))])->assertCreated();

    expect($position->refresh()->payment_status->value)->toBe('paid_rt')->and($position->paid_amount_cents)->toBe(10000);
});

test('a receipt books the collection on the invoice of the position', function (): void {
    $config = hubConfig($this);
    $invoice = ebInvoice(ebCustomer(), [], 100.0);
    $position = hubPosition($this, $config, ['invoice_id' => $invoice->id]);

    $this->postJson('/api/v1/fiscal/pagopa/rt-receipts', ['config_id' => $config->id, 'format' => 'json', 'payload' => json_encode(hubReceipt($position->iuv, 10810, 'CCP-INV'))])
        ->assertCreated()->assertJsonPath('data.reconciliation_status', 'matched');

    $payment = Payment::query()->where('invoice_id', $invoice->id)->sole();

    expect($payment->payment_method)->toBe('pagopa')
        ->and($payment->reference)->toBe('PAGOPA-'.$position->iuv.'-CCP-INV')
        ->and((float) $payment->amount)->toBe(108.10)
        ->and($invoice->refresh()->payment_status)->toBe('paid');
});

test('a position with a payment cannot be cancelled, an unpaid one can', function (): void {
    $config = hubConfig($this);
    $paid = hubPosition($this, $config);
    $open = hubPosition($this, $config, ['debtor_full_name' => 'Open']);

    $this->postJson('/api/v1/fiscal/pagopa/rt-receipts', ['config_id' => $config->id, 'format' => 'json', 'payload' => json_encode(hubReceipt($paid->iuv, 10000))])->assertCreated();

    $this->postJson('/api/v1/fiscal/pagopa/debt-positions/'.$paid->id.'/cancel')->assertStatus(409)->assertJsonPath('code', 'payment_already_received');
    $this->postJson('/api/v1/fiscal/pagopa/debt-positions/'.$open->id.'/cancel')->assertOk()->assertJsonPath('data.gpd_sync_status', 'cancelled');
});

test('the debtor is notified in App IO when the fiscal code is known', function (): void {
    $config = hubConfig($this);
    $known = hubPosition($this, $config);
    $unknown = hubPosition($this, $config, ['debtor_fiscal_code' => null, 'debtor_full_name' => 'Anonimo']);

    $this->postJson('/api/v1/fiscal/pagopa/debt-positions/'.$known->id.'/notify-app-io')->assertOk();
    $this->postJson('/api/v1/fiscal/pagopa/debt-positions/'.$unknown->id.'/notify-app-io')->assertStatus(422)->assertJsonPath('code', 'app_io_recipient_unknown');

    expect($known->refresh()->app_io_message_id)->toStartWith('APPIO-')->and($known->app_io_notified_at)->not->toBeNull();
});

test('the published positions that nobody paid expire after their validity', function (): void {
    $config = hubConfig($this);
    $position = hubPosition($this, $config, ['due_date' => '2026-03-10']);
    hubPublish($this, $config, $position);

    expect(app(DebtPositionService::class)->expireOverdue(Carbon::parse('2026-03-09')))->toBe(0);
    expect(app(DebtPositionService::class)->expireOverdue(Carbon::parse('2026-03-11')))->toBe(1)
        ->and($position->refresh()->gpd_sync_status->value)->toBe('expired');
});

test('the positions are listed, filtered and exported', function (): void {
    $config = hubConfig($this);
    hubPosition($this, $config, ['debtor_full_name' => 'Alpha Srl']);
    hubPosition($this, $config, ['debtor_full_name' => 'Beta Srl']);

    $this->getJson('/api/v1/fiscal/pagopa/debt-positions?search=alpha')->assertOk()->assertJsonCount(1, 'data')->assertJsonPath('meta.total', 1);
    $this->getJson('/api/v1/fiscal/pagopa/debt-positions?payment_status=paid_rt')->assertOk()->assertJsonCount(0, 'data');

    $csv = $this->get('/api/v1/fiscal/pagopa/debt-positions/export')->assertOk()->streamedContent();

    expect($csv)->toContain('iuv,notice_number')->toContain('Alpha Srl')->toContain('Beta Srl');
});

test('the dictionary lists the enumerations and the companies', function (): void {
    $this->getJson('/api/v1/fiscal/pagopa/dictionary')->assertOk()
        ->assertJsonPath('data.aux_digits', ['0', '1', '2', '3'])
        ->assertJsonPath('data.transports', ['rest', 'soap'])
        ->assertJsonStructure(['data' => ['gpd_statuses', 'payment_statuses', 'fdr_statuses', 'split_kinds', 'companies']]);
});

test('another company does not see the creditor institutions and its positions', function (): void {
    $other = app(TenantContext::class)->runWithTenant($this->otherTenant, fn (): PagoPaIntermediaryConfig => PagoPaIntermediaryConfig::query()->create([
        'creditor_fiscal_code' => '00000000019', 'creditor_name' => 'Altro', 'station_id' => 'ST_OTHER', 'intermediary_id' => '1', 'aux_digit' => '1', 'application_code' => '02',
    ]));

    $this->getJson('/api/v1/fiscal/pagopa/configs/'.$other->id)->assertNotFound();
    $this->getJson('/api/v1/fiscal/pagopa/configs')->assertOk()->assertJsonCount(0, 'data');
    $this->postJson('/api/v1/fiscal/pagopa/debt-positions', ['config_id' => $other->id, 'debtor_full_name' => 'X', 'amount_cents' => 100, 'due_date' => '2026-04-30'])
        ->assertStatus(422)->assertJsonValidationErrors(['config_id']);
    expect(PagoPaDebtPosition::query()->count())->toBe(0);
});

test('a user without access to the module cannot reach the hub', function (): void {
    ebSetUp($this, 'member', false);

    $this->getJson('/api/v1/fiscal/pagopa/configs')->assertForbidden();
    $this->postJson('/api/v1/fiscal/pagopa/configs', [])->assertForbidden();
});
