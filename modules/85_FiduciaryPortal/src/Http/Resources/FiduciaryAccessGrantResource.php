<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\FiduciaryPortal\Models\FiduciaryAccessGrant;

/**
 * @mixin FiduciaryAccessGrant
 */
final class FiduciaryAccessGrantResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => (string) $this->id,
            'invitee_email' => $this->invitee_email,
            'invitee_name' => $this->invitee_name,
            'role' => $this->role,
            'access_level' => $this->access_level->value,
            'scopes' => $this->scopes ?? [],
            'period_from' => $this->period_from?->toDateString(),
            'period_to' => $this->period_to?->toDateString(),
            'expires_at' => $this->expires_at->toIso8601String(),
            'status' => $this->status(),
            'user_id' => $this->user_id,
            'accepted_at' => $this->accepted_at?->toIso8601String(),
            'revoked_at' => $this->revoked_at?->toIso8601String(),
            'revoke_reason' => $this->revoke_reason,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
