<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FxHedgingTreasury\Models\ContractAllocation;

/**
 * Allocation of a contract to a commercial item.
 *
 * @mixin ContractAllocation
 */
final class AllocationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'contract_id' => $this->contract_id,
            'item_type' => $this->item_type->value,
            'item_id' => $this->item_id,
            'item_reference' => $this->item_reference,
            'item_currency' => $this->item_currency,
            'item_due_date' => $this->item_due_date?->toDateString(),
            'allocated_amount' => $this->allocated_amount,
            'allocated_notional' => $this->allocated_notional,
            'locked_rate' => $this->locked_rate,
            'status' => $this->status->value,
            'settled_amount' => $this->settled_amount,
            'settlement_date' => $this->settlement_date?->toDateString(),
            'settlement_spot_rate' => $this->settlement_spot_rate === null ? null : (string) $this->settlement_spot_rate,
            'hedged_value_reporting' => $this->hedged_value_reporting === null ? null : (string) $this->hedged_value_reporting,
            'unhedged_value_reporting' => $this->unhedged_value_reporting === null ? null : (string) $this->unhedged_value_reporting,
            'realized_result' => $this->realized_result === null ? null : (string) $this->realized_result,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
