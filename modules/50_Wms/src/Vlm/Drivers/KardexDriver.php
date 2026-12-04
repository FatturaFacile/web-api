<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Drivers;

use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\Enums\VlmVendor;

/**
 * Kardex gateway: the lift works on "orders" for a carrier (tray); the answer carries `orderId`, `state` and `quantityDone`.
 */
final class KardexDriver extends AbstractVlmDriver
{
    public function vendor(): string
    {
        return VlmVendor::Kardex->value;
    }

    protected function payload(WmsVlmDevice $device, WmsVlmRequest $request, string $callbackUrl): array
    {
        return array_filter([
            'externalId' => $request->correlation_id,
            'orderType' => $this->operationOf($device, $request),
            'carrier' => $request->tray_code,
            'openingNumber' => $request->bay,
            'compartment' => $request->position_code,
            'articleNumber' => $request->payload['sku'] ?? null,
            'batch' => $request->payload['lot_code'] ?? null,
            'quantity' => $request->quantity,
            'notificationUrl' => $callbackUrl,
        ], static fn (mixed $value): bool => $value !== null);
    }

    protected function referenceOf(array $body): ?string
    {
        return isset($body['orderId']) ? (string) $body['orderId'] : null;
    }

    protected function stateOf(array $body): ?string
    {
        return isset($body['state']) ? (string) $body['state'] : null;
    }

    protected function quantityOf(array $body): ?string
    {
        return isset($body['quantityDone']) ? (string) $body['quantityDone'] : null;
    }
}
