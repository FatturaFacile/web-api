<?php

declare(strict_types=1);

namespace Modules\McpServer\Protocol;

use RuntimeException;

/**
 * A tool could not do what was asked for a reason the AI client should see (record not found, rule violated). It is
 * reported as a tool result with isError, not as a protocol error.
 */
final class ToolExecutionException extends RuntimeException {}
