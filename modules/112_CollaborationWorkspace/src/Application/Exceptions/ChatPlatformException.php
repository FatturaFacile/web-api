<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Exceptions;

use RuntimeException;

/**
 * A call to Slack, Microsoft or Google that failed. The message is safe to log: it never contains a token.
 */
final class ChatPlatformException extends RuntimeException {}
