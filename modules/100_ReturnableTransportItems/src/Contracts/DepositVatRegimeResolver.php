<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Contracts;

/**
 * The VAT treatment of the deposit of a returnable container in the fiscal country of the active company: the regime of the
 * deposit while the container is expected back (Italy: art. 15 c. 1 n. 4 DPR 633/72, SDI nature N1; Switzerland: art. 18 LIVA) and
 * the ordinary VAT rate that applies when the container is not returned and the deposit becomes the price of a sale. Implemented by
 * the packaging compliance module, which owns the country rules; without it the deposit carries no regime and the configured rates apply.
 */
interface DepositVatRegimeResolver
{
    /**
     * @return array{regime: string, country: string, sdi_nature: string|null, taxable_vat_rate: float}|null null when the country has no deposit regime
     */
    public function forActiveCompany(): ?array;
}
