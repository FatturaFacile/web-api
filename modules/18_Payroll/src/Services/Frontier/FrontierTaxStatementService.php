<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use App\Models\User;
use Illuminate\Support\Collection;
use Modules\HumanResources\Models\Employee;
use Modules\Payroll\Calculation\Dec;
use Modules\Payroll\Exceptions\PayrollException;
use Modules\Payroll\Models\PayrollEmployeeProfile;
use Modules\Payroll\Models\PayrollFrontierTaxStatement;
use Modules\Payroll\Models\PayrollRun;
use Modules\Payroll\Models\Payslip;
use Modules\Payroll\Services\Withholding\WithholdingTaxAmounts;

/**
 * Payslip level cross-border breakdown and the annual Art. 165 TUIR statement of the new frontier workers, built from the
 * closed payroll runs, frozen on request with the exchange rate it was calculated with.
 */
final class FrontierTaxStatementService
{
    public function __construct(
        private readonly FrontierRulesResolver $rules,
        private readonly FrontierProfileService $profiles,
        private readonly CrossBorderPayrollCalculatorService $payroll,
        private readonly Art165TaxCreditCalculatorService $art165,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function payslipBreakdown(Employee $employee, Payslip $payslip, ?string $rate): array
    {
        $payslip->loadMissing('lines');
        $rules = $this->rules->forYear((int) $payslip->year);
        $profile = $this->profile($employee);
        $regime = $this->profiles->classify($profile, (int) $payslip->year, $rules)->effective;
        $rate ??= $rules->chfEurRate;

        return [
            'payslip_id' => (string) $payslip->id,
            'period' => sprintf('%04d-%02d', $payslip->year, $payslip->month),
            ...$this->payroll->fromPayslip($payslip, $regime, $rules->swissSharePercent, (bool) $profile->frontier_apply_80_percent_basis, $rate),
        ];
    }

    /**
     * The Art. 165 statement of a year from the closed runs; the exchange rate is the request's or the one of the
     * parameters of the year.
     *
     * @return array<string, mixed>
     */
    public function statement(Employee $employee, int $year, ?string $rate, string $otherIncomeEur = '0'): array
    {
        $rules = $this->rules->forYear($year);
        $profile = $this->profile($employee);
        $regime = $this->profiles->classify($profile, $year, $rules)->effective;
        $source = $rate !== null ? 'request' : 'parameters';
        $rate ??= $rules->chfEurRate ?? throw new PayrollException('frontier.exchange_rate_missing');
        $payslips = $this->closedPayslips($employee, $year);
        $amounts = WithholdingTaxAmounts::of($payslips);
        $withheld = $amounts['tax'];
        $theoretical = $profile->frontier_apply_80_percent_basis && $regime === FrontierRegime::New && ! Dec::isZero($rules->swissSharePercent)
            ? Dec::round(Dec::div(Dec::mul($withheld, '100'), $rules->swissSharePercent))
            : $withheld;

        $statement = $this->art165->calculate($regime, $amounts['gross'], $amounts['social_contributions'], $withheld, $rate, $rules, $otherIncomeEur, '0', $theoretical);
        $statement['warnings'] = array_values(array_merge($statement['warnings'], $payslips->isEmpty() ? ['no_closed_payslips'] : []));

        return $this->envelope($employee, $year, $source, $statement);
    }

    /**
     * Stateless simulation: nothing is read or saved.
     *
     * @return array<string, mixed>
     */
    public function simulate(int $year, string $grossChf, string $socialChf, string $swissTaxPaidChf, string $rate, string $otherIncomeEur = '0'): array
    {
        $rules = $this->rules->forYear($year);
        $statement = $this->art165->calculate(FrontierRegime::New, $grossChf, $socialChf, $swissTaxPaidChf, $rate, $rules, $otherIncomeEur, '0', Dec::round(Dec::div(Dec::mul($swissTaxPaidChf, '100'), $rules->swissSharePercent)));

        return ['employee_id' => null, 'employee_name' => null, 'year' => $year, 'exchange_rate_source' => 'request', 'frozen' => null, ...$statement];
    }

    /**
     * Freezes the statement of the year: a second call replaces the first.
     *
     * @return array<string, mixed>
     */
    public function freeze(Employee $employee, int $year, ?string $rate, string $otherIncomeEur, ?User $actor): array
    {
        $statement = $this->statement($employee, $year, $rate, $otherIncomeEur);
        $row = PayrollFrontierTaxStatement::query()->withTrashed()->firstOrNew(['employee_id' => $employee->id, 'year' => $year]);
        $row->fill([
            'regime' => $statement['regime'],
            'exchange_rate' => $statement['exchange_rate'],
            'gross_eur' => $statement['income']['gross_eur'],
            'taxable_base_eur' => $statement['taxable_base_eur'],
            'swiss_tax_paid_eur' => $statement['swiss_tax']['paid_eur'],
            'credit_art165_eur' => $statement['credit_art165_eur'],
            'residual_irpef_eur' => $statement['residual_irpef_eur'],
            'figures' => $statement,
            'generated_at' => now(),
            'generated_by' => $actor?->id,
        ]);
        $row->deleted_at = null;
        $row->save();

        return $this->envelope($employee, $year, $statement['exchange_rate_source'], $statement);
    }

    /**
     * @param  array<string, mixed>  $statement
     * @return array<string, mixed>
     */
    private function envelope(Employee $employee, int $year, string $source, array $statement): array
    {
        $frozen = PayrollFrontierTaxStatement::query()->where('employee_id', $employee->id)->where('year', $year)->first();

        return [
            ...$statement,
            'employee_id' => (string) $employee->id,
            'employee_name' => (string) $employee->full_name,
            'year' => $year,
            'exchange_rate_source' => $source,
            'frozen' => $frozen === null ? null : ['id' => (string) $frozen->id, 'generated_at' => $frozen->generated_at->toIso8601String()],
        ];
    }

    private function profile(Employee $employee): PayrollEmployeeProfile
    {
        return PayrollEmployeeProfile::query()->where('employee_id', $employee->id)->first() ?? new PayrollEmployeeProfile(['employee_id' => $employee->id]);
    }

    /**
     * @return Collection<int, Payslip>
     */
    public function closedPayslips(Employee $employee, int $year): Collection
    {
        $runs = PayrollRun::query()->where('year', $year)->where('status', PayrollRun::StatusFinal)->pluck('id');

        return Payslip::query()->whereIn('payroll_run_id', $runs)->where('employee_id', $employee->id)->with('lines')->get();
    }
}
