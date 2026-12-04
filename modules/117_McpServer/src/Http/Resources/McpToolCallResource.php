<?php

declare(strict_types=1);

namespace Modules\McpServer\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\McpServer\Models\McpToolCall;

/**
 * @mixin McpToolCall
 */
final class McpToolCallResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            'id' => $this->id,
            'connection_id' => $this->mcp_connection_id,
            'connection_name' => $this->relationLoaded('connection') ? $this->connection?->name : null,
            'rpc_method' => $this->rpc_method,
            'tool_name' => $this->tool_name,
            'arguments' => $this->arguments,
            'status' => $this->status,
            'error_code' => $this->error_code,
            'error_message' => $this->error_message,
            'duration_ms' => $this->duration_ms,
            'created_at' => $this->created_at?->toIso8601String(),
        ];
    }
}
