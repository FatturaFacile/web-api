<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Events;

use Modules\FiscalRetail\Contracts\ChannelEvent;

/**
 * A web shop or marketplace order reserved stock.
 */
final readonly class OrderPlaced implements ChannelEvent
{
    public function __construct(
        private string $tenantId,
        public string $reference,
        private string $orderChannel,
        /** @var list<array{product_id: string, quantity: string}> */
        public array $lines,
    ) {}

    public function tenantId(): string
    {
        return $this->tenantId;
    }

    public function type(): string
    {
        return 'order_placed';
    }

    public function channel(): string
    {
        return $this->orderChannel;
    }

    public function payload(): array
    {
        return [
            'reference' => $this->reference,
            'lines' => $this->lines,
        ];
    }
}
