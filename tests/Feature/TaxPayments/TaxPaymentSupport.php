<?php

declare(strict_types=1);

use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Database\Seeders\TaxPaymentComplianceReferenceSeeder;
use Database\Seeders\TaxPaymentTranslationsSeeder;
use Database\Seeders\TranslationSeeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Models\FiscalPeriod;
use Modules\GeneralLedger\Models\FiscalYear;
use Modules\GeneralLedger\Models\VatSettlement;
use Modules\GeneralLedger\Models\WithholdingSettlement;
use Modules\GeneralLedger\Models\WithholdingSettlementLine;

require_once __DIR__.'/../Logistics/fixtures.php';

const TP_API = '/api/v1/tax-payments';

/**
 * Builders of the tax payment tests (Mod 165): an Italian company with an administrator, the dictionaries and the reference data (codici tributo, legal
 * interest rates, sanction bands, Swiss rules) and an open fiscal period for the F24 journal entries.
 */
function tpSetUp(object $test, string $role = 'admin'): void
{
    DB::statement('PRAGMA defer_foreign_keys = ON');
    $test->seed(TranslationSeeder::class);
    (new TaxPaymentTranslationsSeeder)->run();
    (new TaxPaymentComplianceReferenceSeeder)->run();

    $test->tenant = logisticsTenant('Azienda Fiscale');
    app(TenantContext::class)->setTenant($test->tenant);
    $test->actor = logisticsUser($test->tenant, $role);
    tpOpenFiscalPeriod($test->tenant, CarbonImmutable::parse('2026-06-15'));
}

function tpOpenFiscalPeriod(object $tenant, CarbonImmutable $day): FiscalPeriod
{
    $year = FiscalYear::create([
        'tenant_id' => $tenant->id,
        'year_code' => 'FY'.$day->year,
        'start_date' => $day->startOfYear()->toDateString(),
        'end_date' => $day->endOfYear()->toDateString(),
        'status' => 'open',
    ]);

    return FiscalPeriod::create([
        'tenant_id' => $tenant->id,
        'fiscal_year_id' => $year->id,
        'period_number' => 1,
        'period_name' => (string) $day->year,
        'start_date' => $day->startOfYear()->toDateString(),
        'end_date' => $day->endOfYear()->toDateString(),
        'status' => 'open',
    ]);
}

/**
 * @param  array<string, mixed>  $overrides
 */
function tpProfile(object $test, array $overrides = []): void
{
    $test->putJson(TP_API.'/profile', array_merge([
        'fiscal_code' => '00743110157',
        'vat_number' => '00743110157',
        'taxpayer_name' => 'Azienda Fiscale Srl',
        'canton_code' => 'TI',
        'debtor_iban' => 'CH9300762011623852957',
        'inps_matricola' => '1234567890',
        'inps_office_code' => '1234',
    ], $overrides))->assertOk();
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function tpLinePayload(array $overrides = []): array
{
    return array_merge(['section' => 'erario', 'tax_code' => '6002', 'installment' => '02', 'reference_year' => '2026', 'debit_amount' => '300.00', 'credit_amount' => '0.00'], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed> the data of the created F24
 */
function tpCreateF24(object $test, array $overrides = []): array
{
    return $test->postJson(TP_API.'/f24', array_merge([
        'payment_due_date' => '2026-03-16',
        'lines' => [tpLinePayload()],
    ], $overrides))->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 */
function tpVatSettlement(object $test, string $from, string $to, array $overrides = []): VatSettlement
{
    $start = CarbonImmutable::parse($from);

    return VatSettlement::create($overrides + [
        'tenant_id' => $test->tenant->id,
        'country' => 'IT',
        'currency' => 'EUR',
        'year' => $start->year,
        'period' => $start->month,
        'period_type' => 'monthly',
        'period_from' => $from,
        'period_to' => $to,
        'status' => 'posted',
        'output_vat_amount' => '1000.0000',
        'input_vat_amount' => '700.0000',
        'taxable_turnover' => '4545.45',
        'passive_operations' => '3181.82',
        'net_vat_payable' => '300.0000',
        'payable_amount' => '300.00',
    ]);
}

function tpWithholding(object $test, int $month, string $withheld): WithholdingSettlement
{
    $settlement = WithholdingSettlement::create([
        'tenant_id' => $test->tenant->id, 'year' => 2026, 'month' => $month, 'currency' => 'EUR', 'total_withheld' => $withheld, 'total_f24' => $withheld,
        'due_date' => '2026-03-16', 'status' => 'calculated',
    ]);

    WithholdingSettlementLine::create([
        'tenant_id' => $test->tenant->id, 'withholding_settlement_id' => $settlement->id, 'passive_invoice_id' => (string) Str::uuid(), 'supplier_payment_id' => (string) Str::uuid(),
        'supplier_id' => (string) Str::uuid(), 'invoice_number' => 'F'.Str::random(4), 'paid_at' => '2026-02-10', 'withholding_type' => 'professional', 'reason' => 'A', 'f24_code' => '1040',
        'gross_paid' => '1000.00', 'taxable_amount' => '1000.00', 'withheld_amount' => $withheld,
    ]);

    return $settlement;
}
