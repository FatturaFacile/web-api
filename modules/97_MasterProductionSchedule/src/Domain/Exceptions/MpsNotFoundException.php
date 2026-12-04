<?php

declare(strict_types=1);

namespace Modules\MasterProductionSchedule\Domain\Exceptions;

/**
 * A horizon, item schedule or bucket does not exist for the tenant (maps to HTTP 404).
 */
final class MpsNotFoundException extends MpsException {}
