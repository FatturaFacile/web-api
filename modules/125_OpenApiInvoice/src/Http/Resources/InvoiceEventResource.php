<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Models\OaiInvoiceEvent;

/**
 * @mixin OaiInvoiceEvent
 */
final class InvoiceEventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'source' => $this->source,
            'state' => $this->state,
            'external_status' => $this->external_status,
            'message' => $this->message,
            'payload' => $this->payload,
            'occurred_at' => $this->occurred_at->toIso8601String(),
        ];
    }
}
