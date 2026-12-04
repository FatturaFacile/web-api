<?php

declare(strict_types=1);

namespace Modules\McpServer\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\SoftDeletes;

/**
 * Append-only audit entry of one JSON-RPC call made through an MCP connection.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $mcp_connection_id
 * @property string $rpc_method
 * @property string|null $tool_name
 * @property array<string, mixed>|null $arguments
 * @property string $status ok|error|denied
 * @property int|null $error_code
 * @property string|null $error_message
 * @property int $duration_ms
 */
class McpToolCall extends Model
{
    use BelongsToTenant, HasUuids, SoftDeletes;

    public const string StatusOk = 'ok';

    public const string StatusError = 'error';

    public const string StatusDenied = 'denied';

    protected $table = 'mcp_tool_calls';

    protected $fillable = [
        'tenant_id', 'mcp_connection_id', 'rpc_method', 'tool_name', 'arguments', 'status', 'error_code', 'error_message', 'duration_ms',
    ];

    protected function casts(): array
    {
        return ['arguments' => 'array', 'error_code' => 'integer', 'duration_ms' => 'integer'];
    }

    /**
     * @return BelongsTo<McpConnection, $this>
     */
    public function connection(): BelongsTo
    {
        return $this->belongsTo(McpConnection::class, 'mcp_connection_id');
    }
}
