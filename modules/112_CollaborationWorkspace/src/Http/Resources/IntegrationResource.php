<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\CollaborationWorkspace\Models\CollaborationWorkspaceIntegration;

/**
 * A connected workspace without its tokens: only the fact that they are stored is exposed.
 *
 * @mixin CollaborationWorkspaceIntegration
 */
final class IntegrationResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'platform_type' => $this->platform_type->value,
            'external_tenant_or_workspace_id' => $this->external_tenant_or_workspace_id,
            'external_workspace_name' => $this->external_workspace_name,
            'default_alerts_channel_id' => $this->default_alerts_channel_id,
            'bot_user_id' => $this->bot_user_id,
            'is_active' => $this->is_active,
            'has_credentials' => ! empty($this->encrypted_oauth_tokens_json),
            'connected_by_user_id' => $this->connected_by_user_id,
            'last_health_check_at' => $this->last_health_check_at?->toIso8601String(),
            'last_health_status' => $this->last_health_status,
            'last_health_error' => $this->last_health_error,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
