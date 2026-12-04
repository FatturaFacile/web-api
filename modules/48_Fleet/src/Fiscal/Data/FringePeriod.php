<?php

declare(strict_types=1);

namespace Modules\Fleet\Fiscal\Data;

use Carbon\CarbonInterface;

/**
 * The month of a fringe benefit calculation and the days of it the vehicle was assigned to the employee.
 */
final readonly class FringePeriod
{
    public function __construct(
        public int $year,
        public int $month,
        public int $assignedDays,
        public int $daysInMonth,
        public ?CarbonInterface $assignmentStart = null,
    ) {}

    public function label(): string
    {
        return sprintf('%04d-%02d', $this->year, $this->month);
    }
}
