<?php

declare(strict_types=1);

namespace Modules\Wms\Vlm\Exceptions;

use RuntimeException;

/**
 * The lift gateway could not be reached or answered with a transport error.
 */
final class VlmGatewayException extends RuntimeException {}
