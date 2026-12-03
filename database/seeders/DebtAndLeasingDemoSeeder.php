<?php

declare(strict_types=1);

namespace Database\Seeders;

use App\Models\Contact;
use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Database\Seeder;
use Modules\DebtAndLeasing\Application\Services\FacilityService;
use Modules\DebtAndLeasing\Application\Services\GuaranteeService;
use Modules\DebtAndLeasing\Application\Services\LeasingService;
use Modules\DebtAndLeasing\Application\Services\LoanService;
use Modules\DebtAndLeasing\Models\BankGuaranteeSurety;
use Modules\DebtAndLeasing\Models\FinancialLoanOrMortgage;
use Modules\DebtAndLeasing\Models\LeasingContractSchedule;

/**
 * Debt, leasing and guarantees (Mod 147) for the first company of the installation, so the PFN dashboard, the amortization
 * plans, the Nota Integrativa table and the guarantee alerts are populated in demo environments: an Italian mortgage, a Swiss
 * SARON mortgage (second rank amortizing in 15 years), a lease booked with OIC 12 and one with FER 13, a guarantee facility and
 * two guarantees. Partners are the first suppliers of the company. Idempotent: every record is keyed by its code or number.
 * Amounts and names are demo content; the interface texts are in the frontend dictionary seeders.
 */
final class DebtAndLeasingDemoSeeder extends Seeder
{
    public function run(): void
    {
        $tenant = Tenant::query()->orderBy('created_at')->first();
        if ($tenant === null) {
            return;
        }

        app(TenantContext::class)->runWithTenant($tenant, function (): void {
            $partners = Contact::query()->where('type', 'supplier')->orderBy('created_at')->limit(2)->get();
            if ($partners->isEmpty()) {
                return;
            }
            $bank = (string) $partners[0]->id;
            $lessor = (string) ($partners[1] ?? $partners[0])->id;

            $this->loans($bank);
            $this->leases($lessor);
            $this->guarantees($bank);
        });
    }

    private function loans(string $bank): void
    {
        $service = app(LoanService::class);
        $year = (int) now()->format('Y');

        if (! FinancialLoanOrMortgage::query()->where('code', 'DEMO-MUTUO-IT')->exists()) {
            $loan = $service->create([
                'bank_partner_id' => $bank,
                'code' => 'DEMO-MUTUO-IT',
                'description' => 'Mutuo ipotecario sede (demo)',
                'loan_type' => 'mortgage_it',
                'mortgage_rank' => 'first_rank',
                'currency' => 'EUR',
                'principal_amount' => '500000.00',
                'disbursement_date' => ($year - 1).'-03-01',
                'first_installment_date' => ($year - 1).'-04-01',
                'duration_months' => 180,
                'installment_frequency' => 'monthly',
                'interest_type' => 'floating_euribor_3m',
                'base_rate_percent' => '2.0000',
                'spread_bps' => '180',
                'amortization_method' => 'french_constant_installment',
                'day_count_convention' => 'act_360',
                'upfront_costs' => '2500.00',
                'early_settlement_penalty_percent' => '1.0000',
            ], null);
            $service->activate((string) $loan->id, null);
        }

        if (! FinancialLoanOrMortgage::query()->where('code', 'DEMO-HYPO-CH')->exists()) {
            $loan = $service->create([
                'bank_partner_id' => $bank,
                'code' => 'DEMO-HYPO-CH',
                'description' => 'Hypothek Betriebsliegenschaft (demo)',
                'loan_type' => 'swiss_saron_mortgage',
                'mortgage_rank' => 'second_rank',
                'currency' => 'CHF',
                'principal_amount' => '300000.00',
                'disbursement_date' => $year.'-01-01',
                'first_installment_date' => $year.'-04-01',
                'duration_months' => 120,
                'installment_frequency' => 'quarterly',
                'interest_type' => 'floating_saron_compound',
                'base_rate_percent' => '0.5000',
                'spread_bps' => '95',
                'floor_rate_percent' => '0.0000',
                'saron_lookback_days' => 5,
                'amortization_method' => 'swiss_direct_indirect',
                'amortization_mode' => 'direct',
                'amortizing_amount' => '300000.00',
                'amortization_months' => 120,
                'day_count_convention' => 'act_360',
            ], null);
            $service->activate((string) $loan->id, null);
        }
    }

    private function leases(string $lessor): void
    {
        $service = app(LeasingService::class);
        $year = (int) now()->format('Y');

        if (! LeasingContractSchedule::query()->where('contract_number', 'DEMO-LSG-OIC12')->exists()) {
            $service->create([
                'lessor_company_id' => $lessor,
                'contract_number' => 'DEMO-LSG-OIC12',
                'description' => 'Leasing macchinario (demo, metodo patrimoniale OIC 12)',
                'currency' => 'EUR',
                'asset_value' => '120000.00',
                'initial_down_payment_maxicanone' => '12000.00',
                'monthly_installments_count' => 48,
                'periodic_installment_amount' => '2300.00',
                'final_redemption_buyout_amount' => '1200.00',
                'start_date' => ($year - 1).'-07-01',
                'accounting_method' => 'financial_commitment_oic12',
            ], null);
        }

        if (! LeasingContractSchedule::query()->where('contract_number', 'DEMO-LSG-FER13')->exists()) {
            $service->create([
                'lessor_company_id' => $lessor,
                'contract_number' => 'DEMO-LSG-FER13',
                'description' => 'Leasing Fahrzeugflotte (demo, Swiss GAAP FER 13)',
                'currency' => 'CHF',
                'asset_value' => '80000.00',
                'initial_down_payment_maxicanone' => '8000.00',
                'monthly_installments_count' => 36,
                'periodic_installment_amount' => '2150.00',
                'final_redemption_buyout_amount' => '2000.00',
                'start_date' => $year.'-02-01',
                'accounting_method' => 'patrimonial_ifrs16_swiss_gaap',
            ], null);
        }
    }

    private function guarantees(string $bank): void
    {
        $facilities = app(FacilityService::class);
        $guarantees = app(GuaranteeService::class);
        $year = (int) now()->format('Y');

        $facility = collect($facilities->all())->firstWhere('code', 'DEMO-CASTELLETTO')
            ?? $facilities->create([
                'issuer_bank_id' => $bank,
                'code' => 'DEMO-CASTELLETTO',
                'description' => 'Castelletto fideiussorio (demo)',
                'currency' => 'EUR',
                'ceiling_amount' => '400000.00',
                'valid_from' => $year.'-01-01',
                'valid_until' => ($year + 1).'-12-31',
            ], null);

        foreach ([
            ['DEMO-FID-GARA', 'public_tender_deposit', '60000.00', '0.600000', now()->subMonths(2)->toDateString(), now()->addDays(20)->toDateString(), null, false, 0],
            ['DEMO-FID-BE', 'performance_bond', '150000.00', '0.500000', now()->subMonths(8)->toDateString(), now()->addMonths(10)->toDateString(), now()->addDays(10)->toDateString(), true, 60],
        ] as [$number, $purpose, $amount, $rate, $issue, $expiry, $completion, $renewal, $notice]) {
            if (BankGuaranteeSurety::query()->where('guarantee_number', $number)->exists()) {
                continue;
            }
            $guarantees->create([
                'issuer_bank_or_insurance_id' => $bank,
                'beneficiary_partner_id' => $bank,
                'credit_facility_line_id' => $facility->id,
                'guarantee_number' => $number,
                'guarantee_purpose' => $purpose,
                'description' => 'Fideiussione (demo)',
                'currency' => 'EUR',
                'guaranteed_amount' => $amount,
                'commission_rate_percent' => $rate,
                'commission_billing_frequency' => 'quarterly',
                'minimum_commission_amount' => '50.00',
                'issue_date' => $issue,
                'expiry_date' => $expiry,
                'project_completion_expected_date' => $completion,
                'auto_renewal_flag' => $renewal,
                'auto_renewal_notice_days' => $notice,
            ], null);
        }
    }
}
