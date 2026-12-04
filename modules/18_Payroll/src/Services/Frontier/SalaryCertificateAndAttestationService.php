<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use App\Contracts\PdfGenerator;
use App\Services\Tenancy\TenantContext;
use Modules\HumanResources\Models\Employee;
use Modules\Payroll\Calculation\Dec;
use Modules\Payroll\Exports\CsvBuilder;
use Modules\Payroll\Exports\GeneratedFile;
use Modules\Payroll\Models\PayrollEmployeeProfile;
use Modules\Payroll\Models\PayrollFrontierWorkLog;
use Modules\Payroll\Models\PayrollFrontierYear;
use Modules\Payroll\Services\Withholding\WithholdingTaxAmounts;

/**
 * The documents of the cross-border employees: the data of the Swiss salary certificate with the annotations of box 15, the
 * border return attestation, the Art. 165 statement as PDF, and the data of the cantonal financial compensation to the
 * municipalities of the border zone.
 */
final class SalaryCertificateAndAttestationService
{
    public function __construct(
        private readonly FrontierRulesResolver $rules,
        private readonly FrontierProfileService $profiles,
        private readonly FrontierTeleworkService $telework,
        private readonly FrontierTaxStatementService $statements,
        private readonly FrontierDocumentLabels $labels,
        private readonly PdfGenerator $pdf,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function certificate(Employee $employee, int $year): array
    {
        $rules = $this->rules->forYear($year);
        $profile = $this->profile($employee);
        $regime = $this->profiles->classify($profile, $year, $rules)->effective;
        $amounts = WithholdingTaxAmounts::of($this->statements->closedPayslips($employee, $year));
        $municipality = $this->profiles->municipality($profile->frontier_municipality_istat);
        $ratio = (float) $this->telework->yearSummary($employee, $year)['projected_ratio_percent'];
        $tenant = $this->tenantContext->getTenant();
        $net = Dec::round(Dec::sub(Dec::sub($amounts['gross'], $amounts['social_contributions']), $amounts['tax']));
        $codes = array_values(array_filter([
            $regime === FrontierRegime::Old ? 'frontier_old_regime' : ($regime === FrontierRegime::New ? 'frontier_new_regime' : null),
            'teleworking_ratio',
            $municipality === null ? null : 'residence_municipality',
        ]));

        return [
            'year' => $year,
            'employee' => [
                'name' => (string) $employee->full_name,
                'birth_date' => $employee->birth_date?->format('Y-m-d'),
                'permit_type' => $profile->swiss_permit_type,
                'residence_municipality' => $municipality?->name,
            ],
            'employer' => ['name' => $tenant->legal_name ?? $tenant->name, 'uid' => $tenant->vat_number ?? $tenant->fiscal_code],
            'period' => [
                'from' => max("{$year}-01-01", $employee->hire_date?->format('Y-m-d') ?? "{$year}-01-01"),
                'to' => min("{$year}-12-31", $employee->termination_date?->format('Y-m-d') ?? "{$year}-12-31"),
            ],
            'boxes' => ['gross_chf' => $amounts['gross'], 'social_chf' => $amounts['social_contributions'], 'withholding_tax_chf' => $amounts['tax'], 'net_chf' => $net],
            'box_15' => [
                'regime' => $regime->value,
                'telework_ratio_percent' => $ratio,
                'residence_municipality' => $municipality === null ? null : ['name' => $municipality->name, 'istat_code' => $municipality->istat_code],
                'codes' => $codes,
            ],
        ];
    }

    public function certificatePdf(Employee $employee, int $year, string $locale): string
    {
        $data = $this->certificate($employee, $year);
        $labels = $this->labels->forLocale($locale);
        $remarks = [];

        foreach ($data['box_15']['codes'] as $code) {
            $remarks[] = match ($code) {
                'frontier_old_regime' => FrontierDocumentLabels::text($labels, 'XBORDER_PDF.CERT_REMARK_OLD'),
                'frontier_new_regime' => FrontierDocumentLabels::text($labels, 'XBORDER_PDF.CERT_REMARK_NEW'),
                'teleworking_ratio' => FrontierDocumentLabels::text($labels, 'XBORDER_PDF.CERT_REMARK_TELEWORK', ['percent' => number_format((float) $data['box_15']['telework_ratio_percent'], 2, '.', '')]),
                default => FrontierDocumentLabels::text($labels, 'XBORDER_PDF.CERT_REMARK_MUNICIPALITY', ['name' => (string) $data['box_15']['residence_municipality']['name'], 'istat' => (string) $data['box_15']['residence_municipality']['istat_code']]),
            };
        }

        return $this->pdf->render('payroll::frontier-salary-certificate', ['t' => $labels, 'data' => $data, 'remarks' => $remarks]);
    }

    /**
     * @return array<string, mixed>
     */
    public function attestation(Employee $employee, int $year): array
    {
        $rules = $this->rules->forYear($year);
        $profile = $this->profile($employee);
        $logs = PayrollFrontierWorkLog::query()->where('employee_id', $employee->id)->whereBetween('work_date', ["{$year}-01-01", "{$year}-12-31"])->get();
        $days = static fn (array $locations): float => (float) Dec::round(Dec::sum($logs->whereIn('location', $locations)->map(static fn (PayrollFrontierWorkLog $log): string => (string) $log->day_fraction)->all()));
        $swiss = $days([WorkLocation::SwissOffice->value, WorkLocation::BusinessTravelCh->value]);
        $nights = (int) (PayrollFrontierYear::query()->where('employee_id', $employee->id)->where('year', $year)->value('nights_away') ?? 0);
        $returnsDaily = $profile->frontier_returns_daily;

        return [
            'year' => $year,
            'days_in_switzerland' => $swiss,
            'remote_days_italy' => $days([WorkLocation::ItalyRemote->value]),
            'business_travel_days' => $days([WorkLocation::BusinessTravelCh->value, WorkLocation::BusinessTravelOther->value]),
            'leave_days' => $days([WorkLocation::LeaveHoliday->value]),
            'daily_return_days' => $returnsDaily === false ? 0.0 : $swiss,
            'nights_away' => $nights,
            'daily_return_compliant' => $returnsDaily !== false && $nights <= $rules->maximumNightsAway,
            'weekly_return' => $returnsDaily === false,
        ];
    }

    public function attestationPdf(Employee $employee, int $year, string $locale): string
    {
        return $this->pdf->render('payroll::frontier-attestation', [
            't' => $this->labels->forLocale($locale),
            'employee' => (string) $employee->full_name,
            'data' => $this->attestation($employee, $year),
        ]);
    }

    public function statementPdf(Employee $employee, int $year, ?string $rate, string $otherIncomeEur, string $locale): string
    {
        return $this->pdf->render('payroll::frontier-tax-statement', [
            't' => $this->labels->forLocale($locale),
            'data' => $this->statements->statement($employee, $year, $rate, $otherIncomeEur),
        ]);
    }

    /**
     * Days worked in Switzerland, gross pay and withholding tax by municipality of residence, for the workers of a regime.
     *
     * @return array<string, mixed>
     */
    public function municipalCompensation(int $year, string $regimeFilter = 'old'): array
    {
        $rules = $this->rules->forYear($year);
        $profiles = PayrollEmployeeProfile::query()->where('residence_country', 'IT')->get();
        $employees = Employee::query()->whereIn('id', $profiles->pluck('employee_id'))->get()->keyBy('id');
        $logs = PayrollFrontierWorkLog::query()->whereIn('employee_id', $profiles->pluck('employee_id'))->whereBetween('work_date', ["{$year}-01-01", "{$year}-12-31"])->get()->groupBy('employee_id');
        $groups = [];
        $unassigned = 0;

        foreach ($profiles as $profile) {
            $employee = $employees->get($profile->employee_id);
            $regime = $this->profiles->classify($profile, $year, $rules)->effective;

            if ($employee === null || $regime === FrontierRegime::NotCovered || ($regimeFilter !== 'all' && $regime->value !== $regimeFilter)) {
                continue;
            }

            $istat = $profile->frontier_municipality_istat;

            if ($istat === null || $istat === '') {
                $unassigned++;

                continue;
            }

            $amounts = WithholdingTaxAmounts::of($this->statements->closedPayslips($employee, $year));
            $swissDays = Dec::sum($logs->get($profile->employee_id, collect())->filter(static fn (PayrollFrontierWorkLog $log): bool => WorkLocation::from($log->location)->isSwissWork())->map(static fn (PayrollFrontierWorkLog $log): string => (string) $log->day_fraction)->all());
            $municipality = $this->profiles->municipality($istat);
            $group = $groups[$istat] ?? ['istat_code' => $istat, 'name' => $municipality?->name, 'province' => $municipality?->province, 'workers_count' => 0, 'days_worked_ch' => '0', 'gross_chf' => '0', 'withholding_tax_chf' => '0'];
            $group['workers_count']++;
            $group['days_worked_ch'] = Dec::add($group['days_worked_ch'], $swissDays);
            $group['gross_chf'] = Dec::add($group['gross_chf'], $amounts['gross']);
            $group['withholding_tax_chf'] = Dec::add($group['withholding_tax_chf'], $amounts['tax']);
            $groups[$istat] = $group;
        }

        ksort($groups);
        $rows = array_values(array_map(static fn (array $group): array => [...$group, 'days_worked_ch' => (float) Dec::round($group['days_worked_ch']), 'gross_chf' => Dec::round($group['gross_chf']), 'withholding_tax_chf' => Dec::round($group['withholding_tax_chf'])], $groups));
        $totals = [
            'workers_count' => array_sum(array_column($rows, 'workers_count')),
            'days_worked_ch' => array_sum(array_column($rows, 'days_worked_ch')),
            'gross_chf' => Dec::round(Dec::sum(array_column($rows, 'gross_chf'))),
            'withholding_tax_chf' => Dec::round(Dec::sum(array_column($rows, 'withholding_tax_chf'))),
            'unassigned_workers' => $unassigned,
        ];

        return ['year' => $year, 'regime' => $regimeFilter, 'rows' => $rows, 'totals' => $totals];
    }

    public function municipalCompensationFile(int $year, string $regimeFilter, string $locale): GeneratedFile
    {
        $labels = $this->labels->forLocale($locale);
        $data = $this->municipalCompensation($year, $regimeFilter);
        $csv = new CsvBuilder;
        $csv->row(...array_map(static fn (string $key): string => FrontierDocumentLabels::text($labels, $key), [
            'XBORDER_PDF.COMP_ISTAT', 'XBORDER_PDF.COMP_NAME', 'XBORDER_PDF.COMP_PROVINCE', 'XBORDER_PDF.COMP_WORKERS', 'XBORDER_PDF.COMP_DAYS', 'XBORDER_PDF.COMP_GROSS', 'XBORDER_PDF.COMP_TAX',
        ]));

        foreach ($data['rows'] as $row) {
            $csv->row($row['istat_code'], $row['name'], $row['province'], $row['workers_count'], $row['days_worked_ch'], $row['gross_chf'], $row['withholding_tax_chf']);
        }

        return new GeneratedFile("Ristorno_comuni_{$year}.csv", $csv->encoded(), FrontierDocumentLabels::text($labels, 'XBORDER_PDF.COMP_NOTE'));
    }

    private function profile(Employee $employee): PayrollEmployeeProfile
    {
        return PayrollEmployeeProfile::query()->where('employee_id', $employee->id)->first() ?? new PayrollEmployeeProfile(['employee_id' => $employee->id]);
    }
}
