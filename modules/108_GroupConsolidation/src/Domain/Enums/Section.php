<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Statement section of a group account.
 */
enum Section: string
{
    use ListsValues;

    case Cash = 'cash';
    case Receivables = 'receivables';
    case Inventory = 'inventory';
    case FixedAssets = 'fixed_assets';
    case Intangibles = 'intangibles';
    case Investments = 'investments';
    case OtherAssets = 'other_assets';
    case Payables = 'payables';
    case Loans = 'loans';
    case TaxLiabilities = 'tax_liabilities';
    case Provisions = 'provisions';
    case OtherLiabilities = 'other_liabilities';
    case Equity = 'equity';
    case Nci = 'nci';
    case Revenue = 'revenue';
    case CostOfSales = 'cost_of_sales';
    case OperatingCosts = 'operating_costs';
    case Financial = 'financial';
    case Taxes = 'taxes';
    case NciAllocation = 'nci_allocation';

}
