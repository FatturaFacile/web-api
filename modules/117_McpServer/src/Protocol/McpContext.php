<?php

declare(strict_types=1);

namespace Modules\McpServer\Protocol;

use Modules\McpServer\Models\McpConnection;

/**
 * Who is calling: the connection and the tenant it is bound to. The tenant comes only from the stored connection,
 * never from the request.
 */
final readonly class McpContext
{
    public function __construct(
        public McpConnection $connection,
        public string $tenantId,
        public ?string $userId,
    ) {}
}
