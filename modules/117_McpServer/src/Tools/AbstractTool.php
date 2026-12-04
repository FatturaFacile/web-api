<?php

declare(strict_types=1);

namespace Modules\McpServer\Tools;

use Modules\McpServer\Contracts\McpTool;

abstract class AbstractTool implements McpTool
{
    public function isWrite(): bool
    {
        return false;
    }

    /**
     * @param  array<string, mixed>  $arguments
     */
    protected function limit(array $arguments): int
    {
        $max = (int) config('mcp_server.max_search_results', 50);

        return max(1, min($max, (int) ($arguments['limit'] ?? 20)));
    }

    /**
     * Escapes the LIKE wildcards of a search term so that it only matches literally.
     */
    protected function like(string $term): string
    {
        return '%'.str_replace(['\\', '%', '_'], ['\\\\', '\\%', '\\_'], mb_strtolower(trim($term))).'%';
    }

    /**
     * @return array<string, mixed>
     */
    protected function limitProperty(): array
    {
        return ['type' => 'integer', 'minimum' => 1, 'maximum' => (int) config('mcp_server.max_search_results', 50), 'description' => 'Maximum number of results (default 20).'];
    }
}
