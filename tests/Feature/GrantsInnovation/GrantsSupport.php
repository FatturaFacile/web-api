<?php

declare(strict_types=1);

use App\Models\Tenant;
use App\Models\User;
use Database\Seeders\GrantsDictionarySeeder;
use Database\Seeders\GrantsReferenceDataSeeder;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\GeneralLedger\Models\FiscalPeriod;
use Modules\GeneralLedger\Models\FiscalYear;

require_once __DIR__.'/../Treasury/TreasurySupport.php';

const GR_API = '/api/v1/grants';
const GR_TEST_CUP = 'J12F24000010001';
const GR_TEST_CLAUSE = "Bene agevolato ai sensi dell'art. 38 D.L. 19/2024 (Piano Transizione 5.0)";

/**
 * Builders of the grants tests (Mod 385): an Italian company, a finance user signed in, the global dictionary and reference data, projects, dossiers,
 * assets with their depreciation plan and supplier invoices driven through the API. The clock stands on Monday 18 January 2027.
 */
function grSetUp(object $test, string $role = 'accountant'): void
{
    $test->travelTo('2027-01-18 09:00:00');
    $test->tenant = Tenant::create([
        'name' => 'Officina '.strtoupper(substr(md5((string) microtime(true)), 0, 5)),
        'legal_name' => 'Officina Meccanica Srl',
        'country' => 'IT',
        'default_currency' => 'EUR',
        'vat_number' => 'IT01234567897',
    ]);
    $test->otherTenant = Tenant::create(['name' => 'Altra Officina', 'legal_name' => 'Altra Officina Srl', 'country' => 'IT', 'default_currency' => 'EUR']);
    (new GrantsDictionarySeeder)->run();
    (new GrantsReferenceDataSeeder)->run();
    $test->actor = treasuryActor($test, $role);
    grOpenFiscalYears($test->tenant, 2026, 2033);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function grProjectPayload(array $overrides = []): array
{
    return array_merge([
        'code' => 'T50-'.strtoupper(Str::random(5)), 'title' => 'Packaging line 4', 'project_type' => 'Transition50_IT', 'cup_code' => GR_TEST_CUP,
        'granting_authority' => 'GSE', 'external_portal_ref' => 'GSE-PRACTICE-77', 'start_date' => '2026-09-01', 'end_date' => '2028-12-31',
        'total_approved_budget' => 1_000_000, 'approved_grant_amount' => 350_000,
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function grProject(object $test, array $overrides = []): array
{
    return $test->postJson(GR_API.'/projects', grProjectPayload($overrides))->assertCreated()->json('data');
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function grSwissProject(object $test, array $overrides = []): array
{
    return grProject($test, array_merge([
        'code' => 'INN-'.strtoupper(Str::random(5)), 'title' => 'Edge AI vision', 'project_type' => 'Innosuisse_CH', 'cup_code' => null, 'granting_authority' => 'Innosuisse',
        'external_portal_ref' => 'INNOLINK-5521', 'cash_contribution_budget' => 50_000, 'in_kind_contribution_budget' => 100_000,
    ], $overrides));
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function grDossierPayload(array $overrides = []): array
{
    return array_merge([
        'investment_amount' => 1_000_000, 'pv_investment_amount' => 0, 'energy_reduction_facility_pct' => 4, 'energy_reduction_process_pct' => null,
        'pv_module_enea_registry_tier' => 'none',
    ], $overrides);
}

/**
 * @param  array<string, mixed>  $overrides
 * @return array<string, mixed>
 */
function grDossier(object $test, string $projectId, array $overrides = []): array
{
    return $test->postJson(GR_API.'/projects/'.$projectId.'/dossiers', grDossierPayload($overrides))->assertCreated()->json('data');
}

/**
 * A fixed asset of the company with its statutory depreciation plan (one row per year, booked in December).
 *
 * @param  array<int, float>  $depreciationByYear
 */
function grAsset(object $test, array $depreciationByYear = [2027 => 100000.0, 2028 => 150000.0, 2029 => 150000.0, 2030 => 100000.0], float $base = 500000.0): string
{
    $tenantId = (string) $test->tenant->id;
    $categoryId = (string) Str::uuid();
    $assetId = (string) Str::uuid();

    DB::table('eam_asset_categories')->insert(['id' => $categoryId, 'tenant_id' => $tenantId, 'code' => 'MACH', 'name' => 'Machinery', 'created_at' => now(), 'updated_at' => now()]);
    DB::table('eam_fixed_assets')->insert([
        'id' => $assetId, 'tenant_id' => $tenantId, 'category_id' => $categoryId, 'asset_number' => 'FA-'.strtoupper(Str::random(5)), 'name' => 'Packaging line 4',
        'depreciable_base' => $base, 'acquisition_cost' => $base, 'capitalized_cost' => $base, 'depreciation_rate_percent' => 20, 'created_at' => now(), 'updated_at' => now(),
    ]);

    $accumulated = 0.0;

    foreach ($depreciationByYear as $year => $amount) {
        $opening = $base - $accumulated;
        $accumulated += $amount;
        DB::table('eam_depreciation_schedules')->insert([
            'id' => (string) Str::uuid(), 'tenant_id' => $tenantId, 'asset_id' => $assetId, 'period_code' => $year.'-12', 'depreciation_method' => 'straight_line',
            'opening_book_value' => $opening, 'depreciation_amount' => $amount, 'closing_book_value' => $base - $accumulated, 'accumulated_depreciation' => $accumulated,
            'created_at' => now(), 'updated_at' => now(),
        ]);
    }

    return $assetId;
}

/**
 * Walks a dossier through the GSE ex-ante, the interconnection, the GSE ex-post and the auditor certification: the F24 quotas unlock.
 *
 * @return array<string, mixed>
 */
function grUnlock(object $test, string $dossierId): array
{
    $test->postJson(GR_API.'/dossiers/'.$dossierId.'/ex-ante', ['protocol' => 'GSE-EA-1', 'date' => '2026-12-10', 'status' => 'accepted'])->assertOk();
    $test->postJson(GR_API.'/dossiers/'.$dossierId.'/interconnection', ['date' => '2027-01-15', 'verified' => true])->assertOk();
    $test->postJson(GR_API.'/dossiers/'.$dossierId.'/ex-post', ['protocol' => 'GSE-EP-1', 'date' => '2027-01-16', 'status' => 'submitted'])->assertOk();

    return $test->postJson(GR_API.'/dossiers/'.$dossierId.'/auditor-certification', ['reference' => 'REV-2027-9', 'date' => '2027-01-17', 'certified' => true])
        ->assertOk()->json('data');
}

/**
 * A FatturaPA of a supplier of the project.
 *
 * @param  array{cup?: string|null, causale?: string|null, number?: string}  $parts
 */
function grInvoiceXml(array $parts = []): string
{
    $cup = array_key_exists('cup', $parts) ? $parts['cup'] : GR_TEST_CUP;
    $causale = array_key_exists('causale', $parts) ? $parts['causale'] : GR_TEST_CLAUSE;
    $number = $parts['number'] ?? 'FT-2027/1';
    $cupNode = $cup === null ? '' : "<DatiOrdineAcquisto><IdDocumento>PO-1</IdDocumento><CodiceCUP>{$cup}</CodiceCUP></DatiOrdineAcquisto>";
    $causaleNode = $causale === null ? '' : '<Causale>'.htmlspecialchars($causale, ENT_XML1).'</Causale>';

    return <<<XML
<?xml version="1.0" encoding="UTF-8"?>
<p:FatturaElettronica xmlns:p="http://ivaservizi.agenziaentrate.gov.it/docs/xsd/fatture/v1.2" versione="FPR12">
  <FatturaElettronicaHeader><CedentePrestatore><DatiAnagrafici><Anagrafica><Denominazione>Acme Macchine Srl</Denominazione></Anagrafica></DatiAnagrafici></CedentePrestatore></FatturaElettronicaHeader>
  <FatturaElettronicaBody>
    <DatiGenerali><DatiGeneraliDocumento><TipoDocumento>TD01</TipoDocumento><Numero>{$number}</Numero>{$causaleNode}</DatiGeneraliDocumento>{$cupNode}</DatiGenerali>
    <DatiBeniServizi><DettaglioLinee><NumeroLinea>1</NumeroLinea><Descrizione>Linea di confezionamento</Descrizione></DettaglioLinee></DatiBeniServizi>
  </FatturaElettronicaBody>
</p:FatturaElettronica>
XML;
}

/**
 * Hours of an employee booked through the API with the payroll figures given (no payslip is needed).
 *
 * @param  array<string, mixed>  $overrides
 */
function grTimesheetPayload(string $projectId, string $employeeId, array $overrides = []): array
{
    return array_merge([
        'project_id' => $projectId, 'employee_id' => $employeeId, 'period_year' => 2027, 'period_month' => 1, 'contribution_type' => 'RD_IT', 'hours_logged' => 100,
        'worked_hours' => 160, 'gross_salary' => 3000, 'social_contributions' => 900,
    ], $overrides);
}

/**
 * An employee of the test tenant linked to a user account (the identity allowed to sign the employee's timesheets as researcher).
 */
function grEmployeeFor(object $test, User $user): string
{
    $id = (string) Str::uuid();
    DB::table('hr_employees')->insert([
        'id' => $id, 'tenant_id' => $test->tenant->id, 'user_id' => $user->id, 'employee_number' => 'E-'.strtoupper(substr($id, 0, 6)),
        'first_name' => 'Ada', 'last_name' => 'Rossi', 'full_name' => 'Ada Rossi', 'work_email' => $id.'@example.com', 'hire_date' => '2020-01-01',
        'created_at' => now(), 'updated_at' => now(),
    ]);

    return $id;
}

/**
 * Signs in a second user of the tenant (the technical / project manager) and returns it.
 */
function grActAsManager(object $test): User
{
    return treasuryActor($test, 'accountant');
}

/**
 * The ledger needs an open period around the date of every posting: one open fiscal year per calendar year.
 */
function grOpenFiscalYears(Tenant $tenant, int $from, int $to): void
{
    for ($year = $from; $year <= $to; $year++) {
        $fiscalYear = FiscalYear::create([
            'tenant_id' => $tenant->id, 'year_code' => 'FY'.$year, 'start_date' => $year.'-01-01', 'end_date' => $year.'-12-31', 'status' => 'open',
        ]);
        FiscalPeriod::create([
            'tenant_id' => $tenant->id, 'fiscal_year_id' => $fiscalYear->id, 'period_number' => 1, 'period_name' => (string) $year,
            'start_date' => $year.'-01-01', 'end_date' => $year.'-12-31', 'status' => 'open',
        ]);
    }
}
