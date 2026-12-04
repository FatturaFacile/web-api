<?php

declare(strict_types=1);

namespace Modules\ReturnableTransportItems\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\ReturnableTransportItems\Models\RtiCustodyBalance;

/**
 * @mixin RtiCustodyBalance
 */
final class BalanceResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'counterparty_id' => $this->counterparty_id,
            'rti_container_type_id' => $this->rti_container_type_id,
            'quantity_in_custody' => $this->quantity_in_custody,
            'serialized_units_count' => $this->serialized_units_count,
            'overdue_quantity' => $this->overdue_quantity,
            'accrued_unbilled_demurrage' => $this->accrued_unbilled_demurrage,
            'counterparty_type' => $this->counterparty_type->value,
            'last_movement_at' => $this->last_movement_at?->toIso8601String(),
            'last_statement_sent_at' => $this->last_statement_sent_at?->toIso8601String(),
            'counterparty_name' => $this->getAttribute('counterparty_name'),
            'container_type_code' => $this->relationLoaded('type') ? $this->type?->code : null,
            'container_type_name' => $this->relationLoaded('type') ? $this->type?->name : null,
            'currency' => $this->relationLoaded('type') ? $this->type?->currency : null,
        ];
    }
}
