<?php

declare(strict_types=1);

namespace Modules\CorporateInsurance\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\AssetManagement\Models\FixedAsset;
use Modules\CorporateInsurance\Domain\Enums\AdjustmentBasis;
use Modules\CorporateInsurance\Domain\Enums\CoveredAssetType;
use Modules\CorporateInsurance\Domain\Enums\GeographicZone;
use Modules\CorporateInsurance\Domain\Enums\Jurisdiction;
use Modules\CorporateInsurance\Domain\Enums\RiskClass;
use Modules\CorporateInsurance\Domain\Services\GeographicZoneResolver;
use Modules\CorporateInsurance\Models\CorporatePolicy;
use Modules\CorporateInsurance\Models\CoveredAsset;
use Modules\Fleet\Models\FleetVehicle;
use Modules\HumanResources\Models\Employee;
use Modules\Payroll\Models\PayrollRun;
use Modules\Payroll\Models\Payslip;

/**
 * One-click extraction of the certified data of a fiscal year: posted revenue of the General Ledger by geographic zone (the country of the customer),
 * the gross payroll of the closed payroll runs by risk class (and the occupational accident basis), the average stock valuation of the inventory
 * snapshots and the insured values of the covered assets. Everything is extracted whatever the basis of the policy, so the breakdown is auditable; the
 * basis only selects which part feeds the calculation.
 */
final class CertifiedDataExtractor
{
    public function __construct(private readonly TenantContext $tenantContext, private readonly GeographicZoneResolver $zones) {}

    /**
     * @return array<string, mixed>
     */
    public function extract(CorporatePolicy $policy, int $fiscalYear): array
    {
        $from = sprintf('%04d-01-01', $fiscalYear);
        $to = sprintf('%04d-12-31', $fiscalYear);

        return [
            'fiscal_year' => $fiscalYear,
            'period_start' => $from,
            'period_end' => $to,
            'currency' => $policy->currency,
            'revenue_by_zone' => $this->revenueByZone($policy, $from, $to),
            'payroll' => $this->payroll($fiscalYear),
            'inventory' => $this->inventory($from, $to),
            'assets' => $this->assets($policy, $from, $to),
        ];
    }

    /**
     * The declared base of each component of the calculation, from the basis of the policy.
     *
     * @param  array<string, mixed>  $extraction
     * @return array<string, string>
     */
    public function basesFor(AdjustmentBasis $basis, array $extraction): array
    {
        return match ($basis) {
            AdjustmentBasis::RevenueByGeo => $extraction['revenue_by_zone'],
            AdjustmentBasis::PayrollByRiskClass => $extraction['payroll']['by_risk_class'],
            AdjustmentBasis::AverageInventoryValue => ['TOTAL' => $extraction['inventory']['average_value']],
            AdjustmentBasis::AssetValue => ['TOTAL' => $extraction['assets']['total_declared_value']],
        };
    }

    /**
     * @return array<string, string> revenue by zone, every zone present
     */
    private function revenueByZone(CorporatePolicy $policy, string $from, string $to): array
    {
        $fallback = $policy->fiscal_jurisdiction === Jurisdiction::Italy ? GeographicZone::Italy : GeographicZone::Switzerland;
        $reimbursements = (string) config('corporate_insurance.accounts.reimbursements.code');

        $rows = DB::table('journal_lines as jl')
            ->join('journal_entries as je', 'je.id', '=', 'jl.journal_entry_id')
            ->join('chart_of_accounts as ca', 'ca.id', '=', 'jl.account_id')
            ->leftJoin('contacts as c', static function ($join): void {
                $join->on('c.id', '=', 'jl.partner_id')->where('jl.partner_type', '=', 'customer');
            })
            ->where('jl.tenant_id', $this->tenantContext->getTenantId())
            ->where('je.status', 'posted')
            ->whereNull('jl.deleted_at')
            ->whereNull('je.deleted_at')
            ->whereDate('je.posting_date', '>=', $from)
            ->whereDate('je.posting_date', '<=', $to)
            ->where(static function ($inner): void {
                $inner->where('ca.account_type', 'revenue')->orWhere('ca.type', 'revenue');
            })
            ->where('ca.account_code', '!=', $reimbursements)
            ->groupBy('c.country')
            ->selectRaw('c.country as country, SUM(COALESCE(jl.functional_credit, jl.credit_amount, 0)) as credit, SUM(COALESCE(jl.functional_debit, jl.debit_amount, 0)) as debit')
            ->get();

        $totals = array_fill_keys(GeographicZone::values(), '0.00');

        foreach ($rows as $row) {
            $zone = $this->zones->resolve($row->country === null ? null : (string) $row->country, $fallback)->value;
            $net = bcsub(bcadd((string) ($row->credit ?? '0'), '0', 6), bcadd((string) ($row->debit ?? '0'), '0', 6), 6);
            $totals[$zone] = bcadd($totals[$zone], bcadd($net, '0', 2), 2);
        }

        return $totals;
    }

    /**
     * @return array{by_risk_class: array<string, string>, gross_total: string, occupational_accident_basis: string, non_occupational_basis: string, employees: int, payslips: int}
     */
    private function payroll(int $fiscalYear): array
    {
        $payslips = Payslip::query()
            ->where('year', $fiscalYear)
            ->whereHas('run', static fn ($run) => $run->where('status', PayrollRun::StatusFinal))
            ->get(['employee_id', 'gross_salary', 'uvg_basis']);

        $classes = [];

        foreach (Employee::withTrashed()->whereIn('id', $payslips->pluck('employee_id')->unique()->all())->get(['id', 'metadata']) as $employee) {
            $declared = strtoupper((string) (($employee->metadata ?? [])['risk_class'] ?? ''));
            $classes[(string) $employee->id] = in_array($declared, RiskClass::values(), true) ? $declared : (string) config('corporate_insurance.default_risk_class');
        }

        $byClass = array_fill_keys(RiskClass::values(), '0.00');
        $gross = '0.00';
        $occupational = '0.00';

        foreach ($payslips as $payslip) {
            $class = $classes[(string) $payslip->employee_id] ?? (string) config('corporate_insurance.default_risk_class');
            $amount = bcadd((string) ($payslip->gross_salary ?? '0'), '0', 2);
            $byClass[$class] = bcadd($byClass[$class], $amount, 2);
            $gross = bcadd($gross, $amount, 2);
            $occupational = bcadd($occupational, bcadd((string) ($payslip->uvg_basis ?? '0'), '0', 2), 2);
        }

        return [
            'by_risk_class' => $byClass,
            'gross_total' => $gross,
            'occupational_accident_basis' => $occupational,
            'non_occupational_basis' => bcsub($gross, $occupational, 2),
            'employees' => count($classes),
            'payslips' => $payslips->count(),
        ];
    }

    /**
     * @return array{average_value: string, snapshots: int}
     */
    private function inventory(string $from, string $to): array
    {
        $days = DB::table('stock_valuation_snapshots')
            ->where('tenant_id', $this->tenantContext->getTenantId())
            ->whereNull('deleted_at')
            ->whereDate('snapshot_date', '>=', $from)
            ->whereDate('snapshot_date', '<=', $to)
            ->groupBy('snapshot_date')
            ->selectRaw('snapshot_date, SUM(total_valuation) as total')
            ->get();

        if ($days->isEmpty()) {
            return ['average_value' => '0.00', 'snapshots' => 0];
        }

        $sum = '0';

        foreach ($days as $day) {
            $sum = bcadd($sum, (string) $day->total, 6);
        }

        return ['average_value' => bcdiv($sum, (string) $days->count(), 2), 'snapshots' => $days->count()];
    }

    /**
     * Insured (declared) and book values of the assets covered by the policy during the year.
     *
     * @return array{items: list<array<string, mixed>>, total_declared_value: string, total_book_value: string}
     */
    private function assets(CorporatePolicy $policy, string $from, string $to): array
    {
        $links = CoveredAsset::query()
            ->where('policy_id', $policy->id)
            ->whereDate('coverage_start', '<=', $to)
            ->where(static function ($inner) use ($from): void {
                $inner->whereNull('coverage_end')->orWhereDate('coverage_end', '>=', $from);
            })
            ->orderBy('asset_type')->orderBy('asset_label')->get();

        $fixed = FixedAsset::query()->whereIn('id', $links->where('asset_type', CoveredAssetType::FixedAsset)->pluck('asset_id')->all())->get()->mapWithKeys(static fn (FixedAsset $asset): array => [(string) $asset->id => (string) ($asset->carrying_amount ?? '0')])->all();
        $vehicles = FleetVehicle::query()->whereIn('id', $links->where('asset_type', CoveredAssetType::Vehicle)->pluck('asset_id')->all())->get()->mapWithKeys(static fn (FleetVehicle $vehicle): array => [(string) $vehicle->id => (string) ($vehicle->purchase_value ?? '0')])->all();

        $items = [];
        $declared = '0.00';
        $book = '0.00';

        foreach ($links as $link) {
            $bookValue = match ($link->asset_type) {
                CoveredAssetType::FixedAsset => $fixed[(string) $link->asset_id] ?? '0',
                CoveredAssetType::Vehicle => $vehicles[(string) $link->asset_id] ?? '0',
                CoveredAssetType::Site => '0',
            };
            $declaredValue = bcadd((string) $link->declared_value, '0', 2);
            $bookValue = bcadd($bookValue, '0', 2);
            $declared = bcadd($declared, $declaredValue, 2);
            $book = bcadd($book, $bookValue, 2);
            $items[] = ['asset_type' => $link->asset_type->value, 'asset_id' => (string) $link->asset_id, 'asset_label' => $link->asset_label, 'declared_value' => $declaredValue, 'book_value' => $bookValue];
        }

        return ['items' => $items, 'total_declared_value' => $declared, 'total_book_value' => $book];
    }
}
