<?php

declare(strict_types=1);

namespace Modules\StrategicFinancialPlanning\Application\Services;

use Carbon\CarbonImmutable;
use Modules\GeneralLedger\Enums\ReportingClass;
use Modules\GeneralLedger\Services\LedgerBalanceReader;

/**
 * Builds the opening balance sheet and the last twelve month run rate of a plan from the posted statutory ledger of the tenant.
 *
 * Balance sheet accounts are grouped by reporting class (cash, receivables and other current assets, inventory, non current
 * assets, current liabilities, non current liabilities = term debt, equity). Within the current liabilities the VAT, the tax
 * and the provision accounts are recognised by name (IVA / VAT / MWST / TVA, imposte / tax / Steuer / impôt, TFR / fondo /
 * provision / Rückstellung / LPP / BVG). The result of the year to date goes to the current result. A tenant without any posted
 * entry yields null: the caller falls back to the guided manual opening balance sheet.
 */
final readonly class OpeningSnapshotImporter
{
    private const array VAT = ['iva', 'vat', 'mwst', 'tva', 'umsatzsteuer', 'vorsteuer'];

    private const array TAX = ['imposte', 'irap', 'ires', 'tax', 'steuer', 'impot', 'impôt', 'erario'];

    private const array PROVISION = ['tfr', 'fondo', 'provision', 'rückstell', 'rueckstell', 'lpp', 'bvg', 'pension'];

    private const array PERSONNEL = ['personale', 'salari', 'stipendi', 'wage', 'salary', 'payroll', 'lohn', 'gehalt', 'salaire', 'contributi', 'inps', 'ahv', 'avs', 'tfr'];

    private const array FINANCIAL = ['interess', 'interest', 'zins', 'intérêt', 'imposte', 'tax', 'steuer', 'impôt', 'impot', 'cambio', 'exchange'];

    public function __construct(private LedgerBalanceReader $ledger) {}

    /**
     * @return array<string, float>|null decimal amounts keyed like OpeningBalance, null without ledger history
     */
    public function import(string $tenantId, CarbonImmutable $asOf): ?array
    {
        $rows = $this->ledger->cumulative($tenantId, $asOf->startOfYear(), $asOf);

        if ($rows->isEmpty()) {
            return null;
        }

        $sum = array_fill_keys(['cash', 'receivables', 'inventory', 'vat_credit', 'fixed_assets_net', 'overdraft', 'payables', 'vat_payable', 'tax_payable', 'provision', 'term_debt', 'share_capital', 'legal_reserves', 'retained_earnings'], '0');

        foreach ($rows as $row) {
            $class = ReportingClass::of($row)[0] ?? null;
            $debitSide = bcsub((string) $row->debit, (string) $row->credit, 4);
            $creditSide = bcsub((string) $row->credit, (string) $row->debit, 4);
            $name = mb_strtolower((string) $row->account_name);

            switch ($class) {
                case ReportingClass::Cash:
                    $sum['cash'] = bcadd($sum['cash'], $debitSide, 4);
                    break;
                case ReportingClass::Receivable:
                case ReportingClass::OtherCurrentAsset:
                    $sum['receivables'] = bcadd($sum['receivables'], $debitSide, 4);
                    break;
                case ReportingClass::Inventory:
                    $sum['inventory'] = bcadd($sum['inventory'], $debitSide, 4);
                    break;
                case ReportingClass::NonCurrentAsset:
                    $sum['fixed_assets_net'] = bcadd($sum['fixed_assets_net'], $debitSide, 4);
                    break;
                case ReportingClass::CurrentLiability:
                    $key = match (true) {
                        $this->matches($name, self::VAT) => 'vat_payable',
                        $this->matches($name, self::PROVISION) => 'provision',
                        $this->matches($name, self::TAX) => 'tax_payable',
                        default => 'payables',
                    };
                    $sum[$key] = bcadd($sum[$key], $creditSide, 4);
                    break;
                case ReportingClass::NonCurrentLiability:
                    $key = $this->matches($name, self::PROVISION) ? 'provision' : 'term_debt';
                    $sum[$key] = bcadd($sum[$key], $creditSide, 4);
                    break;
                case ReportingClass::Equity:
                    $key = str_contains($name, 'capitale') || str_contains($name, 'kapital') || str_contains($name, 'capital') ? 'share_capital' : (str_contains($name, 'legale') || str_contains($name, 'reserve') || str_contains($name, 'riserva') ? 'legal_reserves' : 'retained_earnings');
                    $sum[$key] = bcadd($sum[$key], $creditSide, 4);
                    break;
                default:
                    break;
            }
        }

        // A negative VAT payable is a VAT credit.
        if (bccomp($sum['vat_payable'], '0', 4) < 0) {
            $sum['vat_credit'] = bcmul($sum['vat_payable'], '-1', 4);
            $sum['vat_payable'] = '0';
        }

        $runRate = $this->runRate($tenantId, $asOf);
        $sum['current_result'] = $runRate['ytd_result'];
        unset($runRate['ytd_result']);

        return array_map(static fn (string $value): float => round((float) $value, 2), [...$sum, ...$runRate]);
    }

    /**
     * @return array<string, string>
     */
    private function runRate(string $tenantId, CarbonImmutable $asOf): array
    {
        $revenue = '0';
        $cogs = '0';
        $personnel = '0';
        $opex = '0';

        foreach ($this->ledger->movements($tenantId, $asOf->subYear()->addDay(), $asOf) as $row) {
            $name = mb_strtolower((string) $row->account_name);
            $debitSide = bcsub((string) $row->debit, (string) $row->credit, 4);
            $creditSide = bcsub((string) $row->credit, (string) $row->debit, 4);
            $nonCash = (ReportingClass::of($row)[0] ?? null) === ReportingClass::NonCashExpense;

            match ($row->account_type) {
                'revenue' => $revenue = bcadd($revenue, $creditSide, 4),
                'cogs' => $cogs = bcadd($cogs, $debitSide, 4),
                'expense' => match (true) {
                    $nonCash || $this->matches($name, self::FINANCIAL) => null,
                    $this->matches($name, self::PERSONNEL) => $personnel = bcadd($personnel, $debitSide, 4),
                    default => $opex = bcadd($opex, $debitSide, 4),
                },
                default => null,
            };
        }

        $ytd = '0';

        foreach ($this->ledger->movements($tenantId, $asOf->startOfYear(), $asOf) as $row) {
            $ytd = match ($row->account_type) {
                'revenue' => bcadd($ytd, bcsub((string) $row->credit, (string) $row->debit, 4), 4),
                'cogs', 'expense' => bcsub($ytd, bcsub((string) $row->debit, (string) $row->credit, 4), 4),
                default => $ytd,
            };
        }

        return ['ltm_revenue' => $revenue, 'ltm_cogs' => $cogs, 'ltm_personnel' => $personnel, 'ltm_opex' => $opex, 'ytd_result' => $ytd];
    }

    /**
     * @param  list<string>  $needles
     */
    private function matches(string $name, array $needles): bool
    {
        foreach ($needles as $needle) {
            if (str_contains($name, $needle)) {
                return true;
            }
        }

        return false;
    }
}
