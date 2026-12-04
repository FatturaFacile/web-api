<?php

declare(strict_types=1);

namespace Modules\McpServer\Contracts;

use Modules\McpServer\Protocol\McpContext;

interface McpTool
{
    /**
     * Stable snake_case tool name, as clients call it.
     */
    public function name(): string;

    public function title(): string;

    public function description(): string;

    /**
     * JSON Schema (draft 2020-12) of the arguments object.
     *
     * @return array<string, mixed>
     */
    public function inputSchema(): array;

    /**
     * Whether the tool changes data (needs the write scope).
     */
    public function isWrite(): bool;

    /**
     * Runs the tool for the tenant of the connection and returns its structured result.
     *
     * @param  array<string, mixed>  $arguments  already checked against inputSchema()
     * @return array<string, mixed>
     */
    public function execute(array $arguments, McpContext $context): array;
}
