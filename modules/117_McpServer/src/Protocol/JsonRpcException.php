<?php

declare(strict_types=1);

namespace Modules\McpServer\Protocol;

use RuntimeException;

/**
 * A JSON-RPC 2.0 error: carries the protocol error code and optional data.
 */
final class JsonRpcException extends RuntimeException
{
    public const int ParseError = -32700;

    public const int InvalidRequest = -32600;

    public const int MethodNotFound = -32601;

    public const int InvalidParams = -32602;

    public const int InternalError = -32603;

    public const int ResourceNotFound = -32002;

    public const int Forbidden = -32001;

    /**
     * @param  array<string, mixed>|null  $data
     */
    public function __construct(int $code, string $message, public readonly ?array $data = null)
    {
        parent::__construct($message, $code);
    }
}
