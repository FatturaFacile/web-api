<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Commands;

/**
 * Completes (pays) an order: split payments, stock, gift card and loyalty redemption, instant invoicing. Idempotent per `client_offline_uuid`.
 * `$fromSync` marks a sale that was already made at an offline counter: what cannot be fulfilled (stock, gift card balance, invoice) is flagged
 * as a conflict instead of refusing the order.
 */
final readonly class CompletePosOrderCommand
{
    /**
     * @param  array<string, mixed>  $order  validated order input (see docs/pos-terminal-api.md)
     */
    public function __construct(
        public array $order,
        public ?string $userId,
        public bool $fromSync = false,
    ) {}
}
