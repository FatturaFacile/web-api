<?php

declare(strict_types=1);

namespace Modules\FiscalRetail\Events;

use Modules\FiscalRetail\Contracts\ChannelEvent;

/**
 * A till session was closed (Z closure).
 */
final readonly class SessionClosed implements ChannelEvent
{
    public function __construct(
        private string $tenantId,
        public string $sessionId,
        public string $terminalId,
        public string $totalSales,
        public ?string $cashDifference,
    ) {}

    public function tenantId(): string
    {
        return $this->tenantId;
    }

    public function type(): string
    {
        return 'session_closed';
    }

    public function channel(): string
    {
        return 'pos';
    }

    public function payload(): array
    {
        return [
            'session_id' => $this->sessionId,
            'terminal_id' => $this->terminalId,
            'total_sales' => $this->totalSales,
            'cash_difference' => $this->cashDifference,
        ];
    }
}
