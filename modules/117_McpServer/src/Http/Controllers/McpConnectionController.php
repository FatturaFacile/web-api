<?php

declare(strict_types=1);

namespace Modules\McpServer\Http\Controllers;

use App\Http\Controllers\Controller;
use App\Http\Responses\ApiResponse;
use App\Services\Tenancy\TenantContext;
use App\Support\Http\RequestedPerPage;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Modules\McpServer\Contracts\McpResource;
use Modules\McpServer\Contracts\McpTool;
use Modules\McpServer\Http\Requests\StoreMcpConnectionRequest;
use Modules\McpServer\Http\Requests\UpdateMcpConnectionRequest;
use Modules\McpServer\Http\Resources\McpConnectionResource;
use Modules\McpServer\Http\Resources\McpToolCallResource;
use Modules\McpServer\Models\McpConnection;
use Modules\McpServer\Models\McpToolCall;
use Modules\McpServer\Services\McpConfigSnippets;
use Modules\McpServer\Services\McpConnectionService;
use Modules\McpServer\Services\McpRegistry;
use OpenApi\Attributes as OA;

/**
 * Management of the MCP connections of the active tenant and of their audit log. Tokens are shown once, on creation
 * and rotation, together with ready-to-paste client configuration.
 */
final class McpConnectionController extends Controller
{
    use ApiResponse;

    public function __construct(
        private readonly McpConnectionService $connections,
        private readonly McpRegistry $registry,
        private readonly McpConfigSnippets $snippets,
        private readonly TenantContext $tenantContext,
    ) {}

    #[OA\Get(path: '/api/v1/mcp/connections', operationId: 'listMcpConnections', summary: 'List MCP connections', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MCP'], responses: [
        new OA\Response(response: 200, description: 'The connections of the tenant, never with their token', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function index(): JsonResponse
    {
        $page = McpConnection::query()->latest()->paginate(RequestedPerPage::resolve(25));

        return $this->successResponse(
            McpConnectionResource::collection($page->items()),
            __('mcp_server.connections_retrieved'),
            meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()],
        );
    }

    #[OA\Get(path: '/api/v1/mcp/catalog', operationId: 'getMcpCatalog', summary: 'Tools, resources and endpoint of the MCP server', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MCP'], responses: [
        new OA\Response(response: 200, description: 'Catalogue', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function catalog(): JsonResponse
    {
        return $this->successResponse([
            'endpoint' => url('api/mcp'),
            'protocol_version' => config('mcp_server.protocol_version'),
            'client_types' => config('mcp_server.client_types'),
            'tools' => array_values(array_map(fn (McpTool $tool): array => [
                'name' => $tool->name(),
                'title' => $tool->title(),
                'description' => $tool->description(),
                'is_write' => $tool->isWrite(),
                'input_schema' => $tool->inputSchema(),
            ], $this->registry->tools())),
            'resources' => array_values(array_map(fn (McpResource $resource): array => [
                'uri' => $resource->uri(),
                'name' => $resource->name(),
                'description' => $resource->description(),
            ], $this->registry->resources())),
        ], __('mcp_server.catalog_retrieved'));
    }

    #[OA\Post(path: '/api/v1/mcp/connections', operationId: 'createMcpConnection', summary: 'Create an MCP connection', description: 'Returns the token and the client configuration snippets once.', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MCP'], responses: [
        new OA\Response(response: 201, description: 'Created', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 422, description: 'Validation error', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function store(StoreMcpConnectionRequest $request): JsonResponse
    {
        $validated = $request->validated();

        $created = $this->connections->create(
            (string) $this->tenantContext->getTenantId(),
            $validated['name'],
            $validated['client_type'],
            $validated['scopes'] ?? [],
            $validated['allowed_tools'] ?? null,
            isset($validated['expires_at']) ? now()->parse($validated['expires_at']) : null,
            $request->user()?->id,
        );

        return $this->createdResponse($this->withToken($created), __('mcp_server.connection_created'));
    }

    #[OA\Put(path: '/api/v1/mcp/connections/{id}', operationId: 'updateMcpConnection', summary: 'Change name, scopes, allowed tools or expiry', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MCP'], responses: [
        new OA\Response(response: 200, description: 'Updated', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
        new OA\Response(response: 404, description: 'Not found', content: new OA\JsonContent(ref: '#/components/schemas/ApiErrorResponse')),
    ])]
    public function update(UpdateMcpConnectionRequest $request, string $id): JsonResponse
    {
        $connection = McpConnection::query()->findOrFail($id);
        $validated = $request->validated();

        if (isset($validated['scopes'])) {
            $validated['scopes'] = $this->connections->normaliseScopes($validated['scopes']);
        }

        $connection->fill([...$validated, 'updated_by' => $request->user()?->id])->save();

        return $this->successResponse(new McpConnectionResource($connection), __('mcp_server.connection_updated'));
    }

    #[OA\Post(path: '/api/v1/mcp/connections/{id}/rotate', operationId: 'rotateMcpConnection', summary: 'Replace the token of a connection', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MCP'], responses: [
        new OA\Response(response: 200, description: 'The new token, shown once', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function rotate(Request $request, string $id): JsonResponse
    {
        $connection = McpConnection::query()->findOrFail($id);

        return $this->successResponse($this->withToken($this->connections->rotate($connection, $request->user()?->id)), __('mcp_server.connection_rotated'));
    }

    #[OA\Delete(path: '/api/v1/mcp/connections/{id}', operationId: 'revokeMcpConnection', summary: 'Revoke a connection', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MCP'], responses: [
        new OA\Response(response: 200, description: 'Revoked', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function revoke(Request $request, string $id): JsonResponse
    {
        $connection = $this->connections->revoke(McpConnection::query()->findOrFail($id), $request->user()?->id);

        return $this->successResponse(new McpConnectionResource($connection), __('mcp_server.connection_revoked'));
    }

    #[OA\Get(path: '/api/v1/mcp/tool-calls', operationId: 'listMcpToolCalls', summary: 'Audit log of MCP calls', security: [['bearerAuth' => [], 'tenantHeader' => []]], tags: ['MCP'], parameters: [
        new OA\Parameter(name: 'connection_id', in: 'query', required: false, schema: new OA\Schema(type: 'string', format: 'uuid')),
        new OA\Parameter(name: 'status', in: 'query', required: false, schema: new OA\Schema(type: 'string', enum: ['ok', 'error', 'denied'])),
        new OA\Parameter(name: 'tool_name', in: 'query', required: false, schema: new OA\Schema(type: 'string')),
    ], responses: [
        new OA\Response(response: 200, description: 'Calls, newest first', content: new OA\JsonContent(ref: '#/components/schemas/ApiSuccessResponse')),
    ])]
    public function toolCalls(Request $request): JsonResponse
    {
        $filters = $request->validate([
            'connection_id' => ['nullable', 'uuid'],
            'status' => ['nullable', 'in:ok,error,denied'],
            'tool_name' => ['nullable', 'string', 'max:80'],
        ]);

        $page = McpToolCall::query()
            ->with('connection:id,name')
            ->when($filters['connection_id'] ?? null, fn ($q, $v) => $q->where('mcp_connection_id', $v))
            ->when($filters['status'] ?? null, fn ($q, $v) => $q->where('status', $v))
            ->when($filters['tool_name'] ?? null, fn ($q, $v) => $q->where('tool_name', $v))
            ->latest()
            ->paginate(RequestedPerPage::resolve(25));

        return $this->successResponse(
            McpToolCallResource::collection($page->items()),
            __('mcp_server.tool_calls_retrieved'),
            meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()],
        );
    }

    /**
     * @param  array{connection: McpConnection, token: string}  $created
     * @return array<string, mixed>
     */
    private function withToken(array $created): array
    {
        return [
            ...(new McpConnectionResource($created['connection']))->resolve(),
            'token' => $created['token'],
            'snippets' => $this->snippets->build($created['token']),
        ];
    }
}
