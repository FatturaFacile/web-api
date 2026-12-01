<?php

declare(strict_types=1);

namespace Modules\AttendanceTracking\Domain\ValueObjects;

use Modules\AttendanceTracking\Domain\Enums\AnomalyCode;
use Modules\AttendanceTracking\Domain\Enums\AnomalySeverity;

/**
 * A finding of the labour law evaluation: the stable code, the severity and the numbers the message needs.
 */
final readonly class LaborAnomaly
{
    /**
     * @param  array<string, int|float|string>  $params
     */
    public function __construct(
        public AnomalyCode $code,
        public AnomalySeverity $severity,
        public array $params = [],
    ) {}

    /**
     * @return array{code: string, severity: string, params: array<string, int|float|string>}
     */
    public function toArray(): array
    {
        return ['code' => $this->code->value, 'severity' => $this->severity->value, 'params' => $this->params];
    }
}
