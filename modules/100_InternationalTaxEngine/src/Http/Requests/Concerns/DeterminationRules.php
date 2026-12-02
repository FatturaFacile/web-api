<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Http\Requests\Concerns;

use Carbon\CarbonImmutable;
use Illuminate\Validation\Rule;
use Modules\InternationalTaxEngine\Domain\Enums\AllocationMethod;
use Modules\InternationalTaxEngine\Domain\Enums\BuyerType;
use Modules\InternationalTaxEngine\Domain\Enums\ProductTaxGroup;
use Modules\InternationalTaxEngine\Domain\ValueObjects\TaxDeterminationInput;

/**
 * Validation of the facts of a document line and their conversion to the input of the decision matrix, shared by the determination and the recording of
 * a cross-border transaction.
 */
trait DeterminationRules
{
    /**
     * @return array<string, mixed>
     */
    protected function determinationRules(): array
    {
        return [
            'seller_country' => ['required', 'string', 'size:2', 'alpha'],
            'ship_from_country' => ['nullable', 'string', 'size:2', 'alpha'],
            'ship_to_country' => ['required', 'string', 'size:2', 'alpha'],
            'buyer_type' => ['required', Rule::enum(BuyerType::class)],
            'product_tax_group' => ['required', Rule::enum(ProductTaxGroup::class)],
            'net_amount' => ['required', 'numeric', 'min:0', 'max:999999999999'],
            'currency' => ['required', 'string', 'size:3', 'alpha'],
            'invoice_date' => ['required', 'date_format:Y-m-d'],
            'service_period_start_date' => ['nullable', 'date_format:Y-m-d'],
            'service_period_end_date' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:service_period_start_date'],
            'buyer_vies_valid' => ['nullable', 'boolean'],
            'buyer_vat_number' => ['nullable', 'string', 'max:30'],
            'document_locale' => ['nullable', 'string', Rule::in(['it', 'de', 'fr', 'en'])],
            'oss_threshold_exceeded' => ['nullable', 'boolean'],
            'ch_mail_order_threshold_exceeded' => ['nullable', 'boolean'],
            'consignment_value_eur' => ['nullable', 'numeric', 'min:0'],
            'consignment_tax_chf' => ['nullable', 'numeric', 'min:0'],
            'allocation_method' => ['nullable', Rule::enum(AllocationMethod::class)],
        ];
    }

    public function toInput(string $locale): TaxDeterminationInput
    {
        $date = static fn (?string $value): ?CarbonImmutable => $value === null || $value === '' ? null : CarbonImmutable::createFromFormat('Y-m-d', $value)?->startOfDay();
        $seller = strtoupper((string) $this->input('seller_country'));
        $shipTo = strtoupper((string) $this->input('ship_to_country'));
        $nullableBool = fn (string $key): ?bool => $this->input($key) === null ? null : $this->boolean($key);
        $nullableString = fn (string $key): ?string => $this->input($key) === null || $this->input($key) === '' ? null : number_format((float) $this->input($key), 2, '.', '');

        return new TaxDeterminationInput(
            sellerCountry: $seller,
            shipFromCountry: strtoupper((string) ($this->input('ship_from_country') ?: $seller)),
            shipToCountry: $shipTo,
            buyerType: BuyerType::from((string) $this->input('buyer_type')),
            productGroup: ProductTaxGroup::from((string) $this->input('product_tax_group')),
            netAmount: number_format((float) $this->input('net_amount'), 2, '.', ''),
            currency: strtoupper((string) $this->input('currency')),
            invoiceDate: $date((string) $this->input('invoice_date')) ?? CarbonImmutable::today(),
            serviceStart: $date($this->input('service_period_start_date')),
            serviceEnd: $date($this->input('service_period_end_date')),
            buyerViesValid: $nullableBool('buyer_vies_valid'),
            buyerVatNumber: $this->input('buyer_vat_number') ?: null,
            locale: $locale,
            documentLocale: $this->input('document_locale') ?: null,
            ossThresholdExceeded: $nullableBool('oss_threshold_exceeded'),
            mailOrderThresholdExceeded: $nullableBool('ch_mail_order_threshold_exceeded'),
            consignmentValueEur: $nullableString('consignment_value_eur'),
            consignmentTaxChf: $nullableString('consignment_tax_chf'),
            allocationMethod: $this->input('allocation_method') ? AllocationMethod::from((string) $this->input('allocation_method')) : AllocationMethod::DayCount,
        );
    }
}
