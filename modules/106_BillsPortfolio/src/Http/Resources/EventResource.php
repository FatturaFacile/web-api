<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BillsPortfolio\Models\EffectLifecycleEvent;

/**
 * @mixin EffectLifecycleEvent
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
            'event_type' => $this->event_type,
            'from_status' => $this->from_status,
            'to_status' => $this->to_status,
            'amount' => $this->amount === null ? null : (string) $this->amount,
            'financials' => $this->financials,
            'prima_nota_id' => $this->prima_nota_id,
            'bill_discount_list_id' => $this->bill_discount_list_id,
            'protest_dossier_id' => $this->protest_dossier_id,
            'user_id' => $this->user_id,
            'occurred_at' => $this->occurred_at->toIso8601String(),
            'notes' => $this->notes,
        ];
    }
}
