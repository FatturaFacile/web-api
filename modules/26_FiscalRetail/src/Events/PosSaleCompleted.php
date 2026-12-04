<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Events;

use Modules\FiscalRetail\Contracts\ChannelEvent;

/**
 * A sale was registered at a till.
 */
final readonly class PosSaleCompleted implements ChannelEvent
{
    public function __construct(
        private string $tenantId,
        public string $saleId,
        public string $sessionId,
        public string $receiptNumber,
        public string $totalGross,
        private string $saleChannel = 'pos',
    ) {}

    public function tenantId(): string
    {
        return $this->tenantId;
    }

    public function type(): string
    {
        return 'pos_sale_completed';
    }

    public function channel(): string
    {
        return $this->saleChannel;
    }

    public function payload(): array
    {
        return [
            'sale_id' => $this->saleId,
            'session_id' => $this->sessionId,
            'receipt_number' => $this->receiptNumber,
            'total_gross' => $this->totalGross,
        ];
    }
}
