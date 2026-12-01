<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Enums;

use Modules\TaxPaymentCompliance\Domain\Enums\Concerns\HasValues;

enum SwissVatMethod: string
{
    use HasValues;

    case EffectiveQuarterly = 'effective_quarterly';
    case SaldoNetTaxRateSemiAnnual = 'saldo_net_tax_rate_semi_annual';
    case NotApplicable = 'not_applicable';

    public function periodsPerYear(): int
    {
        return match ($this) {
            self::EffectiveQuarterly => 4,
            self::SaldoNetTaxRateSemiAnnual => 2,
            self::NotApplicable => 0,
        };
    }
}
