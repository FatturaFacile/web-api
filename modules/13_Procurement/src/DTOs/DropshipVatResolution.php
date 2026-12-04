<?php

declare(strict_types=1);

namespace Modules\Procurement\DTOs;

use Modules\Procurement\Enums\DropshipVatScheme;

/**
 * The VAT treatment determined for a dropshipment: scheme, reverse charge flags, invoice annotation keys and Intrastat.
 */
final readonly class DropshipVatResolution
{
    /**
     * @param  list<string>  $annotationKeys  translation keys of the annotations the invoices must carry
     */
    public function __construct(
        public DropshipVatScheme $scheme,
        public string $buyerCountry,
        public string $supplierCountry,
        public string $customerCountry,
        public string $deliveryCountry,
        public bool $reverseChargePurchase,
        public bool $reverseChargeSale,
        public bool $importVat,
        public bool $zeroRatedSale,
        public bool $requiresForeignRegistration,
        public bool $intrastatRequired,
        public ?string $intrastatFlow,
        public array $annotationKeys,
        public ?string $legalReference,
        public bool $customerCountryMismatch,
    ) {}

    /**
     * Column values persisted on the dropshipment.
     *
     * @return array<string, mixed>
     */
    public function toAttributes(): array
    {
        return [
            'vat_scheme' => $this->scheme->value,
            'vat_buyer_country' => $this->buyerCountry,
            'vat_supplier_country' => $this->supplierCountry,
            'vat_customer_country' => $this->customerCountry,
            'vat_reverse_charge_purchase' => $this->reverseChargePurchase,
            'vat_reverse_charge_sale' => $this->reverseChargeSale,
            'vat_import' => $this->importVat,
            'vat_zero_rated_sale' => $this->zeroRatedSale,
            'vat_requires_foreign_registration' => $this->requiresForeignRegistration,
            'vat_annotation_keys' => $this->annotationKeys,
            'vat_legal_reference' => $this->legalReference,
            'intrastat_required' => $this->intrastatRequired,
            'intrastat_flow' => $this->intrastatFlow,
        ];
    }
}
