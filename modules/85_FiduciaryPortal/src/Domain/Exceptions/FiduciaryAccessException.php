<?php

declare(strict_types=1);

namespace Modules\FiduciaryPortal\Domain\Exceptions;

use RuntimeException;

/**
 * An invitation or grant cannot be used. The message never says which check failed, so a token cannot be probed.
 */
final class FiduciaryAccessException extends RuntimeException {}
