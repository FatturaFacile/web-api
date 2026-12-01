<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\SelfBilling\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\SelfBilling\Models\SelfBillingEvent;

/**
 * One entry of the history of an agreement or a run.
 *
 * @mixin SelfBillingEvent
 */
final class EventResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'event' => $this->event,
            'from_status' => $this->from_status,
            'to_status' => $this->to_status,
            'actor_id' => $this->actor_id,
            'actor_type' => $this->actor_type,
            'ip' => $this->ip,
            'payload' => $this->payload,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
