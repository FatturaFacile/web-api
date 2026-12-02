<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Domain\Enums;

use Modules\FxHedgingTreasury\Domain\Enums\Concerns\HasValues;

/**
 * Function of a ledger account in the derivative and cash pool postings. Each tenant maps its own accounts: the application ships no account code.
 */
enum HedgingAccountRole: string
{
    use HasValues;

    case DerivativeAsset = 'derivative_asset';
    case DerivativeLiability = 'derivative_liability';
    case CashFlowHedgeReserve = 'cash_flow_hedge_reserve';
    case DeferredHedgeResult = 'deferred_hedge_result';
    case DeferredTaxLiability = 'deferred_tax_liability';
    case DerivativeGain = 'derivative_gain';
    case DerivativeLoss = 'derivative_loss';
    case HedgedItemAdjustment = 'hedged_item_adjustment';
    case RealizedFxResult = 'realized_fx_result';
    case BankClearing = 'bank_clearing';
    case InterestIncomeIntercompany = 'interest_income_intercompany';
    case InterestExpenseIntercompany = 'interest_expense_intercompany';
    case WithholdingTaxReceivable = 'withholding_tax_receivable';
    case WithholdingTaxPayable = 'withholding_tax_payable';
}
