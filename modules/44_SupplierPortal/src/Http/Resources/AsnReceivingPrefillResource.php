<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

/**
 * What the warehouse needs to receive a shipping notice (see AsnReceivingBridge::prefill).
 *
 * @property array<string, mixed> $resource
 */
final class AsnReceivingPrefillResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return (array) $this->resource;
    }
}
