<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\DangerousGoods\Models\CustomerSdsDelivery;

/**
 * @mixin CustomerSdsDelivery
 */
final class SdsDeliveryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'customer_id' => $this->customer_id,
            'product_id' => $this->product_id,
            'sds_document_revision_id' => $this->sds_document_revision_id,
            'revision_version' => $this->relationLoaded('revision') ? $this->revision?->version_number : null,
            'trigger_type' => $this->trigger_type->value,
            'source_document_type' => $this->source_document_type,
            'source_document_id' => $this->source_document_id,
            'recipient_email' => $this->recipient_email,
            'recipient_pec' => $this->recipient_pec,
            'dispatch_channel' => $this->dispatch_channel->value,
            'language_sent' => $this->language_sent,
            'sds_sha256_snapshot' => $this->sds_sha256_snapshot,
            'delivery_status' => $this->delivery_status->value,
            'provider_message_id' => $this->provider_message_id,
            'error_message' => $this->error_message,
            'sent_at' => $this->sent_at?->toIso8601String(),
            'delivered_at' => $this->delivered_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
