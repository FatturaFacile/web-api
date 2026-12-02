<?php

declare(strict_types=1);

use App\Models\Contact;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const DL_API = '/api/v1/debt-leasing';
const DL_IBAN = 'IT60X0542811101000000123456';

/**
 * An Italian company with an open fiscal calendar for 2026 and an accountant signed in (treasury support), the bank
 * account of the payments linked to the ledger account 1001, a lender and a lessor. The clock is fixed in 2026.
 */
function dlSetUp(object $test): void
{
    $test->travelTo('2026-06-15 10:00:00');
    treasurySetUp($test);
    $test->bank = treasuryBank($test->tenant, DL_IBAN, $test->accounts['1001']);
    $test->lender = Contact::factory()->create(['tenant_id' => $test->tenant->id, 'type' => 'supplier', 'company_name' => 'Banca Mutuante Spa', 'country' => 'IT']);
    $test->lessor = Contact::factory()->create(['tenant_id' => $test->tenant->id, 'type' => 'supplier', 'company_name' => 'Leasing Alfa Spa', 'country' => 'IT']);
}

/**
 * A fixed rate French loan of 120,000 over 12 monthly installments from 2026-02-01 at 6 % (30E/360).
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function dlLoanPayload(object $test, array $overrides = []): array
{
    return array_merge([
        'bank_partner_id' => (string) $test->lender->id,
        'code' => 'MUT-001',
        'description' => 'Mutuo sede',
        'payment_bank_account_id' => (string) $test->bank->id,
        'loan_type' => 'chirographic_loan',
        'currency' => 'EUR',
        'principal_amount' => '120000.00',
        'disbursement_date' => '2026-01-01',
        'first_installment_date' => '2026-02-01',
        'duration_months' => 12,
        'installment_frequency' => 'monthly',
        'interest_type' => 'fixed',
        'base_rate_percent' => '6.00',
        'amortization_method' => 'french_constant_installment',
        'day_count_convention' => 'thirty_e_360',
        'upfront_costs' => '600.00',
        'early_settlement_penalty_percent' => '1.00',
    ], $overrides);
}

/**
 * A lease of a 100,000 asset: 10,000 maxicanone, 48 monthly installments of 2,000 and a 5,000 redemption price.
 *
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function dlLeasePayload(object $test, array $overrides = []): array
{
    return array_merge([
        'lessor_company_id' => (string) $test->lessor->id,
        'contract_number' => 'LSG-001',
        'description' => 'Leasing macchinario',
        'payment_bank_account_id' => (string) $test->bank->id,
        'currency' => 'EUR',
        'asset_value' => '100000.00',
        'initial_down_payment_maxicanone' => '10000.00',
        'monthly_installments_count' => 48,
        'periodic_installment_amount' => '2000.00',
        'final_redemption_buyout_amount' => '5000.00',
        'start_date' => '2026-07-01',
        'accounting_method' => 'financial_commitment_oic12',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function dlGuaranteePayload(object $test, array $overrides = []): array
{
    return array_merge([
        'issuer_bank_or_insurance_id' => (string) $test->lender->id,
        'beneficiary_partner_id' => (string) $test->lessor->id,
        'guarantee_number' => 'FID-001',
        'guarantee_purpose' => 'performance_bond',
        'currency' => 'EUR',
        'guaranteed_amount' => '100000.00',
        'commission_rate_percent' => '0.5',
        'commission_billing_frequency' => 'quarterly',
        'issue_date' => '2026-01-10',
        'expiry_date' => '2026-12-31',
    ], $overrides);
}

/**
 * Creates a loan through the API and returns its id.
 *
 * @param  array<string, mixed>  $overrides
 */
function dlCreateLoan(object $test, array $overrides = [], bool $activate = true): string
{
    $id = (string) $test->postJson(DL_API.'/loans', dlLoanPayload($test, $overrides))->assertCreated()->json('data.id');
    if ($activate) {
        $test->postJson(DL_API.'/loans/'.$id.'/activate')->assertOk();
    }

    return $id;
}

/**
 * @param  array<string, mixed>  $overrides
 */
function dlCreateLease(object $test, array $overrides = []): string
{
    return (string) $test->postJson(DL_API.'/leasing', dlLeasePayload($test, $overrides))->assertCreated()->json('data.id');
}
