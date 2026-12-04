<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Seeding\Domains;

use App\Models\User;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\Payroll\Models\PayrollRun;
use Modules\Payroll\Services\PayrollRunService;
use Modules\Payroll\Services\PayrollSetupService;
use Modules\SandboxProvisioning\Seeding\Contracts\DemoDomainSeeder;
use Modules\SandboxProvisioning\Seeding\DemoSeedContext;
use Modules\SandboxProvisioning\Seeding\Domains\Support\AccountMap;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoDb;
use Modules\SandboxProvisioning\Seeding\Domains\Support\DemoLedger;
use Modules\SandboxProvisioning\Seeding\Domains\Support\Identifiers;

/**
 * Employees and monthly payroll of the demo company, calculated by the real payroll engines of the ERP.
 *
 * Swiss company: 15 employees with permits B, C and G (cross-border commuters resident in Como, Varese and Lecco, under the old and the new frontier
 * regime), AHV/IV/EO, ALV, UVG, BVG/LPP and the Quellensteuer of the B and G employees, run through the Swiss engine (Swissdec wage types).
 * Italian company: 14 employees under the metalworking collective agreement, INPS, IRPEF, regional and municipal surcharges and TFR, run through the
 * Italian engine (LUL payslips). Each month of the history is calculated, approved and finalized; the finalization posts the run to the general ledger
 * through the payroll ledger service; the net pay, the social contributions and the withholding taxes are then paid from the bank.
 */
final class PayrollDemoSeeder implements DemoDomainSeeder
{
    /**
     * first name, last name, job title, department, permit, residence key, monthly or annual gross, birth year, sex, children, hire date, persona
     *
     * @var list<array{0: string, 1: string, 2: string, 3: string, 4: string, 5: string, 6: float, 7: int, 8: string, 9: int, 10: string, 11: ?string}>
     */
    private const array CH_ROSTER = [
        ['Marco', 'Bernasconi', 'Direttore generale', 'ADM', 'C', 'lugano', 148000, 1971, 'M', 2, '2012-03-01', 'CEO'],
        ['Elena', 'Gerosa', 'Responsabile amministrazione e finanza', 'ADM', 'C', 'lugano', 128000, 1976, 'F', 1, '2014-09-01', 'CFO'],
        ['Chiara', 'Pedrazzini', 'Responsabile risorse umane', 'ADM', 'C', 'mendrisio', 104000, 1984, 'F', 0, '2017-05-01', 'HRManager'],
        ['Stefan', 'Keller', 'Responsabile vendite Svizzera tedesca', 'ZH', 'B', 'zurich', 118000, 1982, 'M', 1, '2021-02-01', 'SalesAgent'],
        ['Luca', 'Mazzola', 'Responsabile magazzino e logistica', 'PROD', 'B', 'lugano', 86000, 1985, 'M', 2, '2022-06-01', 'WarehouseManager'],
        ['Giorgio', 'Crivelli', 'Capo produzione', 'PROD', 'C', 'lugano', 112000, 1973, 'M', 3, '2010-01-01', null],
        ['Matteo', 'Cattaneo', 'Operatore CNC senior', 'PROD', 'C', 'bellinzona', 84000, 1979, 'M', 2, '2013-04-01', null],
        ['Sara', 'Beretta', 'Progettista CAM', 'PSA', 'B', 'lugano', 98000, 1990, 'F', 0, '2023-03-01', null],
        ['Andrea', 'Colombo', 'Operatore CNC', 'PROD', 'G', 'como', 76000, 1987, 'M', 1, '2016-02-01', null],
        ['Paolo', 'Ferrari', 'Rettificatore', 'PROD', 'G', 'varese', 74000, 1983, 'M', 2, '2019-09-01', null],
        ['Francesca', 'Ricci', 'Controllo qualità e metrologia', 'PROD', 'G', 'como', 79000, 1991, 'F', 0, '2021-01-01', null],
        ['Stefano', 'Rossi', 'Operatore CNC', 'PROD', 'G', 'lecco', 72000, 1989, 'M', 1, '2022-10-01', 'Employee'],
        ['Laura', 'Bianchi', 'Progettista meccanico', 'PSA', 'G', 'varese', 96000, 1992, 'F', 0, '2024-04-01', null],
        ['Davide', 'Gianella', 'Addetto vendite e assistenza clienti', 'VEND', 'B', 'lugano', 82000, 1994, 'M', 0, '2025-02-01', null],
        ['Giulia', 'Lombardi', 'Amministrazione e contabilità', 'ADM', 'B', 'mendrisio', 78000, 1995, 'F', 0, '2024-09-01', null],
    ];

    /**
     * first name, last name, job title, department, level, monthly base salary, birth year, sex, children, hire date, persona
     *
     * @var list<array{0: string, 1: string, 2: string, 3: string, 4: string, 5: float, 6: int, 7: string, 8: int, 9: string, 10: ?string}>
     */
    private const array IT_ROSTER = [
        ['Giovanni', 'Beretta', 'Direttore generale', 'ADM', 'Q', 4200, 1968, 'M', 2, '2009-02-01', 'CEO'],
        ['Anna', 'Colombo', 'Responsabile amministrazione e finanza', 'ADM', 'Q', 3500, 1975, 'F', 1, '2013-05-01', 'CFO'],
        ['Silvia', 'Ferrari', 'Responsabile risorse umane', 'ADM', '7', 2850, 1983, 'F', 0, '2016-09-01', 'HRManager'],
        ['Roberto', 'Gerosa', 'Responsabile commerciale', 'VEN', '7', 3000, 1979, 'M', 2, '2015-03-01', 'SalesAgent'],
        ['Marco', 'Villa', 'Responsabile magazzino', 'PROD', '6', 2450, 1981, 'M', 2, '2018-01-01', 'WarehouseManager'],
        ['Franco', 'Brambilla', 'Capo officina', 'PROD', '6', 2600, 1972, 'M', 3, '2008-04-01', null],
        ['Luca', 'Pozzi', 'Tornitore CNC', 'PROD', '5', 2200, 1986, 'M', 1, '2014-06-01', null],
        ['Davide', 'Sala', 'Fresatore CNC', 'PROD', '5', 2200, 1989, 'M', 0, '2017-10-01', null],
        ['Massimo', 'Radice', 'Saldatore qualificato', 'PROD', '5', 2150, 1980, 'M', 2, '2012-01-01', null],
        ['Simone', 'Ghezzi', 'Carpentiere', 'PROD', '4', 2050, 1993, 'M', 0, '2020-02-01', 'Employee'],
        ['Elena', 'Corti', 'Disegnatrice tecnica', 'COMM', '6', 2400, 1991, 'F', 0, '2019-09-01', null],
        ['Paolo', 'Mauri', 'Capocantiere commesse pubbliche', 'COMM', '6', 2550, 1977, 'M', 2, '2011-11-01', null],
        ['Chiara', 'Riva', 'Addetta amministrazione e fatturazione', 'ADM', '4', 2000, 1996, 'F', 0, '2022-04-01', null],
        ['Matteo', 'Fumagalli', 'Operaio generico', 'PROD', '3', 1850, 2001, 'M', 0, '2025-03-01', null],
    ];

    /** Belfiore codes of the birth municipalities used for the generated codici fiscali. */
    private const array BELFIORE = ['milano' => 'F205', 'como' => 'C933', 'varese' => 'L682', 'lecco' => 'E507', 'monza' => 'F704', 'bergamo' => 'A794'];

    public function code(): string
    {
        return 'payroll';
    }

    public function supports(DemoSeedContext $context): bool
    {
        return $context->isSwiss() || $context->isItalian();
    }

    public function seed(DemoSeedContext $context): int
    {
        $rows = $context->isSwiss() ? $this->swissEmployees($context) : $this->italianEmployees($context);
        $rows += $this->setup($context);
        $rows += $this->runs($context);

        return $rows;
    }

    private function swissEmployees(DemoSeedContext $context): int
    {
        $tenantId = $context->tenantId();
        $employees = [];
        $profiles = [];
        $permits = [];
        $towns = [
            'lugano' => ['Lugano', '6900', 'TI'], 'mendrisio' => ['Mendrisio', '6850', 'TI'], 'bellinzona' => ['Bellinzona', '6500', 'TI'], 'zurich' => ['Zürich', '8005', 'ZH'],
            'como' => ['Como', '22100', 'CO'], 'varese' => ['Varese', '21100', 'VA'], 'lecco' => ['Lecco', '23900', 'LC'],
        ];
        $bag = [];

        foreach (self::CH_ROSTER as $i => [$first, $last, $title, $dept, $permit, $town, $salary, $birthYear, $sex, $children, $hire, $persona]) {
            $n = $i + 1;
            $id = $context->id('employee-'.$n);
            $isG = $permit === 'G';
            $birth = CarbonImmutable::create($birthYear, 1 + ($n * 5) % 12, 1 + ($n * 7) % 27)->toDateString();
            [$city, $zip, $region] = $towns[$town];
            $country = $isG ? 'IT' : 'CH';
            $slug = $context->slug($first.'.'.$last);
            $iban = Identifiers::swissIban('00762', (string) (200_000_000_000 + $n * 7_919));
            $ahv = Identifiers::avsNumber(1_000_000 + $n * 37_717);
            $cf = $isG ? Identifiers::codiceFiscale($last, $first, $birth, $sex, self::BELFIORE[$town]) : null;
            $costCenter = $context->get('cost_center.'.$dept);
            $regime = $isG ? (CarbonImmutable::parse($hire) < CarbonImmutable::create(2023, 7, 17) ? 'old' : 'new') : null;
            $married = $children > 0 || $n % 3 === 0;

            $employees[] = [
                'id' => $id,
                'tenant_id' => $tenantId,
                'user_id' => $persona !== null ? $context->personaUserId($persona) : null,
                'employee_number' => sprintf('E%03d', $n),
                'first_name' => $first,
                'last_name' => $last,
                'full_name' => $first.' '.$last,
                'work_email' => $slug.'@ticino-precision.sandbox.invalid',
                'birth_date' => $birth,
                'gender' => $sex === 'F' ? 'female' : 'male',
                'nationality' => $isG ? 'IT' : ($permit === 'C' ? 'CH' : ($n % 2 === 0 ? 'DE' : 'IT')),
                'tax_code' => $cf,
                'social_security_number' => $ahv,
                'cost_center_id' => null,
                'employment_status' => 'active',
                'employment_type' => 'full_time',
                'hire_date' => $hire,
                'base_annual_salary' => $salary,
                'hourly_cost_rate' => round($salary / 2080, 2),
                'currency' => 'CHF',
                'fte_ratio' => 1,
                'work_schedule_code' => 'STD-42H',
                'approval_status' => 'approved',
                'tax_residency_country' => $country,
                'domicile_address' => 'Via '.['Roma', 'Cantonale', 'Mazzini', 'Verdi', 'Dante'][$n % 5].' '.(3 + $n),
                'domicile_postal_code' => $zip,
                'domicile_city' => $city,
                'is_within_20km_border_zone' => $isG,
                'marital_status' => $married ? 'married' : 'single',
                'dependent_children_count' => $children,
                'swiss_ahv_number' => $ahv,
                'italian_codice_fiscale' => $cf,
                'iban' => $iban,
                'bic_swift' => 'BSCTCH22XXX',
                'bank_name' => 'Banca dello Stato del Cantone Ticino (demo)',
                'is_eu_eea_ch_citizen' => true,
                'metadata' => ['job_title' => $title, 'department_code' => $dept, 'cost_center' => $costCenter],
            ];

            $profiles[] = [
                'id' => $context->id('payroll-profile-'.$n),
                'tenant_id' => $tenantId,
                'employee_id' => $id,
                'social_security_number' => $ahv,
                'iban' => $iban,
                'street' => 'Via '.['Roma', 'Cantonale', 'Mazzini', 'Verdi', 'Dante'][$n % 5],
                'house_number' => (string) (3 + $n),
                'postal_code' => $zip,
                'city' => $city,
                'gender' => $sex,
                'residence_permit' => $permit,
                'residence_country' => $country,
                'residence_canton' => $isG ? null : $region,
                'work_canton' => $dept === 'ZH' ? 'ZH' : 'TI',
                'civil_status' => $married ? 'married' : 'single',
                'pay_type' => 'monthly',
                'salary_installments_per_year' => 12,
                'weekly_hours' => 42,
                'holiday_weeks' => 5,
                'is_withholding_tax_subject' => $permit !== 'C',
                'withholding_tax_code' => $permit === 'C' ? null : ($married ? 'B'.min($children, 3).'N' : 'A0N'),
                'withholding_tax_rate_percent' => $permit === 'C' ? null : ($isG ? [6.5, 7.8, 5.9, 8.2, 9.0][$n % 5] : [8.4, 10.1, 6.8][$n % 3]),
                'non_occupational_accident_rate_percent' => 1.2,
                'occupational_accident_rate_percent' => 0.6,
                'daily_sickness_rate_percent' => 0.5,
                'family_allowance_fund_rate_percent' => 1.4,
                'pension_fund_employee_rate_percent' => 7.0,
                'italian_tax_code' => $cf,
                'birth_place' => $isG ? ucfirst($town) : null,
                'frontier_regime' => $regime,
                'frontier_status_valid_from' => $isG ? $hire : null,
                'frontier_commune_in_zone' => $isG ? true : null,
                'frontier_returns_daily' => true,
                'swiss_permit_type' => $permit,
                'swiss_permit_number' => $permit.'-'.str_pad((string) (4_000_000 + $n * 913), 7, '0', STR_PAD_LEFT),
                'swiss_permit_valid_until' => $permit === 'C' ? null : CarbonImmutable::parse($hire)->addYears(5 + $n % 3)->toDateString(),
            ];

            $permits[] = [
                'id' => $context->id('swiss-permit-'.$n),
                'tenant_id' => $tenantId,
                'employee_id' => $id,
                'permit_type' => $permit,
                'permit_number' => $permit.'-'.str_pad((string) (4_000_000 + $n * 913), 7, '0', STR_PAD_LEFT),
                'issuing_canton' => $permit === 'G' ? 'TI' : $region,
                'issue_date' => $hire,
                'permit_expiry_date' => $permit === 'C' ? null : CarbonImmutable::parse($hire)->addYears(5)->toDateString(),
                'cross_border_regime' => $isG ? ($regime === 'old' ? 'OldFrontier' : 'NewFrontier') : 'NotApplicable',
                'first_cross_border_employment_date' => $isG ? $hire : null,
                'weekly_return_confirmed' => $isG,
                'weekly_return_last_verified_at' => $isG ? $context->anchorDate->subDays(20)->toDateString() : null,
                'remote_work_days_cap_percent' => 25,
                'annual_working_days_baseline' => 220,
                'remote_work_days_used_ytd' => $isG ? 12 + $n : 0,
            ];
            $bag[] = ['id' => $id, 'name' => $first.' '.$last, 'permit' => $permit, 'user_id' => $persona !== null ? $context->personaUserId($persona) : null];
        }
        $context->put('employees', $bag);

        return DemoDb::insert($context, 'hr_employees', $employees)
            + DemoDb::insert($context, 'payroll_employee_profiles', $profiles)
            + DemoDb::insert($context, 'swiss_work_permit_profiles', $permits);
    }

    private function italianEmployees(DemoSeedContext $context): int
    {
        $tenantId = $context->tenantId();
        $employees = [];
        $profiles = [];
        $bag = [];
        $towns = ['milano', 'monza', 'bergamo', 'como', 'varese', 'lecco'];
        $agreementId = $context->id('collective-agreement-metal');

        foreach (self::IT_ROSTER as $i => [$first, $last, $title, $dept, $level, $monthly, $birthYear, $sex, $children, $hire, $persona]) {
            $n = $i + 1;
            $id = $context->id('employee-'.$n);
            $birth = CarbonImmutable::create($birthYear, 1 + ($n * 5) % 12, 1 + ($n * 7) % 27)->toDateString();
            $town = $towns[$n % count($towns)];
            $cf = Identifiers::codiceFiscale($last, $first, $birth, $sex, self::BELFIORE[$town]);
            $slug = $context->slug($first.'.'.$last);
            $iban = Identifiers::italianIban('03069', '09400', (string) (400_000_000_000 + $n * 7_919));
            $annual = round($monthly * 13, 2);
            $married = $children > 0 || $n % 3 === 0;

            $employees[] = [
                'id' => $id,
                'tenant_id' => $tenantId,
                'user_id' => $persona !== null ? $context->personaUserId($persona) : null,
                'employee_number' => sprintf('D%03d', $n),
                'first_name' => $first,
                'last_name' => $last,
                'full_name' => $first.' '.$last,
                'work_email' => $slug.'@meccanica-lombarda.sandbox.invalid',
                'birth_date' => $birth,
                'gender' => $sex === 'F' ? 'female' : 'male',
                'nationality' => 'IT',
                'tax_code' => $cf,
                'department_id' => null,
                'employment_status' => 'active',
                'employment_type' => 'full_time',
                'hire_date' => $hire,
                'base_annual_salary' => $annual,
                'hourly_cost_rate' => round($annual / 1720, 2),
                'currency' => 'EUR',
                'fte_ratio' => 1,
                'work_schedule_code' => 'STD-40H',
                'approval_status' => 'approved',
                'tax_residency_country' => 'IT',
                'domicile_city' => ucfirst($town),
                'marital_status' => $married ? 'married' : 'single',
                'dependent_children_count' => $children,
                'italian_codice_fiscale' => $cf,
                'iban' => $iban,
                'bank_name' => 'Banca Meneghina S.p.A. (demo)',
                'is_eu_eea_ch_citizen' => true,
                'metadata' => ['job_title' => $title, 'department_code' => $dept, 'cost_center' => $context->get('cost_center.'.$dept)],
            ];
            $profiles[] = [
                'id' => $context->id('payroll-profile-'.$n),
                'tenant_id' => $tenantId,
                'employee_id' => $id,
                'iban' => $iban,
                'gender' => $sex,
                'residence_country' => 'IT',
                'civil_status' => $married ? 'married' : 'single',
                'pay_type' => 'monthly',
                'salary_installments_per_year' => 13,
                'weekly_hours' => 40,
                'holiday_weeks' => 4,
                'collective_agreement_code' => 'CCNL-METAL',
                'contract_level' => $level,
                'inps_qualification' => in_array($level, ['Q', '7'], true) ? 'impiegato' : (in_array($level, ['3', '4', '5'], true) ? 'operaio' : 'impiegato'),
                'region_code' => 'LOM',
                'municipality_code' => self::BELFIORE['milano'],
                'birth_place' => ucfirst($town),
                'italian_tax_code' => $cf,
                'regional_surcharge_rate_percent' => 1.73,
                'municipal_surcharge_rate_percent' => 0.8,
            ];
            $bag[] = ['id' => $id, 'name' => $first.' '.$last, 'level' => $level, 'user_id' => $persona !== null ? $context->personaUserId($persona) : null];
        }
        $context->put('employees', $bag);

        $levels = ['3' => 1750, '4' => 1850, '5' => 1980, '5S' => 2100, '6' => 2200, '7' => 2500, 'Q' => 2900];
        $levelRows = [];
        foreach ($levels as $level => $minimum) {
            $levelRows[] = ['id' => $context->id('collective-level-'.$level), 'tenant_id' => $tenantId, 'agreement_id' => $agreementId, 'level' => $level, 'description' => 'Livello '.$level.' CCNL metalmeccanica industria (valore indicativo)', 'monthly_minimum' => $minimum];
        }

        return DemoDb::insert($context, 'hr_employees', $employees)
            + DemoDb::insert($context, 'payroll_collective_agreements', [[
                'id' => $agreementId, 'tenant_id' => $tenantId, 'code' => 'CCNL-METAL', 'name' => 'CCNL metalmeccanica industria (valori indicativi)',
                'weekly_hours' => 40, 'installments' => 13, 'fourteenth_month' => 7, 'notes' => 'Minimi tabellari indicativi, da verificare con il CCNL vigente.',
            ]])
            + DemoDb::insert($context, 'payroll_collective_agreement_levels', $levelRows)
            + DemoDb::insert($context, 'payroll_employee_profiles', $profiles);
    }

    private function setup(DemoSeedContext $context): int
    {
        $tenantId = $context->tenantId();
        $ledger = DemoLedger::of($context);
        $rows = 0;

        if ($context->isSwiss()) {
            app(PayrollSetupService::class)->ensureSwissSetup();
            DB::table('payroll_swiss_settings')->where('tenant_id', $tenantId)->update([
                'nbu_employee_rate_percent' => 1.2,
                'bu_employer_rate_percent' => 0.6,
                'ktg_employee_rate_percent' => 0.5,
                'ktg_employer_rate_percent' => 0.5,
                'fak_employer_rate_percent' => 1.4,
                'bvg_employer_share_percent' => 55,
                'default_work_canton' => 'TI',
                'ahv_member_number' => '123.456',
                'uvg_insurer' => 'Assicuratore infortuni (demo)',
                'bvg_insurer' => 'Fondazione collettiva LPP (demo)',
            ]);
        } else {
            $rows += DemoDb::insert($context, 'payroll_italian_settings', [[
                'id' => $context->id('payroll-italian-settings'), 'tenant_id' => $tenantId, 'inps_company_number' => '4812345600', 'inps_office_code' => 'MILANO',
                'inail_code' => '12345678', 'employee_inps_rate_percent' => 9.19, 'employer_inps_rate_percent' => 29.0,
            ]]);
        }

        $rows += DemoDb::insert($context, 'payroll_ledger_settings', [[
            'id' => $context->id('payroll-ledger-settings'),
            'tenant_id' => $tenantId,
            'salary_expense_account_id' => $ledger->account(AccountMap::code($context, 'salaries')),
            'employer_cost_account_id' => $ledger->account(AccountMap::code($context, 'social_costs')),
            'expense_allowance_account_id' => $ledger->account(AccountMap::code($context, 'other_personnel')),
            'employee_payable_account_id' => $ledger->account(AccountMap::code($context, 'employees_payable')),
            'social_payable_account_id' => $ledger->account(AccountMap::code($context, 'social_payable')),
            'tax_payable_account_id' => $ledger->account(AccountMap::code($context, 'withholding_payable')),
            'non_cash_benefit_account_id' => $ledger->account(AccountMap::code($context, 'other_personnel')),
            'rounding_account_id' => $ledger->account(AccountMap::code($context, 'other_personnel')),
            'wage_type_accounts' => $context->isItalian() ? ['IT8100' => $ledger->account(AccountMap::code($context, 'tfr_fund'))] : null,
        ]]);

        return $rows;
    }

    /**
     * One run per month of the history: calculated, approved and finalized by the HR persona; then the bank payments of each finalized run.
     */
    private function runs(DemoSeedContext $context): int
    {
        $actorId = $context->personaUserId('HRManager') ?? $context->personaUserId('CFO');
        $actor = User::query()->findOrFail($actorId);
        $service = app(PayrollRunService::class);
        $ledger = DemoLedger::of($context);
        $rows = 0;
        $ch = $context->isSwiss();
        $anchor = $context->anchorDate;

        $month = $context->historyStart();
        $runs = [];
        while ($month <= $anchor) {
            $payDate = $month->setDay($ch ? 25 : 27);
            $closed = $month->endOfMonth() < $anchor && $payDate <= $anchor;
            $run = $service->calculate($context->tenant, $actor, (int) $month->format('Y'), (int) $month->format('n'), $payDate->toDateString());
            if ($closed) {
                $run = $service->approve($run, $actor);
                $run = $service->finalize($run, $actor);
                $runs[] = ['run' => $run, 'date' => $payDate, 'month' => $month];
            }
            $rows += 1 + $run->payslips->count();
            $month = $month->addMonthNoOverflow()->startOfMonth();
        }

        foreach ($runs as $item) {
            $rows += $this->payRun($context, $ledger, $item['run'], $item['date']);
        }
        $context->put('payroll.runs', count($runs));

        return $rows;
    }

    /**
     * Pays what the finalized payroll entry owes: net pay on the payment date, withholding taxes and social contributions the following month.
     */
    private function payRun(DemoSeedContext $context, DemoLedger $ledger, PayrollRun $run, CarbonImmutable $payDate): int
    {
        $entry = DB::table('journal_entries')
            ->where('tenant_id', $context->tenantId())
            ->where('source_document_type', 'payroll_run')
            ->where('source_document_id', $run->id)
            ->where('status', 'posted')
            ->first(['id']);
        if ($entry === null) {
            return 0;
        }

        $credits = DB::table('journal_lines as l')
            ->join('chart_of_accounts as a', 'a.id', '=', 'l.account_id')
            ->where('l.journal_entry_id', $entry->id)
            ->where('l.credit_amount', '>', 0)
            ->groupBy('a.account_code')
            ->selectRaw('a.account_code as code, sum(l.credit_amount) as amount')
            ->pluck('amount', 'code')
            ->map(static fn ($v): float => round((float) $v, 2))
            ->all();

        $netCode = AccountMap::code($context, 'employees_payable');
        $bank = AccountMap::code($context, 'bank');
        $posted = 0;
        $next = $payDate->addMonthNoOverflow()->setDay(15);
        while ($next->isWeekend()) {
            $next = $next->addDay();
        }

        foreach ($credits as $rawCode => $amount) {
            $code = (string) $rawCode;
            $isNet = $code === $netCode;
            $date = $isNet ? $payDate : $next;
            if ($date > $context->anchorDate || $amount <= 0) {
                continue;
            }
            $ledger->post($date, ($isNet ? 'Pagamento stipendi ' : 'Versamento oneri e ritenute ').$run->year.'-'.str_pad((string) $run->month, 2, '0', STR_PAD_LEFT), [
                ['account' => (string) $code, 'debit' => $amount, 'description' => $isNet ? 'Stipendi netti' : 'Oneri sociali e ritenute'],
                ['account' => $bank, 'credit' => $amount, 'description' => $isNet ? 'Bonifici stipendi' : 'Pagamento enti previdenziali e erario'],
            ], 'payroll_payment', $context->id('payroll-payment-'.$run->id.'-'.$code), 'PAY-'.$run->year.str_pad((string) $run->month, 2, '0', STR_PAD_LEFT));
            $posted += 3;
        }

        return $posted;
    }
}
