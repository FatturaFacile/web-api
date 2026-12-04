<?php

declare(strict_types=1);

namespace Modules\HumanResources\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * Log of a sent HR deadline alert: each threshold is sent once per deadline.
 *
 * @property string $subject_type contract_end, probation_end or residence_permit
 * @property string $subject_id
 * @property int $threshold_days 60, 30 or 7
 * @property Carbon $alert_date the deadline the alert is about
 * @property int $recipients_count
 */
final class HrDeadlineAlert extends BaseEnterpriseModel
{
    protected $table = 'hr_deadline_alerts';

    protected function casts(): array
    {
        return ['alert_date' => 'date', 'threshold_days' => 'integer', 'recipients_count' => 'integer'];
    }
}
