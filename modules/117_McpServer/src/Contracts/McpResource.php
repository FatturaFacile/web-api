<?php

declare(strict_types=1);

namespace Modules\McpServer\Contracts;

use Modules\McpServer\Protocol\McpContext;

interface McpResource
{
    /**
     * Resource URI, e.g. fatturafacile://settings/fiscal.
     */
    public function uri(): string;

    public function name(): string;

    public function description(): string;

    /**
     * Contents of the resource for the tenant of the connection (serialised as JSON text).
     *
     * @return array<string, mixed>
     */
    public function read(McpContext $context): array;
}
