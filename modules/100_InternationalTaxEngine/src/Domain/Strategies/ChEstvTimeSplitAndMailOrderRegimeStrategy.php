<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Strategies;

use Modules\InternationalTaxEngine\Domain\ValueObjects\RuleMatch;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxTreatment;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;

/**
 * Switzerland (AFC / ESTV). The rate follows the service period, not the invoice date (Art. 115 MWSTG): a supply that straddles a rate change is split
 * pro rata temporis (7.7 % until 2023-12-31, 8.1 % from 2024-01-01 and the reduced / hotel rates alike) and every part carries its AFC form cipher
 * (302 / 303, 312 / 313, 342 / 343, 220 exports, 221 supplies abroad). It also owns the mail-order regime (Versandhandelsregelung, Art. 7 para. 3 lit. b
 * MWSTG): a foreign seller of low-value consignments (import tax up to CHF 5) above CHF 100,000 a year, or by option, supplies in Switzerland and
 * charges Swiss VAT on the invoice instead of the export exemption.
 */
final class ChEstvTimeSplitAndMailOrderRegimeStrategy extends AbstractCrossBorderStrategy
{
    public function key(): string
    {
        return 'ch_estv';
    }

    public function supports(TaxDeterminationInput $input, RuleMatch $match): bool
    {
        return $input->sellerCountry === 'CH' || $match->rule->regime === 'ch_mail_order';
    }

    protected function refine(TaxDeterminationInput $input, TaxTreatment $treatment, ThresholdState $state): TaxTreatment
    {
        $flags = [];
        $warnings = [];

        if ($treatment->regime === 'ch_mail_order') {
            $flags[] = 'mail_order';
            $flags[] = 'swiss_vat_settlement';
            $warnings[] = 'ch_mail_order_registration_required';
        }

        if ($treatment->proRata->isSplit) {
            $flags[] = 'split_by_service_period';
        }

        return $treatment->withExtras($flags, $warnings);
    }
}
