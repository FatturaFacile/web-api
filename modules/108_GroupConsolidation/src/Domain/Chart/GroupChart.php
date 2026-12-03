<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Chart;

use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\AccountingStandard;
use Modules\GroupConsolidation\Domain\Enums\Section;

/**
 * The group chart of accounts the consolidation books on, with the reserved accounts of the consolidation entries (CTA, minority interests, goodwill,
 * deferred taxes, ...). The same chart serves OIC 17, Swiss GAAP FER 30 and IFRS 10; the names are translation keys (CONS.ACC.<code>).
 * Cash flow classes: cash, operating_wc (working capital), investing, financing, tax, none (equity and result accounts).
 */
final class GroupChart
{
    public const string Cash = '1000';

    public const string TradeReceivables = '1100';

    public const string IcReceivables = '1110';

    public const string IcLoanReceivables = '1120';

    public const string Inventory = '1200';

    public const string GoodsInTransit = '1210';

    public const string DeferredTaxAssets = '1300';

    public const string FixedAssets = '1400';

    public const string AccumulatedDepreciation = '1410';

    public const string Intangibles = '1500';

    public const string FairValueStepUp = '1520';

    public const string InvestmentSubsidiaries = '1600';

    public const string InvestmentAssociates = '1610';

    public const string Goodwill = '1700';

    public const string AccumulatedGoodwillAmortization = '1710';

    public const string OtherAssets = '1800';

    public const string TradePayables = '2000';

    public const string IcPayables = '2010';

    public const string IcLoanPayables = '2020';

    public const string BankLoans = '2100';

    public const string DeferredTaxLiabilities = '2200';

    public const string Provisions = '2300';

    public const string OtherLiabilities = '2400';

    public const string ShareCapital = '3000';

    public const string Reserves = '3100';

    public const string RetainedEarnings = '3200';

    public const string Cta = '3300';

    public const string Dividends = '3400';

    public const string ConsolidationReserve = '3500';

    public const string NciEquity = '3900';

    public const string Revenue = '4000';

    public const string IcRevenue = '4010';

    public const string InterestIncome = '4100';

    public const string IcInterestIncome = '4110';

    public const string DividendIncome = '4200';

    public const string EquityMethodIncome = '4300';

    public const string ConsolidationReserveRelease = '4910';

    public const string IntragroupGain = '4920';

    public const string CostOfSales = '5000';

    public const string IcPurchases = '5010';

    public const string Depreciation = '5100';

    public const string OperatingCosts = '5200';

    public const string InterestExpense = '5300';

    public const string IcInterestExpense = '5310';

    public const string GoodwillAmortization = '5400';

    public const string GoodwillImpairment = '5410';

    public const string IncomeTaxes = '5500';

    public const string DeferredTaxResult = '5510';

    public const string NciResultAllocation = '5900';

    public const string EliminationDifference = '6900';

    /**
     * Group account => [nature, section, cash flow class, reserved role].
     *
     * @return array<string, array{nature: AccountNature, section: Section, cash_flow_class: string, reserved: string|null}>
     */
    public static function definitions(): array
    {
        $a = AccountNature::Asset;
        $l = AccountNature::Liability;
        $e = AccountNature::Equity;
        $r = AccountNature::Revenue;
        $x = AccountNature::Expense;

        return [
            self::Cash => self::row($a, Section::Cash, 'cash'),
            self::TradeReceivables => self::row($a, Section::Receivables, 'operating_wc'),
            self::IcReceivables => self::row($a, Section::Receivables, 'operating_wc'),
            self::IcLoanReceivables => self::row($a, Section::Receivables, 'financing'),
            self::Inventory => self::row($a, Section::Inventory, 'operating_wc'),
            self::GoodsInTransit => self::row($a, Section::Inventory, 'operating_wc', 'goods_in_transit'),
            self::DeferredTaxAssets => self::row($a, Section::OtherAssets, 'tax', 'deferred_tax_assets'),
            self::FixedAssets => self::row($a, Section::FixedAssets, 'investing'),
            self::AccumulatedDepreciation => self::row($a, Section::FixedAssets, 'investing'),
            self::Intangibles => self::row($a, Section::Intangibles, 'investing'),
            self::FairValueStepUp => self::row($a, Section::Intangibles, 'investing', 'fair_value_step_up'),
            self::InvestmentSubsidiaries => self::row($a, Section::Investments, 'investing', 'investment_subsidiaries'),
            self::InvestmentAssociates => self::row($a, Section::Investments, 'investing', 'investment_associates'),
            self::Goodwill => self::row($a, Section::Intangibles, 'investing', 'goodwill'),
            self::AccumulatedGoodwillAmortization => self::row($a, Section::Intangibles, 'investing', 'goodwill_accumulated'),
            self::OtherAssets => self::row($a, Section::OtherAssets, 'operating_wc'),
            self::TradePayables => self::row($l, Section::Payables, 'operating_wc'),
            self::IcPayables => self::row($l, Section::Payables, 'operating_wc'),
            self::IcLoanPayables => self::row($l, Section::Loans, 'financing'),
            self::BankLoans => self::row($l, Section::Loans, 'financing'),
            self::DeferredTaxLiabilities => self::row($l, Section::TaxLiabilities, 'tax', 'deferred_tax_liabilities'),
            self::Provisions => self::row($l, Section::Provisions, 'operating_wc'),
            self::OtherLiabilities => self::row($l, Section::OtherLiabilities, 'operating_wc'),
            self::ShareCapital => self::row($e, Section::Equity, 'financing'),
            self::Reserves => self::row($e, Section::Equity, 'financing'),
            self::RetainedEarnings => self::row($e, Section::Equity, 'financing', 'retained_earnings'),
            self::Cta => self::row($e, Section::Equity, 'none', 'cta'),
            self::Dividends => self::row($e, Section::Equity, 'financing'),
            self::ConsolidationReserve => self::row($e, Section::Equity, 'none', 'consolidation_reserve'),
            self::NciEquity => self::row($e, Section::Nci, 'none', 'nci_equity'),
            self::Revenue => self::row($r, Section::Revenue, 'none'),
            self::IcRevenue => self::row($r, Section::Revenue, 'none'),
            self::InterestIncome => self::row($r, Section::Financial, 'none'),
            self::IcInterestIncome => self::row($r, Section::Financial, 'none'),
            self::DividendIncome => self::row($r, Section::Financial, 'none'),
            self::EquityMethodIncome => self::row($r, Section::Financial, 'none', 'equity_method_income'),
            self::ConsolidationReserveRelease => self::row($r, Section::Financial, 'none', 'consolidation_reserve_release'),
            self::IntragroupGain => self::row($r, Section::Revenue, 'none', 'intragroup_gain'),
            self::CostOfSales => self::row($x, Section::CostOfSales, 'none'),
            self::IcPurchases => self::row($x, Section::CostOfSales, 'none'),
            self::Depreciation => self::row($x, Section::OperatingCosts, 'none', 'depreciation'),
            self::OperatingCosts => self::row($x, Section::OperatingCosts, 'none'),
            self::InterestExpense => self::row($x, Section::Financial, 'none'),
            self::IcInterestExpense => self::row($x, Section::Financial, 'none'),
            self::GoodwillAmortization => self::row($x, Section::OperatingCosts, 'none', 'goodwill_amortization'),
            self::GoodwillImpairment => self::row($x, Section::OperatingCosts, 'none', 'goodwill_impairment'),
            self::IncomeTaxes => self::row($x, Section::Taxes, 'none'),
            self::DeferredTaxResult => self::row($x, Section::Taxes, 'none', 'deferred_tax_result'),
            self::NciResultAllocation => self::row($x, Section::NciAllocation, 'none', 'nci_result'),
            self::EliminationDifference => self::row($x, Section::Financial, 'none', 'elimination_difference'),
        ];
    }

    /**
     * @return list<array{code: string, label_key: string, nature: string, section: string, cash_flow_class: string, reserved: string|null}>
     */
    public static function preset(AccountingStandard $standard): array
    {
        $rows = [];

        foreach (self::definitions() as $code => $definition) {
            $rows[] = [
                'code' => $code,
                'label_key' => self::labelKey($code),
                'nature' => $definition['nature']->value,
                'section' => $definition['section']->value,
                'cash_flow_class' => $definition['cash_flow_class'],
                'reserved' => $definition['reserved'],
            ];
        }

        return $rows;
    }

    public static function labelKey(string $code): string
    {
        return 'CONS.ACC.'.$code;
    }

    public static function isKnown(string $code): bool
    {
        return isset(self::definitions()[$code]);
    }

    /**
     * Nature, section and cash flow class of an account: the preset one for a group account, the nature given by the package otherwise.
     *
     * @return array{nature: AccountNature, section: Section, cash_flow_class: string, reserved: string|null}
     */
    public static function describe(string $code, AccountNature $fallbackNature): array
    {
        $known = self::definitions()[$code] ?? null;

        if ($known !== null) {
            return $known;
        }

        return match ($fallbackNature) {
            AccountNature::Asset => self::row($fallbackNature, Section::OtherAssets, 'operating_wc'),
            AccountNature::Liability => self::row($fallbackNature, Section::OtherLiabilities, 'operating_wc'),
            AccountNature::Equity => self::row($fallbackNature, Section::Equity, 'financing'),
            AccountNature::Revenue => self::row($fallbackNature, Section::Revenue, 'none'),
            AccountNature::Expense => self::row($fallbackNature, Section::OperatingCosts, 'none'),
        };
    }

    /**
     * @return array{nature: AccountNature, section: Section, cash_flow_class: string, reserved: string|null}
     */
    private static function row(AccountNature $nature, Section $section, string $class, ?string $reserved = null): array
    {
        return ['nature' => $nature, 'section' => $section, 'cash_flow_class' => $class, 'reserved' => $reserved];
    }
}
