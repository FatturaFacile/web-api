<?php

declare(strict_types=1);

namespace Modules\McpServer\Http\Controllers;

use App\Http\Controllers\Controller;
use Illuminate\Http\JsonResponse;
use Illuminate\Http\Request;
use Illuminate\Http\Response;
use Modules\McpServer\Models\McpConnection;
use Modules\McpServer\Protocol\JsonRpcException;
use Modules\McpServer\Protocol\McpContext;
use Modules\McpServer\Protocol\McpServer;
use OpenApi\Attributes as OA;

/**
 * The Model Context Protocol endpoint (Streamable HTTP transport, JSON responses): a client POSTs one JSON-RPC message or
 * a batch and gets the JSON-RPC response; notifications are acknowledged with 202. There is no server-initiated stream,
 * so GET answers 405 as the specification allows.
 */
#[OA\SecurityScheme(
    securityScheme: 'mcpToken',
    type: 'http',
    scheme: 'bearer',
    description: 'Token of an MCP connection (prefix mcp_), created in Settings > MCP connections. It fixes the tenant and the tools the client may call.'
)]
final class McpEndpointController extends Controller
{
    #[OA\Post(
        path: '/api/mcp',
        operationId: 'mcpJsonRpc',
        summary: 'Model Context Protocol endpoint (JSON-RPC 2.0)',
        description: 'Authenticated with an MCP connection token (Authorization: Bearer mcp_...). Methods: initialize, ping, tools/list, tools/call, resources/list, resources/read.',
        security: [['mcpToken' => []]],
        tags: ['MCP'],
        requestBody: new OA\RequestBody(required: true, content: new OA\JsonContent(
            required: ['jsonrpc', 'method'],
            properties: [
                new OA\Property(property: 'jsonrpc', type: 'string', example: '2.0'),
                new OA\Property(property: 'id', type: 'integer', example: 1),
                new OA\Property(property: 'method', type: 'string', example: 'tools/list'),
                new OA\Property(property: 'params', type: 'object'),
            ],
        )),
        responses: [
            new OA\Response(response: 200, description: 'JSON-RPC response (or batch of responses)'),
            new OA\Response(response: 202, description: 'Notification accepted, no body'),
            new OA\Response(response: 401, description: 'Missing, revoked or expired token'),
            new OA\Response(response: 429, description: 'Rate limit exceeded'),
        ],
    )]
    public function handle(Request $request, McpServer $server): JsonResponse|Response
    {
        /** @var McpConnection $connection */
        $connection = $request->attributes->get('mcp_connection');
        $context = new McpContext($connection, (string) $connection->tenant_id, $connection->created_by);

        $payload = json_decode($request->getContent(), true);

        if (! is_array($payload) || $payload === []) {
            return response()->json(['jsonrpc' => '2.0', 'id' => null, 'error' => ['code' => JsonRpcException::ParseError, 'message' => 'Parse error']], 400);
        }

        if (array_is_list($payload)) {
            $responses = [];
            foreach ($payload as $message) {
                $response = is_array($message)
                    ? $server->handle($message, $context)
                    : ['jsonrpc' => '2.0', 'id' => null, 'error' => ['code' => JsonRpcException::InvalidRequest, 'message' => 'Invalid JSON-RPC request']];

                if ($response !== null) {
                    $responses[] = $response;
                }
            }

            return $responses === [] ? response('', 202) : response()->json($responses);
        }

        $response = $server->handle($payload, $context);

        return $response === null ? response('', 202) : response()->json($response);
    }

    public function unsupported(): Response
    {
        return response('', 405, ['Allow' => 'POST']);
    }
}
