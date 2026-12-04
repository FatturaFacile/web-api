<?php

declare(strict_types=1);

namespace Modules\Associations\Services;

use App\Contracts\PdfGenerator;
use App\Services\Tenancy\TenantContext;
use Modules\Associations\Support\CsvFile;
use Modules\Associations\Support\Money;

/**
 * The annual accounts of a non-profit body presented as Swiss GAAP FER 21 asks: the balance sheet (Bilanz) with the capital of the organisation split in the
 * funds with a restriction (Fondskapital) and the free capital (Organisationskapital), the operating statement (Betriebsrechnung) with the result before and
 * after the change of the funds, and the statement of changes in capital (Rechnung über die Veränderung des Kapitals) with one row per fund. The ledger figures
 * come from the same mapped statements as the Italian third sector accounts; the funds come from the fund register of the module and are compared to the
 * restricted capital of the ledger, the difference being reported instead of hidden.
 */
final class SwissGaapFer21Service
{
    private const string RestrictedCapital = 'A-LI.A.II';

    public function __construct(
        private readonly ThirdSectorStatementService $statements,
        private readonly FundAccountingService $funds,
        private readonly TenantContext $tenantContext,
        private readonly PdfGenerator $pdf,
    ) {}

    /**
     * @return array<string, mixed>
     */
    public function statement(int $year): array
    {
        $balance = $this->statements->balanceSheet($year);
        $management = $this->statements->managementReport($year);
        $lines = collect($balance['lines'])->keyBy('code');
        $current = static fn (string $prefix, string $side): string => $lines->filter(static fn (array $line): bool => str_starts_with((string) $line['code'], $prefix) && $line['side'] === $side)
            ->reduce(static fn (string $total, array $line): string => Money::add($total, (string) $line['current']), '0.00');

        $fixed = $current('A-AS.B', 'asset');
        $assets = $current('A-AS.', 'asset');
        $restrictedLedger = $current(self::RestrictedCapital, 'liability');
        $equity = $current('A-LI.A', 'liability');
        $liabilities = $current('A-LI.', 'liability');

        $fundsNow = $this->funds->balances($year);
        $fundsBefore = $this->funds->balances($year - 1);
        $before = collect($fundsBefore['funds'])->keyBy(static fn (array $row): string => (string) ($row['id'] ?? 'free'));
        $capital = [];
        $fundChange = '0.00';

        foreach ($fundsNow['funds'] as $row) {
            $previous = $before->get((string) ($row['id'] ?? 'free'));
            $opening = (string) ($previous['balance'] ?? '0.00');
            $allocations = Money::sub((string) $row['income'], (string) ($previous['income'] ?? '0.00'));
            $uses = Money::sub((string) $row['released'], (string) ($previous['released'] ?? '0.00'));
            $capital[] = [
                'fund_id' => $row['id'],
                'code' => $row['code'],
                'name' => $row['name'],
                'fund_type' => $row['fund_type'],
                'opening' => $opening,
                'allocations' => $allocations,
                'uses' => $uses,
                'closing' => (string) $row['balance'],
            ];

            if ($row['id'] !== null) {
                $fundChange = Money::add($fundChange, Money::sub($allocations, $uses));
            }
        }

        $operatingResult = (string) $management['totals']['result'];
        $annualResult = Money::sub($operatingResult, $fundChange);

        return [
            'year' => $year,
            'currency' => (string) ($this->tenantContext->getTenant()?->default_currency ?: 'CHF'),
            'balance_sheet' => [
                'assets' => ['fixed_assets' => $fixed, 'current_assets' => Money::sub($assets, $fixed), 'total' => $assets],
                'liabilities' => [
                    'borrowed_capital' => Money::sub($liabilities, $equity),
                    'restricted_funds' => $restrictedLedger,
                    'organisation_capital' => Money::sub($equity, $restrictedLedger),
                    'total' => $liabilities,
                ],
                'difference' => $balance['totals']['difference'],
            ],
            'operating_statement' => [
                'sections' => $management['sections'],
                'revenues' => $management['totals']['revenues'],
                'costs' => $management['totals']['costs'],
                'operating_result' => $operatingResult,
                'fund_change' => $fundChange,
                'annual_result' => $annualResult,
            ],
            'capital_changes' => [
                'funds' => $capital,
                'restricted_total' => $fundsNow['totals']['restricted'],
                'unrestricted_total' => $fundsNow['totals']['unrestricted'],
            ],
            'checks' => [
                'ledger_restricted_vs_fund_register' => Money::sub($restrictedLedger, $fundsNow['totals']['restricted']),
                'unmapped_accounts' => count($balance['unmapped']) + count($management['unmapped']),
            ],
        ];
    }

    public function csv(int $year): string
    {
        $statement = $this->statement($year);
        $rows = [];

        foreach (['assets', 'liabilities'] as $side) {
            foreach ($statement['balance_sheet'][$side] as $line => $amount) {
                $rows[] = ['balance_sheet.'.$side, $line, (string) $amount];
            }
        }

        foreach (['revenues', 'costs', 'operating_result', 'fund_change', 'annual_result'] as $line) {
            $rows[] = ['operating_statement', $line, (string) $statement['operating_statement'][$line]];
        }

        foreach ($statement['capital_changes']['funds'] as $fund) {
            foreach (['opening', 'allocations', 'uses', 'closing'] as $column) {
                $rows[] = ['capital_changes.'.$column, (string) $fund['code'], (string) $fund[$column]];
            }
        }

        return CsvFile::write(['section', 'line', 'amount'], $rows);
    }

    public function pdf(int $year): string
    {
        return $this->pdf->render('associations::pdf.statement-fer21', ['tenant' => $this->tenantContext->getTenant(), 'statement' => $this->statement($year)]);
    }
}
