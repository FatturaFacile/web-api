<?php

declare(strict_types=1);

namespace Modules\McpServer\Models;

use App\Models\Concerns\BelongsToTenant;
use App\Models\Tenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\SoftDeletes;

/**
 * An AI client (Claude Desktop, Claude Code, Cursor, custom agent) allowed to call the MCP endpoint of one tenant.
 * The bearer token is stored hashed; the scopes (read, write) and the allowed tool names bound what it may do.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $name
 * @property string $client_type
 * @property string $token_prefix
 * @property string $token_hash
 * @property list<string> $scopes
 * @property list<string> $allowed_tools
 * @property array<string, mixed>|null $client_info
 * @property string|null $protocol_version
 * @property \Illuminate\Support\Carbon|null $expires_at
 * @property \Illuminate\Support\Carbon|null $last_connected_at
 * @property \Illuminate\Support\Carbon|null $revoked_at
 * @property string|null $created_by
 */
class McpConnection extends Model
{
    use BelongsToTenant, HasUuids, SoftDeletes;

    public const string ScopeRead = 'read';

    public const string ScopeWrite = 'write';

    protected $table = 'mcp_connections';

    protected $fillable = [
        'tenant_id', 'name', 'client_type', 'token_prefix', 'token_hash', 'scopes', 'allowed_tools', 'client_info',
        'protocol_version', 'expires_at', 'last_connected_at', 'revoked_at', 'created_by', 'updated_by',
    ];

    /**
     * @var list<string>
     */
    protected $hidden = ['token_hash'];

    protected function casts(): array
    {
        return [
            'scopes' => 'array',
            'allowed_tools' => 'array',
            'client_info' => 'array',
            'expires_at' => 'datetime',
            'last_connected_at' => 'datetime',
            'revoked_at' => 'datetime',
        ];
    }

    /**
     * @return BelongsTo<Tenant, $this>
     */
    public function tenant(): BelongsTo
    {
        return $this->belongsTo(Tenant::class);
    }

    /**
     * @return HasMany<McpToolCall, $this>
     */
    public function toolCalls(): HasMany
    {
        return $this->hasMany(McpToolCall::class, 'mcp_connection_id');
    }

    public function isUsable(): bool
    {
        return $this->revoked_at === null && ($this->expires_at === null || $this->expires_at->isFuture());
    }

    public function hasScope(string $scope): bool
    {
        return in_array($scope, $this->scopes ?? [], true);
    }

    public function allowsTool(string $name): bool
    {
        return in_array($name, $this->allowed_tools ?? [], true);
    }
}
