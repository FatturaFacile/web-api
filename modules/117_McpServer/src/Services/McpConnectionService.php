<?php

declare(strict_types=1);

namespace Modules\McpServer\Services;

use Carbon\CarbonInterface;
use Illuminate\Support\Str;
use Modules\McpServer\Models\McpConnection;

/**
 * Creates, rotates and revokes MCP connections. The plain token exists only in the return value of create() and
 * rotate(): the database keeps its SHA-256 hash and a short prefix to recognise it.
 */
final class McpConnectionService
{
    public function __construct(private readonly McpRegistry $registry) {}

    /**
     * @param  list<string>  $scopes
     * @param  list<string>|null  $allowedTools  null: every read tool, plus the write tools when the write scope is given
     * @return array{connection: McpConnection, token: string}
     */
    public function create(string $tenantId, string $name, string $clientType, array $scopes, ?array $allowedTools, ?CarbonInterface $expiresAt, ?string $userId): array
    {
        $token = $this->newToken();
        $scopes = $this->normaliseScopes($scopes);
        $allowedTools ??= array_values(array_map(
            fn ($tool): string => $tool->name(),
            array_filter($this->registry->tools(), fn ($tool): bool => ! $tool->isWrite() || in_array(McpConnection::ScopeWrite, $scopes, true)),
        ));

        $connection = McpConnection::create([
            'tenant_id' => $tenantId,
            'name' => $name,
            'client_type' => $clientType,
            'token_prefix' => substr($token, 0, 12),
            'token_hash' => hash('sha256', $token),
            'scopes' => $this->normaliseScopes($scopes),
            'allowed_tools' => array_values(array_unique($allowedTools)),
            'expires_at' => $expiresAt,
            'created_by' => $userId,
        ]);

        return ['connection' => $connection, 'token' => $token];
    }

    /**
     * Replaces the token: the old one stops working at once.
     *
     * @return array{connection: McpConnection, token: string}
     */
    public function rotate(McpConnection $connection, ?string $userId): array
    {
        $token = $this->newToken();

        $connection->forceFill([
            'token_prefix' => substr($token, 0, 12),
            'token_hash' => hash('sha256', $token),
            'revoked_at' => null,
            'updated_by' => $userId,
        ])->save();

        return ['connection' => $connection, 'token' => $token];
    }

    public function revoke(McpConnection $connection, ?string $userId): McpConnection
    {
        if ($connection->revoked_at === null) {
            $connection->forceFill(['revoked_at' => now(), 'updated_by' => $userId])->save();
        }

        return $connection;
    }

    /**
     * Every connection can read; write is added only when asked for.
     *
     * @param  list<string>  $scopes
     * @return list<string>
     */
    public function normaliseScopes(array $scopes): array
    {
        return in_array(McpConnection::ScopeWrite, $scopes, true)
            ? [McpConnection::ScopeRead, McpConnection::ScopeWrite]
            : [McpConnection::ScopeRead];
    }

    private function newToken(): string
    {
        return (string) config('mcp_server.token_prefix').Str::random(48);
    }
}
