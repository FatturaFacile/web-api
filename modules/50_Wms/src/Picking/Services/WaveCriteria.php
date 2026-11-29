<?php

declare(strict_types=1);

namespace Modules\Wms\Picking\Services;

use Modules\Wms\Models\PickingWaveRule;

/**
 * What selects the sales orders of a wave: filters and size caps, either typed in or taken from a saved wave rule.
 */
final readonly class WaveCriteria
{
    /**
     * @param  list<string>  $carrierIds
     * @param  list<string>  $countryCodes
     * @param  list<string>  $postalCodePrefixes
     * @param  list<string>  $salesOrderIds  explicit selection; when given, only these orders are considered
     */
    public function __construct(
        public string $warehouseId,
        public ?string $customerId = null,
        public array $carrierIds = [],
        public ?string $deliveryDateFrom = null,
        public ?string $deliveryDateTo = null,
        public ?string $cutoffTime = null,
        public ?string $productCategoryId = null,
        public bool $singleLineOnly = false,
        public ?string $shippingZone = null,
        public array $countryCodes = [],
        public array $postalCodePrefixes = [],
        public string $deliveryPriority = 'all',
        public ?int $maxOrders = null,
        public ?int $maxLines = null,
        public ?string $maxWeightKg = null,
        public array $salesOrderIds = [],
    ) {}

    /**
     * The same criteria capped to at most the given number of orders.
     */
    public function withMaxOrders(int $limit): self
    {
        return new self($this->warehouseId, $this->customerId, $this->carrierIds, $this->deliveryDateFrom, $this->deliveryDateTo, $this->cutoffTime, $this->productCategoryId, $this->singleLineOnly, $this->shippingZone, $this->countryCodes, $this->postalCodePrefixes, $this->deliveryPriority, $this->maxOrders === null ? $limit : min($this->maxOrders, $limit), $this->maxLines, $this->maxWeightKg, $this->salesOrderIds);
    }

    /**
     * @param  array<string, mixed>  $overrides  request filters that win over the rule
     */
    public static function fromRule(PickingWaveRule $rule, array $overrides = []): self
    {
        $base = [
            'warehouse_id' => (string) $rule->warehouse_id,
            'carrier_ids' => $rule->carrier_ids ?? [],
            'cutoff_time' => $rule->cutoff_time,
            'delivery_priority' => (string) $rule->delivery_priority,
            'shipping_zone' => $rule->shipping_zone,
            'country_codes' => $rule->country_codes ?? [],
            'postal_code_prefixes' => $rule->postal_code_prefixes ?? [],
            'single_line_only' => (bool) $rule->single_line_only,
            'max_orders' => $rule->max_orders_per_wave,
            'max_lines' => $rule->max_lines_per_wave,
            'max_weight_kg' => $rule->max_total_weight_kg,
        ];

        return self::fromArray([...$base, ...array_filter($overrides, static fn (mixed $value): bool => $value !== null && $value !== [])]);
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public static function fromArray(array $data): self
    {
        $text = static fn (string $key): ?string => isset($data[$key]) && $data[$key] !== '' ? (string) $data[$key] : null;
        $list = static fn (string $key): array => array_values(array_map('strval', (array) ($data[$key] ?? [])));
        $int = static fn (string $key): ?int => isset($data[$key]) && $data[$key] !== '' ? (int) $data[$key] : null;

        return new self(
            warehouseId: (string) $data['warehouse_id'],
            customerId: $text('customer_id'),
            carrierIds: $list('carrier_ids'),
            deliveryDateFrom: $text('delivery_date_from'),
            deliveryDateTo: $text('delivery_date_to'),
            cutoffTime: $text('cutoff_time'),
            productCategoryId: $text('product_category_id'),
            singleLineOnly: (bool) ($data['single_line_only'] ?? false),
            shippingZone: $text('shipping_zone'),
            countryCodes: $list('country_codes'),
            postalCodePrefixes: $list('postal_code_prefixes'),
            deliveryPriority: $text('delivery_priority') ?? 'all',
            maxOrders: $int('max_orders'),
            maxLines: $int('max_lines'),
            maxWeightKg: $text('max_weight_kg'),
            salesOrderIds: $list('sales_order_ids'),
        );
    }
}
