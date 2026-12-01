<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Exceptions;

/**
 * An edit inside the Frozen zone (or of a locked or released bucket) lacks the management override or its audit note.
 */
final class TimeFenceViolationException extends MpsException {}
