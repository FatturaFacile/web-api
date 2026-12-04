<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use Modules\ReturnableTransportItems\Contracts\DepositVatRegimeResolver;

/**
 * Gives the returnable transport items module the deposit regime of the fiscal country of the company: art. 15 c. 1 n. 4 DPR 633/72 with SDI nature N1
 * in Italy, art. 18 LIVA (Info IVA 04) in Switzerland, and the ordinary VAT rate that applies when the deposit becomes the price of a sale.
 */
final class RtiDepositRegimeAdapter implements DepositVatRegimeResolver
{
    public function __construct(private readonly ComplianceStrategyResolver $strategies) {}

    public function forActiveCompany(): ?array
    {
        $strategy = $this->strategies->forTenant();

        if ($strategy === null) {
            return null;
        }

        $regime = $strategy->depositRegime();

        return [
            'regime' => $regime->value,
            'country' => $regime->country(),
            'sdi_nature' => $regime->sdiNature(),
            'taxable_vat_rate' => (float) $strategy->taxableSaleVatRate(),
        ];
    }
}
