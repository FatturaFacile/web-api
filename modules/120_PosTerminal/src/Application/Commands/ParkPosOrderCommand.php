<?php

declare(strict_types=1);

namespace Modules\PosTerminal\Application\Commands;

/**
 * Parks (suspends) a cart: stored as a `parked` order, upserted by `client_offline_uuid`, with no stock movement and no payment.
 */
final readonly class ParkPosOrderCommand
{
    /**
     * @param  array<string, mixed>  $order  validated order input
     */
    public function __construct(
        public array $order,
        public ?string $userId,
    ) {}
}
