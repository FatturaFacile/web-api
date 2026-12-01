<?php

declare(strict_types=1);

namespace Modules\PublicAdministration\Application\Services;

use Modules\PublicAdministration\Models\NsoOrder;
use Modules\PublicAdministration\Models\NsoOrderEvent;

/**
 * Writes the history of an NSO order.
 */
final class NsoOrderEvents
{
    /**
     * @param  array<string, mixed>|null  $payload
     */
    public function record(NsoOrder $order, string $type, ?string $from = null, ?string $to = null, ?string $userId = null, ?array $payload = null): NsoOrderEvent
    {
        return NsoOrderEvent::query()->create([
            'tenant_id' => $order->tenant_id,
            'nso_order_id' => $order->id,
            'type' => $type,
            'from_status' => $from,
            'to_status' => $to,
            'user_id' => $userId,
            'payload' => $payload,
        ]);
    }
}
