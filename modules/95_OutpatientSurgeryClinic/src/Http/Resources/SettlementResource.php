<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSettlement;

/**
 * @mixin DoctorFeeSettlement
 */
final class SettlementResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'clinic_staff_member_id' => $this->clinic_staff_member_id,
            'statement_number' => $this->statement_number,
            'total_amount' => (float) $this->total_amount,
            'currency' => $this->currency,
            'status' => $this->status,
            'settled_on' => $this->settled_on->toDateString(),
            'settled_by' => $this->settled_by,
            'created_at' => $this->created_at?->toIso8601String(),
            'items' => $this->whenLoaded('items', fn () => $this->items->map(fn ($item): array => ['id' => (string) $item->id, 'doctor_fee_split_id' => (string) $item->doctor_fee_split_id, 'amount' => (float) $item->amount])->values()->all()),
            'staff_member' => $this->whenLoaded('staffMember', fn () => $this->staffMember->name),
        ];
    }
}
