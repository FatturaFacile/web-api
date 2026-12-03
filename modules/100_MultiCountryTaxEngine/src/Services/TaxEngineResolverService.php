<?php

declare(strict_types=1);

namespace Modules\MultiCountryTaxEngine\Services;

use Modules\MultiCountryTaxEngine\Models\TaxJurisdiction;
use Modules\MultiCountryTaxEngine\Models\TaxRateVersion;
use Modules\MultiCountryTaxEngine\Models\TaxRuleMatrix;

final class TaxEngineResolverService
{
    public function __construct(
        private readonly ViesUidValidationService $viesUidService,
    ) {}

    /**
     * @param array{
     *   seller_country: string,
     *   buyer_country: string,
     *   buyer_type: string,
     *   product_category: string,
     *   supply_date: string,
     *   net_amount: float,
     *   rate_type?: string,
     *   buyer_vat_number?: string|null,
     *   eu_distance_sales_ytd_eur?: float,
     *   ch_mail_order_sales_ytd_chf?: float,
     *   oss_registered?: bool,
     *   ioss_registered?: bool,
     *   tenant_id?: string|null
     * } $input
     * @return array<string, mixed>
     */
    public function resolve(array $input): array
    {
        $sellerCountry = strtoupper($input['seller_country']);
        $buyerCountry = strtoupper($input['buyer_country']);
        $buyerType = strtoupper($input['buyer_type']);
        $productCategory = strtoupper($input['product_category']);
        $supplyDate = $input['supply_date'];
        $netAmount = (float) $input['net_amount'];
        $rateType = $input['rate_type'] ?? 'standard';
        $tenantId = $input['tenant_id'] ?? null;

        $sellerJurisdiction = TaxJurisdiction::where('country_code', $sellerCountry)->first();
        $buyerJurisdiction = TaxJurisdiction::where('country_code', $buyerCountry)->first();

        $vatValidationStatus = 'NOT_APPLICABLE';
        $vatValidationResult = null;
        if (! empty($input['buyer_vat_number']) && $buyerType === 'B2B') {
            $vatValidationResult = $this->viesUidService->validate($buyerCountry, $input['buyer_vat_number'], $tenantId);
            $vatValidationStatus = $vatValidationResult['is_valid'] ? 'VALID' : 'INVALID';
        }

        // 1. IOSS Check: Extra-EU seller -> EU B2C goods <= 150 EUR
        if (
            $sellerJurisdiction !== null
            && ! $sellerJurisdiction->is_eu_member
            && $buyerJurisdiction !== null
            && $buyerJurisdiction->is_eu_member
            && $buyerType === 'B2C'
            && $productCategory === 'GOODS'
            && $netAmount <= 150.00
            && ($input['ioss_registered'] ?? false) === true
        ) {
            return $this->buildResolution(
                regime: 'IOSS',
                targetCountry: $buyerCountry,
                rateType: $rateType,
                supplyDate: $supplyDate,
                netAmount: $netAmount,
                uncl5305: 'S',
                naturaIva: null,
                vatexCode: null,
                exemptionReasonKey: null,
                legalNoticeKey: 'TAX_ENGINE.NOTICE.OSS_DESTINATION_VAT',
                vatValidationResult: $vatValidationResult,
                tenantId: $tenantId,
            );
        }

        // 2. Swiss Mail-Order Regulation: Non-CH -> CH B2C goods >= 100,000 CHF
        if (
            $sellerCountry !== 'CH'
            && $buyerCountry === 'CH'
            && $buyerType === 'B2C'
            && $productCategory === 'GOODS'
            && (($input['ch_mail_order_sales_ytd_chf'] ?? 0.0) >= 100000.00)
        ) {
            return $this->buildResolution(
                regime: 'CH_MAIL_ORDER',
                targetCountry: 'CH',
                rateType: $rateType,
                supplyDate: $supplyDate,
                netAmount: $netAmount,
                uncl5305: 'S',
                naturaIva: null,
                vatexCode: null,
                exemptionReasonKey: null,
                legalNoticeKey: 'TAX_ENGINE.NOTICE.CH_MAIL_ORDER_100K',
                vatValidationResult: $vatValidationResult,
                tenantId: $tenantId,
            );
        }

        // 3. Intra-EU B2C Distance Sales (< 10,000 EUR -> Seller VAT; >= 10,000 EUR or OSS -> Destination VAT)
        if (
            $sellerCountry !== $buyerCountry
            && $sellerJurisdiction?->is_eu_member
            && $buyerJurisdiction?->is_eu_member
            && $buyerType === 'B2C'
        ) {
            $overThreshold = ($input['eu_distance_sales_ytd_eur'] ?? 0.0) >= 10000.00 || ($input['oss_registered'] ?? false);
            $targetCountry = $overThreshold ? $buyerCountry : $sellerCountry;
            $regime = $overThreshold ? 'OSS' : 'DOMESTIC';

            return $this->buildResolution(
                regime: $regime,
                targetCountry: $targetCountry,
                rateType: $rateType,
                supplyDate: $supplyDate,
                netAmount: $netAmount,
                uncl5305: 'S',
                naturaIva: null,
                vatexCode: null,
                exemptionReasonKey: null,
                legalNoticeKey: $overThreshold ? 'TAX_ENGINE.NOTICE.OSS_DESTINATION_VAT' : null,
                vatValidationResult: $vatValidationResult,
                tenantId: $tenantId,
            );
        }

        // 4. Rule Matrix Lookup
        $buyerGroup = $this->resolveBuyerCountryGroup($sellerCountry, $buyerCountry, $buyerJurisdiction);

        $rule = TaxRuleMatrix::query()
            ->effectiveOn($supplyDate)
            ->where('seller_country', $sellerCountry)
            ->where(function ($q) use ($buyerCountry, $buyerGroup): void {
                $q->where('buyer_country', $buyerCountry)
                    ->orWhere(function ($q2) use ($buyerGroup): void {
                        $q2->whereNull('buyer_country')
                            ->where('buyer_country_group', $buyerGroup);
                    });
            })
            ->whereIn('buyer_type', [$buyerType, 'ANY'])
            ->whereIn('vat_validation_status', [$vatValidationStatus, 'ANY'])
            ->whereIn('product_category', [$productCategory, 'ANY'])
            ->orderBy('priority')
            ->first();

        if ($rule !== null) {
            $isZeroOrExempt = in_array($rule->rate_type, ['zero_rated', 'exempt'], true);
            $targetCountry = $rule->regime === 'OSS' ? $buyerCountry : $sellerCountry;

            return $this->buildResolution(
                regime: $rule->regime,
                targetCountry: $targetCountry,
                rateType: $isZeroOrExempt ? $rule->rate_type : $rateType,
                supplyDate: $supplyDate,
                netAmount: $netAmount,
                uncl5305: $rule->uncl5305_category_code,
                naturaIva: $rule->natura_iva_code,
                vatexCode: $rule->vatex_code,
                exemptionReasonKey: $rule->exemption_reason_key,
                legalNoticeKey: $rule->legal_notice_key,
                vatValidationResult: $vatValidationResult,
                tenantId: $tenantId,
                forceZeroRate: $isZeroOrExempt,
            );
        }

        // Default fallback: Domestic standard
        return $this->buildResolution(
            regime: 'DOMESTIC',
            targetCountry: $sellerCountry,
            rateType: $rateType,
            supplyDate: $supplyDate,
            netAmount: $netAmount,
            uncl5305: 'S',
            naturaIva: null,
            vatexCode: null,
            exemptionReasonKey: null,
            legalNoticeKey: null,
            vatValidationResult: $vatValidationResult,
            tenantId: $tenantId,
        );
    }

    private function resolveBuyerCountryGroup(
        string $sellerCountry,
        string $buyerCountry,
        ?TaxJurisdiction $buyerJurisdiction,
    ): string {
        if ($sellerCountry === $buyerCountry) {
            return 'DOMESTIC';
        }
        if ($buyerCountry === 'CH') {
            return 'CH';
        }
        if ($buyerJurisdiction?->is_eu_member) {
            return 'EU';
        }

        return 'EXTRA_EU';
    }

    /**
     * @param  array<string, mixed>|null  $vatValidationResult
     * @return array<string, mixed>
     */
    private function buildResolution(
        string $regime,
        string $targetCountry,
        string $rateType,
        string $supplyDate,
        float $netAmount,
        string $uncl5305,
        ?string $naturaIva,
        ?string $vatexCode,
        ?string $exemptionReasonKey,
        ?string $legalNoticeKey,
        ?array $vatValidationResult,
        ?string $tenantId,
        bool $forceZeroRate = false,
    ): array {
        $ratePercentage = 0.0;
        $legalReference = null;

        if (! $forceZeroRate) {
            $jurisdiction = TaxJurisdiction::where('country_code', $targetCountry)->first();
            if ($jurisdiction !== null) {
                $rateVersion = TaxRateVersion::query()
                    ->effectiveOn($supplyDate)
                    ->where('jurisdiction_id', $jurisdiction->id)
                    ->where('rate_type', $rateType)
                    ->where(function ($q) use ($tenantId): void {
                        $q->whereNull('tenant_id');
                        if ($tenantId !== null) {
                            $q->orWhere('tenant_id', $tenantId);
                        }
                    })
                    ->orderByRaw('CASE WHEN tenant_id IS NULL THEN 1 ELSE 0 END')
                    ->first();

                if ($rateVersion !== null) {
                    $ratePercentage = (float) $rateVersion->rate_percentage;
                    $legalReference = $rateVersion->legal_reference;
                }
            }
        }

        $taxAmount = round($netAmount * ($ratePercentage / 100.0), 2);
        $grossAmount = round($netAmount + $taxAmount, 2);

        return [
            'regime' => $regime,
            'regime_label_key' => "TAX_ENGINE.REGIME.{$regime}",
            'applied_country' => $targetCountry,
            'rate_type' => $rateType,
            'rate_percentage' => $ratePercentage,
            'net_amount' => round($netAmount, 2),
            'tax_amount' => $taxAmount,
            'gross_amount' => $grossAmount,
            'uncl5305_category_code' => $uncl5305,
            'natura_iva_code' => $naturaIva,
            'vatex_code' => $vatexCode,
            'exemption_reason_key' => $exemptionReasonKey,
            'legal_notice_key' => $legalNoticeKey,
            'legal_reference' => $legalReference,
            'supply_date' => $supplyDate,
            'en16931_compliant' => true,
            'vat_validation' => $vatValidationResult,
        ];
    }
}
