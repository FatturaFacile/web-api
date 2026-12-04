<?php

declare(strict_types=1);

namespace Modules\McpServer\Services;

use Modules\McpServer\Models\McpToolCall;
use Modules\McpServer\Protocol\McpContext;

/**
 * Writes the audit log of the MCP endpoint: one row per method call, with outcome and duration.
 */
final class McpAuditLogger
{
    /**
     * @param  array<string, mixed>|null  $arguments
     */
    public function record(
        McpContext $context,
        string $rpcMethod,
        ?string $toolName,
        ?array $arguments,
        string $status,
        ?int $errorCode,
        ?string $errorMessage,
        int $durationMs,
    ): void {
        McpToolCall::create([
            'tenant_id' => $context->tenantId,
            'mcp_connection_id' => $context->connection->id,
            'rpc_method' => mb_substr($rpcMethod, 0, 60),
            'tool_name' => $toolName === null ? null : mb_substr($toolName, 0, 80),
            'arguments' => $arguments === [] ? null : $arguments,
            'status' => $status,
            'error_code' => $errorCode,
            'error_message' => $errorMessage === null ? null : mb_substr($errorMessage, 0, 500),
            'duration_ms' => $durationMs,
        ]);
    }
}
