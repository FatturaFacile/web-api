<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Support;

/**
 * One billable source record (a goods receipt line or a certified work statement) as the billing sees it. Quantities and
 * prices are exact decimal strings; the net amount is already rounded to two decimals.
 */
final readonly class SourceItem
{
    public function __construct(
        public string $kind,
        public string $sourceId,
        public ?string $headerId,
        public ?string $reference,
        public string $description,
        public string $quantity,
        public ?string $uom,
        public string $unitPrice,
        public string $netAmount,
        public string $vatRate,
        public ?string $vatNature,
        public string $performanceDate,
        public string $currency,
    ) {}

    /**
     * @return array<string, string|null>
     */
    public function toArray(): array
    {
        return [
            'kind' => $this->kind,
            'source_id' => $this->sourceId,
            'header_id' => $this->headerId,
            'reference' => $this->reference,
            'description' => $this->description,
            'quantity' => $this->quantity,
            'uom' => $this->uom,
            'unit_price' => $this->unitPrice,
            'net_amount' => $this->netAmount,
            'vat_rate' => $this->vatRate,
            'vat_nature' => $this->vatNature,
            'performance_date' => $this->performanceDate,
            'currency' => $this->currency,
        ];
    }
}
