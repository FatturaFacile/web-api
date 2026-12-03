<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Strategies;

use Modules\InternationalTaxEngine\Domain\Services\EuCountries;
use Modules\InternationalTaxEngine\Domain\Services\Money;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RuleMatch;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxTreatment;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;

/**
 * Italy (Agenzia delle Entrate / SDI) and the other EU sellers. Every domestic, intra-EU and extra-EU scenario ends in the FatturaPA Natura subcode
 * the rule's code carries (N1, N2.1, N2.2, N3.1 to N3.6, N4, N5, N6.1 to N6.9, N7). B2B intra-Community supplies of goods need an active VIES number on
 * the transaction date and go into the Intrastat return; B2C distance sales and TBE services above the EUR 10,000 threshold (or by option) take the VAT
 * of the Member State of consumption on the date of the supply, Natura N7, and stay out of the domestic periodic settlement (LIPE).
 */
final class ItSdiNatureOssIntrastatStrategy extends AbstractCrossBorderStrategy
{
    /** Share of the OSS threshold from which the simulator warns that it is about to be crossed. */
    private const int NEAR_THRESHOLD_PERCENT = 80;

    public function key(): string
    {
        return 'it_sdi';
    }

    public function supports(TaxDeterminationInput $input, RuleMatch $match): bool
    {
        return true;
    }

    protected function refine(TaxDeterminationInput $input, TaxTreatment $treatment, ThresholdState $state): TaxTreatment
    {
        $flags = [];
        $warnings = [];

        if ($treatment->hasFlag('intrastat') && $input->hasValidVies()) {
            $flags[] = 'vies_verified';
        }

        if ($input->isBusinessBuyer() && EuCountries::isMember($input->shipToCountry) && $input->shipToCountry !== $input->sellerCountry && ! $input->hasValidVies()) {
            $warnings[] = 'vies_not_validated';
        }

        if ($input->buyerType->value === 'B2C_PrivateConsumer' && EuCountries::isMember($input->shipToCountry) && $input->shipToCountry !== $input->sellerCountry
            && ! $state->ossExceeded && $this->isNearThreshold($state)) {
            $warnings[] = 'oss_threshold_near';
        }

        if ($treatment->regime === 'oss_union' && $state->ossOptIn && ! $this->isAboveThreshold($state)) {
            $warnings[] = 'oss_by_option';
        }

        return $treatment->withExtras($flags, $warnings);
    }

    private function isNearThreshold(ThresholdState $state): bool
    {
        return Money::toMinor($state->euVolumeEur) * 100 >= Money::toMinor(ThresholdState::OSS_THRESHOLD_EUR) * self::NEAR_THRESHOLD_PERCENT;
    }

    private function isAboveThreshold(ThresholdState $state): bool
    {
        return Money::toMinor($state->euVolumeEur) > Money::toMinor(ThresholdState::OSS_THRESHOLD_EUR);
    }
}
