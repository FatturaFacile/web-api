<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Enums;

use Modules\GroupConsolidation\Domain\Enums\Concerns\ListsValues;

/**
 * Nature of an account of a trial balance: it decides the exchange rate of the translation and the statement the account belongs to.
 */
enum AccountNature: string
{
    use ListsValues;

    case Asset = 'asset';
    case Liability = 'liability';
    case Equity = 'equity';
    case Revenue = 'revenue';
    case Expense = 'expense';

    public function isBalanceSheet(): bool
    {
        return in_array($this, [self::Asset, self::Liability, self::Equity], true);
    }

    public function isProfitAndLoss(): bool
    {
        return ! $this->isBalanceSheet();
    }
}
