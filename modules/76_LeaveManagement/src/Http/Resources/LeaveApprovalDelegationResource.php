<?php

declare(strict_types=1);

namespace Modules\LeaveManagement\Http\Resources;

use Carbon\CarbonImmutable;
use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\LeaveManagement\Models\LeaveApprovalDelegation;

/**
 * @property LeaveApprovalDelegation $resource
 */
final class LeaveApprovalDelegationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $delegation = $this->resource;

        return [
            'id' => $delegation->id,
            'delegator_user_id' => $delegation->delegator_user_id,
            'delegate_user_id' => $delegation->delegate_user_id,
            'valid_from' => $delegation->valid_from->toDateString(),
            'valid_to' => $delegation->valid_to->toDateString(),
            'reason' => $delegation->reason,
            'revoked_at' => $delegation->revoked_at?->toIso8601String(),
            'is_active' => $delegation->isActiveAt(CarbonImmutable::today()),
        ];
    }
}
