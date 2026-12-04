<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Domain\ValueObjects;

/** Result of the geographic price resolution of one product line. */
final readonly class ResolvedPrice
{
    public const string SOURCE_ITEM_OVERRIDE = 'item_override';

    public const string SOURCE_BASE_PRICE_LIST = 'base_price_list_markup';

    public function __construct(
        public ?string $priceListId,
        public ?string $priceListCode,
        public string $source,
        public string $currency,
        public float $baseUnitPrice,
        public float $markupPct,
        public float $unitPrice,
        public float $quantity,
        public float $transportSurcharge,
        public float $lineSubtotal,
        public float $lineTotal,
    ) {}

    /**
     * @return array<string, float|string|null>
     */
    public function toArray(): array
    {
        return [
            'price_list_id' => $this->priceListId,
            'price_list_code' => $this->priceListCode,
            'source' => $this->source,
            'currency' => $this->currency,
            'base_unit_price' => $this->baseUnitPrice,
            'markup_pct' => $this->markupPct,
            'unit_price' => $this->unitPrice,
            'quantity' => $this->quantity,
            'transport_surcharge' => $this->transportSurcharge,
            'line_subtotal' => $this->lineSubtotal,
            'line_total' => $this->lineTotal,
        ];
    }
}
