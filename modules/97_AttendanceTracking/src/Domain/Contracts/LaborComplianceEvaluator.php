<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\Contracts;

use Modules\AttendanceTracking\Domain\Enums\Jurisdiction;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborInput;
use Modules\AttendanceTracking\Domain\ValueObjects\LaborVerdict;

/**
 * Judges one working day against the labour law of a jurisdiction. Pure: no storage, no clock.
 */
interface LaborComplianceEvaluator
{
    public function jurisdiction(): Jurisdiction;

    public function evaluate(LaborInput $input): LaborVerdict;
}
