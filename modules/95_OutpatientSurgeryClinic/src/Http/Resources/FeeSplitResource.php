<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSplit;

/**
 * @mixin DoctorFeeSplit
 */
final class FeeSplitResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'surgical_procedure_id' => $this->surgical_procedure_id,
            'clinic_staff_member_id' => $this->clinic_staff_member_id,
            'role' => $this->role->value,
            'rule_type' => $this->rule_type->value,
            'rule_value' => (float) $this->rule_value,
            'gross_amount' => (float) $this->gross_amount,
            'room_rental_deduction' => (float) $this->room_rental_deduction,
            'materials_deduction' => (float) $this->materials_deduction,
            'accrued_amount' => (float) $this->accrued_amount,
            'collected_amount' => (float) $this->collected_amount,
            'settled_amount' => (float) $this->settled_amount,
            'status' => $this->status->value,
            'currency' => $this->currency,
            'liquidatable_amount' => max(0.0, round((float) $this->collected_amount - (float) $this->settled_amount, 2)),
            'created_at' => $this->created_at?->toIso8601String(),
            'staff_member' => $this->whenLoaded('staffMember', fn () => $this->staffMember === null ? null : ['id' => (string) $this->staffMember->id, 'name' => $this->staffMember->name]),
            'procedure' => $this->whenLoaded('procedure', fn () => ['id' => (string) $this->procedure->id, 'procedure_code' => $this->procedure->procedure_code, 'procedure_name' => $this->procedure->procedure_name, 'surgery_start_at' => $this->procedure->surgery_start_at->toIso8601String(), 'invoice_id' => $this->procedure->invoice_id]),
        ];
    }
}
