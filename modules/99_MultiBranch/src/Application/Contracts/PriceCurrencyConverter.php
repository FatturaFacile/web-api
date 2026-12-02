<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Application\Contracts;

use Modules\MultiBranch\Domain\Exceptions\MultiBranchRuleViolation;

/** Converts a price between two currencies (CHF / EUR price lists) at the rates of a date. */
interface PriceCurrencyConverter
{
    /**
     * @throws MultiBranchRuleViolation When no rate is available for the date.
     */
    public function convert(float $amount, string $from, string $to, string $date): float;
}
