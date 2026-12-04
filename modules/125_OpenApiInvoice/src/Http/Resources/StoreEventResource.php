<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Models\OaiStoreEvent;

/**
 * @mixin OaiStoreEvent
 */
final class StoreEventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'remote_id' => $this->remote_id,
            'fiscal_id' => $this->fiscal_id,
            'store_id' => $this->store_id,
            'pem_serial' => $this->pem_serial,
            'action' => $this->action,
            'request_data' => $this->request_data,
            'response' => $this->response,
            'occurred_at' => $this->occurred_at?->toIso8601String(),
        ];
    }
}
