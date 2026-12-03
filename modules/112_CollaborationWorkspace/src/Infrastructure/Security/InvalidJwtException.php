<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Infrastructure\Security;

use RuntimeException;

/**
 * A token that is malformed, signed by an unknown key, expired or issued for somebody else. The message is for the log, never for the caller.
 */
final class InvalidJwtException extends RuntimeException {}
