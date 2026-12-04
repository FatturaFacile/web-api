<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Drivers;

use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\Enums\VlmVendor;

/**
 * Haenel gateway: the lift works on "tasks" for a shelf (tray); the answer carries `taskId`, `status` and `confirmedQty`. A task
 * is withdrawn with DELETE.
 */
final class HaenelDriver extends AbstractVlmDriver
{
    public function vendor(): string
    {
        return VlmVendor::Haenel->value;
    }

    protected function cancelMethod(): string
    {
        return 'DELETE';
    }

    protected function payload(WmsVlmDevice $device, WmsVlmRequest $request, string $callbackUrl): array
    {
        return array_filter([
            'clientReference' => $request->correlation_id,
            'taskType' => $this->operationOf($device, $request),
            'shelf' => $request->tray_code,
            'station' => $request->bay,
            'slot' => $request->position_code,
            'item' => $request->payload['sku'] ?? null,
            'charge' => $request->payload['lot_code'] ?? null,
            'amount' => $request->quantity,
            'callback' => $callbackUrl,
        ], static fn (mixed $value): bool => $value !== null);
    }

    protected function referenceOf(array $body): ?string
    {
        return isset($body['taskId']) ? (string) $body['taskId'] : null;
    }

    protected function stateOf(array $body): ?string
    {
        return isset($body['status']) ? (string) $body['status'] : null;
    }

    protected function quantityOf(array $body): ?string
    {
        return isset($body['confirmedQty']) ? (string) $body['confirmedQty'] : null;
    }
}
