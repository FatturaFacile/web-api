<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Exceptions;

use RuntimeException;

/**
 * A business rule of the master production schedule was violated (maps to HTTP 422).
 */
class MpsException extends RuntimeException {}
