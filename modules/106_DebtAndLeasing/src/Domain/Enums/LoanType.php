<?php

declare(strict_types=1);

namespace Modules\DebtAndLeasing\Domain\Enums;

use Modules\DebtAndLeasing\Domain\Enums\Concerns\HasValues;

enum LoanType: string
{
    use HasValues;

    case CHIROGRAPHIC_LOAN = 'chirographic_loan';
    case MORTGAGE_IT = 'mortgage_it';
    case SWISS_FIXED_RATE_MORTGAGE = 'swiss_fixed_rate_mortgage';
    case SWISS_SARON_MORTGAGE = 'swiss_saron_mortgage';

    public function jurisdiction(): Jurisdiction
    {
        return match ($this) {
            self::CHIROGRAPHIC_LOAN, self::MORTGAGE_IT => Jurisdiction::IT,
            self::SWISS_FIXED_RATE_MORTGAGE, self::SWISS_SARON_MORTGAGE => Jurisdiction::CH,
        };
    }
}
