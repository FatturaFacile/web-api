<?php

declare(strict_types=1);

namespace Modules\TaxPaymentCompliance\Domain\Enums;

use Modules\TaxPaymentCompliance\Domain\Enums\Concerns\HasValues;

enum SwissAuthorityLevel: string
{
    use HasValues;

    case FederalDirectTax = 'federal_direct_tax_ifd';
    case CantonalAndMunicipalTax = 'cantonal_and_municipal_tax';
    case EstvMwSt = 'estv_mwst';
    case WithholdingTax = 'withholding_tax_verrechnungssteuer_35';

    /** Income-type taxes are compared with the provisional YTD profit; VAT and withholding tax are not. */
    public function isProfitBased(): bool
    {
        return $this === self::FederalDirectTax || $this === self::CantonalAndMunicipalTax;
    }
}
