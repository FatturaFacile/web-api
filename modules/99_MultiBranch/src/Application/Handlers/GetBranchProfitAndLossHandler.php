<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Handlers;

use App\Enums\InvoiceStatus;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\MultiBranch\Application\Queries\GetBranchProfitAndLossQuery;
use Modules\MultiBranch\Application\Services\ActiveBranchContext;
use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;
use Modules\MultiBranch\Models\CompanyBranchLocation;

/**
 * Profit and loss per branch (Conto Economico per Filiale / Unità Locale): revenues (issued invoices net of the credit notes, the transport surcharges are the
 * part of them charged for the transport zone), cost of goods sold and direct expenses (posted journal lines of the cogs / expense accounts of the branch), the
 * gross and net margin, with the consolidated total. Documents without branch appear as a separate row only to the users that see every branch. Internal
 * transfers between separate VAT activities are not invoices: they never reach the revenues.
 */
final class GetBranchProfitAndLossHandler
{
    public function __construct(private readonly ActiveBranchContext $context, private readonly TenantContext $tenantContext) {}

    /**
     * @return array{period: array{from: string, to: string}, rows: list<array<string, mixed>>, consolidated: array<string, float>}
     *
     * @throws MultiBranchRuleViolation
     */
    public function handle(GetBranchProfitAndLossQuery $query): array
    {
        if ($query->from > $query->to) {
            throw MultiBranchRuleViolation::because('period_invalid', ['period' => $query->from.' / '.$query->to], 422);
        }

        $visible = $this->context->branchIds();
        $requested = $query->branchIds;

        if ($requested !== null && $visible !== null && array_diff($requested, $visible) !== []) {
            throw MultiBranchRuleViolation::because('active_branch_forbidden', [], 403);
        }

        $scope = $requested ?? $visible;
        $branches = CompanyBranchLocation::query()
            ->when($scope !== null, static fn ($builder) => $builder->whereIn('id', $scope))
            ->orderByDesc('is_headquarters')
            ->orderBy('branch_code')
            ->get();

        $figures = [];

        foreach ($branches as $branch) {
            $figures[(string) $branch->id] = $this->empty();
        }

        $includeUnassigned = $scope === null;

        if ($includeUnassigned) {
            $figures[''] = $this->empty();
        }

        $this->revenues($query, $figures, $scope);
        $this->costs($query, $figures, $scope);

        $rows = [];

        foreach ($branches as $branch) {
            $rows[] = ['branch_id' => (string) $branch->id, 'branch_code' => $branch->branch_code, 'name' => $branch->name] + $this->finish($figures[(string) $branch->id]);
        }

        if ($includeUnassigned && array_sum($figures['']) !== 0.0) {
            $rows[] = ['branch_id' => null, 'branch_code' => null, 'name' => null] + $this->finish($figures['']);
        }

        $total = $this->empty();

        foreach ($figures as $key => $row) {
            if ($key === '' && array_sum($row) === 0.0) {
                continue;
            }

            foreach ($row as $name => $value) {
                $total[$name] += $value;
            }
        }

        return ['period' => ['from' => $query->from, 'to' => $query->to], 'rows' => $rows, 'consolidated' => $this->finish($total)];
    }

    /**
     * @return array{revenue: float, transport_surcharges: float, cogs: float, direct_expenses: float}
     */
    private function empty(): array
    {
        return ['revenue' => 0.0, 'transport_surcharges' => 0.0, 'cogs' => 0.0, 'direct_expenses' => 0.0];
    }

    /**
     * @param  array{revenue: float, transport_surcharges: float, cogs: float, direct_expenses: float}  $figures
     * @return array<string, float>
     */
    private function finish(array $figures): array
    {
        $revenue = round($figures['revenue'], 2);
        $gross = round($revenue - $figures['cogs'], 2);
        $net = round($gross - $figures['direct_expenses'], 2);

        return [
            'revenue' => $revenue,
            'transport_surcharges' => round($figures['transport_surcharges'], 2),
            'cogs' => round($figures['cogs'], 2),
            'direct_expenses' => round($figures['direct_expenses'], 2),
            'gross_margin' => $gross,
            'gross_margin_pct' => $revenue == 0.0 ? 0.0 : round($gross / $revenue * 100, 2),
            'net_margin' => $net,
            'net_margin_pct' => $revenue == 0.0 ? 0.0 : round($net / $revenue * 100, 2),
        ];
    }

    /**
     * @param  array<string, array{revenue: float, transport_surcharges: float, cogs: float, direct_expenses: float}>  $figures
     * @param  list<string>|null  $scope
     */
    private function revenues(GetBranchProfitAndLossQuery $query, array &$figures, ?array $scope): void
    {
        $invoices = SalesInvoice::query()
            ->whereIn('status', [InvoiceStatus::Approved->value, InvoiceStatus::Posted->value])
            ->whereDate('date', '>=', $query->from)
            ->whereDate('date', '<=', $query->to)
            ->when($scope !== null, static fn ($builder) => $builder->whereIn('branch_id', $scope))
            ->get(['branch_id', 'invoice_type', 'total_net', 'transport_surcharge_amount']);

        foreach ($invoices as $invoice) {
            $sign = $invoice->invoice_type === 'credit_note' ? -1.0 : 1.0;
            $key = (string) ($invoice->branch_id ?? '');

            if (! isset($figures[$key])) {
                continue;
            }

            $figures[$key]['revenue'] += $sign * abs((float) $invoice->total_net);
            $figures[$key]['transport_surcharges'] += $sign * abs((float) $invoice->getAttribute('transport_surcharge_amount'));
        }
    }

    /**
     * @param  array<string, array{revenue: float, transport_surcharges: float, cogs: float, direct_expenses: float}>  $figures
     * @param  list<string>|null  $scope
     */
    private function costs(GetBranchProfitAndLossQuery $query, array &$figures, ?array $scope): void
    {
        $rows = DB::table('journal_lines as l')
            ->join('journal_entries as e', 'e.id', '=', 'l.journal_entry_id')
            ->join('chart_of_accounts as a', 'a.id', '=', 'l.account_id')
            ->where('e.tenant_id', $this->tenantContext->getTenantId())
            ->whereNull('e.deleted_at')
            ->where('e.status', 'posted')
            ->whereDate('e.posting_date', '>=', $query->from)
            ->whereDate('e.posting_date', '<=', $query->to)
            ->whereIn('a.account_type', ['cogs', 'expense'])
            ->when($scope !== null, static fn ($builder) => $builder->whereIn('e.branch_id', $scope))
            ->groupBy('e.branch_id', 'a.account_type')
            ->selectRaw('e.branch_id as branch_id, a.account_type as account_type, SUM(l.debit_amount) as debit, SUM(l.credit_amount) as credit')
            ->get();

        foreach ($rows as $row) {
            $key = (string) ($row->branch_id ?? '');

            if (! isset($figures[$key])) {
                continue;
            }

            $amount = (float) $row->debit - (float) $row->credit;
            $figures[$key][$row->account_type === 'cogs' ? 'cogs' : 'direct_expenses'] += $amount;
        }
    }
}
