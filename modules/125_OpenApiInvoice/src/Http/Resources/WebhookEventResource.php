<?php

declare(strict_types=1);

namespace Modules\OpenApiInvoice\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OpenApiInvoice\Models\OaiWebhookEvent;

/**
 * @mixin OaiWebhookEvent
 */
final class WebhookEventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'event' => $this->event,
            // `$this->resource` is the wrapped model of the JsonResource: the column of the same name is read from it.
            'resource' => $this->resource->getAttribute('resource'),
            'remote_id' => $this->remote_id,
            'status' => $this->status->value,
            'attempts' => $this->attempts,
            'payload' => $this->payload,
            'error_message' => $this->error_message,
            'received_at' => $this->received_at->toIso8601String(),
            'processed_at' => $this->processed_at?->toIso8601String(),
        ];
    }
}
