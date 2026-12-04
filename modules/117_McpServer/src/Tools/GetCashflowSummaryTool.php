<?php

declare(strict_types=1);

namespace Modules\McpServer\Tools;

use App\Models\PassiveInvoice;
use Illuminate\Database\Eloquent\Builder;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\McpServer\Protocol\McpContext;

final class GetCashflowSummaryTool extends AbstractTool
{
    public function name(): string
    {
        return 'get_cashflow_summary';
    }

    public function title(): string
    {
        return 'Get cash-flow summary';
    }

    public function description(): string
    {
        return 'Summarises open receivables (issued sales invoices not fully paid) against open payables (purchase invoices not fully paid), per currency, split into overdue and not yet due.';
    }

    public function inputSchema(): array
    {
        return ['type' => 'object', 'additionalProperties' => false, 'properties' => []];
    }

    public function execute(array $arguments, McpContext $context): array
    {
        $today = now()->toDateString();

        $receivables = SalesInvoice::query()
            ->where('status', 'posted')
            ->where('invoice_type', '!=', 'credit_note')
            ->where('payment_status', '!=', 'paid');
        $payables = PassiveInvoice::query()->where('payment_status', '!=', 'paid');

        $receivable = $this->bucket($receivables, 'total_gross', $today);
        $payable = $this->bucket($payables, 'total_amount', $today);

        $currencies = array_values(array_unique([...array_keys($receivable), ...array_keys($payable)]));
        sort($currencies);

        $net = [];
        foreach ($currencies as $currency) {
            $net[$currency] = number_format(
                (float) ($receivable[$currency]['total'] ?? 0) - (float) ($payable[$currency]['total'] ?? 0),
                2,
                '.',
                '',
            );
        }

        return [
            'as_of' => $today,
            'receivables' => $receivable,
            'payables' => $payable,
            'net_position' => $net,
            'note' => 'Open amounts are gross totals minus payments received/made. Credit notes are not netted.',
        ];
    }

    /**
     * @param  Builder<*>  $query
     * @return array<string, array{total: string, overdue: string, not_due: string, count: int}>
     */
    private function bucket(Builder $query, string $amountColumn, string $today): array
    {
        $rows = $query
            ->selectRaw(
                "currency, COUNT(*) as documents, COALESCE(SUM($amountColumn - total_paid), 0) as open_total, "
                .'COALESCE(SUM(CASE WHEN due_date IS NOT NULL AND due_date < ? THEN '."$amountColumn - total_paid ELSE 0 END), 0) as overdue_total",
                [$today],
            )
            ->groupBy('currency')
            ->get();

        $buckets = [];
        foreach ($rows as $row) {
            $total = (float) $row->getAttribute('open_total');
            $overdue = (float) $row->getAttribute('overdue_total');
            $buckets[(string) $row->getAttribute('currency')] = [
                'total' => number_format($total, 2, '.', ''),
                'overdue' => number_format($overdue, 2, '.', ''),
                'not_due' => number_format($total - $overdue, 2, '.', ''),
                'count' => (int) $row->getAttribute('documents'),
            ];
        }

        return $buckets;
    }
}
