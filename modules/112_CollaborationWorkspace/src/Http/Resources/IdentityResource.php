<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CollaborationWorkspace\Models\CollaborationUserIdentity;

/**
 * The link of a user with an external account, without the delegated tokens.
 *
 * @mixin CollaborationUserIdentity
 */
final class IdentityResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'platform_type' => $this->platform_type->value,
            'external_user_id' => $this->external_user_id,
            'external_email' => $this->external_email,
            'has_calendar_access' => $this->token('refresh_token') !== null,
            'verified_at' => $this->verified_at?->toIso8601String(),
        ];
    }
}
