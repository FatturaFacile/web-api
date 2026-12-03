<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Carbon\CarbonImmutable;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\HumanResources\Casts\UtcInstant;
use Modules\HumanResources\Enums\WorkLocation;
use Modules\HumanResources\Models\Concerns\ProtectsTimeRecord;
use Modules\HumanResources\Services\TimeTracking\SwissWorkingTimeRules;

/**
 * A daily working time record for employees with simplified recording (art. 73b OLL 1): only the daily duration, plus
 * start and end for night or Sunday work.
 *
 * @property CarbonImmutable|null $start_time
 * @property CarbonImmutable|null $end_time
 * @property WorkLocation|null $work_location
 * @property string|null $work_location_note
 */
final class TimeDailyRecord extends BaseEnterpriseModel
{
    use ProtectsTimeRecord;

    protected $table = 'time_daily_records';

    protected function casts(): array
    {
        return [
            'work_date' => 'date',
            'worked_minutes' => 'integer',
            'start_time' => UtcInstant::class,
            'end_time' => UtcInstant::class,
            'qualifying_break_minutes' => 'integer',
            'work_location' => WorkLocation::class,
        ];
    }

    /**
     * The values kept in the history of the changes.
     *
     * @return array<string, mixed>
     */
    public function auditValues(): array
    {
        return [
            'work_date' => $this->work_date->format('Y-m-d'),
            'worked_minutes' => $this->worked_minutes,
            'start_time' => $this->start_time === null ? null : SwissWorkingTimeRules::toLocal($this->start_time)->toIso8601String(),
            'end_time' => $this->end_time === null ? null : SwissWorkingTimeRules::toLocal($this->end_time)->toIso8601String(),
            'note' => $this->note,
            ...($this->work_location === null ? [] : ['work_location' => $this->work_location->value, 'work_location_note' => $this->work_location_note]),
        ];
    }
}
