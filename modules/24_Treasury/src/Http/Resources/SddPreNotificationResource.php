<?php

declare(strict_types=1);

namespace Modules\Treasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\Treasury\Models\SddPreNotification;

/**
 * @mixin SddPreNotification
 */
final class SddPreNotificationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'mandate_id' => $this->mandate_id,
            'receivable_item_id' => $this->receivable_item_id,
            'mandate_reference' => $this->mandate_reference,
            'amount' => (string) $this->amount,
            'currency' => $this->currency,
            'collection_date' => $this->collection_date->toDateString(),
            'channel' => $this->channel,
            'recipient' => $this->recipient,
            'status' => $this->status,
            'notice_days' => $this->notice_days,
            'error' => $this->error,
            'notified_at' => $this->notified_at->toIso8601String(),
        ];
    }
}
