<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Intercompany nature of a trial balance line. `ic_in_transit` lines are memo lines (goods or cash in transit reported by a party): they are not part of the trial balance and only explain the reciprocal differences.
 */
enum IcTag: string
{
    use ListsValues;

    case Receivable = 'ic_receivable';
    case Payable = 'ic_payable';
    case LoanReceivable = 'ic_loan_receivable';
    case LoanPayable = 'ic_loan_payable';
    case InterestIncome = 'ic_interest_income';
    case InterestExpense = 'ic_interest_expense';
    case Revenue = 'ic_revenue';
    case Purchase = 'ic_purchase';
    case DividendIncome = 'ic_dividend_income';
    case DividendPaid = 'ic_dividend_paid';
    case InTransit = 'ic_in_transit';

    /**
     * The reciprocal tag the counterparty books the same item with.
     */
    public function reciprocal(): ?self
    {
        return match ($this) {
            self::Receivable => self::Payable,
            self::Payable => self::Receivable,
            self::LoanReceivable => self::LoanPayable,
            self::LoanPayable => self::LoanReceivable,
            self::InterestIncome => self::InterestExpense,
            self::InterestExpense => self::InterestIncome,
            self::Revenue => self::Purchase,
            self::Purchase => self::Revenue,
            self::DividendIncome => self::DividendPaid,
            self::DividendPaid => self::DividendIncome,
            self::InTransit => null,
        };
    }

    public function isMemo(): bool
    {
        return $this === self::InTransit;
    }
}
