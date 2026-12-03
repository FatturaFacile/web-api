<?php

declare(strict_types=1);

namespace Modules\BondedWarehouses\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\BondedWarehouses\Models\BondedMrnLotProposal;

/**
 * @mixin BondedMrnLotProposal
 */
final class MrnLotProposalResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'customs_declaration_id' => $this->customs_declaration_id,
            'customs_declaration_item_id' => $this->customs_declaration_item_id,
            'trigger' => $this->trigger,
            'mrn_number' => $this->mrn,
            'mrn_item_number' => $this->mrn_item_number,
            'product_id' => $this->product_id,
            'taric_hs_code' => $this->taric_hs_code,
            'country_of_origin' => $this->country_of_origin,
            'suggested_quantity' => $this->suggested_quantity,
            'net_weight_kg' => $this->net_weight_kg,
            'gross_weight_kg' => $this->gross_weight_kg,
            'customs_statistical_value' => $this->customs_statistical_value,
            'duty_rate_percent' => $this->duty_rate_percent,
            'entry_date' => $this->entry_date->toDateString(),
            'suggested_authorization_id' => $this->suggested_authorization_id,
            'status' => $this->status,
            'bonded_mrn_lot_id' => $this->bonded_mrn_lot_id,
            'failure_reason' => $this->failure_reason,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
