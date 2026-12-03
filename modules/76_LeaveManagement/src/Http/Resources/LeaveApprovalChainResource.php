<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\LeaveManagement\Models\LeaveApprovalChain;

/**
 * @property LeaveApprovalChain $resource
 */
final class LeaveApprovalChainResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $chain = $this->resource;

        return [
            'id' => $chain->id,
            'name' => $chain->name,
            'leave_type' => $chain->leave_type,
            'country' => $chain->country,
            'is_active' => $chain->is_active,
            'steps' => $chain->steps->map(static fn ($step): array => [
                'step_order' => $step->step_order,
                'label' => $step->label,
                'approver_kind' => $step->approver_kind->value,
                'approver_role' => $step->approver_role,
                'approver_user_id' => $step->approver_user_id,
            ])->values()->all(),
        ];
    }
}
