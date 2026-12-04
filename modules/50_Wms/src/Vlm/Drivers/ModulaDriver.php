<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Drivers;

use Modules\Wms\Models\WmsVlmDevice;
use Modules\Wms\Models\WmsVlmRequest;
use Modules\Wms\Vlm\Enums\VlmVendor;

/**
 * Modula gateway: a tray is "called" to a bay; the answer carries `requestId`, `status` and `pickedQuantity`.
 */
final class ModulaDriver extends AbstractVlmDriver
{
    public function vendor(): string
    {
        return VlmVendor::Modula->value;
    }

    protected function payload(WmsVlmDevice $device, WmsVlmRequest $request, string $callbackUrl): array
    {
        return array_filter([
            'reference' => $request->correlation_id,
            'operation' => $this->operationOf($device, $request),
            'tray' => $request->tray_code,
            'bay' => $request->bay,
            'position' => $request->position_code,
            'article' => $request->payload['sku'] ?? null,
            'lot' => $request->payload['lot_code'] ?? null,
            'quantity' => $request->quantity,
            'callbackUrl' => $callbackUrl,
        ], static fn (mixed $value): bool => $value !== null);
    }

    protected function referenceOf(array $body): ?string
    {
        return isset($body['requestId']) ? (string) $body['requestId'] : null;
    }

    protected function stateOf(array $body): ?string
    {
        return isset($body['status']) ? (string) $body['status'] : null;
    }

    protected function quantityOf(array $body): ?string
    {
        return isset($body['pickedQuantity']) ? (string) $body['pickedQuantity'] : null;
    }
}
