<?php

declare(strict_types=1);

namespace Modules\McpServer\Protocol;

use Illuminate\Validation\ValidationException;
use Modules\McpServer\Models\McpToolCall;
use Modules\McpServer\Services\McpAuditLogger;
use Modules\McpServer\Services\McpRegistry;
use Throwable;

/**
 * Dispatches one JSON-RPC 2.0 message of the Model Context Protocol (initialize, ping, tools/*, resources/*) for the
 * tenant bound to the connection, and writes the audit log. Returns null for notifications (no id, no response).
 */
final class McpServer
{
    public function __construct(
        private readonly McpRegistry $registry,
        private readonly SchemaValidator $validator,
        private readonly McpAuditLogger $audit,
    ) {}

    /**
     * @param  array<mixed>  $message
     * @return array<string, mixed>|null
     */
    public function handle(array $message, McpContext $context): ?array
    {
        $id = $message['id'] ?? null;
        $isNotification = ! array_key_exists('id', $message);

        if (($message['jsonrpc'] ?? null) !== '2.0' || ! isset($message['method']) || ! is_string($message['method'])
            || ($id !== null && ! is_int($id) && ! is_string($id))) {
            return $this->error($id, JsonRpcException::InvalidRequest, 'Invalid JSON-RPC request');
        }

        $method = $message['method'];
        $params = is_array($message['params'] ?? null) ? $message['params'] : [];

        if ($isNotification) {
            return null;
        }

        $started = hrtime(true);
        $toolName = $method === 'tools/call' && is_string($params['name'] ?? null) ? $params['name'] : null;
        $arguments = $method === 'tools/call' && is_array($params['arguments'] ?? null) ? $params['arguments'] : null;
        $status = McpToolCall::StatusOk;
        $errorCode = null;
        $errorMessage = null;

        try {
            $result = $this->dispatch($method, $params, $context);

            if (($result['isError'] ?? false) === true) {
                $status = McpToolCall::StatusError;
                $errorMessage = (string) ($result['content'][0]['text'] ?? '');
            }
            $response = ['jsonrpc' => '2.0', 'id' => $id, 'result' => $result];
        } catch (JsonRpcException $e) {
            $status = $e->getCode() === JsonRpcException::Forbidden ? McpToolCall::StatusDenied : McpToolCall::StatusError;
            $errorCode = $e->getCode();
            $errorMessage = $e->getMessage();
            $response = $this->error($id, $e->getCode(), $e->getMessage(), $e->data);
        } catch (Throwable $e) {
            report($e);
            $status = McpToolCall::StatusError;
            $errorCode = JsonRpcException::InternalError;
            $errorMessage = 'Internal error';
            $response = $this->error($id, JsonRpcException::InternalError, 'Internal error');
        }

        $this->audit->record($context, $method, $toolName, $arguments, $status, $errorCode, $errorMessage, (int) ((hrtime(true) - $started) / 1_000_000));

        return $response;
    }

    /**
     * @param  array<mixed>  $params
     * @return array<string, mixed>
     */
    private function dispatch(string $method, array $params, McpContext $context): array
    {
        return match ($method) {
            'initialize' => $this->initialize($params, $context),
            'ping' => [],
            'tools/list' => $this->listTools($context),
            'tools/call' => $this->callTool($params, $context),
            'resources/list' => $this->listResources(),
            'resources/templates/list' => ['resourceTemplates' => []],
            'resources/read' => $this->readResource($params, $context),
            default => throw new JsonRpcException(JsonRpcException::MethodNotFound, "Method not found: $method"),
        };
    }

    /**
     * @param  array<mixed>  $params
     * @return array<string, mixed>
     */
    private function initialize(array $params, McpContext $context): array
    {
        $supported = (array) config('mcp_server.supported_protocol_versions');
        $requested = is_string($params['protocolVersion'] ?? null) ? $params['protocolVersion'] : null;
        $version = $requested !== null && in_array($requested, $supported, true) ? $requested : (string) config('mcp_server.protocol_version');

        $context->connection->forceFill([
            'last_connected_at' => now(),
            'protocol_version' => $version,
            'client_info' => is_array($params['clientInfo'] ?? null) ? $params['clientInfo'] : null,
        ])->save();

        return [
            'protocolVersion' => $version,
            'capabilities' => [
                'tools' => ['listChanged' => false],
                'resources' => ['subscribe' => false, 'listChanged' => false],
            ],
            'serverInfo' => (array) config('mcp_server.server'),
            'instructions' => 'Read-only access to invoices, clients, suppliers, F24 deadlines and cash flow of one company. Write tools only create drafts or proformas and never send anything to SDI.',
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function listTools(McpContext $context): array
    {
        $tools = [];

        foreach ($this->registry->toolsFor($context->connection) as $tool) {
            $tools[] = [
                'name' => $tool->name(),
                'title' => $tool->title(),
                'description' => $tool->description(),
                'inputSchema' => $tool->inputSchema(),
                'annotations' => ['readOnlyHint' => ! $tool->isWrite(), 'destructiveHint' => false, 'openWorldHint' => false],
            ];
        }

        return ['tools' => $tools];
    }

    /**
     * @param  array<mixed>  $params
     * @return array<string, mixed>
     */
    private function callTool(array $params, McpContext $context): array
    {
        $name = $params['name'] ?? null;
        $arguments = $params['arguments'] ?? [];

        if (! is_string($name) || ! is_array($arguments)) {
            throw new JsonRpcException(JsonRpcException::InvalidParams, 'tools/call needs a tool name and an arguments object');
        }

        $tool = $this->registry->toolsFor($context->connection)[$name] ?? null;

        if ($tool === null) {
            $exists = $this->registry->tool($name) !== null;

            throw new JsonRpcException(
                $exists ? JsonRpcException::Forbidden : JsonRpcException::InvalidParams,
                $exists ? "Tool not permitted for this connection: $name" : "Unknown tool: $name",
            );
        }

        $problems = $this->validator->validate($arguments === [] ? [] : $arguments, $tool->inputSchema());

        if ($problems !== []) {
            return $this->toolError(implode('; ', $problems));
        }

        try {
            $structured = $tool->execute($arguments, $context);
        } catch (ValidationException $e) {
            return $this->toolError(implode('; ', array_merge(...array_values($e->errors()))));
        } catch (ToolExecutionException $e) {
            return $this->toolError($e->getMessage());
        }

        return [
            'content' => [['type' => 'text', 'text' => json_encode($structured, JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR)]],
            'structuredContent' => $structured,
            'isError' => false,
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function listResources(): array
    {
        $resources = [];

        foreach ($this->registry->resources() as $resource) {
            $resources[] = [
                'uri' => $resource->uri(),
                'name' => $resource->name(),
                'description' => $resource->description(),
                'mimeType' => 'application/json',
            ];
        }

        return ['resources' => $resources];
    }

    /**
     * @param  array<mixed>  $params
     * @return array<string, mixed>
     */
    private function readResource(array $params, McpContext $context): array
    {
        $uri = $params['uri'] ?? null;
        $resource = is_string($uri) ? ($this->registry->resources()[$uri] ?? null) : null;

        if ($resource === null) {
            throw new JsonRpcException(JsonRpcException::ResourceNotFound, 'Resource not found', ['uri' => $uri]);
        }

        return ['contents' => [[
            'uri' => $resource->uri(),
            'mimeType' => 'application/json',
            'text' => json_encode($resource->read($context), JSON_UNESCAPED_UNICODE | JSON_UNESCAPED_SLASHES | JSON_THROW_ON_ERROR),
        ]]];
    }

    /**
     * @return array<string, mixed>
     */
    private function toolError(string $message): array
    {
        return ['content' => [['type' => 'text', 'text' => $message]], 'isError' => true];
    }

    /**
     * @param  array<string, mixed>|null  $data
     * @return array<string, mixed>
     */
    private function error(int|string|null $id, int $code, string $message, ?array $data = null): array
    {
        return [
            'jsonrpc' => '2.0',
            'id' => $id,
            'error' => array_filter(['code' => $code, 'message' => $message, 'data' => $data], static fn (mixed $v): bool => $v !== null),
        ];
    }
}
