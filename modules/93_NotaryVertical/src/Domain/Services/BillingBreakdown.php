<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Services;

/**
 * Split of a notarial bill (parcella), in cents:
 *  1. anticipated expenses ex art. 15 D.P.R. 633/72 (taxes, fees, Tassa di Archivio): outside the VAT scope (natura N1);
 *  2. taxable professional fee and Cassa contribution, with VAT (22 % IT, 8.1 % CH);
 *  3. withholding tax (ritenuta d'acconto 20 %) on the fee when the client is a withholding agent (Italy only).
 */
final class BillingBreakdown
{
    /**
     * @param  list<array{code: string, cents: int}>  $anticipated
     * @return array{anticipated_cents: int, fee_cents: int, cassa_cents: int, taxable_cents: int, vat_rate: float, vat_cents: int, withholding_cents: int, gross_cents: int, payable_cents: int}
     */
    public function compute(array $anticipated, int $feeCents, int $cassaCents, float $vatRate, bool $withholdingAgent, float $withholdingRate): array
    {
        $anticipatedCents = array_sum(array_column($anticipated, 'cents'));
        $taxable = $feeCents + $cassaCents;
        $vat = (int) round($taxable * $vatRate / 100);
        $withholding = $withholdingAgent ? (int) round($feeCents * $withholdingRate / 100) : 0;
        $gross = $anticipatedCents + $taxable + $vat;

        return [
            'anticipated_cents' => $anticipatedCents,
            'fee_cents' => $feeCents,
            'cassa_cents' => $cassaCents,
            'taxable_cents' => $taxable,
            'vat_rate' => $vatRate,
            'vat_cents' => $vat,
            'withholding_cents' => $withholding,
            'gross_cents' => $gross,
            'payable_cents' => $gross - $withholding,
        ];
    }
}
