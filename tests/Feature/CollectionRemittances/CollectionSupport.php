<?php

declare(strict_types=1);

use App\Models\Contact;
use Illuminate\Http\UploadedFile;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const CRF_API = '/api/v1/collection-remittances';
const CRF_CREDITOR_ID = 'IT86ZZZ01234567890';
const CRF_IBAN_IT = 'IT60X0542811101000000123456';
const CRF_IBAN_DE = 'DE89370400440532013000';
const CRF_IBAN_CH = 'CH9300762011623852957';

/**
 * An Italian company with an open fiscal calendar and an accountant signed in (treasury support), the bank account of the remittances linked to the
 * ledger account 1001 and a customer.
 */
function crfSetUp(object $test): void
{
    treasurySetUp($test);
    $test->bank = treasuryBank($test->tenant, CRF_IBAN_IT, $test->accounts['1001']);
    $test->customer = Contact::factory()->create([
        'tenant_id' => $test->tenant->id, 'type' => 'customer', 'company_name' => 'Cliente Alfa Spa', 'country' => 'IT', 'vat_number' => 'IT09876543210',
        'iban' => CRF_IBAN_IT,
    ]);
}

/**
 * A posted, unpaid sales invoice with its installments, written directly (the invoicing flow is not under test); returns the installment ids.
 *
 * @param  list<array{0: string, 1: string}>  $installments  [due date, amount]
 * @param  array<string, mixed>  $overrides
 * @return list<string>
 */
function crfInvoice(object $test, string $number, array $installments, array $overrides = []): array
{
    $invoiceId = (string) Str::uuid7();
    $total = array_sum(array_map(static fn (array $row): float => (float) $row[1], $installments));

    DB::table('invoices')->insert(array_merge([
        'id' => $invoiceId, 'tenant_id' => $test->tenant->id, 'contact_id' => $test->customer->id, 'invoice_type' => 'standard', 'invoice_number' => $number,
        'date' => now()->subDays(5)->toDateString(), 'due_date' => $installments[0][0], 'currency' => 'EUR', 'total_net' => $total, 'total_tax' => 0,
        'total_gross' => $total, 'payment_status' => 'unpaid', 'status' => 'posted', 'total_paid' => 0, 'payment_method' => 'riba',
        'created_at' => now(), 'updated_at' => now(),
    ], $overrides));

    $ids = [];

    foreach ($installments as $index => [$due, $amount]) {
        $id = (string) Str::uuid7();
        DB::table('invoice_installments')->insert([
            'id' => $id, 'tenant_id' => $test->tenant->id, 'invoice_id' => $invoiceId, 'sequence' => $index + 1, 'due_date' => $due, 'amount' => $amount,
            'created_at' => now(), 'updated_at' => now(),
        ]);
        $ids[] = $id;
    }

    return $ids;
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function crfRemittancePayload(object $test, array $installmentIds, array $overrides = []): array
{
    return array_merge([
        'company_bank_account_id' => $test->bank->id, 'batch_type' => 'CBI_RIBA', 'installment_ids' => $installmentIds,
        'remittance_date' => now()->toDateString(), 'execution_date' => now()->addDays(3)->toDateString(), 'sia_code' => 'A1B2C',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function crfCreditLinePayload(object $test, array $overrides = []): array
{
    return array_merge([
        'company_bank_account_id' => $test->bank->id, 'facility_type' => 'SBF_RIBA', 'granted_limit_amount' => 1000, 'interest_rate_percentage' => 6, 'commission_fee_amount' => 0,
        'advance_percentage' => 80, 'currency' => 'EUR',
    ], $overrides);
}

/**
 * An active SEPA (or Swiss) mandate of the customer: created, signed document uploaded, activated.
 *
 * @param  array<string, mixed>  $overrides
 */
function crfActiveMandate(object $test, array $overrides = []): string
{
    $id = (string) $test->postJson(CRF_API.'/mandates', array_merge([
        'customer_id' => $test->customer->id, 'scheme_type' => 'SEPA_SDD_CORE', 'creditor_identifier' => CRF_CREDITOR_ID, 'debtor_iban' => CRF_IBAN_DE,
        'debtor_bic' => 'COBADEFF', 'debtor_name' => 'Cliente Alfa Spa', 'signed_at' => now()->subDays(20)->toDateString(),
    ], $overrides))->assertCreated()->json('data.id');

    $test->postJson(CRF_API.'/mandates/'.$id.'/document', ['document' => UploadedFile::fake()->create('mandate.pdf', 20, 'application/pdf')])->assertOk();
    $test->postJson(CRF_API.'/mandates/'.$id.'/activate')->assertOk()->assertJsonPath('data.status', 'ACTIVE');

    return $id;
}
