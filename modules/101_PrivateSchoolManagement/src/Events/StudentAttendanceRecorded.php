<?php

declare(strict_types=1);

namespace Modules\PrivateSchoolManagement\Events;

use Illuminate\Foundation\Events\Dispatchable;
use Illuminate\Queue\SerializesModels;
use Modules\PrivateSchoolManagement\Models\ClassAttendanceLog;

class StudentAttendanceRecorded
{
    use Dispatchable;
    use SerializesModels;

    public function __construct(
        public readonly ClassAttendanceLog $attendanceLog,
    ) {}
}
