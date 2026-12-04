<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\LeaveManagement\Models\LeaveRequestApprovalStep;

/**
 * @property LeaveRequestApprovalStep $resource
 */
final class LeaveApprovalStepResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $step = $this->resource;

        return [
            'id' => $step->id,
            'leave_request_id' => $step->leave_request_id,
            'step_order' => $step->step_order,
            'label' => $step->label,
            'approver_kind' => $step->approver_kind->value,
            'approver_role' => $step->approver_role,
            'approver_user_id' => $step->approver_user_id,
            'decision' => $step->decision->value,
            'decided_by_user_id' => $step->decided_by_user_id,
            'on_behalf_of_user_id' => $step->on_behalf_of_user_id,
            'comment' => $step->comment,
            'decided_at' => $step->decided_at?->toIso8601String(),
        ];
    }
}
