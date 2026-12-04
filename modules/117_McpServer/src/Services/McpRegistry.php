<?php

declare(strict_types=1);

namespace Modules\McpServer\Services;

use Modules\McpServer\Contracts\McpResource;
use Modules\McpServer\Contracts\McpTool;
use Modules\McpServer\Models\McpConnection;

/**
 * The tools and resources the server exposes (from config/mcp_server.php) and which of them a connection may use.
 */
final class McpRegistry
{
    /** @var array<string, McpTool>|null */
    private ?array $tools = null;

    /** @var array<string, McpResource>|null */
    private ?array $resources = null;

    /**
     * @return array<string, McpTool>
     */
    public function tools(): array
    {
        if ($this->tools === null) {
            $this->tools = [];

            foreach ((array) config('mcp_server.tools', []) as $class) {
                /** @var McpTool $tool */
                $tool = app($class);
                $this->tools[$tool->name()] = $tool;
            }
        }

        return $this->tools;
    }

    public function tool(string $name): ?McpTool
    {
        return $this->tools()[$name] ?? null;
    }

    /**
     * Tools the connection may list and call: allowed by name, and a write tool only with the write scope.
     *
     * @return array<string, McpTool>
     */
    public function toolsFor(McpConnection $connection): array
    {
        return array_filter(
            $this->tools(),
            fn (McpTool $tool): bool => $connection->allowsTool($tool->name())
                && (! $tool->isWrite() || $connection->hasScope(McpConnection::ScopeWrite)),
        );
    }

    /**
     * @return array<string, McpResource>
     */
    public function resources(): array
    {
        if ($this->resources === null) {
            $this->resources = [];

            foreach ((array) config('mcp_server.resources', []) as $class) {
                /** @var McpResource $resource */
                $resource = app($class);
                $this->resources[$resource->uri()] = $resource;
            }
        }

        return $this->resources;
    }
}
