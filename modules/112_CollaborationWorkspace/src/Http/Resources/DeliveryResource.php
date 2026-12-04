<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CollaborationWorkspace\Models\InteractiveApprovalCardDelivery;

/**
 * One line of the delivery log of the approval cards.
 *
 * @mixin InteractiveApprovalCardDelivery
 */
final class DeliveryResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'approval_instance_id' => $this->approval_instance_id,
            'approval_step_id' => $this->approval_step_id,
            'recipient_user_id' => $this->recipient_user_id,
            'recipient_name' => $this->recipient?->name,
            'platform_type' => $this->platform_type->value,
            'card_state' => $this->card_state->value,
            'action_comment' => $this->action_comment,
            'actioned_at' => $this->actioned_at?->toIso8601String(),
            'expires_at' => $this->expires_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
