<?php

declare(strict_types=1);

namespace Modules\McpServer\Http\Middleware;

use App\Services\Tenancy\TenantContext;
use Closure;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Support\Facades\RateLimiter;
use Modules\McpServer\Models\McpConnection;
use Modules\McpServer\Protocol\JsonRpcException;
use Symfony\Component\HttpFoundation\Response;

/**
 * Authenticates an MCP client with its connection token. The connection fixes the tenant, so no tenant header is read
 * from the caller. Failures answer with a JSON-RPC error body, as MCP clients expect; calls are rate limited per
 * connection.
 */
final class AuthenticateMcpConnection
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  Closure(Request): (Response)  $next
     */
    public function handle(Request $request, Closure $next): Response
    {
        $token = (string) $request->bearerToken();
        $connection = str_starts_with($token, (string) config('mcp_server.token_prefix'))
            ? McpConnection::withoutGlobalScopes()->with('tenant')->where('token_hash', hash('sha256', $token))->first()
            : null;

        if ($connection === null || ! $connection->isUsable() || $connection->tenant === null) {
            return $this->rpcError(Response::HTTP_UNAUTHORIZED, JsonRpcException::Forbidden, 'The MCP token is missing, revoked or expired.')
                ->header('WWW-Authenticate', 'Bearer realm="mcp"');
        }

        $key = 'mcp:'.$connection->id;
        $limit = (int) config('mcp_server.rate_limit_per_minute', 120);

        if (RateLimiter::tooManyAttempts($key, $limit)) {
            return $this->rpcError(Response::HTTP_TOO_MANY_REQUESTS, JsonRpcException::Forbidden, 'Rate limit exceeded.')
                ->header('Retry-After', (string) RateLimiter::availableIn($key));
        }
        RateLimiter::hit($key, 60);

        $request->attributes->set('mcp_connection', $connection);
        $this->tenantContext->setTenant($connection->tenant);

        try {
            return $next($request);
        } finally {
            $this->tenantContext->clear();
        }
    }

    private function rpcError(int $status, int $code, string $message): JsonResponse
    {
        return response()->json(['jsonrpc' => '2.0', 'id' => null, 'error' => ['code' => $code, 'message' => $message]], $status);
    }
}
