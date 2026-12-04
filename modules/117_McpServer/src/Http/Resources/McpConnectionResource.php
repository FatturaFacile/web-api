<?php

declare(strict_types=1);

namespace Modules\McpServer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\McpServer\Models\McpConnection;

/**
 * @mixin McpConnection
 */
final class McpConnectionResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'name' => $this->name,
            'client_type' => $this->client_type,
            'token_prefix' => $this->token_prefix,
            'scopes' => $this->scopes,
            'allowed_tools' => $this->allowed_tools,
            'client_info' => $this->client_info,
            'protocol_version' => $this->protocol_version,
            'status' => $this->revoked_at !== null ? 'revoked' : ($this->expires_at !== null && $this->expires_at->isPast() ? 'expired' : 'active'),
            'expires_at' => $this->expires_at?->toIso8601String(),
            'last_connected_at' => $this->last_connected_at?->toIso8601String(),
            'revoked_at' => $this->revoked_at?->toIso8601String(),
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
