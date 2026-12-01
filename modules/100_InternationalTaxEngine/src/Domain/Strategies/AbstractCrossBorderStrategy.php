<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Domain\Strategies;

use Modules\InternationalTaxEngine\Domain\Contracts\ICrossBorderTaxEngineStrategy;
use Modules\InternationalTaxEngine\Domain\Contracts\VatRateCatalog;
use Modules\InternationalTaxEngine\Domain\Enums\ProductTaxGroup;
use Modules\InternationalTaxEngine\Domain\Enums\RateResolution;
use Modules\InternationalTaxEngine\Domain\Enums\TaxCategory;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\Services\ProRataSplitCalculator;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RateInterval;
use Modules\InternationalTaxEngine\Domain\ValueObjects\RuleMatch;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxTreatment;
use Modules\InternationalTaxEngine\Domain\ValueObjects\ThresholdState;
use Modules\InternationalTaxEngine\Domain\ValueObjects\VatCodeData;

/**
 * The part both national strategies share: find the code of the rule and the rate code, read the rate intervals of the service period, allocate the
 * amount across them (pro rata temporis when the period crosses a rate change) and collect the wording. A strategy adds its national cipher, flags and
 * warnings on top.
 */
abstract class AbstractCrossBorderStrategy implements ICrossBorderTaxEngineStrategy
{
    public function __construct(protected readonly ProRataSplitCalculator $calculator) {}

    public function resolve(TaxDeterminationInput $input, RuleMatch $match, ThresholdState $state, VatRateCatalog $catalog): TaxTreatment
    {
        $rule = $match->rule;
        $fixed = $rule->resolvedVatCode === null
            ? null
            : ($catalog->codeByCode($rule->resolvedVatCode) ?? throw TaxEngineException::because('vat_code_not_found', ['code' => $rule->resolvedVatCode], 404));

        $notes = [];
        $destination = $rule->rateResolution === RateResolution::SellerCountry ? $input->sellerCountry : $input->shipToCountry;

        $rateCode = match ($rule->rateResolution) {
            RateResolution::Fixed => $fixed ?? throw TaxEngineException::because('rule_without_vat_code', ['rule' => $rule->key]),
            RateResolution::SellerCountry => $this->codeForCountry($input->sellerCountry, $input->productGroup, $catalog, $notes),
            RateResolution::ShipToCountry => $this->codeForCountry($input->shipToCountry, $input->productGroup, $catalog, $notes),
        };

        $intervals = $catalog->intervalsOverlapping($rateCode, $input->periodStart(), $input->periodEnd());
        $proRata = $this->calculator->split($intervals, $input->periodStart(), $input->periodEnd(), $input->netAmount, $input->currency, $input->allocationMethod);

        $documentCode = $fixed ?? $rateCode;
        $fixedInterval = $fixed === null ? null : $catalog->intervalAt($fixed, $input->supplyDate());
        $first = $proRata->lines[0];

        if ($proRata->isSplit) {
            $notes[] = 'pro_rata_split';
        }

        $invoiceInterval = $catalog->intervalAt($rateCode, $input->invoiceDate);
        $warnings = $this->commonWarnings($invoiceInterval, $catalog->intervalAt($rateCode, $input->supplyDate()));

        $treatment = new TaxTreatment(
            match: $match,
            regime: $rule->regime ?? 'none',
            vatCode: $documentCode,
            rateVatCode: $rateCode,
            proRata: $proRata,
            sdiNaturaCode: $fixedInterval?->sdiNaturaCode ?? $first->sdiNaturaCode,
            estvFormCode: $first->estvFormCode ?? $fixedInterval?->estvFormCode,
            legalWordings: $documentCode->legalWordings !== [] ? $documentCode->legalWordings : $rateCode->legalWordings,
            flags: $rule->flags,
            warnings: $warnings,
            notes: $notes,
            destinationCountry: $destination,
        );

        return $this->refine($input, $treatment, $state);
    }

    /**
     * National refinements: flags, warnings and ciphers of the jurisdiction.
     */
    abstract protected function refine(TaxDeterminationInput $input, TaxTreatment $treatment, ThresholdState $state): TaxTreatment;

    /**
     * @param  list<string>  $notes
     */
    protected function codeForCountry(string $country, ProductTaxGroup $group, VatRateCatalog $catalog, array &$notes): VatCodeData
    {
        $category = $this->categoryOf($group, $country);
        $code = $catalog->codeFor($country, $category);

        if ($code === null && in_array($category, [TaxCategory::Reduced, TaxCategory::HotelSpecial], true)) {
            $code = $catalog->codeFor($country, TaxCategory::Standard);
            $notes[] = 'category_fallback_standard';
        }

        return $code ?? throw TaxEngineException::because('no_vat_code_for_country', ['country' => $country, 'category' => $category->value], 404);
    }

    protected function categoryOf(ProductTaxGroup $group, string $country): TaxCategory
    {
        return match ($group) {
            ProductTaxGroup::StandardGoods, ProductTaxGroup::DigitalServicesTbe, ProductTaxGroup::ConstructionSubcontract => TaxCategory::Standard,
            ProductTaxGroup::FoodBooksReduced => TaxCategory::Reduced,
            ProductTaxGroup::HotelAccommodation => $country === 'CH' ? TaxCategory::HotelSpecial : TaxCategory::Reduced,
            ProductTaxGroup::ExemptServices => TaxCategory::Exempt,
        };
    }

    /**
     * @return list<string>
     */
    private function commonWarnings(?RateInterval $atInvoiceDate, ?RateInterval $atSupplyDate): array
    {
        $warnings = [];

        // The classic error: the rate of the invoice date is applied to a supply made under another rate.
        if ($atInvoiceDate !== null && $atSupplyDate !== null && $atInvoiceDate->id !== $atSupplyDate->id) {
            $warnings[] = 'rate_by_invoice_date_differs';
        }

        return $warnings;
    }
}
