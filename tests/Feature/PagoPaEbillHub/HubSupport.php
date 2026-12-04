<?php

declare(strict_types=1);

use App\Contracts\PdfGenerator;
use App\Models\BankStatementLine;
use Database\Factories\BankStatementFactory;
use Illuminate\Support\Facades\Storage;
use Modules\PagoPaEbillHub\Models\PagoPaDebtPosition;
use Modules\PagoPaEbillHub\Models\PagoPaIntermediaryConfig;

require_once __DIR__.'/../SwissEbill/EbillSupport.php';

const HUB_PRIMARY_IBAN = 'IT60X0542811101000000123456';
const HUB_TEFA_IBAN = 'IT02L1234512345123456789012';

/**
 * A company with an accountant signed in (the Swiss eBill fixtures: two companies, the PDF renderer mocked), a fake private disk and a notice renderer that
 * returns a fixed document instead of drawing one.
 */
function hubSetUp(object $test, string $role = 'accountant'): void
{
    ebSetUp($test, $role, false);
    Storage::fake('local');
    // `TestCase::mock()` is protected, so a global helper binds a Mockery double on the container itself.
    $pdf = Mockery::mock(PdfGenerator::class);
    $pdf->shouldReceive('render')->andReturn('%PDF-1.4 notice');
    app()->instance(PdfGenerator::class, $pdf);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function hubConfig(object $test, array $overrides = []): PagoPaIntermediaryConfig
{
    $id = $test->postJson('/api/v1/fiscal/pagopa/configs', $overrides + [
        'creditor_fiscal_code' => '00000000019', 'creditor_name' => 'Comune di Esempio', 'station_id' => 'ST_01', 'intermediary_id' => '00000000019',
        'application_code' => '02', 'aux_digit' => '3', 'segregation_code' => '01', 'cbill_code' => 'AAAAA', 'transport' => 'rest', 'provider' => 'sandbox',
        'default_iban' => HUB_PRIMARY_IBAN, 'secondary_iban' => HUB_TEFA_IBAN, 'api_key' => 'secret-api-key', 'webhook_secret' => 'webhook-secret-0123456789',
        'split_rules' => [['iban' => HUB_TEFA_IBAN, 'label' => 'TEFA', 'kind' => 'tefa', 'percentage' => 5]],
    ])->assertCreated()->json('data.id');

    return PagoPaIntermediaryConfig::query()->findOrFail($id);
}

/**
 * A free standing debt position through the API.
 *
 * @param  array<string, mixed>  $overrides
 */
function hubPosition(object $test, PagoPaIntermediaryConfig $config, array $overrides = []): PagoPaDebtPosition
{
    // A position tied to an invoice takes its amount from the invoice; a default amount would override it.
    $defaults = [
        'config_id' => $config->id, 'debtor_full_name' => 'Mario Rossi', 'debtor_fiscal_code' => 'RSSMRA80A01H501U',
        'due_date' => '2026-04-30', 'causale' => 'Canone 2026',
    ];

    if (! isset($overrides['invoice_id'])) {
        $defaults['amount_cents'] = 10000;
    }

    $id = $test->postJson('/api/v1/fiscal/pagopa/debt-positions', $overrides + $defaults)->assertCreated()->json('data.id');

    return PagoPaDebtPosition::query()->findOrFail($id);
}

function hubPublish(object $test, PagoPaIntermediaryConfig $config, PagoPaDebtPosition ...$positions): void
{
    $test->postJson('/api/v1/fiscal/pagopa/debt-positions/publish-batch', [
        'config_id' => $config->id, 'ids' => array_map(static fn (PagoPaDebtPosition $position): string => (string) $position->id, $positions),
    ])->assertOk();
}

/**
 * The receipt payload a PSP sends for a position.
 *
 * @return array<string, mixed>
 */
function hubReceipt(string $iuv, int $cents, string $ccp = 'CCP-1'): array
{
    return ['iuv' => $iuv, 'ccp' => $ccp, 'psp_id' => 'PSP01', 'psp_name' => 'Banca Esempio', 'payment_channel' => 'app', 'paid_amount_cents' => $cents, 'fee_cents' => 100, 'payment_timestamp' => '2026-03-05T09:00:00+01:00'];
}

/**
 * The reporting flow a PSP sends for payments (iuv => cents).
 *
 * @param  array<string, int>  $payments
 * @return array<string, mixed>
 */
function hubFlow(array $payments, string $iur = 'IUR-0001', string $flowId = 'FLOW-0001', ?int $declaredTotal = null): array
{
    $items = [];

    foreach ($payments as $iuv => $cents) {
        $items[] = ['iuv' => (string) $iuv, 'iur' => $iur, 'paid_amount_cents' => $cents, 'outcome_code' => '0', 'settlement_date' => '2026-03-06'];
    }

    return [
        'flow_id' => $flowId, 'flow_date' => '2026-03-06', 'psp_id' => 'PSP01', 'psp_name' => 'Banca Esempio', 'iur' => $iur, 'regulation_date' => '2026-03-06',
        'total_payments_count' => count($items), 'total_amount_cents' => $declaredTotal ?? array_sum($payments), 'items' => $items,
    ];
}

/**
 * The credit of a cumulative wire in the bank statement.
 */
function hubBankCredit(string $amount, string $reference = 'SEPA CREDIT TRANSFER IUR-0001'): BankStatementLine
{
    $statement = BankStatementFactory::new()->create();

    return BankStatementLine::create([
        'tenant_id' => $statement->tenant_id, 'bank_statement_id' => $statement->id, 'line_number' => 1, 'booking_date' => '2026-03-06', 'value_date' => '2026-03-06',
        'amount' => $amount, 'direction' => 'credit', 'description' => $reference, 'reference' => $reference, 'reconciled' => false,
    ]);
}
