<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Events;

use Modules\FiscalRetail\Contracts\ChannelEvent;

/**
 * The quantity a channel can sell of a product changed (a movement or a reservation).
 */
final readonly class StockUpdated implements ChannelEvent
{
    public function __construct(
        private string $tenantId,
        public string $productId,
        public ?string $warehouseId,
        private string $sourceChannel = 'pos',
    ) {}

    public function tenantId(): string
    {
        return $this->tenantId;
    }

    public function type(): string
    {
        return 'stock_updated';
    }

    public function channel(): string
    {
        return $this->sourceChannel;
    }

    public function payload(): array
    {
        return [
            'product_id' => $this->productId,
            'warehouse_id' => $this->warehouseId,
        ];
    }
}
