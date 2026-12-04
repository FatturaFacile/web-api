<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Commands;

/**
 * Replays the orders and cash movements queued while the till was offline, one by one and idempotently.
 */
final readonly class SyncOfflinePosOrdersBatchCommand
{
    /**
     * @param  list<array<string, mixed>>  $orders
     * @param  list<array<string, mixed>>  $cashMovements  each with its `pos_session_id`
     */
    public function __construct(
        public array $orders,
        public array $cashMovements,
        public ?string $userId,
    ) {}
}
